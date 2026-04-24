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
    public class AppEmailController : Controller
    {
        private dbContext db = new dbContext();

        // GET: AppEmail
        public ActionResult Index()
        {
            return View(db.AppEmail.ToList());
        }


        // GET: AppEmail/Detail/5
        public ActionResult Detail(int? id)
        {
            if (id == null) return null;
            var Model = db.AppEmail.SingleOrDefault(c => c.EmailID == id);
            if (Model == null) return null;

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