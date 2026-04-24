using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.SUPERVISOR)]
    public class AppLanguageController : Controller
    {
        private readonly AppDbContext _db;

        public AppLanguageController(AppDbContext db)
        {
            _db = db;
        }

        // GET: AppLanguage
        public IActionResult Index()
        {
            return View(_db.AppLanguage.ToList());
        }

        // GET: AppLanguage/Create
        public IActionResult Create()
        {
            var model = new AppLanguage();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AppLanguage model)
        {
            if (ModelState.IsValid)
            {
                _db.AppLanguage.Add(model);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(model);
        }

        // GET: AppLanguage/Edit/5
        public IActionResult Edit(string id)
        {
            if (id == null) return NotFound();

            var model = _db.AppLanguage.SingleOrDefault(c => c.LanguageID == id);

            if (model == null) return NotFound();

            return View(model);
        }

        // POST: AppLanguage/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AppLanguage model)
        {
            if (ModelState.IsValid)
            {
                var modelUpdate = _db.AppLanguage.Single(c => c.LanguageID == model.LanguageID);
                modelUpdate.LanguageDescr = model.LanguageDescr;

                modelUpdate.Modified = DateTime.Now;
                modelUpdate.ModifiedBy = MySession.Current!.Username;
                _db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(model);
        }
    }
}
