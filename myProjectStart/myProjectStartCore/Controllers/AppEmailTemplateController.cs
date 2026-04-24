using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;
using myProjectStartCore.ViewModels;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.SUPERVISOR)]
    public class AppEmailTemplateController : Controller
    {
        private readonly AppDbContext _db;

        public AppEmailTemplateController(AppDbContext db)
        {
            _db = db;
        }

        // ─── Template list ────────────────────────────────────────────────────

        public IActionResult Index(int? filterTypeID, string? filterLanguageID)
        {
            IQueryable<AppEmailTemplate> query = _db.AppEmailTemplate
                .Include(t => t.SEmailTemplateType)
                .Include(t => t.AppLanguage);

            if (filterTypeID.HasValue)
                query = query.Where(t => t.EmailTemplateTypeID == filterTypeID.Value);

            if (!string.IsNullOrEmpty(filterLanguageID))
                query = query.Where(t => t.LanguageID == filterLanguageID);

            var model = new AppEmailTemplateIndexViewModel
            {
                FilterTypeID = filterTypeID,
                FilterLanguageID = filterLanguageID,
                ListOfType = new SelectList(
                    _db.SEmailTemplateType.Where(t => t.isEnabled).OrderBy(t => t.RowOrder).ToList(),
                    "EmailTemplateTypeID", "EmailTemplateTypeDescr"),
                ListOfLanguage = new SelectList(
                    _db.AppLanguage.OrderBy(l => l.LanguageDescr).ToList(),
                    "LanguageID", "LanguageDescr"),
                ListOfTemplate = query
                    .OrderBy(t => t.SEmailTemplateType!.RowOrder)
                    .ThenBy(t => t.LanguageID)
                    .Select(t => new AppEmailTemplateListItem
                    {
                        EmailTemplateID = t.EmailTemplateID,
                        EmailTemplateTypeDescr = t.SEmailTemplateType!.EmailTemplateTypeDescr,
                        LanguageID = t.LanguageID,
                        LanguageDescr = t.AppLanguage!.LanguageDescr,
                        EmailTemplateSubject = t.EmailTemplateSubject,
                        isEnabled = t.isEnabled
                    }).ToList()
            };

            return View(model);
        }

        // ─── Template create ─────────────────────────────────────────────────

        public IActionResult Create()
        {
            var model = BuildEditViewModel(null);
            return View("Edit", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AppEmailTemplateEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                PopulateSelectLists(model);
                PopulateFieldGroups(model);
                return View("Edit", model);
            }

            var entity = new AppEmailTemplate
            {
                EmailTemplateTypeID = model.EmailTemplateTypeID,
                LanguageID = model.LanguageID,
                EmailTemplateSubject = model.EmailTemplateSubject,
                EmailTemplateBody = model.EmailTemplateBody,
                isEnabled = model.isEnabled
            };

            _db.AppEmailTemplate.Add(entity);
            _db.SaveChanges();

            TempData["NotificationSuccess"] = "#SAVED".Translate();
            return RedirectToAction("Index");
        }

        // ─── Template edit ────────────────────────────────────────────────────

        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var model = BuildEditViewModel(id);
            if (model == null) return NotFound();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AppEmailTemplateEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                PopulateSelectLists(model);
                PopulateFieldGroups(model);
                return View(model);
            }

            var entity = _db.AppEmailTemplate.SingleOrDefault(t => t.EmailTemplateID == model.EmailTemplateID);
            if (entity == null) return NotFound();

            entity.EmailTemplateTypeID = model.EmailTemplateTypeID;
            entity.LanguageID = model.LanguageID;
            entity.EmailTemplateSubject = model.EmailTemplateSubject;
            entity.EmailTemplateBody = model.EmailTemplateBody;
            entity.isEnabled = model.isEnabled;

            _db.SaveChanges();

            TempData["NotificationSuccess"] = "#SAVED".Translate();
            return RedirectToAction("Index");
        }

        // ─── Template disable ─────────────────────────────────────────────────

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Disable(int id)
        {
            var entity = _db.AppEmailTemplate.SingleOrDefault(t => t.EmailTemplateID == id);
            if (entity == null) return NotFound();

            entity.isEnabled = false;
            _db.SaveChanges();

            TempData["NotificationSuccess"] = "#DISABLED".Translate();
            return RedirectToAction("Index");
        }

        // ─── Helpers ──────────────────────────────────────────────────────────

        private AppEmailTemplateEditViewModel? BuildEditViewModel(int? id)
        {
            AppEmailTemplateEditViewModel model;

            if (id.HasValue)
            {
                var entity = _db.AppEmailTemplate.SingleOrDefault(t => t.EmailTemplateID == id.Value);
                if (entity == null) return null;

                model = new AppEmailTemplateEditViewModel
                {
                    EmailTemplateID = entity.EmailTemplateID,
                    EmailTemplateTypeID = entity.EmailTemplateTypeID,
                    LanguageID = entity.LanguageID,
                    EmailTemplateSubject = entity.EmailTemplateSubject,
                    EmailTemplateBody = entity.EmailTemplateBody,
                    isEnabled = entity.isEnabled
                };
            }
            else
            {
                model = new AppEmailTemplateEditViewModel { isEnabled = true };
            }

            PopulateSelectLists(model);
            PopulateFieldGroups(model);
            return model;
        }

        private void PopulateSelectLists(AppEmailTemplateEditViewModel model)
        {
            model.ListOfType = new SelectList(
                _db.SEmailTemplateType.Where(t => t.isEnabled).OrderBy(t => t.RowOrder).ToList(),
                "EmailTemplateTypeID", "EmailTemplateTypeDescr",
                model.EmailTemplateTypeID);

            model.ListOfLanguage = new SelectList(
                _db.AppLanguage.OrderBy(l => l.LanguageDescr).ToList(),
                "LanguageID", "LanguageDescr",
                model.LanguageID);
        }

        private void PopulateFieldGroups(AppEmailTemplateEditViewModel model)
        {
            var fields = _db.SEmailTemplateField
                .Where(f => f.isEnabled)
                .OrderBy(f => f.RowOrder)
                .ThenBy(f => f.FieldTable)
                .ThenBy(f => f.FieldName)
                .ToList();

            model.ListOfFieldGroup = fields
                .GroupBy(f => f.FieldTable)
                .Select(g => new SEmailTemplateFieldGroup
                {
                    TableName = g.Key,
                    ListOfField = g.Select(f => new SEmailTemplateFieldItem
                    {
                        FieldName = f.FieldName,
                        FieldDescr = f.FieldDescr,
                        Placeholder = $"{{{{{g.Key}.{f.FieldName}}}}}"
                    }).ToList()
                }).ToList();
        }
    }
}
