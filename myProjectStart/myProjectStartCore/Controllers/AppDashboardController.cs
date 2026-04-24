using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;
using myProjectStartCore.ViewModels;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.USER)]
    public class AppDashboardController : Controller
    {
        private readonly AppDbContext _db;

        public AppDashboardController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index(int? Edit, string id)
        {
            var model = new DashboardViewModel();
            model.EditNow = false;
            if (Edit != null && Edit == 1) model.EditNow = true;
            model.DashboardList = _db.AppDashboard.Where(x => x.DashboardType == "Home" && x.isEnabled == true).ToList();
            if (string.IsNullOrEmpty(id))
            {
                model.DashboardID = model.DashboardList.First().DashboardID.ToString();
            }
            else
            {
                model.DashboardID = id;
            }
            return View(model);
        }

        public IActionResult Clone(int? id)
        {
            if (id == null) return NotFound();

            var model = _db.AppDashboard.SingleOrDefault(c => c.DashboardID == id);

            if (model == null) return NotFound();

            var nn = new AppDashboard();
            nn.DashboardName = model.DashboardName + " (copy)";
            nn.DashboardType = model.DashboardType;
            nn.DashboardXml = model.DashboardXml;
            nn.GlobalDashboard = false;
            nn.OwnerDashboard = MySession.Current!.Username;
            nn.rowOrder = 100;
            nn.isEnabled = true;
            nn.Inserted = DateTime.Now;
            nn.InsertedBy = MySession.Current.Username;
            nn.Modified = DateTime.Now;
            nn.ModifiedBy = MySession.Current.Username;
            _db.AppDashboard.Add(nn);
            _db.SaveChanges();

            return RedirectToAction("Index", new { Edit = 1, id = nn.DashboardID });
        }

        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var model = _db.AppDashboard.SingleOrDefault(c => c.DashboardID == id);

            if (model == null) return NotFound();

            model.isEnabled = false;
            model.Modified = DateTime.Now;
            model.ModifiedBy = MySession.Current!.Username;
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
