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
    [CodeAuthorize(Role.SUPERVISOR)]
    public class AppLanguageController : Controller
    {
        private dbContext db = new dbContext();

        // GET: AppLanguage
        public ActionResult Index()
        { 
            return View(db.AppLanguage.ToList());
        }

        // GET: AppLanguage/Create
        public ActionResult Create()
        {
            var Model = new AppLanguage();
            return View(Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AppLanguage Model)
        {
            if (ModelState.IsValid)
            {
                db.AppLanguage.Add(Model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }


            return View(Model);
        }



        // GET: AppLanguage/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null) return null;

            var Model = db.AppLanguage.SingleOrDefault(c => c.LanguageID == id);

            if (Model == null) return null;

            return View(Model);
        }


        // POST: AppLanguage/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AppLanguage Model)
        {
            if (ModelState.IsValid)
            {
                var ModelUpdate = db.AppLanguage.Single(c => c.LanguageID == Model.LanguageID);
                ModelUpdate.LanguageDescr = Model.LanguageDescr;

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