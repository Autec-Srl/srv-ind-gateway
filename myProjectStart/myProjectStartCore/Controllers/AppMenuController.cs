using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;
using myProjectStartCore.ViewModels;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.ADMIN)]
    public class AppMenuController : Controller
    {
        private readonly AppDbContext _db;

        public AppMenuController(AppDbContext db)
        {
            _db = db;
        }

        // GET: AppMenu
        public IActionResult Index()
        {
            var model = new AppMenuIndexViewModel
            {
                AppMenuList = _db.AppMenu
                    .Include(m => m.AppMenuDetail)
                        .ThenInclude(md => md.AppRole)
                    .Include(m => m.AppRole)
                    .ToList(),
                AppRoleSelectList = new SelectList(_db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
            };
            MySession.Current!.MenuUser = null;
            return View(model);
        }

        public IActionResult Reorder()
        {
            var listMenu = _db.AppMenu.OrderBy(x => x.MenuOrder).ToList();

            var conta = 10;
            foreach (var item in listMenu)
            {
                if (item.MenuOrder != conta)
                {
                    item.MenuOrder = conta;
                    _db.SaveChanges();
                }
                conta += 10;

                var listSubMenu = _db.AppMenuDetail.Where(y => y.MenuID == item.MenuID).OrderBy(x => x.SubMenuOrder).ToList();
                var contaSub = 10;
                foreach (var itemSub in listSubMenu)
                {
                    if (itemSub.SubMenuOrder != contaSub)
                    {
                        itemSub.SubMenuOrder = contaSub;
                        _db.SaveChanges();
                    }
                    contaSub += 10;
                }
            }

            return RedirectToAction("Index");
        }

        // GET: AppMenu/Create
        public IActionResult Create()
        {
            var model = new AppMenuEditViewModel
            {
                AppMenu = new AppMenu(),
                AppRoleSelectList = new SelectList(_db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AppMenuEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                _db.AppMenu.Add(model.AppMenu);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            model.AppRoleSelectList = new SelectList(_db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr");

            return View(model);
        }

        // GET: AppMenu/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var appMenu = _db.AppMenu.SingleOrDefault(c => c.MenuID == id);

            if (appMenu == null) return NotFound();

            var model = new AppMenuEditViewModel
            {
                AppMenu = appMenu,
                AppRoleSelectList = new SelectList(_db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
            };

            return View(model);
        }

        // POST: AppMenu/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AppMenuEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var modelUpdate = _db.AppMenu.Single(c => c.MenuID == model.AppMenu.MenuID);
                modelUpdate.MenuDescr = model.AppMenu.MenuDescr;
                modelUpdate.MenuPage = model.AppMenu.MenuPage;
                modelUpdate.MenuClass = model.AppMenu.MenuClass;
                modelUpdate.MenuOrder = model.AppMenu.MenuOrder;
                modelUpdate.RoleID = model.AppMenu.RoleID;
                modelUpdate.isLink = model.AppMenu.isLink;

                modelUpdate.Modified = DateTime.Now;
                modelUpdate.ModifiedBy = MySession.Current!.Username;
                _db.SaveChanges();

                MySession.Current.MenuUser = null;
                return RedirectToAction("Index");
            }

            model.AppRoleSelectList = new SelectList(_db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr");

            return View(model);
        }

        public IActionResult DeleteMenu(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var model = _db.AppMenu
                .Include(m => m.AppMenuDetail)
                .SingleOrDefault(z => z.MenuID == id.Value);
            if (model != null)
            {
                if (model.AppMenuDetail.Count == 0)
                {
                    _db.AppMenu.Remove(model);
                    _db.SaveChanges();
                }
            }
            return RedirectToAction("Index");
        }

        // GET: AppMenuDetail/Edit/5
        public IActionResult EditSubMenu(int? id)
        {
            if (id == null) return NotFound();

            var appMenuDetail = _db.AppMenuDetail.SingleOrDefault(c => c.SubMenuID == id);

            if (appMenuDetail == null) return NotFound();

            var model = new AppMenuDetailEditViewModel
            {
                AppMenuDetail = appMenuDetail,
                AppRoleSelectList = new SelectList(_db.AppRole.OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
            };

            return View(model);
        }

        // POST: AppMenuDetail/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditSubMenu(AppMenuDetailEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var modelUpdate = _db.AppMenuDetail.Single(c => c.SubMenuID == model.AppMenuDetail.SubMenuID);
                modelUpdate.MenuID = model.AppMenuDetail.MenuID;
                modelUpdate.SubMenuDescr = model.AppMenuDetail.SubMenuDescr;
                modelUpdate.SubMenuPage = model.AppMenuDetail.SubMenuPage;
                modelUpdate.SubMenuClass = model.AppMenuDetail.SubMenuClass;
                modelUpdate.SubMenuOrder = model.AppMenuDetail.SubMenuOrder;
                modelUpdate.RoleID = model.AppMenuDetail.RoleID;
                modelUpdate.ShowMenuLine = model.AppMenuDetail.ShowMenuLine;
                modelUpdate.isLink = model.AppMenuDetail.isLink;
                modelUpdate.Modified = DateTime.Now;
                modelUpdate.ModifiedBy = MySession.Current!.Username;
                _db.SaveChanges();

                MySession.Current.MenuUser = null;

                return RedirectToAction("Index");
            }
            model.AppRoleSelectList = new SelectList(_db.AppRole.OrderBy(x => x.RoleID), "RoleID", "RoleDescr");
            return View(model);
        }

        // GET: AppMenuDetail/Create
        public IActionResult CreateSubMenu(int? MenuID)
        {
            if (MenuID == null) return RedirectToAction("Index");
            var model = new AppMenuDetailEditViewModel
            {
                AppMenuDetail = new AppMenuDetail { MenuID = MenuID.Value },
                AppRoleSelectList = new SelectList(_db.AppRole.OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateSubMenu(AppMenuDetailEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                _db.AppMenuDetail.Add(model.AppMenuDetail);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            model.AppRoleSelectList = new SelectList(_db.AppRole.OrderBy(x => x.RoleID), "RoleID", "RoleDescr");

            return View(model);
        }

        public IActionResult DeleteSubMenu(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var model = _db.AppMenuDetail.SingleOrDefault(z => z.SubMenuID == id.Value);
            if (model != null)
            {
                _db.AppMenuDetail.Remove(model);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // AJAX Endpoints for Modal Editing
        [HttpGet]
        public IActionResult GetMenuModal(int? id)
        {
            if (id == null)
            {
                // Create new
                var model = new AppMenuEditViewModel
                {
                    AppMenu = new AppMenu(),
                    AppRoleSelectList = new SelectList(_db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
                };
                return PartialView("_MenuModal", model);
            }
            else
            {
                // Edit existing
                var appMenu = _db.AppMenu.SingleOrDefault(c => c.MenuID == id);
                if (appMenu == null) return NotFound();

                var model = new AppMenuEditViewModel
                {
                    AppMenu = appMenu,
                    AppRoleSelectList = new SelectList(_db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
                };
                return PartialView("_MenuModal", model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult SaveMenu(AppMenuEditViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (model.AppMenu.MenuID == 0)
                    {
                        // Create new
                        model.AppMenu.Inserted = DateTime.Now;
                        model.AppMenu.InsertedBy = MySession.Current!.Username;
                        model.AppMenu.Modified = DateTime.Now;
                        model.AppMenu.ModifiedBy = MySession.Current.Username;
                        _db.AppMenu.Add(model.AppMenu);
                    }
                    else
                    {
                        // Update existing
                        var modelUpdate = _db.AppMenu.Single(c => c.MenuID == model.AppMenu.MenuID);
                        modelUpdate.MenuDescr = model.AppMenu.MenuDescr;
                        modelUpdate.MenuPage = model.AppMenu.MenuPage;
                        modelUpdate.MenuClass = model.AppMenu.MenuClass;
                        modelUpdate.MenuOrder = model.AppMenu.MenuOrder;
                        modelUpdate.RoleID = model.AppMenu.RoleID;
                        modelUpdate.isLink = model.AppMenu.isLink;
                        modelUpdate.Modified = DateTime.Now;
                        modelUpdate.ModifiedBy = MySession.Current!.Username;
                    }
                    _db.SaveChanges();
                    MySession.Current!.MenuUser = null;

                    return Json(new { success = true, message = "#SAVED-SUCCESSFULLY".Translate() });
                }
                else
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    return Json(new { success = false, message = string.Join(", ", errors) });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult GetSubMenuModal(int? id, int? menuId)
        {
            if (id == null)
            {
                // Create new
                if (menuId == null) return BadRequest();
                var model = new AppMenuDetailEditViewModel
                {
                    AppMenuDetail = new AppMenuDetail { MenuID = menuId.Value },
                    AppRoleSelectList = new SelectList(_db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
                };
                return PartialView("_SubMenuModal", model);
            }
            else
            {
                // Edit existing
                var appMenuDetail = _db.AppMenuDetail.SingleOrDefault(c => c.SubMenuID == id);
                if (appMenuDetail == null) return NotFound();

                var model = new AppMenuDetailEditViewModel
                {
                    AppMenuDetail = appMenuDetail,
                    AppRoleSelectList = new SelectList(_db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
                };
                return PartialView("_SubMenuModal", model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult SaveSubMenu(AppMenuDetailEditViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (model.AppMenuDetail.SubMenuID == 0)
                    {
                        // Create new
                        model.AppMenuDetail.Inserted = DateTime.Now;
                        model.AppMenuDetail.InsertedBy = MySession.Current!.Username;
                        model.AppMenuDetail.Modified = DateTime.Now;
                        model.AppMenuDetail.ModifiedBy = MySession.Current.Username;
                        _db.AppMenuDetail.Add(model.AppMenuDetail);
                    }
                    else
                    {
                        // Update existing
                        var modelUpdate = _db.AppMenuDetail.Single(c => c.SubMenuID == model.AppMenuDetail.SubMenuID);
                        modelUpdate.MenuID = model.AppMenuDetail.MenuID;
                        modelUpdate.SubMenuDescr = model.AppMenuDetail.SubMenuDescr;
                        modelUpdate.SubMenuPage = model.AppMenuDetail.SubMenuPage;
                        modelUpdate.SubMenuClass = model.AppMenuDetail.SubMenuClass;
                        modelUpdate.SubMenuOrder = model.AppMenuDetail.SubMenuOrder;
                        modelUpdate.RoleID = model.AppMenuDetail.RoleID;
                        modelUpdate.ShowMenuLine = model.AppMenuDetail.ShowMenuLine;
                        modelUpdate.isLink = model.AppMenuDetail.isLink;
                        modelUpdate.ShowOnHome = model.AppMenuDetail.ShowOnHome;
                        modelUpdate.Modified = DateTime.Now;
                        modelUpdate.ModifiedBy = MySession.Current!.Username;
                    }
                    _db.SaveChanges();
                    MySession.Current!.MenuUser = null;

                    return Json(new { success = true, message = "#SAVED-SUCCESSFULLY".Translate() });
                }
                else
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    return Json(new { success = false, message = string.Join(", ", errors) });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult UpdateMenuOrder([FromBody] List<int> menuIds)
        {
            try
            {
                // Load all menus at once for better performance
                var menus = _db.AppMenu.Where(m => menuIds.Contains(m.MenuID)).ToList();

                for (int i = 0; i < menuIds.Count; i++)
                {
                    var menuId = menuIds[i];
                    var menu = menus.FirstOrDefault(m => m.MenuID == menuId);
                    if (menu != null)
                    {
                        menu.MenuOrder = i + 1;
                        menu.Modified = DateTime.Now;
                        menu.ModifiedBy = MySession.Current!.Username;
                    }
                }
                _db.SaveChanges();
                MySession.Current!.MenuUser = null;
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult UpdateSubMenuOrder([FromBody] UpdateSubMenuOrderRequest request)
        {
            if (request?.SubMenuIds == null)
                return Json(new { success = false, message = "Invalid request." });
            try
            {
                var menuId = request.MenuId;
                var subMenuIds = request.SubMenuIds;
                // Load all submenus at once for better performance
                var subMenus = _db.AppMenuDetail.Where(m => m.MenuID == menuId && subMenuIds.Contains(m.SubMenuID)).ToList();

                for (int i = 0; i < subMenuIds.Count; i++)
                {
                    var subMenuId = subMenuIds[i];
                    var subMenu = subMenus.FirstOrDefault(m => m.SubMenuID == subMenuId);
                    if (subMenu != null)
                    {
                        subMenu.SubMenuOrder = i + 1;
                        subMenu.Modified = DateTime.Now;
                        subMenu.ModifiedBy = MySession.Current!.Username;
                    }
                }
                _db.SaveChanges();
                MySession.Current!.MenuUser = null;
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult DeleteMenuAjax(int id)
        {
            try
            {
                var menu = _db.AppMenu
                    .Include(m => m.AppMenuDetail)
                    .SingleOrDefault(z => z.MenuID == id);
                if (menu != null)
                {
                    if (menu.AppMenuDetail.Count == 0)
                    {
                        _db.AppMenu.Remove(menu);
                        _db.SaveChanges();
                        MySession.Current!.MenuUser = null;
                        return Json(new { success = true, message = "#DELETED-SUCCESSFULLY".Translate() });
                    }
                    else
                    {
                        return Json(new { success = false, message = "#CANNOT-DELETE-MENU-WITH-SUBMENUS".Translate() });
                    }
                }
                return Json(new { success = false, message = "#MENU-NOT-FOUND".Translate() });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult DeleteSubMenuAjax(int id)
        {
            try
            {
                var subMenu = _db.AppMenuDetail.SingleOrDefault(z => z.SubMenuID == id);
                if (subMenu != null)
                {
                    _db.AppMenuDetail.Remove(subMenu);
                    _db.SaveChanges();
                    MySession.Current!.MenuUser = null;
                    return Json(new { success = true, message = "#DELETED-SUCCESSFULLY".Translate() });
                }
                return Json(new { success = false, message = "#SUBMENU-NOT-FOUND".Translate() });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult MoveMenuToSubmenu(int menuId, int parentMenuId)
        {
            try
            {
                var menu = _db.AppMenu
                    .Include(m => m.AppMenuDetail)
                    .SingleOrDefault(m => m.MenuID == menuId);
                if (menu == null)
                {
                    return Json(new { success = false, message = "#MENU-NOT-FOUND".Translate() });
                }

                // Check if menu has submenus
                if (menu.AppMenuDetail.Any())
                {
                    return Json(new { success = false, message = "#CANNOT-MOVE-MENU-WITH-SUBMENUS".Translate() });
                }

                // Check if parent menu exists
                var parentMenu = _db.AppMenu.SingleOrDefault(m => m.MenuID == parentMenuId);
                if (parentMenu == null)
                {
                    return Json(new { success = false, message = "#PARENT-MENU-NOT-FOUND".Translate() });
                }

                // Get the next submenu order
                var maxOrder = _db.AppMenuDetail.Where(m => m.MenuID == parentMenuId).Max(m => (int?)m.SubMenuOrder) ?? 0;

                // Create new submenu from menu
                var newSubMenu = new AppMenuDetail
                {
                    MenuID = parentMenuId,
                    SubMenuDescr = menu.MenuDescr,
                    SubMenuPage = menu.MenuPage,
                    SubMenuClass = menu.MenuClass,
                    SubMenuOrder = maxOrder + 1,
                    RoleID = menu.RoleID,
                    ShowMenuLine = false,
                    isLink = menu.isLink,
                    Inserted = DateTime.Now,
                    InsertedBy = MySession.Current!.Username,
                    Modified = DateTime.Now,
                    ModifiedBy = MySession.Current.Username
                };

                _db.AppMenuDetail.Add(newSubMenu);
                _db.AppMenu.Remove(menu);
                _db.SaveChanges();
                MySession.Current!.MenuUser = null;

                return Json(new { success = true, message = "#MOVED-TO-SUBMENU-SUCCESSFULLY".Translate() });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult PromoteSubmenuToMenu(int subMenuId)
        {
            try
            {
                var subMenu = _db.AppMenuDetail.SingleOrDefault(m => m.SubMenuID == subMenuId);
                if (subMenu == null)
                {
                    return Json(new { success = false, message = "#SUBMENU-NOT-FOUND".Translate() });
                }

                // Get the next menu order
                var maxOrder = _db.AppMenu.Max(m => (int?)m.MenuOrder) ?? 0;

                // Create new menu from submenu
                var newMenu = new AppMenu
                {
                    MenuDescr = subMenu.SubMenuDescr,
                    MenuPage = subMenu.SubMenuPage,
                    MenuClass = subMenu.SubMenuClass,
                    MenuOrder = maxOrder + 1,
                    RoleID = subMenu.RoleID,
                    isLink = subMenu.isLink,
                    Inserted = DateTime.Now,
                    InsertedBy = MySession.Current!.Username,
                    Modified = DateTime.Now,
                    ModifiedBy = MySession.Current.Username
                };

                _db.AppMenu.Add(newMenu);
                _db.AppMenuDetail.Remove(subMenu);
                _db.SaveChanges();
                MySession.Current!.MenuUser = null;

                return Json(new { success = true, message = "#PROMOTED-TO-MENU-SUCCESSFULLY".Translate() });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }

    /// <summary>Request body for UpdateSubMenuOrder AJAX (JSON).</summary>
    public class UpdateSubMenuOrderRequest
    {
        public int MenuId { get; set; }
        public List<int> SubMenuIds { get; set; } = new List<int>();
    }
}
