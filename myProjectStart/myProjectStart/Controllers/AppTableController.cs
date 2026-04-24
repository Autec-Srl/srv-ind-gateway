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

namespace myProjectStart.Controllers
{
    [CodeAuthorize(Role.SUPERVISOR)]
    public class AppTableController : Controller
    {
        private dbContext db = new dbContext();


        public ActionResult Index()
        {
            var Model = db.AppTable.ToList();
            return View(Model);
        }


        public ActionResult Create()
        {
            var Model = new AppTable();
            Model.isEnabled = true;


            return View(Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AppTable Model)
        {
            if (ModelState.IsValid)
            {
                db.AppTable.Add(Model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }


            return View(Model);
        }



        public ActionResult Edit(int? id)
        {
            if (id == null) return null;

            var Model = db.AppTable.SingleOrDefault(c => c.TableID == id);

            if (Model == null) return null;



            return View(Model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AppTable Model)
        {
            if (ModelState.IsValid)
            {
                var ModelUpdate = db.AppTable.Single(c => c.TableID == Model.TableID);
                ModelUpdate.TableDescr = Model.TableDescr;
                ModelUpdate.TableCode = Model.TableCode;
                ModelUpdate.isEnabled = Model.isEnabled;

                ModelUpdate.Modified = DateTime.Now;
                ModelUpdate.ModifiedBy = mySession.Current.Username;
                db.SaveChanges();
                return RedirectToAction("Index");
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