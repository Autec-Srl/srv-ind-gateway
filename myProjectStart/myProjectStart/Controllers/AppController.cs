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
using Newtonsoft.Json;

namespace myProjectStart.Controllers
{
    [CodeAuthorize(Role.ADMIN)]
    public class AppController : Controller
    {
        private dbContext db = new dbContext();

        // GET: App
        public ActionResult Index()
        {
            return View(db.App.First());
        }


        public PartialViewResult PPEdit(string id)
        {
            if (id == null) return null;

            var app = db.App.SingleOrDefault(c => c.AppID == id);

            if (app == null) return null;

            var Model = new AppEditViewModel
            {
                App = app,
                Reload = false
            };

            return PartialView("_PPEdit", Model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult PPEdit(AppEditViewModel Model)
        {
            if (ModelState.IsValid)
            {
                var ModelUpdate = db.App.Single(c => c.AppID == Model.App.AppID);
                ModelUpdate.AppName = Model.App.AppName;
                ModelUpdate.AppDataPath = Model.App.AppDataPath;
                ModelUpdate.AppEnvironment = Model.App.AppEnvironment;
                ModelUpdate.UsernameJob = Model.App.UsernameJob;
                ModelUpdate.EmailFrom = Model.App.EmailFrom;
                ModelUpdate.EmailAlert = Model.App.EmailAlert;

                ModelUpdate.SmtpServer = Model.App.SmtpServer;
                ModelUpdate.SmtpPort = Model.App.SmtpPort;
                ModelUpdate.SmtpUsername = Model.App.SmtpUsername;
                ModelUpdate.SmtpPassword = Model.App.SmtpPassword;

                ModelUpdate.Modified = DateTime.Now;
                ModelUpdate.ModifiedBy = mySession.Current.Username;
                db.SaveChanges();
                Model.Reload = true;
            }

            return PartialView("_PPEdit", Model);
        }

        public ActionResult TestEmail()
        {
            var app = db.App.First();
            CodeEmailService.SendEmail(app.EmailFrom, app.EmailAlert, "", "", "TEST EMAIL", $"TEST {DateTime.Now}");
            return RedirectToAction("Index");
        }


        public PartialViewResult PPEditTemplate()
        { 
            var Model = new AppEditViewModel
            {
                App = db.App.First(),
                Reload = false
            };
            return PartialView("_PPEditTemplate", Model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public PartialViewResult PPEditTemplate(AppEditViewModel Model)
        {
            var ModelUpdate = db.App.Single(c => c.AppID == Model.App.AppID);
            ModelUpdate.EmailTemplate = Model.App.EmailTemplate;

            ModelUpdate.Modified = DateTime.Now;
            ModelUpdate.ModifiedBy = mySession.Current.Username;
            db.SaveChanges();
            Model.Reload = true;
            return PartialView("_PPEditTemplate", Model);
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