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

namespace myProjectStart.Controllers
{
    [CodeAuthorize(Role.ADMIN)]
    public class AppSettingsController : Controller
    {
        private dbContext db = new dbContext();

        // GET: AppSettings
        public ActionResult Index()
        { 

            return View(db.AppSettings.ToList());
        }


        // GET: AppSettings/Create
        public ActionResult Create()
        {
            var Model = new AppSettings();

            return View(Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AppSettings Model)
        {
            if (ModelState.IsValid)
            {
                db.AppSettings.Add(Model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }


            return View(Model);
        }


        // GET: AppSettings/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null) return null;

            var Model = db.AppSettings.SingleOrDefault(c => c.SettingsID == id);

            if (Model == null) return null;



            return View(Model);
        }


        // POST: AppSettings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AppSettings Model)
        {
            if (ModelState.IsValid)
            {
                var ModelUpdate = db.AppSettings.Single(c => c.SettingsID == Model.SettingsID);
                ModelUpdate.SettingsDescr = Model.SettingsDescr;
                ModelUpdate.SettingsValue = Model.SettingsValue;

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