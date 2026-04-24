using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.ADMIN)]
    public class AppRoleController : Controller
    {
        private readonly AppDbContext _db;

        public AppRoleController(AppDbContext db)
        {
            _db = db;
        }

        // GET: AppRole
        public IActionResult Index()
        {
            return View(_db.AppRole.ToList());
        }

        // GET: AppRole/Create
        public IActionResult Create()
        {
            var model = new AppRole
            {
                isEnabled = true
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AppRole model)
        {
            if (ModelState.IsValid)
            {
                _db.AppRole.Add(model);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(model);
        }

        // GET: AppRole/Edit/5
        public IActionResult Edit(string id)
        {
            if (id == null) return NotFound();

            var model = _db.AppRole.SingleOrDefault(c => c.RoleID == id);

            if (model == null) return NotFound();

            return View(model);
        }

        // POST: AppRole/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AppRole model)
        {
            if (ModelState.IsValid)
            {
                var modelUpdate = _db.AppRole.Single(c => c.RoleID == model.RoleID);
                modelUpdate.RoleDescr = model.RoleDescr;
                modelUpdate.isEnabled = model.isEnabled;

                modelUpdate.Modified = DateTime.Now;
                modelUpdate.ModifiedBy = MySession.Current!.Username;
                _db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(model);
        }
    }
}
