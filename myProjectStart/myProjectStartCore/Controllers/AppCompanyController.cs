using Microsoft.AspNetCore.Mvc;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;
using myProjectStartCore.ViewModels;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.ADMIN)]
    public class AppCompanyController : Controller
    {
        private readonly AppDbContext _db;

        public AppCompanyController(AppDbContext db)
        {
            _db = db;
        }

        // GET: AppCompany
        public IActionResult Index()
        {
            var list = _db.AppCompany
                .OrderBy(c => c.CompanyID)
                .ToList();
            return View(list);
        }

        // GET: AppCompany/Create
        public IActionResult Create()
        {
            var model = new AppCompanyEditViewModel
            {
                AppCompany = new AppCompany { isEnabled = true },
                IsNew = true
            };
            return View("Edit", model);
        }

        // POST: AppCompany/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AppCompanyEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (_db.AppCompany.Any(c => c.CompanyID == model.AppCompany.CompanyID))
                {
                    ModelState.AddModelError("AppCompany.CompanyID", "#COMPANYID-EXISTS".Translate());
                    model.IsNew = true;
                    return View("Edit", model);
                }

                _db.AppCompany.Add(model.AppCompany);
                _db.SaveChanges();

                TempData["NotificationSuccess"] = "#SAVED-SUCCESSFULLY".Translate();
                return RedirectToAction("Index");
            }

            model.IsNew = true;
            return View("Edit", model);
        }

        // GET: AppCompany/Edit/{id}
        public IActionResult Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Index");

            var company = _db.AppCompany.SingleOrDefault(c => c.CompanyID == id);
            if (company == null) return RedirectToAction("Index");

            var model = new AppCompanyEditViewModel
            {
                AppCompany = company,
                IsNew = false
            };
            return View(model);
        }

        // POST: AppCompany/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AppCompanyEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existing = _db.AppCompany.SingleOrDefault(c => c.CompanyID == model.AppCompany.CompanyID);
                if (existing == null) return RedirectToAction("Index");

                existing.CompanyDescr = model.AppCompany.CompanyDescr;
                existing.isEnabled = model.AppCompany.isEnabled;
                _db.SaveChanges();

                TempData["NotificationSuccess"] = "#SAVED-SUCCESSFULLY".Translate();
                return RedirectToAction("Index");
            }

            model.IsNew = false;
            return View(model);
        }

        // POST: AppCompany/Disable
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Disable(string id)
        {
            var company = _db.AppCompany.SingleOrDefault(c => c.CompanyID == id);
            if (company != null)
            {
                company.isEnabled = false;
                _db.SaveChanges();
                TempData["NotificationSuccess"] = "#SAVED-SUCCESSFULLY".Translate();
            }
            return RedirectToAction("Index");
        }
    }
}
