using AppsCore;
using myProjectStart.Models;
using myProjectStart.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace myProjectStart.Controllers
{
    [CodeAuthorize(Role.USER)]
    public class AppDashboardController : Controller
    {
        private dbContext db = new dbContext();

        public ActionResult Index(int? Edit, string id)
        {
            var Model = new DashboardViewModel();
            Model.EditNow = false;
            if (Edit != null && Edit == 1) Model.EditNow = true;
            Model.DashboardList = db.AppDashboard.Where(x => x.DashboardType == "Home" && x.isEnabled == true).ToList();
            if (string.IsNullOrEmpty(id))
            {
                Model.DashboardID = Model.DashboardList.First().DashboardID.ToString();
            }
            else
            {
                Model.DashboardID = id;
            }
            return View(Model);
        }

        public ActionResult Clone(int? id)
        {
            if (id == null) return null;

            var Model = db.AppDashboard.SingleOrDefault(c => c.DashboardID == id);

            if (Model == null) return null;

            var nn = new AppDashboard();
            nn.DashboardName = Model.DashboardName + " (copy)";
            nn.DashboardType = Model.DashboardType;
            nn.DashboardXml = Model.DashboardXml;
            nn.GlobalDashboard = false;
            nn.OwnerDashboard = mySession.Current.Username;
            nn.rowOrder = 100;
            nn.isEnabled = true;
            nn.Inserted = DateTime.Now;
            nn.InsertedBy = mySession.Current.Username;
            nn.Modified = DateTime.Now;
            nn.ModifiedBy = mySession.Current.Username;
            db.AppDashboard.Add(nn);
            db.SaveChanges();

            return RedirectToAction("Index", new { Edit = 1, id = nn.DashboardID });
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return null;

            var Model = db.AppDashboard.SingleOrDefault(c => c.DashboardID == id);

            if (Model == null) return null;

            Model.isEnabled = false;
            Model.Modified = DateTime.Now;
            Model.ModifiedBy = mySession.Current.Username;
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}