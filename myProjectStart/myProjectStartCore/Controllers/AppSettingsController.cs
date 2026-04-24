using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.ADMIN)]
    public class AppSettingsController : Controller
    {
        private readonly AppDbContext _db;

        public AppSettingsController(AppDbContext db)
        {
            _db = db;
        }

        // GET: AppSettings
        public IActionResult Index()
        {
            return View(_db.AppSettings.ToList());
        }

        // GET: AppSettings/Create
        public IActionResult Create()
        {
            var model = new AppSettings();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AppSettings model)
        {
            if (ModelState.IsValid)
            {
                _db.AppSettings.Add(model);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(model);
        }

        // GET: AppSettings/Edit/5
        public IActionResult Edit(string id)
        {
            if (id == null) return NotFound();

            var model = _db.AppSettings.SingleOrDefault(c => c.SettingsID == id);

            if (model == null) return NotFound();

            return View(model);
        }

        // POST: AppSettings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AppSettings model)
        {
            if (ModelState.IsValid)
            {
                var modelUpdate = _db.AppSettings.Single(c => c.SettingsID == model.SettingsID);
                modelUpdate.SettingsDescr = model.SettingsDescr;
                modelUpdate.SettingsValue = model.SettingsValue;

                modelUpdate.Modified = DateTime.Now;
                modelUpdate.ModifiedBy = MySession.Current!.Username;
                _db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(model);
        }
    }
}
