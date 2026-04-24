using AppsCore;
using myProjectStart.Models;
using myProjectStart.Services;
using myProjectStart.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace myProjectStart.Controllers
{
	[CodeAuthorize(Role.ADMIN)] //Scegliere un ruolo solo
	public class AppMenuController : Controller
	{
		private dbContext db = new dbContext();

		// GET: AppMenu
		public ActionResult Index()
		{
			var Model = new AppMenuIndexViewModel
			{
				AppMenuList = db.AppMenu.ToList(),
				AppRoleSelectList = new SelectList(db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
			};
			mySession.Current.MenuUser = null;
			return View(Model);
		}

		public ActionResult reorder()
		{
			var ListMenu = db.AppMenu.OrderBy(x => x.MenuOrder).ToList();

			var conta = 10;
			foreach (var item in ListMenu)
			{
				if (item.MenuOrder != conta)
				{
					item.MenuOrder = conta;
					db.SaveChanges();
				}
				conta += 10;

				var LiestSubMenu = db.AppMenuDetail.Where(y => y.MenuID == item.MenuID).OrderBy(x => x.SubMenuOrder).ToList();
				var contaSub = 10;
				foreach (var itemSub in LiestSubMenu)
				{
					if (itemSub.SubMenuOrder != contaSub)
					{
						itemSub.SubMenuOrder = contaSub;
						db.SaveChanges();
					}
					contaSub += 10;
				}
			}

			return RedirectToAction("Index");
		}

		// GET: AppMenu/Create
		public ActionResult Create()
		{
			var Model = new AppMenuEditViewModel
			{
				AppMenu = new AppMenu(),
				AppRoleSelectList = new SelectList(db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
			};

			return View(Model);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Create(AppMenuEditViewModel Model)
		{
			if (ModelState.IsValid)
			{
				db.AppMenu.Add(Model.AppMenu);
				db.SaveChanges();
				return RedirectToAction("Index");
			}

			Model.AppRoleSelectList = new SelectList(db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr");

			return View(Model);
		}



		// GET: AppMenu/Edit/5
		public ActionResult Edit(int? id)
		{
			if (id == null) return null;

			var appMenu = db.AppMenu.SingleOrDefault(c => c.MenuID == id);

			if (appMenu == null) return null;

			var Model = new AppMenuEditViewModel
			{
				AppMenu = appMenu,
				AppRoleSelectList = new SelectList(db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
			};

			return View(Model);
		}


		// POST: AppMenu/Edit/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Edit(AppMenuEditViewModel Model)
		{
			if (ModelState.IsValid)
			{
				var ModelUpdate = db.AppMenu.Single(c => c.MenuID == Model.AppMenu.MenuID);
				ModelUpdate.MenuDescr = Model.AppMenu.MenuDescr;
				ModelUpdate.MenuPage = Model.AppMenu.MenuPage;
				ModelUpdate.MenuClass = Model.AppMenu.MenuClass;
				ModelUpdate.MenuOrder = Model.AppMenu.MenuOrder;
				ModelUpdate.RoleID = Model.AppMenu.RoleID;
				ModelUpdate.isLink = Model.AppMenu.isLink;

				ModelUpdate.Modified = DateTime.Now;
				ModelUpdate.ModifiedBy = mySession.Current.Username;
				db.SaveChanges();

				mySession.Current.MenuUser = null;
				return RedirectToAction("Index");
			}

			Model.AppRoleSelectList = new SelectList(db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr");

			return View(Model);
		}

		public ActionResult DeleteMenu(int? id)
		{
			if (id == null) return RedirectToAction("Index");

			var Model = db.AppMenu.SingleOrDefault(z => z.MenuID == id.Value);
			if (Model != null)
			{
				if (Model.AppMenuDetail.Count() == 0)
				{
					db.AppMenu.Remove(Model);
					db.SaveChanges();
				}
			}
			return RedirectToAction("Index");
		}


		// GET: AppMenuDetail/Edit/5
		public ActionResult EditSubMenu(int? id)
		{
			if (id == null) return null;

			var appMenuDetail = db.AppMenuDetail.SingleOrDefault(c => c.SubMenuID == id);

			if (appMenuDetail == null) return null;

			var Model = new AppMenuDetailEditViewModel
			{
				AppMenuDetail = appMenuDetail,
				AppRoleSelectList = new SelectList(db.AppRole.OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
			};

			return View(Model);
		}


		// POST: AppMenuDetail/Edit/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult EditSubMenu(AppMenuDetailEditViewModel Model)
		{
			if (ModelState.IsValid)
			{
				var ModelUpdate = db.AppMenuDetail.Single(c => c.SubMenuID == Model.AppMenuDetail.SubMenuID);
				ModelUpdate.MenuID = Model.AppMenuDetail.MenuID;
				ModelUpdate.SubMenuDescr = Model.AppMenuDetail.SubMenuDescr;
				ModelUpdate.SubMenuPage = Model.AppMenuDetail.SubMenuPage;
				ModelUpdate.SubMenuClass = Model.AppMenuDetail.SubMenuClass;
				ModelUpdate.SubMenuOrder = Model.AppMenuDetail.SubMenuOrder;
				ModelUpdate.RoleID = Model.AppMenuDetail.RoleID;
				ModelUpdate.ShowMenuLine = Model.AppMenuDetail.ShowMenuLine;
				ModelUpdate.isLink = Model.AppMenuDetail.isLink;
				ModelUpdate.Modified = DateTime.Now;
				ModelUpdate.ModifiedBy = mySession.Current.Username;
				db.SaveChanges();

				mySession.Current.MenuUser = null;

				return RedirectToAction("Index");
			}
			Model.AppRoleSelectList = new SelectList(db.AppRole.OrderBy(x => x.RoleID), "RoleID", "RoleDescr");
			return View(Model);
		}




		// GET: AppMenuDetail/Create
		public ActionResult CreateSubMenu(int? MenuID)
		{
			if (MenuID == null) return RedirectToAction("Index");
			var Model = new AppMenuDetailEditViewModel
			{
				AppMenuDetail = new AppMenuDetail { MenuID = MenuID.Value },
				AppRoleSelectList = new SelectList(db.AppRole.OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
			};

			return View(Model);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult CreateSubMenu(AppMenuDetailEditViewModel Model)
		{
			if (ModelState.IsValid)
			{
				db.AppMenuDetail.Add(Model.AppMenuDetail);
				db.SaveChanges();
				return RedirectToAction("Index");
			}
			Model.AppRoleSelectList = new SelectList(db.AppRole.OrderBy(x => x.RoleID), "RoleID", "RoleDescr");

			return View(Model);
		}



		public ActionResult DeleteSubMenu(int? id)
		{
			if (id == null) return RedirectToAction("Index");

			var Model = db.AppMenuDetail.SingleOrDefault(z => z.SubMenuID == id.Value);
			if (Model != null)
			{
				db.AppMenuDetail.Remove(Model);
				db.SaveChanges();
			}
			return RedirectToAction("Index");
		}

		// AJAX Endpoints for Modal Editing
		[HttpGet]
		public ActionResult GetMenuModal(int? id)
		{
			if (id == null)
			{
				// Create new
				var Model = new AppMenuEditViewModel
				{
					AppMenu = new AppMenu(),
					AppRoleSelectList = new SelectList(db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
				};
				return PartialView("_MenuModal", Model);
			}
			else
			{
				// Edit existing
				var appMenu = db.AppMenu.SingleOrDefault(c => c.MenuID == id);
				if (appMenu == null) return new HttpStatusCodeResult(HttpStatusCode.NotFound);

				var Model = new AppMenuEditViewModel
				{
					AppMenu = appMenu,
					AppRoleSelectList = new SelectList(db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
				};
				return PartialView("_MenuModal", Model);
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public JsonResult SaveMenu(AppMenuEditViewModel Model)
		{
			try
			{
				if (ModelState.IsValid)
				{
					if (Model.AppMenu.MenuID == 0)
					{
						// Create new
						Model.AppMenu.Inserted = DateTime.Now;
						Model.AppMenu.InsertedBy = mySession.Current.Username;
						Model.AppMenu.Modified = DateTime.Now;
						Model.AppMenu.ModifiedBy = mySession.Current.Username;
						db.AppMenu.Add(Model.AppMenu);
					}
					else
					{
						// Update existing
						var ModelUpdate = db.AppMenu.Single(c => c.MenuID == Model.AppMenu.MenuID);
						ModelUpdate.MenuDescr = Model.AppMenu.MenuDescr;
						ModelUpdate.MenuPage = Model.AppMenu.MenuPage;
						ModelUpdate.MenuClass = Model.AppMenu.MenuClass;
						ModelUpdate.MenuOrder = Model.AppMenu.MenuOrder;
						ModelUpdate.RoleID = Model.AppMenu.RoleID;
						ModelUpdate.isLink = Model.AppMenu.isLink;
						ModelUpdate.Modified = DateTime.Now;
						ModelUpdate.ModifiedBy = mySession.Current.Username;
					}
					db.SaveChanges();
					mySession.Current.MenuUser = null;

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
		public ActionResult GetSubMenuModal(int? id, int? menuId)
		{
			if (id == null)
			{
				// Create new
				if (menuId == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
				var Model = new AppMenuDetailEditViewModel
				{
					AppMenuDetail = new AppMenuDetail { MenuID = menuId.Value },
					AppRoleSelectList = new SelectList(db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
				};
				return PartialView("_SubMenuModal", Model);
			}
			else
			{
				// Edit existing
				var appMenuDetail = db.AppMenuDetail.SingleOrDefault(c => c.SubMenuID == id);
				if (appMenuDetail == null) return new HttpStatusCodeResult(HttpStatusCode.NotFound);

				var Model = new AppMenuDetailEditViewModel
				{
					AppMenuDetail = appMenuDetail,
					AppRoleSelectList = new SelectList(db.AppRole.Where(x => x.isEnabled == true).OrderBy(x => x.RoleID), "RoleID", "RoleDescr")
				};
				return PartialView("_SubMenuModal", Model);
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public JsonResult SaveSubMenu(AppMenuDetailEditViewModel Model)
		{
			try
			{
				if (ModelState.IsValid)
				{
					if (Model.AppMenuDetail.SubMenuID == 0)
					{
						// Create new
						Model.AppMenuDetail.Inserted = DateTime.Now;
						Model.AppMenuDetail.InsertedBy = mySession.Current.Username;
						Model.AppMenuDetail.Modified = DateTime.Now;
						Model.AppMenuDetail.ModifiedBy = mySession.Current.Username;
						db.AppMenuDetail.Add(Model.AppMenuDetail);
					}
					else
					{
						// Update existing
						var ModelUpdate = db.AppMenuDetail.Single(c => c.SubMenuID == Model.AppMenuDetail.SubMenuID);
						ModelUpdate.MenuID = Model.AppMenuDetail.MenuID;
						ModelUpdate.SubMenuDescr = Model.AppMenuDetail.SubMenuDescr;
						ModelUpdate.SubMenuPage = Model.AppMenuDetail.SubMenuPage;
						ModelUpdate.SubMenuClass = Model.AppMenuDetail.SubMenuClass;
						ModelUpdate.SubMenuOrder = Model.AppMenuDetail.SubMenuOrder;
						ModelUpdate.RoleID = Model.AppMenuDetail.RoleID;
						ModelUpdate.ShowMenuLine = Model.AppMenuDetail.ShowMenuLine;
						ModelUpdate.isLink = Model.AppMenuDetail.isLink;
						ModelUpdate.Modified = DateTime.Now;
						ModelUpdate.ModifiedBy = mySession.Current.Username;
					}
					db.SaveChanges();
					mySession.Current.MenuUser = null;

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
		public JsonResult UpdateMenuOrder(List<int> menuIds)
		{
			try
			{
				// Load all menus at once for better performance
				var menus = db.AppMenu.Where(m => menuIds.Contains(m.MenuID)).ToList();
				
				for (int i = 0; i < menuIds.Count; i++)
				{
					var menuId = menuIds[i];
					var menu = menus.FirstOrDefault(m => m.MenuID == menuId);
					if (menu != null)
					{
						menu.MenuOrder = i + 1;
						menu.Modified = DateTime.Now;
						menu.ModifiedBy = mySession.Current.Username;
					}
				}
				db.SaveChanges();
				mySession.Current.MenuUser = null;
				return Json(new { success = true });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, message = ex.Message });
			}
		}

		[HttpPost]
		public JsonResult UpdateSubMenuOrder(int menuId, List<int> subMenuIds)
		{
			try
			{
				// Load all submenus at once for better performance
				var subMenus = db.AppMenuDetail.Where(m => m.MenuID == menuId && subMenuIds.Contains(m.SubMenuID)).ToList();
				
				for (int i = 0; i < subMenuIds.Count; i++)
				{
					var subMenuId = subMenuIds[i];
					var subMenu = subMenus.FirstOrDefault(m => m.SubMenuID == subMenuId);
					if (subMenu != null)
					{
						subMenu.SubMenuOrder = i + 1;
						subMenu.Modified = DateTime.Now;
						subMenu.ModifiedBy = mySession.Current.Username;
					}
				}
				db.SaveChanges();
				mySession.Current.MenuUser = null;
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
				var menu = db.AppMenu.SingleOrDefault(z => z.MenuID == id);
				if (menu != null)
				{
					if (menu.AppMenuDetail.Count() == 0)
					{
						db.AppMenu.Remove(menu);
						db.SaveChanges();
						mySession.Current.MenuUser = null;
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
				var subMenu = db.AppMenuDetail.SingleOrDefault(z => z.SubMenuID == id);
				if (subMenu != null)
				{
					db.AppMenuDetail.Remove(subMenu);
					db.SaveChanges();
					mySession.Current.MenuUser = null;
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
				var menu = db.AppMenu.SingleOrDefault(m => m.MenuID == menuId);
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
				var parentMenu = db.AppMenu.SingleOrDefault(m => m.MenuID == parentMenuId);
				if (parentMenu == null)
				{
					return Json(new { success = false, message = "#PARENT-MENU-NOT-FOUND".Translate() });
				}

				// Get the next submenu order
				var maxOrder = db.AppMenuDetail.Where(m => m.MenuID == parentMenuId).Max(m => (int?)m.SubMenuOrder) ?? 0;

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
					InsertedBy = mySession.Current.Username,
					Modified = DateTime.Now,
					ModifiedBy = mySession.Current.Username
				};

				db.AppMenuDetail.Add(newSubMenu);
				db.AppMenu.Remove(menu);
				db.SaveChanges();
				mySession.Current.MenuUser = null;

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
				var subMenu = db.AppMenuDetail.SingleOrDefault(m => m.SubMenuID == subMenuId);
				if (subMenu == null)
				{
					return Json(new { success = false, message = "#SUBMENU-NOT-FOUND".Translate() });
				}

				// Get the next menu order
				var maxOrder = db.AppMenu.Max(m => (int?)m.MenuOrder) ?? 0;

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
					InsertedBy = mySession.Current.Username,
					Modified = DateTime.Now,
					ModifiedBy = mySession.Current.Username
				};

				db.AppMenu.Add(newMenu);
				db.AppMenuDetail.Remove(subMenu);
				db.SaveChanges();
				mySession.Current.MenuUser = null;

				return Json(new { success = true, message = "#PROMOTED-TO-MENU-SUCCESSFULLY".Translate() });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, message = ex.Message });
			}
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