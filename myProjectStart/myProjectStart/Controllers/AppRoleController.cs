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
    [CodeAuthorize(Role.ADMIN)] //Scegliere un ruolo solo
    public class AppRoleController : Controller
    {
        private dbContext db = new dbContext();

        // GET: AppRole
        public ActionResult Index()
        {
            return View(db.AppRole.ToList());
        }

        // GET: AppRole/Create
        public ActionResult Create()
        {
            var Model = new AppRole();
            Model.isEnabled = true;


            return View(Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AppRole Model)
        {
            if (ModelState.IsValid)
            {
                db.AppRole.Add(Model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }


            return View(Model);
        }



        // GET: AppRole/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null) return null;

            var Model = db.AppRole.SingleOrDefault(c => c.RoleID == id);

            if (Model == null) return null;


            return View(Model);
        }


        // POST: AppRole/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AppRole Model)
        {
            if (ModelState.IsValid)
            {
                var ModelUpdate = db.AppRole.Single(c => c.RoleID == Model.RoleID);
                ModelUpdate.RoleDescr = Model.RoleDescr;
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