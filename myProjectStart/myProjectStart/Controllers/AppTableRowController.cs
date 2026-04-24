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
using myProjectStart.ViewModels;

namespace myProjectStart.Controllers
{
    [CodeAuthorize(Role.SUPERVISOR)]  
    public class AppTableRowController : Controller
    {
        private dbContext db = new dbContext();

        
        public ActionResult Index(int? id)
        {
            if (id == null) return RedirectToAction("Index", "AppTable");
			var table = db.AppTable.SingleOrDefault(x => x.TableID == id.Value);
            if (table == null) return RedirectToAction("Index", "AppTable");
            
            var Model = new AppTableRowIndexViewModel
            {
                AppTableRowList = db.AppTableRow.Where(x => x.TableID == id.Value).ToList(),
                TableID = id.Value,
                TableDescr = table.TableDescr
            };
            
		    return View(Model);
        }
		
 
        public ActionResult Create(int? id)
        {
            if (id == null) return RedirectToAction("Index", "AppTable");
            var table = db.AppTable.SingleOrDefault(x => x.TableID == id.Value);
            if (table == null) return RedirectToAction("Index", "AppTable");
            
            var Model = new AppTableRowEditViewModel
            {
                AppTableRow = new AppTableRow { TableID = id.Value, isEnabled = true },
                TableID = id.Value,
                TableDescr = table.TableDescr
            };
            
            return View(Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AppTableRowEditViewModel Model)
        {
            if (ModelState.IsValid)
            {
                db.AppTableRow.Add(Model.AppTableRow);
                db.SaveChanges();
                return RedirectToAction("Index", new { id = Model.AppTableRow.TableID });
            }

            var table = db.AppTable.SingleOrDefault(x => x.TableID == Model.AppTableRow.TableID);
            if (table != null)
            {
                Model.TableDescr = table.TableDescr;
            }

            return View(Model);
        }


 
        public ActionResult Edit(int? id)
        {
            if (id == null) return null;
   
			var appTableRow = db.AppTableRow.SingleOrDefault(c => c.TableRowID == id);
          
            if (appTableRow == null) return null;

            var table = db.AppTable.SingleOrDefault(x => x.TableID == appTableRow.TableID);
            
            var Model = new AppTableRowEditViewModel
            {
                AppTableRow = appTableRow,
                TableID = appTableRow.TableID,
                TableDescr = table != null ? table.TableDescr : ""
            };

            return View(Model);
        }
				
 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AppTableRowEditViewModel Model)
        {
            if (ModelState.IsValid)
            {
				var ModelUpdate = db.AppTableRow.Single(c => c.TableRowID == Model.AppTableRow.TableRowID);
				ModelUpdate.TableID = Model.AppTableRow.TableID;
				ModelUpdate.TableRowValue = Model.AppTableRow.TableRowValue;
				ModelUpdate.TableRowDescr = Model.AppTableRow.TableRowDescr;
				ModelUpdate.isEnabled = Model.AppTableRow.isEnabled;
                
				ModelUpdate.Modified = DateTime.Now;
                ModelUpdate.ModifiedBy = mySession.Current.Username;
                db.SaveChanges();
                return RedirectToAction("Index", new { id = Model.AppTableRow.TableID });
            }

            var table = db.AppTable.SingleOrDefault(x => x.TableID == Model.AppTableRow.TableID);
            if (table != null)
            {
                Model.TableDescr = table.TableDescr;
            }

            return View(Model);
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