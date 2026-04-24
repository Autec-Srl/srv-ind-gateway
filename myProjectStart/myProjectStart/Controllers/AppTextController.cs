using AppsCore;
using myProjectStart.Models;
using myProjectStart.Services;
using myProjectStart.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace myProjectStart.Controllers
{
    [CodeAuthorize(Role.SUPERVISOR)]
    public class AppTextController : Controller
    {
        private dbContext db = new dbContext();

        // GET: AppText
        public ActionResult Index()
        {
            var Model = new AppTextViewModel();

            if (mySession.Current.OnlyErrors)
            {
                if (string.IsNullOrEmpty(mySession.Current.TextSearch))
                {
                    Model.ListText = db.AppText.Where(z => z.TextDescr.Contains("_errx")).ToList();
                }
                else
                {
                    Model.Search = mySession.Current.TextSearch;
                    Model.ListText = db.AppText.Where(z => z.TextDescr.Contains("_errx") && (z.TextDescr.Contains(Model.Search) || z.TextID.Contains(Model.Search))).ToList();
                }
                Model.OnlyErrors = true;
            }
            else
            {
                if (string.IsNullOrEmpty(mySession.Current.TextSearch))
                {
                    Model.ListText = new List<AppText>();
                    Model.OnlyErrors = false;
                }
                else
                {

                    Model.Search = mySession.Current.TextSearch;
                    Model.ListText = db.AppText.Where(z => z.TextDescr.Contains(Model.Search.Trim()) || z.TextID.Contains(Model.Search.Trim())).ToList();
                }
            }
            return View(Model);
        }

        [HttpPost]
        public ActionResult Index(AppTextViewModel Model)
        {
            IQueryable<AppText> result = db.AppText;
            if (Model.OnlyErrors) result = result.Where(z => z.TextDescr.Contains("_errx"));
            if ((Model.Search ?? "").Trim() != "") result = result.Where(z => z.TextDescr.Contains(Model.Search.Trim()) || z.TextID.Contains(Model.Search.Trim()));

            mySession.Current.OnlyErrors = Model.OnlyErrors;
            mySession.Current.TextSearch = Model.Search;

            Model.ListText = result.ToList();
            return View(Model);
        }


        public ActionResult Edit(string id)
        {
            if (id == null) return RedirectToAction("Index");

            var Atext = db.AppText.FirstOrDefault(c => c.TextID.Equals(id));
            if (Atext == null) return RedirectToAction("Index");

            var Model = new AppTextEditViewModel();

            Model.TextID = Atext.TextID;

            var languages = db.AppLanguage.ToList();
            var AllAppText = db.AppText.Where(c => c.TextID.Equals(id)).ToList();

            foreach (var item in languages)
            {
                Model.AppTextList.Add(new AppTextAllLangViewModelItem()
                {
                    LanguageID = item.LanguageID,
                    LanguageDescr = item.LanguageDescr
                });
            }

            foreach (var item in Model.AppTextList)
            {
                var myText = AllAppText.FirstOrDefault(x => x.LanguageID == item.LanguageID);
                if (myText != null)
                {
                    item.TextID = myText.TextID;
                    item.TextDescr = myText.TextDescr;
                }
            }

            return View(Model);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AppTextEditViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var AppTextList = db.AppText.Where(x => x.TextID == viewModel.TextID);

            foreach (var item in AppTextList)
            {
                item.TextDescr = viewModel.AppTextList.FirstOrDefault(x => x.TextID == item.TextID && x.LanguageID == item.LanguageID).TextDescr;
            }
            db.SaveChanges();

            return RedirectToAction("Index");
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