using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.ViewModels;

namespace myProjectStartCore.Controllers
{
    public class AppDocumentController : Controller
    {
        private readonly IAppDocumentService _documentService;
        private readonly AppDbContext _db;

        public AppDocumentController(IAppDocumentService documentService, AppDbContext db)
        {
            _documentService = documentService;
            _db = db;
        }

        // ─── ADMIN DASHBOARD ───────────────────────────────────────────────

        [CodeAuthorize(Role.ADMIN)]
        public async Task<IActionResult> Index()
        {
            var model = new AppDocumentIndexViewModel();
            var allDocsQuery = _db.AppDocument.AsNoTracking();

            model.TotalDocuments = await allDocsQuery.CountAsync();
            long totalBytes = await allDocsQuery.SumAsync(d => (long?)d.FileSize) ?? 0;
            model.TotalSizeFormatted = FormatFileSize(totalBytes);

            model.EntityTypeList = new SelectList(await _db.SEntityType.OrderBy(e => e.RowOrder).ToListAsync(), "ID", "Descr");
            model.StatusList = new SelectList(await _db.SDocumentStatus.OrderBy(s => s.RowOrder).ToListAsync(), "ID", "Descr");

            // Group by EntityType
            var grouped = await allDocsQuery
                .GroupBy(d => d.EntityTypeID)
                .Select(g => new
                {
                    EntityTypeID = g.Key,
                    Total = g.Count(),
                    Active = g.Count(d => d.DocumentStatusID == 1 && d.isEnabled),
                    Accepted = g.Count(d => d.DocumentStatusID == 2 && d.isEnabled),
                    Rejected = g.Count(d => d.DocumentStatusID == 3 && d.isEnabled),
                    Obsolete = g.Count(d => d.DocumentStatusID == 4 && d.isEnabled),
                    Disabled = g.Count(d => d.DocumentStatusID == 5 || !d.isEnabled)
                })
                .ToListAsync();

            var entityTypes = await _db.SEntityType.ToListAsync();

            foreach (var g in grouped)
            {
                var et = entityTypes.FirstOrDefault(e => e.ID == g.EntityTypeID);
                if (et != null)
                {
                    model.ListOfStat.Add(new AppDocumentStatRow
                    {
                        EntityTypeDescr = et.Descr,
                        TotalCount = g.Total,
                        ActiveCount = g.Active,
                        AcceptedCount = g.Accepted,
                        RejectedCount = g.Rejected,
                        ObsoleteCount = g.Obsolete,
                        DisabledCount = g.Disabled
                    });
                }
            }

            model.ListOfStat = model.ListOfStat.OrderBy(s => s.EntityTypeDescr).ToList();

            return View(model);
        }

        [CodeAuthorize(Role.ADMIN)]
        [HttpGet]
        public async Task<IActionResult> Search(int? entityTypeID, int? statusID, string? keyword)
        {
            var query = _db.AppDocument
                .Include(d => d.EntityType)
                .Include(d => d.DocumentStatus)
                .AsQueryable();

            if (entityTypeID.HasValue)
                query = query.Where(d => d.EntityTypeID == entityTypeID.Value);

            if (statusID.HasValue)
            {
                if (statusID.Value == 5) // "Disabled" usually means isEnabled=false or Status=5
                    query = query.Where(d => d.DocumentStatusID == 5 || !d.isEnabled);
                else
                    query = query.Where(d => d.DocumentStatusID == statusID.Value && d.isEnabled);
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(d => d.FileName.Contains(keyword) || 
                                        (d.DocumentLabel != null && d.DocumentLabel.Contains(keyword)) ||
                                        d.EntityID.Contains(keyword));
            }

            var results = await query.OrderByDescending(d => d.Inserted).Take(1000).ToListAsync();

            var data = results.Select(d => new
            {
                documentID = d.DocumentID,
                fileName = d.FileName,
                label = d.DocumentLabel ?? "",
                entityType = d.EntityType?.Descr ?? "",
                entityID = d.EntityID,
                statusID = d.DocumentStatusID,
                statusDescr = d.DocumentStatus?.Descr ?? "",
                badgeClass = GetStatusBadgeClass(d.DocumentStatusID, d.isEnabled),
                size = FormatFileSize(d.FileSize),
                insertedBy = d.InsertedBy,
                inserted = d.Inserted.ToString("dd/MM/yyyy HH:mm"),
                isEnabled = d.isEnabled
            });

            return Json(new { data = data });
        }

        // ─── USER ACTIONS ──────────────────────────────────────────────

        [CodeAuthorize(Role.USER)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile file, int entityTypeID, string entityID, string subFolder, string? documentLabel)
        {
            try
            {
                var doc = await _documentService.UploadAsync(file, entityTypeID, entityID, subFolder, documentLabel);
                return Json(new { success = true, documentID = doc.DocumentID, fileName = doc.FileName });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [CodeAuthorize(Role.USER)]
        [HttpGet]
        public async Task<IActionResult> Download(int id)
        {
            try
            {
                var (stream, doc) = await _documentService.DownloadAsync(id);
                return File(stream, doc.MimeType ?? "application/octet-stream", doc.FileName);
            }
            catch (Exception)
            {
                return NotFound("File not found or access denied.");
            }
        }

        [CodeAuthorize(Role.USER)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Disable(int id)
        {
            await _documentService.DisableAsync(id);
            return Json(new { success = true });
        }

        [CodeAuthorize(Role.USER)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetStatus(int id, int statusID)
        {
            await _documentService.SetStatusAsync(id, statusID);
            var status = await _db.SDocumentStatus.FindAsync(statusID);
            
            return Json(new 
            { 
                success = true, 
                statusDescr = status?.Descr ?? "", 
                badgeClass = GetStatusBadgeClass(statusID, true) 
            });
        }

        [CodeAuthorize(Role.USER)]
        [HttpGet]
        public async Task<IActionResult> List(int entityTypeID, string entityID)
        {
            var docs = await _documentService.GetListAsync(entityTypeID, entityID);
            
            var data = docs.Select(d => new
            {
                documentID = d.DocumentID,
                fileName = d.FileName,
                label = d.DocumentLabel ?? "",
                size = FormatFileSize(d.FileSize),
                inserted = d.Inserted.ToString("dd/MM/yyyy HH:mm"),
                statusID = d.DocumentStatusID,
                statusDescr = d.DocumentStatus?.Descr ?? "",
                badgeClass = GetStatusBadgeClass(d.DocumentStatusID, d.isEnabled)
            });

            return Json(new { data = data });
        }

        // ─── HELPERS ───────────────────────────────────────────────────

        private static string FormatFileSize(long bytes)
        {
            string[] suf = { "B", "KB", "MB", "GB", "TB" };
            if (bytes == 0) return "0 B";
            long bytesCopy = Math.Abs(bytes);
            int place = Convert.ToInt32(Math.Floor(Math.Log(bytesCopy, 1024)));
            double num = Math.Round(bytesCopy / Math.Pow(1024, place), 1);
            return (Math.Sign(bytes) * num).ToString() + " " + suf[place];
        }

        private static string GetStatusBadgeClass(int? statusID, bool isEnabled)
        {
            if (!isEnabled) return "badge bg-dark";
            return statusID switch
            {
                1 => "badge bg-secondary", // Active
                2 => "badge bg-success",   // Accepted
                3 => "badge bg-danger",    // Rejected
                4 => "badge bg-warning text-dark", // Obsolete
                5 => "badge bg-dark",      // Disabled
                _ => "badge bg-secondary"
            };
        }
    }
}
