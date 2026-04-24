using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;
using myProjectStartCore.Services;
using myProjectStartCore.ViewModels;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.SUPERVISOR)]
    public class AppUserController : Controller
    {
        private readonly AppDbContext _db;

        private const string SETTING_SEARCHNAME = "APPUSER_SEARCHNAME";
        private const string SETTING_SEARCHROLES = "APPUSER_SEARCHROLES";
        private const string SETTING_GRID_USERS = "APPUSER_GRID_USERS";
        private const string SETTING_GRID_ROLES = "APPUSER_GRID_ROLES";

        public AppUserController(AppDbContext db)
        {
            _db = db;
        }

        // GET: AppUser
        public IActionResult Index()
        {
            var model = new AppUserViewModel();
            var currentUser = MySession.Current!.Username;

            model.SearchName = GetUserSetting(currentUser, SETTING_SEARCHNAME);
            var savedRoles = GetUserSetting(currentUser, SETTING_SEARCHROLES);
            if (!string.IsNullOrEmpty(savedRoles))
                model.SelectedRoleList = savedRoles.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

            model.AllRoleList = _db.AppRole.Where(r => r.isEnabled).OrderBy(r => r.RoleID).ToList();

            IQueryable<AppUser> query = _db.AppUser
                .Include(u => u.AppUserRole)
                    .ThenInclude(ur => ur.AppRole)
                .Include(u => u.AppCompany);

            if (!string.IsNullOrWhiteSpace(model.SearchName))
            {
                var searchTerm = model.SearchName.Trim().ToLower();
                query = query.Where(u =>
                    u.CompleteName.ToLower().Contains(searchTerm) ||
                    u.Firstname.ToLower().Contains(searchTerm) ||
                    u.Surname.ToLower().Contains(searchTerm));
            }

            if (model.SelectedRoleList.Count > 0)
                query = query.Where(u => u.AppUserRole.Any(ur => model.SelectedRoleList.Contains(ur.RoleID)));

            model.Users = query.ToList();

            return View(model);
        }

        // POST: AppUser/Search
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Search(AppUserViewModel model)
        {
            var currentUser = MySession.Current!.Username;

            // Save search criteria to AppUserSettings
            SaveUserSetting(currentUser, SETTING_SEARCHNAME, model.SearchName ?? "");
            SaveUserSetting(currentUser, SETTING_SEARCHROLES, string.Join(",", model.SelectedRoleList ?? new List<string>()));

            return RedirectToAction("Index");
        }

        // POST: AppUser/ClearSearch
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearSearch()
        {
            var currentUser = MySession.Current!.Username;

            SaveUserSetting(currentUser, SETTING_SEARCHNAME, "");
            SaveUserSetting(currentUser, SETTING_SEARCHROLES, "");

            return RedirectToAction("Index");
        }

        private string GetUserSetting(string userID, string settingID)
        {
            var setting = _db.AppUserSettings
                .FirstOrDefault(s => s.UserID == userID && s.UserSettingID == settingID);
            return setting?.UserSettingValue ?? "";
        }

        private void SaveUserSetting(string userID, string settingID, string value)
        {
            // Ensure the parent AppSettingsUser record exists (FK requirement)
            var settingDef = _db.AppSettingsUser.FirstOrDefault(s => s.UserSettingID == settingID);
            if (settingDef == null)
            {
                _db.AppSettingsUser.Add(new AppSettingsUser
                {
                    UserSettingID = settingID,
                    UserSettingDescription = settingID,
                    isEnabled = true,
                    rowOrder = 0,
                    Inserted = DateTime.Now,
                    InsertedBy = MySession.Current!.Username,
                    Modified = DateTime.Now,
                    ModifiedBy = MySession.Current!.Username
                });
                _db.SaveChanges();
            }

            var setting = _db.AppUserSettings
                .FirstOrDefault(s => s.UserID == userID && s.UserSettingID == settingID);

            if (setting != null)
            {
                setting.UserSettingValue = value;
            }
            else
            {
                _db.AppUserSettings.Add(new AppUserSettings
                {
                    UserID = userID,
                    UserSettingID = settingID,
                    UserSettingValue = value
                });
            }

            _db.SaveChanges();
        }

        // GET: AppUser/GetAddUserFromPeopleModal
        public IActionResult GetAddUserFromPeopleModal()
        {
            return PartialView("_AddUserFromPeopleModal");
        }

        // POST: AppUser/SearchPeopleUsers (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SearchPeopleUsers(string searchTerm)
        {
            var url = $"{CodeUtil.AppSettingsGetValue("PeopleUrl")}home/getallusers";
            var allUsers = WebRequestHelper.MakeRequest<List<UserApi>>(url);
            if (allUsers == null)
                return Json(new { success = false, message = "#CHECK-ENABLED-API-ERROR".Translate() });

            var existingIds = _db.AppUser.Select(u => u.UserID).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var term = (searchTerm ?? "").Trim().ToLower();

            var results = allUsers
                .Where(x => (x.UserTypeID == 1 || x.UserTypeID == 2) && !existingIds.Contains(x.UserID))
                .Where(x => string.IsNullOrEmpty(term) ||
                    (x.UserCompleteName ?? "").ToLower().Contains(term) ||
                    (x.UserID ?? "").ToLower().Contains(term) ||
                    (x.UserEmail ?? "").ToLower().Contains(term))
                .OrderBy(x => x.UserCompleteName)
                .Take(50)
                .Select(x => new { x.UserID, x.UserCompleteName, x.UserEmail, x.CompanyID, x.CompanyDescr, x.LocationDescr, x.DepartmentDescr, x.EmployeeJobDescription })
                .ToList();

            return Json(new { success = true, results });
        }

        // POST: AppUser/AddUserFromPeople (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddUserFromPeople(string userID, string? locationDescr = null, string? departmentDescr = null, string? jobDescription = null)
        {
            if (string.IsNullOrEmpty(userID))
                return Json(new { success = false, message = "#MANDATORY-FIELD".Translate() });

            var existingUser = _db.AppUser.SingleOrDefault(x => x.UserID == userID);
            if (existingUser != null)
                return Json(new { success = false, message = "#USER-ALREADY-EXISTS".Translate() });

            var url = $"{CodeUtil.AppSettingsGetValue("PeopleUrl")}home/getuserdata?userid={userID}";
            var output = WebRequestHelper.MakeRequest<List<UserApi>>(url);
            if (output == null || output.Count == 0)
                return Json(new { success = false, message = "#CHECK-ENABLED-API-ERROR".Translate() });

            var uo = output.First();
            var now = DateTime.Now;
            var currentUser = MySession.Current!.Username;

            EnsureCompanyExists(uo.CompanyID, uo.CompanyDescr, currentUser, now);

            var newUser = new AppUser
            {
                UserID = uo.UserID,
                Firstname = uo.UserName,
                Surname = uo.UserSurname,
                CompleteName = uo.UserCompleteName,
                Email = uo.UserEmail,
                CompanyID = uo.CompanyID,
                Language = uo.LanguageID,
                DateFormat = uo.DateFormat,
                TimeAMPM = uo.TimeAMPM,
                NumberDecimalSeparator = uo.NumberDecimalSeparator,
                NumberGroupSeparator = uo.NumberGroupSeparator,
                LocationDescr = !string.IsNullOrWhiteSpace(uo.LocationDescr) ? uo.LocationDescr
                              : !string.IsNullOrWhiteSpace(locationDescr) ? locationDescr!.Trim() : null,
                DepartmentDescr = !string.IsNullOrWhiteSpace(uo.DepartmentDescr) ? uo.DepartmentDescr
                                : !string.IsNullOrWhiteSpace(departmentDescr) ? departmentDescr!.Trim() : null,
                EmployeeJobDescription = !string.IsNullOrWhiteSpace(uo.EmployeeJobDescription) ? uo.EmployeeJobDescription
                                       : !string.IsNullOrWhiteSpace(jobDescription) ? jobDescription!.Trim() : null,
                PasswordExternal = "",
                LastAccess = null,
                isEnabled = true,
                Inserted = now,
                InsertedBy = currentUser,
                Modified = now,
                ModifiedBy = currentUser
            };
            _db.AppUser.Add(newUser);
            _db.AppUserRole.Add(new AppUserRole
            {
                UserID = newUser.UserID,
                RoleID = "USER",
                isEnabled = true,
                Inserted = now,
                InsertedBy = currentUser,
                Modified = now,
                ModifiedBy = currentUser
            });
            _db.SaveChanges();

            return Json(new { success = true, message = "#SAVED-SUCCESSFULLY".Translate() });
        }

        // GET: AppUser/GetCreateExternalUserModal
        public IActionResult GetCreateExternalUserModal()
        {
            var listLang = _db.AppLanguage.OrderBy(x => x.LanguageID).ToList();
            foreach (var l1 in listLang) { l1.LanguageDescr = l1.LanguageDescr.Translate(); }
            var model = new CreateExternalUserViewModel
            {
                AppLanguageSelectList = new SelectList(listLang, "LanguageID", "LanguageDescr"),
                Language = listLang.FirstOrDefault()?.LanguageID ?? "EN",
                CompanyID = "EXT"
            };
            return PartialView("_CreateExternalUserModal", model);
        }

        // POST: AppUser/CreateExternalUser (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateExternalUser(CreateExternalUserViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Firstname) || string.IsNullOrWhiteSpace(model.Surname))
                return Json(new { success = false, message = "#MANDATORY-FIELD".Translate() });
            if (model.Password != model.ConfirmPassword)
                return Json(new { success = false, message = "#PASSWORD-MISMATCH".Translate() });
            if (model.Password.Length < 6)
                return Json(new { success = false, message = "#PASSWORD-MIN-LENGTH".Translate() });

            var baseId = GenerateExternalUserID(model.Firstname, model.Surname);
            var userID = baseId;
            var suffix = 2;
            while (_db.AppUser.Any(x => x.UserID == userID))
            {
                userID = baseId + suffix;
                suffix++;
            }

            var completeName = $"{model.Firstname.Trim()} {model.Surname.Trim()}".Trim();
            var now = DateTime.Now;
            var currentUser = MySession.Current!.Username;

            var newUser = new AppUser
            {
                UserID = userID,
                Firstname = model.Firstname.Trim(),
                Surname = model.Surname.Trim(),
                CompleteName = completeName,
                Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
                CompanyID = model.CompanyID?.Trim() ?? "EXT",
                Language = model.Language?.Trim() ?? "EN",
                DateFormat = "dd/MM/yyyy",
                TimeAMPM = false,
                NumberDecimalSeparator = ",",
                NumberGroupSeparator = ".",
                PasswordExternal = null,
                PasswordHash = PasswordHashHelper.HashPassword(model.Password),
                LastAccess = null,
                isEnabled = true,
                Inserted = now,
                InsertedBy = currentUser,
                Modified = now,
                ModifiedBy = currentUser
            };
            _db.AppUser.Add(newUser);
            _db.AppUserRole.Add(new AppUserRole
            {
                UserID = newUser.UserID,
                RoleID = "USER",
                isEnabled = true,
                Inserted = now,
                InsertedBy = currentUser,
                Modified = now,
                ModifiedBy = currentUser
            });
            _db.SaveChanges();

            return Json(new { success = true, message = "#SAVED-SUCCESSFULLY".Translate() });
        }

        /// <summary>Generates UserID as ext + lowercase alphanumeric firstname + surname (e.g. extjohndoe).</summary>
        private static string GenerateExternalUserID(string firstname, string surname)
        {
            var norm = new string((firstname + surname).Where(c => char.IsLetterOrDigit(c)).ToArray()).ToLowerInvariant();
            return "ext" + (string.IsNullOrEmpty(norm) ? "user" : norm);
        }


        // GET: AppUser/Edit
        public IActionResult Edit(string UserID)
        {
            if (UserID == null) return RedirectToAction("Index");

            var appUser = _db.AppUser.SingleOrDefault(c => c.UserID == UserID);
            if (appUser == null) return RedirectToAction("Index");

            var listLang = _db.AppLanguage.OrderBy(x => x.LanguageID).ToList();
            foreach (var l1 in listLang) { l1.LanguageDescr = l1.LanguageDescr.Translate(); }

            var listCompany = _db.AppCompany.Where(c => c.isEnabled).OrderBy(c => c.CompanyDescr).ToList();

            var model = new AppUserEditViewModel
            {
                AppUser = appUser,
                AppLanguageSelectList = new SelectList(listLang, "LanguageID", "LanguageDescr"),
                AppCompanySelectList = new SelectList(listCompany, "CompanyID", "CompanyDescr")
            };

            return View(model);
        }

        // POST: AppUser/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AppUserEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var modelUpdate = _db.AppUser.Single(c => c.UserID == model.AppUser.UserID);
                modelUpdate.Firstname = model.AppUser.Firstname;
                modelUpdate.Surname = model.AppUser.Surname;
                modelUpdate.CompleteName = model.AppUser.CompleteName;
                modelUpdate.Email = model.AppUser.Email;
                modelUpdate.CompanyID = model.AppUser.CompanyID;
                modelUpdate.Language = model.AppUser.Language;
                modelUpdate.DateFormat = model.AppUser.DateFormat;
                modelUpdate.TimeAMPM = model.AppUser.TimeAMPM;
                modelUpdate.NumberDecimalSeparator = model.AppUser.NumberDecimalSeparator;
                modelUpdate.NumberGroupSeparator = model.AppUser.NumberGroupSeparator;
                modelUpdate.LocationDescr = model.AppUser.LocationDescr;
                modelUpdate.DepartmentDescr = model.AppUser.DepartmentDescr;
                modelUpdate.EmployeeJobDescription = model.AppUser.EmployeeJobDescription;
                modelUpdate.LastAccess = model.AppUser.LastAccess;
                modelUpdate.isEnabled = model.AppUser.isEnabled;

                modelUpdate.Modified = DateTime.Now;
                modelUpdate.ModifiedBy = MySession.Current!.Username;
                _db.SaveChanges();

                return RedirectToAction("Index");
            }

            var listLang = _db.AppLanguage.OrderBy(x => x.LanguageID).ToList();
            foreach (var l1 in listLang) { l1.LanguageDescr = l1.LanguageDescr.Translate(); }
            model.AppLanguageSelectList = new SelectList(listLang, "LanguageID", "LanguageDescr");
            model.AppCompanySelectList = new SelectList(_db.AppCompany.Where(c => c.isEnabled).OrderBy(c => c.CompanyDescr).ToList(), "CompanyID", "CompanyDescr");

            return View(model);
        }

        // GET: AppUser/UserRoles
        public IActionResult UserRoles(string UserID)
        {
            if (UserID == null) return RedirectToAction("Index");

            var model = new UserRolesViewModel
            {
                UserID = UserID,
                myUser = _db.AppUser.Single(z => z.UserID == UserID),
                AssignedRoles = _db.AppUserRole.Where(x => x.UserID == UserID).ToList(),
                AppRole = _db.AppRole.ToList()
            };

            return View(model);
        }

        // POST: AppUser/UserRoles
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UserRoles(UserRolesViewModel model, List<string> SelectedRoles)
        {
            var existingRoles = _db.AppUserRole.Where(x => x.UserID == model.UserID).ToList();
            if (existingRoles.Count > 0)
            {
                _db.AppUserRole.RemoveRange(existingRoles);
                _db.SaveChanges();
            }

            if (SelectedRoles != null)
            {
                foreach (var roleId in SelectedRoles)
                {
                    if (!string.IsNullOrEmpty(roleId))
                    {
                        _db.AppUserRole.Add(new AppUserRole
                        {
                            UserID = model.UserID,
                            RoleID = roleId,
                            isEnabled = true,
                            Inserted = DateTime.Now,
                            InsertedBy = MySession.Current!.Username,
                            Modified = DateTime.Now,
                            ModifiedBy = MySession.Current!.Username
                        });
                    }
                }
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Syncs with People API: for users without a password (internal users) that are no longer
        /// in the People API, removes all roles and sets isEnabled = false.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CheckEnabledWithPeopleApi()
        {
            var url = $"{CodeUtil.AppSettingsGetValue("PeopleUrl")}home/getallusers";
            var peopleList = WebRequestHelper.MakeRequest<List<UserApi>>(url);
            if (peopleList == null)
                return Json(new { success = false, message = "#CHECK-ENABLED-API-ERROR".Translate() });

            var peopleUserIds = peopleList.Select(x => x.UserID).ToHashSet(StringComparer.OrdinalIgnoreCase);

            var usersWithoutPassword = _db.AppUser
                .Include(u => u.AppUserRole)
                .Where(u => u.isEnabled && string.IsNullOrEmpty(u.PasswordHash))
                .ToList();

            var updated = 0;
            var currentUser = MySession.Current!.Username;
            var now = DateTime.Now;

            foreach (var user in usersWithoutPassword)
            {
                if (peopleUserIds.Contains(user.UserID)) continue;

                foreach (var ur in user.AppUserRole.ToList())
                    _db.AppUserRole.Remove(ur);
                user.isEnabled = false;
                user.Modified = now;
                user.ModifiedBy = currentUser;
                updated++;
            }

            if (updated > 0)
                _db.SaveChanges();

            return Json(new { success = true, updated, message = string.Format("#CHECK-ENABLED-RESULT".Translate(), updated) });
        }

        // GET: AppUser/Grid
        public IActionResult Grid()
        {
            return View(BuildGridModel());
        }

        // POST: AppUser/GridSearch
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GridSearch(AppUserGridViewModel model)
        {
            var currentUser = MySession.Current!.Username;
            SaveUserSetting(currentUser, SETTING_GRID_USERS, string.Join(",", model.SelectedUserIdList ?? new List<string>()));
            SaveUserSetting(currentUser, SETTING_GRID_ROLES, string.Join(",", model.SelectedRoleIdList ?? new List<string>()));
            return RedirectToAction("Grid");
        }

        // POST: AppUser/GridClearSearch
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GridClearSearch()
        {
            var currentUser = MySession.Current!.Username;
            SaveUserSetting(currentUser, SETTING_GRID_USERS, "");
            SaveUserSetting(currentUser, SETTING_GRID_ROLES, "");
            return RedirectToAction("Grid");
        }

        // POST: AppUser/GridToggleRole (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GridToggleRole([FromBody] GridToggleRoleRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.UserID) || string.IsNullOrEmpty(request.RoleID))
                return Json(new { success = false, message = "#MANDATORY-FIELD".Translate() });

            var existing = _db.AppUserRole.FirstOrDefault(x => x.UserID == request.UserID && x.RoleID == request.RoleID);
            var currentUser = MySession.Current!.Username;
            var now = DateTime.Now;

            if (request.Enabled)
            {
                if (existing == null)
                {
                    _db.AppUserRole.Add(new AppUserRole
                    {
                        UserID = request.UserID,
                        RoleID = request.RoleID,
                        isEnabled = true,
                        Inserted = now,
                        InsertedBy = currentUser,
                        Modified = now,
                        ModifiedBy = currentUser
                    });
                }
                else
                {
                    existing.isEnabled = true;
                    existing.Modified = now;
                    existing.ModifiedBy = currentUser;
                }
            }
            else
            {
                if (existing != null)
                {
                    existing.isEnabled = false;
                    existing.Modified = now;
                    existing.ModifiedBy = currentUser;
                }
            }

            _db.SaveChanges();
            return Json(new { success = true });
        }

        // POST: AppUser/SyncDataFromPeople (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SyncDataFromPeople()
        {
            var url = $"{CodeUtil.AppSettingsGetValue("PeopleUrl")}home/getallusers";
            var peopleList = WebRequestHelper.MakeRequest<List<UserApi>>(url);
            if (peopleList == null)
                return Json(new { success = false, message = "#CHECK-ENABLED-API-ERROR".Translate() });

            var peopleDict = peopleList.ToDictionary(x => x.UserID, x => x, StringComparer.OrdinalIgnoreCase);
            var internalUsers = _db.AppUser
                .Where(u => u.isEnabled && string.IsNullOrEmpty(u.PasswordHash))
                .ToList();

            var updated = 0;
            var currentUser = MySession.Current!.Username;
            var now = DateTime.Now;

            foreach (var user in internalUsers)
            {
                if (!peopleDict.TryGetValue(user.UserID, out var p)) continue;

                bool changed = false;
                if (user.Firstname != p.UserName) { user.Firstname = p.UserName; changed = true; }
                if (user.Surname != p.UserSurname) { user.Surname = p.UserSurname; changed = true; }
                if (user.CompleteName != p.UserCompleteName) { user.CompleteName = p.UserCompleteName; changed = true; }
                if (user.Email != p.UserEmail) { user.Email = p.UserEmail; changed = true; }

                if (!string.IsNullOrWhiteSpace(p.CompanyID))
                {
                    EnsureCompanyExists(p.CompanyID, p.CompanyDescr, currentUser, now);
                    SyncCompanyDescr(p.CompanyID, p.CompanyDescr);
                    if (user.CompanyID != p.CompanyID) { user.CompanyID = p.CompanyID; changed = true; }
                }

                var newLocation = string.IsNullOrWhiteSpace(p.LocationDescr) ? null : p.LocationDescr;
                var newDepartment = string.IsNullOrWhiteSpace(p.DepartmentDescr) ? null : p.DepartmentDescr;

                if (user.LocationDescr != newLocation) { user.LocationDescr = newLocation; changed = true; }
                if (user.DepartmentDescr != newDepartment) { user.DepartmentDescr = newDepartment; changed = true; }

                // Only update EmployeeJobDescription when the API explicitly provides a value;
                // getallusers does not include it, so a missing value must not clear what is already stored.
                if (!string.IsNullOrWhiteSpace(p.EmployeeJobDescription) && user.EmployeeJobDescription != p.EmployeeJobDescription.Trim())
                {
                    user.EmployeeJobDescription = p.EmployeeJobDescription.Trim();
                    changed = true;
                }

                if (changed)
                {
                    user.Modified = now;
                    user.ModifiedBy = currentUser;
                    updated++;
                }
            }

            if (updated > 0)
                _db.SaveChanges();

            return Json(new { success = true, updated, message = string.Format("#SYNC-DATA-RESULT".Translate(), updated) });
        }

        private AppUserGridViewModel BuildGridModel()
        {
            var currentUser = MySession.Current!.Username;
            var model = new AppUserGridViewModel();

            var savedUsers = GetUserSetting(currentUser, SETTING_GRID_USERS);
            if (!string.IsNullOrEmpty(savedUsers))
                model.SelectedUserIdList = savedUsers.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

            var savedRoles = GetUserSetting(currentUser, SETTING_GRID_ROLES);
            if (!string.IsNullOrEmpty(savedRoles))
                model.SelectedRoleIdList = savedRoles.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

            model.AllRoleList = _db.AppRole.Where(r => r.isEnabled).OrderBy(r => r.RoleID).ToList();
            model.AllUserList = _db.AppUser.Where(u => u.isEnabled).OrderBy(u => u.CompleteName).ToList();

            IQueryable<AppUser> query = _db.AppUser
                .Include(u => u.AppUserRole)
                .Where(u => u.isEnabled);

            if (model.SelectedUserIdList.Count > 0)
                query = query.Where(u => model.SelectedUserIdList.Contains(u.UserID));

            if (model.SelectedRoleIdList.Count > 0)
                query = query.Where(u => u.AppUserRole.Any(ur => ur.isEnabled && model.SelectedRoleIdList.Contains(ur.RoleID)));

            model.FilteredUsers = query.OrderBy(u => u.CompleteName).ToList();

            model.UserRoleMap = model.FilteredUsers.ToDictionary(
                u => u.UserID,
                u => u.AppUserRole.Where(ur => ur.isEnabled).Select(ur => ur.RoleID).ToHashSet()
            );

            return model;
        }

        private void EnsureCompanyExists(string companyID, string companyDescr, string currentUser, DateTime now)
        {
            if (string.IsNullOrWhiteSpace(companyID)) return;
            if (_db.AppCompany.Any(c => c.CompanyID == companyID)) return;

            _db.AppCompany.Add(new Models.AppCompany
            {
                CompanyID = companyID,
                CompanyDescr = string.IsNullOrWhiteSpace(companyDescr) ? companyID : companyDescr,
                isEnabled = true,
                Inserted = now,
                InsertedBy = currentUser,
                Modified = now,
                ModifiedBy = currentUser
            });
            _db.SaveChanges();
        }

        private void SyncCompanyDescr(string companyID, string companyDescr)
        {
            if (string.IsNullOrWhiteSpace(companyID) || string.IsNullOrWhiteSpace(companyDescr)) return;
            var company = _db.AppCompany.FirstOrDefault(c => c.CompanyID == companyID);
            if (company != null && company.CompanyDescr != companyDescr)
            {
                company.CompanyDescr = companyDescr;
                _db.SaveChanges();
            }
        }

        // GET: AppUser/UserDelete
        public IActionResult UserDelete(string UserID)
        {
            var user = _db.AppUser.SingleOrDefault(x => x.UserID == UserID);
            if (user == null) return RedirectToAction("Index");

            try
            {
                _db.AppUser.Remove(user);
                _db.SaveChanges();
            }
            catch
            {
            }

            return RedirectToAction("Index");
        }
    }
}
