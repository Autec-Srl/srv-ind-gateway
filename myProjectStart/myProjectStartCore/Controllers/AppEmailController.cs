using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;
using myProjectStartCore.ViewModels;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.ADMIN)]
    public class AppEmailController : Controller
    {
        private readonly AppDbContext _db;

        public AppEmailController(AppDbContext db)
        {
            _db = db;
        }

        // GET: AppEmail
        public IActionResult Index(DateTime? filterDateFrom, DateTime? filterDateTo, string? filterText)
        {
            var dateFrom = filterDateFrom ?? DateTime.Today.AddDays(-2);
            var dateTo = filterDateTo ?? DateTime.Today.Date.AddDays(1).AddSeconds(-1); // today at 23:59:59

            IQueryable<AppEmail> query = _db.AppEmail
                .Where(e => e.Inserted >= dateFrom && e.Inserted <= dateTo);

            if (!string.IsNullOrWhiteSpace(filterText))
            {
                var txt = filterText.Trim().ToLower();
                query = query.Where(e =>
                    e.EmailFrom.ToLower().Contains(txt) ||
                    e.EmailFromTo.ToLower().Contains(txt) ||
                    e.EmailSubject.ToLower().Contains(txt) ||
                    e.EmailBody.ToLower().Contains(txt));
            }

            var model = new AppEmailIndexViewModel
            {
                FilterDateFrom = dateFrom,
                FilterDateTo = dateTo,
                FilterText = filterText,
                ListOfEmail = query
                    .OrderByDescending(e => e.Inserted)
                    .Select(e => new AppEmailListItem
                    {
                        EmailID = e.EmailID,
                        EmailFrom = e.EmailFrom,
                        EmailFromTo = e.EmailFromTo,
                        EmailFromCC = e.EmailFromCC,
                        EmailSubject = e.EmailSubject,
                        EmailSent = e.EmailSent,
                        EmailSentTime = e.EmailSentTime,
                        EmailErrors = e.EmailErrors,
                        Inserted = e.Inserted,
                        InsertedBy = e.InsertedBy
                    }).ToList()
            };

            return View(model);
        }

        // GET: AppEmail/Detail/5
        public IActionResult Detail(int? id)
        {
            if (id == null) return NotFound();
            var model = _db.AppEmail
                .Include(e => e.AppEmailAttachment)
                .SingleOrDefault(e => e.EmailID == id);
            if (model == null) return NotFound();

            return View(model);
        }

        // POST: AppEmail/Resend/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Resend(int id)
        {
            var original = _db.AppEmail.SingleOrDefault(e => e.EmailID == id);
            if (original == null) return NotFound();

            var result = CodeEmailService.SendEmail(
                _db,
                original.EmailFrom,
                original.EmailFromTo,
                original.EmailFromCC ?? string.Empty,
                original.EmailFromCCN ?? string.Empty,
                original.EmailSubject,
                original.EmailBody);

            if (result == "OK")
                TempData["NotificationSuccess"] = "#EMAILRESENT".Translate();
            else
                TempData["NotificationError"] = result;

            return RedirectToAction("Index");
        }
    }
}
