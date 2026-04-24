using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.SUPERVISOR)]
    public class AppTableController : Controller
    {
        private readonly AppDbContext _db;

        public AppTableController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var model = _db.AppTable.ToList();
            return View(model);
        }

        public IActionResult Create()
        {
            var model = new AppTable
            {
                isEnabled = true
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AppTable model)
        {
            if (ModelState.IsValid)
            {
                _db.AppTable.Add(model);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(model);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var model = _db.AppTable.SingleOrDefault(c => c.TableID == id);

            if (model == null) return NotFound();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AppTable model)
        {
            if (ModelState.IsValid)
            {
                var modelUpdate = _db.AppTable.Single(c => c.TableID == model.TableID);
                modelUpdate.TableDescr = model.TableDescr;
                modelUpdate.TableCode = model.TableCode;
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
