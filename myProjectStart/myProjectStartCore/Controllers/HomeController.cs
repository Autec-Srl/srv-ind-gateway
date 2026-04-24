using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;
using myProjectStartCore.Services;
using myProjectStartCore.ViewModels;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.USER)]
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly IMemoryCache _cache;

        public HomeController(AppDbContext db, IWebHostEnvironment env, IMemoryCache cache)
        {
            _db = db;
            _env = env;
            _cache = cache;
        }

        public IActionResult Index()
        {
            var userRoles = MySession.Current?.Roles ?? new List<string>();

            var shortcuts = _db.AppMenuDetail
                .Where(d => d.ShowOnHome && userRoles.Contains(d.RoleID))
                .Include(d => d.AppMenu)
                .OrderBy(d => d.AppMenu!.MenuOrder)
                .ThenBy(d => d.SubMenuOrder)
                .Select(d => new HomeShortcutItem
                {
                    Title = d.SubMenuDescr,
                    Icon = d.SubMenuClass,
                    Url = d.SubMenuPage
                })
                .ToList();

            foreach (var item in shortcuts)
            {
                item.Title = item.Title.Translate();
            }

            var model = new HomeIndexViewModel { Shortcuts = shortcuts };
            return View(model);
        }

        public IActionResult UserProfile()
        {
            var listLang = _db.AppLanguage.OrderBy(x => x.LanguageID).ToList();
            foreach (var l1 in listLang)
            {
                l1.LanguageDescr = l1.LanguageDescr.Translate();
            }

            var model = new UserProfileViewModel
            {
                AppUser = _db.AppUser.Single(y => y.UserID == MySession.Current!.Username),
                AppLanguageSelectList = new SelectList(listLang, "LanguageID", "LanguageDescr")
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UserProfile(UserProfileViewModel model)
        {
            var modelUpdate = _db.AppUser.Single(c => c.UserID == model.AppUser.UserID);
            modelUpdate.Language = model.AppUser.Language;
            modelUpdate.Modified = DateTime.Now;
            modelUpdate.ModifiedBy = MySession.Current!.Username;

            _db.SaveChanges();

            MySession.Current.SysText.Clear();
            MySession.Current.MenuUser = null;
            MySession.Current.Language = model.AppUser.Language;

            var listLang = _db.AppLanguage.OrderBy(x => x.LanguageID).ToList();
            foreach (var l1 in listLang)
            {
                l1.LanguageDescr = l1.LanguageDescr.Translate();
            }

            model.AppLanguageSelectList = new SelectList(listLang, "LanguageID", "LanguageDescr");
            model.AppUser = modelUpdate;

            return View(model);
        }

        [ResponseCache(Duration = 3600, VaryByQueryKeys = ["UserID"])]
        public IActionResult GetUserImage(string UserID)
        {
            var cacheKey = $"UserImage:{UserID}";

            if (_cache.TryGetValue(cacheKey, out (byte[] Bytes, string ContentType) cached))
                return File(cached.Bytes, cached.ContentType);

            // External users (username starts with "ext"): use local avatar image only
            if (!string.IsNullOrEmpty(UserID) && UserID.StartsWith("ext", StringComparison.OrdinalIgnoreCase))
                return CacheAndReturn(cacheKey, ReturnLocalAvatarData(UserID));

            // Non-external: try to get image from PeopleUrl (AppSettings)
            var peopleUrl = CodeUtil.AppSettingsGetValue("PeopleUrl");
            if (!string.IsNullOrWhiteSpace(peopleUrl))
            {
                var url = $"{peopleUrl.TrimEnd('/')}/Home/GetUserImage?UserID={Uri.EscapeDataString(UserID ?? "")}";
                var (bytes, contentType) = WebRequestHelper.GetBytes(url);
                if (bytes != null && bytes.Length > 0 && !string.IsNullOrEmpty(contentType))
                    return CacheAndReturn(cacheKey, (bytes, contentType));
            }

            // Fallback: local avatar (e.g. no PeopleUrl or remote request failed)
            return CacheAndReturn(cacheKey, ReturnLocalAvatarData(UserID));
        }

        private IActionResult CacheAndReturn(string cacheKey, (byte[] Bytes, string ContentType) data)
        {
            _cache.Set(cacheKey, data, TimeSpan.FromHours(1));
            return File(data.Bytes, data.ContentType);
        }

        private (byte[] Bytes, string ContentType) ReturnLocalAvatarData(string? UserID)
        {
            var model = _db.AppUser.FirstOrDefault(x => x.UserID == UserID);
            var colors = new[] { "#75AF90", "#FFC39E", "#89B6FF", "#75AF7C", "#779FFF" };
            var avatarString = "";
            if (model != null)
                avatarString = $"{((model.Firstname ?? "") + " ")[0]}{((model.Surname ?? "") + " ")[0]}".ToUpper();
            var random = new Random(UserID?.GetHashCode() ?? 0);
            var bgColor = colors[random.Next(colors.Length)];
            var svg = $"<svg xmlns='http://www.w3.org/2000/svg' width='250' height='250'><rect width='250' height='250' fill='{bgColor}'/><text x='125' y='140' font-size='92' font-weight='bold' font-family='Tahoma,sans-serif' fill='whitesmoke' text-anchor='middle'>{avatarString}</text></svg>";
            return (System.Text.Encoding.UTF8.GetBytes(svg), "image/svg+xml");
        }

        /// <summary>
        /// Returns the application icon image from AppSettings (SettingsID = AppIcon).
        /// Value can be a full URL (http/https) or a local path (e.g. /img/logo.png).
        /// </summary>
        [AllowAnonymous]
        public IActionResult GetIcon()
        {
            var urlOrPath = CodeUtil.AppSettingsGetValue("AppIcon")?.Trim();
            if (string.IsNullOrEmpty(urlOrPath))
                return ReturnDefaultIcon();

            if (urlOrPath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || urlOrPath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                var (bytes, contentType) = WebRequestHelper.GetBytes(urlOrPath);
                if (bytes != null && bytes.Length > 0 && !string.IsNullOrEmpty(contentType))
                    return File(bytes, contentType);
                return ReturnDefaultIcon();
            }

            var localPath = urlOrPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_env.WebRootPath ?? "", localPath);
            if (!System.IO.File.Exists(fullPath))
                return ReturnDefaultIcon();

            var mimeType = GetContentTypeFromExtension(Path.GetExtension(fullPath));
            return PhysicalFile(fullPath, mimeType);
        }

        private IActionResult ReturnDefaultIcon()
        {
            var defaultPath = Path.Combine(_env.WebRootPath ?? "", "img", "logo_bianco.svg");
            if (System.IO.File.Exists(defaultPath))
                return PhysicalFile(defaultPath, "image/svg+xml");
            return NotFound();
        }

        private static string GetContentTypeFromExtension(string ext)
        {
            return ext.ToLowerInvariant() switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                ".svg" => "image/svg+xml",
                ".ico" => "image/x-icon",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };
        }

        public IActionResult Logout()
        {
            return RedirectToAction("Logout", "Auth");
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
