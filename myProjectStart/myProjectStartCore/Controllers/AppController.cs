using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;
using myProjectStartCore.ViewModels;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.ADMIN)]
    public class AppController : Controller
    {
        private readonly AppDbContext _db;

        public AppController(AppDbContext db)
        {
            _db = db;
        }

        // GET: App
        public IActionResult Index()
        {
            return View(_db.App.First());
        }

        public PartialViewResult PPEdit(string id)
        {
            if (id == null) return PartialView("_PPEdit", null);

            var app = _db.App.SingleOrDefault(c => c.AppID == id);

            if (app == null) return PartialView("_PPEdit", null);

            var model = new AppEditViewModel
            {
                App = app,
                Reload = false
            };

            return PartialView("_PPEdit", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult PPEdit(AppEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var modelUpdate = _db.App.Single(c => c.AppID == model.App.AppID);
                modelUpdate.AppName = model.App.AppName;
                modelUpdate.AppDataPath = model.App.AppDataPath;
                modelUpdate.AppEnvironment = model.App.AppEnvironment;
                modelUpdate.UsernameJob = model.App.UsernameJob;
                modelUpdate.EmailFrom = model.App.EmailFrom;
                modelUpdate.EmailAlert = model.App.EmailAlert;

                modelUpdate.SmtpServer = model.App.SmtpServer;
                modelUpdate.SmtpPort = model.App.SmtpPort;
                modelUpdate.SmtpUsername = model.App.SmtpUsername;
                modelUpdate.SmtpPassword = model.App.SmtpPassword;

                modelUpdate.Modified = DateTime.Now;
                modelUpdate.ModifiedBy = MySession.Current!.Username;
                _db.SaveChanges();
                model.Reload = true;
            }

            return PartialView("_PPEdit", model);
        }

        public IActionResult ApiDocs()
        {
            return View();
        }

        public IActionResult TestEmail()
        {
            var app = _db.App.First();
            CodeEmailService.SendEmail(_db, app.EmailFrom ?? "", app.EmailAlert ?? "", "", "", "TEST EMAIL", $"TEST {DateTime.Now}");
            return RedirectToAction("Index");
        }

        public PartialViewResult PPEditTemplate()
        {
            var model = new AppEditViewModel
            {
                App = _db.App.First(),
                Reload = false
            };
            return PartialView("_PPEditTemplate", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult PPEditTemplate(AppEditViewModel model)
        {
            var modelUpdate = _db.App.Single(c => c.AppID == model.App.AppID);
            modelUpdate.EmailTemplate = model.App.EmailTemplate;

            modelUpdate.Modified = DateTime.Now;
            modelUpdate.ModifiedBy = MySession.Current!.Username;
            _db.SaveChanges();
            model.Reload = true;
            return PartialView("_PPEditTemplate", model);
        }
    }
}
