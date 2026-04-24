using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using AppsCore;
using myProjectStart.Models;
using myProjectStart.Services;
using myProjectStart.ViewModels;

namespace myProjectStart.Controllers
{
    [CodeAuthorize(Role.SUPERVISOR)] //Scegliere un ruolo solo
    public class AppUserController : Controller
    {
        private dbContext db = new dbContext();

        // GET: AppUser
        public ActionResult Index()
        {
            var Model = new AppUserViewModel();
            var URL = $"{Code_util.AppSettingsGetValue("PeopleUrl")}home/getallusers";
            var output = WebRequestHelper.MakeRequest<List<UserApi>>(URL);
            Model.UserList = new SelectList(output.Where(x => x.UserTypeID == 1 || x.UserTypeID == 2).OrderBy(x => x.UserCompleteName), "UserID", "UserCompleteName");
            Model.Users = db.AppUser.ToList();

            return View(Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(AppUserViewModel Model)
        {
            if (Model.UserID != null)
            {
                var uz = db.AppUser.SingleOrDefault(x => x.UserID == Model.UserID);
                if (uz != null) return RedirectToAction("Index");

                var URL = $"{Code_util.AppSettingsGetValue("PeopleUrl")}home/getuserdata?userid={Model.UserID}";
                var output = WebRequestHelper.MakeRequest<List<UserApi>>(URL);
                if (output != null && output.Count() > 0)
                {
                    var uo = output.First();

                    var uu = new AppUser();
                    uu.UserID = uo.UserID;
                    uu.Firstname = uo.UserName;
                    uu.Surname = uo.UserSurname;
                    uu.CompleteName = uo.UserCompleteName;
                    uu.Email = uo.UserEmail;
                    uu.CompanyID = uo.CompanyID;
                    uu.Language = uo.LanguageID;
                    uu.DateFormat = uo.DateFormat;
                    uu.TimeAMPM = uo.TimeAMPM;
                    uu.NumberDecimalSeparator = uo.NumberDecimalSeparator;
                    uu.NumberGroupSeparator = uo.NumberGroupSeparator;
                    uu.PasswordExternal = "";
                    uu.LastAccess = null;
                    uu.isEnabled = true;
                    uu.Inserted = DateTime.Now;
                    uu.InsertedBy = mySession.Current.Username;
                    uu.Modified = DateTime.Now;
                    uu.ModifiedBy = mySession.Current.Username;
                    db.AppUser.Add(uu);
                    db.SaveChanges();
                    uu.AppUserRole.Add(new AppUserRole
                    {
                        UserID = uu.UserID,
                        RoleID = "USER",
                        isEnabled = true,
                        Inserted = DateTime.Now,
                        InsertedBy = mySession.Current.Username,
                        Modified = DateTime.Now,
                        ModifiedBy = mySession.Current.Username
                    });
                    db.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            var URL2 = $"{Code_util.AppSettingsGetValue("PeopleUrl")}home/getallusers";
            var output2 = WebRequestHelper.MakeRequest<List<UserApi>>(URL2);
            Model.UserList = new SelectList(output2.Where(x => x.UserTypeID == 1 || x.UserTypeID == 2).OrderBy(x => x.UserCompleteName), "UserID", "UserCompleteName");
            Model.Users = db.AppUser.ToList();

            return View(Model);
        }




        // GET: AppUser/Edit/5
        public ActionResult Edit(string UserID)
        {
            if (UserID == null) return null;
            var appUser = db.AppUser.SingleOrDefault(c => c.UserID == UserID);
            if (appUser == null) return null;
            var ListLang = db.AppLanguage.OrderBy(x => x.LanguageID).ToList();
            foreach (var l1 in ListLang) { l1.LanguageDescr = l1.LanguageDescr.Translate(); }
            
            var Model = new AppUserEditViewModel
            {
                AppUser = appUser,
                AppLanguageSelectList = new SelectList(ListLang, "LanguageID", "LanguageDescr")
            };
            
            return View(Model);
        }


        // POST: AppUser/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AppUserEditViewModel Model)
        {
            if (ModelState.IsValid)
            {
                var ModelUpdate = db.AppUser.Single(c => c.UserID == Model.AppUser.UserID);
                ModelUpdate.Firstname = Model.AppUser.Firstname;
                ModelUpdate.Surname = Model.AppUser.Surname;
                ModelUpdate.CompleteName = Model.AppUser.CompleteName;
                ModelUpdate.Email = Model.AppUser.Email;
                ModelUpdate.CompanyID = Model.AppUser.CompanyID;
                ModelUpdate.Language = Model.AppUser.Language;
                ModelUpdate.DateFormat = Model.AppUser.DateFormat;
                ModelUpdate.TimeAMPM = Model.AppUser.TimeAMPM;
                ModelUpdate.NumberDecimalSeparator = Model.AppUser.NumberDecimalSeparator;
                ModelUpdate.NumberGroupSeparator = Model.AppUser.NumberGroupSeparator;
                ModelUpdate.LastAccess = Model.AppUser.LastAccess;
                ModelUpdate.isEnabled = Model.AppUser.isEnabled;

                ModelUpdate.Modified = DateTime.Now;
                ModelUpdate.ModifiedBy = mySession.Current.Username;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            var ListLang = db.AppLanguage.OrderBy(x => x.LanguageID).ToList();
            foreach (var l1 in ListLang) { l1.LanguageDescr = l1.LanguageDescr.Translate(); }
            Model.AppLanguageSelectList = new SelectList(ListLang, "LanguageID", "LanguageDescr");
            return View(Model);
        }


        public ActionResult UserRoles(string UserID)
        {
            if (UserID == null) return RedirectToAction("Index");

            var Model = new UserRolesViewModel();
            Model.UserID = UserID;
            Model.myUser = db.AppUser.Single(z => z.UserID == UserID);
            Model.AssignedRoles = db.AppUserRole.Where(x => x.UserID == UserID).ToList();
            Model.AppRole = db.AppRole.ToList();
            foreach (var a1 in Model.AssignedRoles)
            {
                if (Model.myRolesInfo != "") Model.myRolesInfo += ";";
                Model.myRolesInfo += a1.RoleID;
            }

            return View(Model);
        }

        [HttpPost]
        public ActionResult UserRoles(UserRolesViewModel Model)
        {
            if (Model.myRolesInfo == "")
            {
                if (db.AppUserRole.Count(x => x.UserID == Model.UserID) > 0)
                {
                    db.AppUserRole.RemoveRange(db.AppUserRole.Where(x => x.UserID == Model.UserID));
                    db.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            else
            {
                if (db.AppUserRole.Count(x => x.UserID == Model.UserID) > 0)
                {
                    db.AppUserRole.RemoveRange(db.AppUserRole.Where(x => x.UserID == Model.UserID));
                    db.SaveChanges();
                }
                var ss = (Model.myRolesInfo ?? "").Split(';');
                foreach (var s1 in ss)
                {
                    if (s1 != "")
                    {
                        var nn = new AppUserRole();
                        nn.UserID = Model.UserID;
                        nn.RoleID = s1;
                        nn.isEnabled = true;
                        nn.Inserted = DateTime.Now;
                        nn.InsertedBy = mySession.Current.Username;
                        nn.Modified = DateTime.Now;
                        nn.ModifiedBy = mySession.Current.Username;
                        db.AppUserRole.Add(nn);
                        db.SaveChanges();
                    }
                }

            }

            return RedirectToAction("Index");
        }


        public ActionResult UserDelete(string UserID)
        {
            var uu = db.AppUser.SingleOrDefault(x => x.UserID == UserID);
            if (uu == null) return RedirectToAction("Index");
            try
            {
                db.AppUser.Remove(uu);
                db.SaveChanges();
            }
            catch
            {

            }

            return RedirectToAction("Index");
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}