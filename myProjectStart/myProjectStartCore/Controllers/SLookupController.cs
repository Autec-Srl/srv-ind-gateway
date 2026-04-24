using Microsoft.AspNetCore.Mvc;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;
using myProjectStartCore.ViewModels;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.ADMIN)]
    public class SLookupController : Controller
    {
        private readonly AppDbContext _db;

        public SLookupController(AppDbContext db)
        {
            _db = db;
        }

        // ─── Index: list of all s_* lookup tables ─────────────────────────────

        public IActionResult Index()
        {
            var model = new SLookupIndexViewModel
            {
                ListOfTable = new List<SLookupTableItem>
                {
                    new SLookupTableItem
                    {
                        TableName = "s_EmailTemplateType",
                        DescriptionKey = "#EMAILTEMPLATETYPES",
                        Icon = "ri-list-check",
                        IndexAction = nameof(EmailTemplateTypeIndex),
                        TotalCount = _db.SEmailTemplateType.Count(),
                        EnabledCount = _db.SEmailTemplateType.Count(t => t.isEnabled)
                    },
                    new SLookupTableItem
                    {
                        TableName = "s_EmailTemplateField",
                        DescriptionKey = "#EMAILTEMPLATEFIELDS",
                        Icon = "ri-braces-line",
                        IndexAction = nameof(EmailTemplateFieldIndex),
                        TotalCount = _db.SEmailTemplateField.Count(),
                        EnabledCount = _db.SEmailTemplateField.Count(f => f.isEnabled)
                    },
                    new SLookupTableItem
                    {
                        TableName = "s_DocumentStatus",
                        DescriptionKey = "#DOCUMENTSTATUS",
                        Icon = "ri-file-info-line",
                        IndexAction = nameof(DocumentStatusIndex),
                        TotalCount = _db.SDocumentStatus.Count(),
                        EnabledCount = _db.SDocumentStatus.Count(f => f.isEnabled)
                    },
                    new SLookupTableItem
                    {
                        TableName = "s_EntityType",
                        DescriptionKey = "#ENTITYTYPES",
                        Icon = "ri-database-2-line",
                        IndexAction = nameof(EntityTypeIndex),
                        TotalCount = _db.SEntityType.Count(),
                        EnabledCount = _db.SEntityType.Count(f => f.isEnabled)
                    }
                }
            };

            return View(model);
        }

        // ─── s_EmailTemplateType ──────────────────────────────────────────────

        public IActionResult EmailTemplateTypeIndex()
        {
            var model = _db.SEmailTemplateType
                .OrderBy(t => t.RowOrder)
                .ThenBy(t => t.EmailTemplateTypeDescr)
                .ToList();
            return View(model);
        }

        public IActionResult EmailTemplateTypeCreate()
        {
            return View("EmailTemplateTypeEdit", new SEmailTemplateType { isEnabled = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EmailTemplateTypeCreate(SEmailTemplateType model)
        {
            if (!ModelState.IsValid)
                return View("EmailTemplateTypeEdit", model);

            _db.SEmailTemplateType.Add(model);
            _db.SaveChanges();

            TempData["NotificationSuccess"] = "#SAVED".Translate();
            return RedirectToAction(nameof(EmailTemplateTypeIndex));
        }

        public IActionResult EmailTemplateTypeEdit(int? id)
        {
            if (id == null) return NotFound();
            var model = _db.SEmailTemplateType.SingleOrDefault(t => t.EmailTemplateTypeID == id);
            if (model == null) return NotFound();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EmailTemplateTypeEdit(SEmailTemplateType model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var entity = _db.SEmailTemplateType.SingleOrDefault(t => t.EmailTemplateTypeID == model.EmailTemplateTypeID);
            if (entity == null) return NotFound();

            entity.EmailTemplateTypeDescr = model.EmailTemplateTypeDescr;
            entity.RowOrder = model.RowOrder;
            entity.isEnabled = model.isEnabled;

            _db.SaveChanges();

            TempData["NotificationSuccess"] = "#SAVED".Translate();
            return RedirectToAction(nameof(EmailTemplateTypeIndex));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EmailTemplateTypeDisable(int id)
        {
            var entity = _db.SEmailTemplateType.SingleOrDefault(t => t.EmailTemplateTypeID == id);
            if (entity == null) return NotFound();

            entity.isEnabled = false;
            _db.SaveChanges();

            TempData["NotificationSuccess"] = "#DISABLED".Translate();
            return RedirectToAction(nameof(EmailTemplateTypeIndex));
        }

        // ─── s_EmailTemplateField ─────────────────────────────────────────────

        public IActionResult EmailTemplateFieldIndex()
        {
            var model = _db.SEmailTemplateField
                .OrderBy(f => f.RowOrder)
                .ThenBy(f => f.FieldTable)
                .ThenBy(f => f.FieldName)
                .ToList();
            return View(model);
        }

        public IActionResult EmailTemplateFieldCreate()
        {
            return View("EmailTemplateFieldEdit", new SEmailTemplateField { isEnabled = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EmailTemplateFieldCreate(SEmailTemplateField model)
        {
            if (!ModelState.IsValid)
                return View("EmailTemplateFieldEdit", model);

            _db.SEmailTemplateField.Add(model);
            _db.SaveChanges();

            TempData["NotificationSuccess"] = "#SAVED".Translate();
            return RedirectToAction(nameof(EmailTemplateFieldIndex));
        }

        public IActionResult EmailTemplateFieldEdit(int? id)
        {
            if (id == null) return NotFound();
            var model = _db.SEmailTemplateField.SingleOrDefault(f => f.EmailTemplateFieldID == id);
            if (model == null) return NotFound();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EmailTemplateFieldEdit(SEmailTemplateField model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var entity = _db.SEmailTemplateField.SingleOrDefault(f => f.EmailTemplateFieldID == model.EmailTemplateFieldID);
            if (entity == null) return NotFound();

            entity.FieldTable = model.FieldTable;
            entity.FieldName = model.FieldName;
            entity.FieldDescr = model.FieldDescr;
            entity.RowOrder = model.RowOrder;
            entity.isEnabled = model.isEnabled;

            _db.SaveChanges();

            TempData["NotificationSuccess"] = "#SAVED".Translate();
            return RedirectToAction(nameof(EmailTemplateFieldIndex));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EmailTemplateFieldDisable(int id)
        {
            var entity = _db.SEmailTemplateField.SingleOrDefault(f => f.EmailTemplateFieldID == id);
            if (entity == null) return NotFound();

            entity.isEnabled = false;
            _db.SaveChanges();

            TempData["NotificationSuccess"] = "#DISABLED".Translate();
            return RedirectToAction(nameof(EmailTemplateFieldIndex));
        }

        // ─── s_DocumentStatus ─────────────────────────────────────────────

        public IActionResult DocumentStatusIndex()
        {
            var model = _db.SDocumentStatus
                .OrderBy(f => f.RowOrder)
                .ThenBy(f => f.Descr)
                .ToList();
            return View(model);
        }

        public IActionResult DocumentStatusCreate()
        {
            return View("DocumentStatusEdit", new SDocumentStatus { isEnabled = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DocumentStatusCreate(SDocumentStatus model)
        {
            if (!ModelState.IsValid)
                return View("DocumentStatusEdit", model);

            _db.SDocumentStatus.Add(model);
            _db.SaveChanges();

            TempData["NotificationSuccess"] = "#SAVED".Translate();
            return RedirectToAction(nameof(DocumentStatusIndex));
        }

        public IActionResult DocumentStatusEdit(int? id)
        {
            if (id == null) return NotFound();
            var model = _db.SDocumentStatus.SingleOrDefault(f => f.ID == id);
            if (model == null) return NotFound();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DocumentStatusEdit(SDocumentStatus model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var entity = _db.SDocumentStatus.SingleOrDefault(f => f.ID == model.ID);
            if (entity == null) return NotFound();

            entity.Descr = model.Descr;
            entity.RowOrder = model.RowOrder;
            entity.isEnabled = model.isEnabled;

            _db.SaveChanges();

            TempData["NotificationSuccess"] = "#SAVED".Translate();
            return RedirectToAction(nameof(DocumentStatusIndex));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DocumentStatusDisable(int id)
        {
            var entity = _db.SDocumentStatus.SingleOrDefault(f => f.ID == id);
            if (entity == null) return NotFound();

            entity.isEnabled = false;
            _db.SaveChanges();

            TempData["NotificationSuccess"] = "#DISABLED".Translate();
            return RedirectToAction(nameof(DocumentStatusIndex));
        }

        // ─── s_EntityType ─────────────────────────────────────────────

        public IActionResult EntityTypeIndex()
        {
            var model = _db.SEntityType
                .OrderBy(f => f.RowOrder)
                .ThenBy(f => f.Descr)
                .ToList();
            return View(model);
        }

        public IActionResult EntityTypeCreate()
        {
            return View("EntityTypeEdit", new SEntityType { isEnabled = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EntityTypeCreate(SEntityType model)
        {
            if (!ModelState.IsValid)
                return View("EntityTypeEdit", model);

            _db.SEntityType.Add(model);
            _db.SaveChanges();

            TempData["NotificationSuccess"] = "#SAVED".Translate();
            return RedirectToAction(nameof(EntityTypeIndex));
        }

        public IActionResult EntityTypeEdit(int? id)
        {
            if (id == null) return NotFound();
            var model = _db.SEntityType.SingleOrDefault(f => f.ID == id);
            if (model == null) return NotFound();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EntityTypeEdit(SEntityType model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var entity = _db.SEntityType.SingleOrDefault(f => f.ID == model.ID);
            if (entity == null) return NotFound();

            entity.Descr = model.Descr;
            entity.RowOrder = model.RowOrder;
            entity.isEnabled = model.isEnabled;

            _db.SaveChanges();

            TempData["NotificationSuccess"] = "#SAVED".Translate();
            return RedirectToAction(nameof(EntityTypeIndex));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EntityTypeDisable(int id)
        {
            var entity = _db.SEntityType.SingleOrDefault(f => f.ID == id);
            if (entity == null) return NotFound();

            entity.isEnabled = false;
            _db.SaveChanges();

            TempData["NotificationSuccess"] = "#DISABLED".Translate();
            return RedirectToAction(nameof(EntityTypeIndex));
        }
    }
}
