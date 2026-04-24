using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;
using myProjectStartCore.ViewModels;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.SUPERVISOR)]
    public class AppTableRowController : Controller
    {
        private readonly AppDbContext _db;

        public AppTableRowController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index(int? TableID)
        {
            if (TableID == null) return NotFound();

            var table = _db.AppTable.SingleOrDefault(t => t.TableID == TableID);
            if (table == null) return NotFound();

            var model = new AppTableRowIndexViewModel
            {
                TableID = table.TableID,
                TableDescr = table.TableDescr,
                AppTableRowList = _db.AppTableRow.Where(r => r.TableID == TableID).OrderBy(r => r.TableRowValue).ToList()
            };

            return View(model);
        }

        public IActionResult Create(int? TableID)
        {
            if (TableID == null) return NotFound();

            var table = _db.AppTable.SingleOrDefault(t => t.TableID == TableID);
            if (table == null) return NotFound();

            var model = new AppTableRowEditViewModel
            {
                TableID = table.TableID,
                TableDescr = table.TableDescr,
                AppTableRow = new AppTableRow { TableID = table.TableID, isEnabled = true }
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AppTableRowEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var now = DateTime.Now;
                var user = MySession.Current!.Username;
                model.AppTableRow.TableID = model.TableID;
                model.AppTableRow.Inserted = now;
                model.AppTableRow.InsertedBy = user;
                model.AppTableRow.Modified = now;
                model.AppTableRow.ModifiedBy = user;

                _db.AppTableRow.Add(model.AppTableRow);
                _db.SaveChanges();
                return RedirectToAction("Index", new { TableID = model.TableID });
            }

            var table = _db.AppTable.SingleOrDefault(t => t.TableID == model.TableID);
            if (table != null)
            {
                model.TableDescr = table.TableDescr;
            }
            return View(model);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var row = _db.AppTableRow.Include(r => r.AppTable).SingleOrDefault(r => r.TableRowID == id);
            if (row == null || row.AppTable == null) return NotFound();

            var model = new AppTableRowEditViewModel
            {
                TableID = row.TableID,
                TableDescr = row.AppTable.TableDescr,
                AppTableRow = row
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AppTableRowEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var row = _db.AppTableRow.SingleOrDefault(r => r.TableRowID == model.AppTableRow.TableRowID);
                if (row == null) return NotFound();

                row.TableRowValue = model.AppTableRow.TableRowValue;
                row.TableRowDescr = model.AppTableRow.TableRowDescr;
                row.isEnabled = model.AppTableRow.isEnabled;
                row.Modified = DateTime.Now;
                row.ModifiedBy = MySession.Current!.Username;

                _db.SaveChanges();
                return RedirectToAction("Index", new { TableID = model.TableID });
            }

            var table = _db.AppTable.SingleOrDefault(t => t.TableID == model.TableID);
            if (table != null)
            {
                model.TableDescr = table.TableDescr;
            }
            return View(model);
        }
    }
}
