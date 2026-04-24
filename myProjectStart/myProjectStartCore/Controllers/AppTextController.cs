using Microsoft.AspNetCore.Mvc;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;
using myProjectStartCore.Services;
using myProjectStartCore.ViewModels;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.SUPERVISOR)]
    public class AppTextController : Controller
    {
        private readonly AppDbContext _db;
        private readonly OllamaService _ollamaService;

        public AppTextController(AppDbContext db, OllamaService ollamaService)
        {
            _db = db;
            _ollamaService = ollamaService;
        }

        private static readonly string DefaultOllamaPrompt =
            "Translate the following text into {language}: {text}. Reply with only the translated text, no explanation.";

        private static string GetOllamaPrompt()
        {
            var prompt = CodeUtil.AppSettingsGetValue("OLLAMAPROMPT").Trim();
            return string.IsNullOrEmpty(prompt) ? DefaultOllamaPrompt : prompt;
        }

        private static string FormatTranslation(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;
            text = text.Trim().ToLower();
            if (text.Length > 0)
                text = char.ToUpper(text[0]) + text[1..];
            text = text.TrimEnd('.').TrimEnd();
            return text;
        }

        // GET: AppText
        public async Task<IActionResult> Index(AppTextViewModel model)
        {
            IQueryable<AppText> result = _db.AppText;

            if (model.OnlyErrors)
            {
                result = result.Where(z => z.TextDescr.ToLower().Contains("_errx"));
            }

            var search = (model.Search ?? "").Trim();
            if (!string.IsNullOrEmpty(search))
            {
                var searchLower = search.ToLower();
                result = result.Where(z => z.TextDescr.ToLower().Contains(searchLower) || z.TextID.ToLower().Contains(searchLower));
                MySession.Current!.TextSearch = search;
            }
            else if (!model.OnlyErrors)
            {
                result = Enumerable.Empty<AppText>().AsQueryable();
            }

            MySession.Current!.OnlyErrors = model.OnlyErrors;

            model.ListText = result.ToList();

            var ollamaModels = await _ollamaService.ListModelsAsync();
            model.ListOllamaModels = ollamaModels;
            if (ollamaModels.Count > 0)
            {
                var defaultModel = CodeUtil.AppSettingsGetValue("OLLAMADEFAULT").Trim();
                if (!string.IsNullOrEmpty(defaultModel) && ollamaModels.Contains(defaultModel))
                    model.SelectedOllamaModel = defaultModel;
                else if (string.IsNullOrEmpty(model.SelectedOllamaModel))
                    model.SelectedOllamaModel = ollamaModels[0];
            }

            model.OllamaPrompt = GetOllamaPrompt();

            return View(model);
        }

        // GET: AppText/Edit/TextID
        public async Task<IActionResult> Edit(string TextID)
        {
            if (TextID == null) return RedirectToAction("Index");

            var appText = _db.AppText.FirstOrDefault(c => c.TextID == TextID);
            if (appText == null) return RedirectToAction("Index");

            var viewModel = new AppTextEditViewModel();
            viewModel.TextID = TextID;

            var languages = _db.AppLanguage.ToList();
            var allAppText = _db.AppText.Where(c => c.TextID == TextID).ToList();

            foreach (var lang in languages)
            {
                viewModel.AppTextList.Add(new AppTextAllLangViewModelItem()
                {
                    LanguageID = lang.LanguageID,
                    LanguageDescr = lang.LanguageDescr
                });
            }

            foreach (var item in viewModel.AppTextList)
            {
                var myText = allAppText.FirstOrDefault(x => x.LanguageID == item.LanguageID);
                if (myText != null)
                {
                    item.TextID = myText.TextID;
                    item.TextDescr = myText.TextDescr;
                }
            }

            var ollamaModels = await _ollamaService.ListModelsAsync();
            viewModel.ListOllamaModels = ollamaModels;
            if (ollamaModels.Count > 0)
            {
                var defaultModel = CodeUtil.AppSettingsGetValue("OLLAMADEFAULT").Trim();
                viewModel.SelectedOllamaModel = !string.IsNullOrEmpty(defaultModel) && ollamaModels.Contains(defaultModel)
                    ? defaultModel
                    : ollamaModels[0];
            }

            viewModel.OllamaPrompt = GetOllamaPrompt();

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AppTextEditViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var appTextList = _db.AppText.Where(x => x.TextID == viewModel.TextID).ToList();

            foreach (var item in appTextList)
            {
                var updated = viewModel.AppTextList.FirstOrDefault(x => x.TextID == item.TextID && x.LanguageID == item.LanguageID);
                if (updated != null)
                {
                    item.TextDescr = updated.TextDescr;
                    item.Modified = DateTime.Now;
                    item.ModifiedBy = MySession.Current!.Username;
                }
            }

            _db.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveOllamaPrompt([FromForm] string? prompt)
        {
            var setting = _db.AppSettings.FirstOrDefault(c => c.SettingsID == "OLLAMAPROMPT");
            if (setting == null)
                return Json(new { success = false, message = "Setting not found." });

            setting.SettingsValue = (prompt ?? "").Trim();
            _db.SaveChanges();
            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult GetTranslateList()
        {
            IQueryable<AppText> result = _db.AppText.Where(z => z.TextDescr.ToLower().Contains("_errx"));
            var search = MySession.Current?.TextSearch?.Trim() ?? "";
            if (!string.IsNullOrEmpty(search))
            {
                var searchLower = search.ToLower();
                result = result.Where(z => z.TextDescr.ToLower().Contains(searchLower) || z.TextID.ToLower().Contains(searchLower));
            }

            var toTranslate = result.ToList();
            var languageById = _db.AppLanguage.ToDictionary(l => l.LanguageID, l => l.LanguageDescr);
            var items = toTranslate.Select(r => new { textId = r.TextID, languageId = r.LanguageID, languageDescr = languageById.TryGetValue(r.LanguageID, out var d) ? d : r.LanguageID }).ToList();
            return Json(new { success = true, items });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TranslateOne([FromForm] string? modelName, [FromForm] string? textId, [FromForm] string? languageId)
        {
            if (string.IsNullOrWhiteSpace(modelName) || string.IsNullOrWhiteSpace(textId) || string.IsNullOrWhiteSpace(languageId))
                return Json(new { success = false, message = "Missing parameters." });

            var row = _db.AppText.FirstOrDefault(c => c.TextID == textId && c.LanguageID == languageId);
            if (row == null || !row.TextDescr.ToLower().Contains("_errx"))
                return Json(new { success = false, message = "Row not found or not marked for translation." });

            var langName = _db.AppLanguage.Where(l => l.LanguageID == languageId).Select(l => l.LanguageDescr).FirstOrDefault().Translate() ?? languageId;
            var textKey = row.TextID.TrimStart('#').Replace("-"," ").Replace("_","");
            var promptTemplate = GetOllamaPrompt();
            var prompt = promptTemplate.Replace("{language}", langName).Replace("{text}", textKey);
            var translatedText = await _ollamaService.GenerateAsync(modelName, prompt);
            if (string.IsNullOrEmpty(translatedText))
                return Json(new { success = true, translated = false });

            row.TextDescr = FormatTranslation(translatedText);
            row.Modified = DateTime.Now;
            row.ModifiedBy = MySession.Current!.Username;
            _db.SaveChanges();
            return Json(new { success = true, translated = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TranslatePreview([FromForm] string? modelName, [FromForm] string? textId, [FromForm] string? languageId, [FromForm] string? currentText)
        {
            if (string.IsNullOrWhiteSpace(modelName) || string.IsNullOrWhiteSpace(textId) || string.IsNullOrWhiteSpace(languageId))
                return Json(new { success = false, message = "Missing parameters." });

            var langName = _db.AppLanguage.Where(l => l.LanguageID == languageId).Select(l => l.LanguageDescr).FirstOrDefault().Translate() ?? languageId;
            var textKey = textId.TrimStart('#').Replace("-", " ").Replace("_", "");
            var source = (currentText ?? "").Trim();
            if (string.IsNullOrEmpty(source)) source = textKey;
            var promptTemplate = GetOllamaPrompt();
            var prompt = promptTemplate.Replace("{language}", langName).Replace("{text}", textKey);
            var translatedText = await _ollamaService.GenerateAsync(modelName, prompt);
            if (string.IsNullOrEmpty(translatedText))
                return Json(new { success = false, message = "Translation failed or empty." });
            return Json(new { success = true, textDescr = FormatTranslation(translatedText) });
        }
    }
}
