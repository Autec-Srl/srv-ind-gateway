using Microsoft.AspNetCore.Mvc;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Services;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.USER)]
    public class FlaskManagerController : Controller
    {
        private readonly IConfiguration _config;
        private readonly IFlaskManagerService _flask;

        public FlaskManagerController(IConfiguration config, IFlaskManagerService flask)
        {
            _config = config;
            _flask = flask;
        }

        public IActionResult Index()
        {
            var baseUrl = _config["DbManager:PublicUrl"] ?? _config["DbManager:BaseUrl"];
            if (string.IsNullOrEmpty(baseUrl))
            {
                TempData["warning"] = "REST Server non configurato (DbManager:BaseUrl mancante in appsettings).";
                return RedirectToAction("Index", "Home");
            }
            ViewBag.BaseUrl = baseUrl;
            ViewBag.IsAdmin = MySession.Current?.Roles?.Contains(Role.ADMIN) ?? false;
            return View();
        }

        [HttpGet]
        public IActionResult Status()
        {
            var uptime = _flask.StartedAt.HasValue
                ? (DateTime.Now - _flask.StartedAt.Value).ToString(@"hh\:mm\:ss")
                : null;
            return Json(new
            {
                running = _flask.IsRunning,
                pid     = _flask.Pid,
                uptime,
                url     = _config["DbManager:BaseUrl"]
            });
        }

        [HttpGet]
        public IActionResult Logs()
        {
            return Json(new { lines = _flask.RecentLogs });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restart()
        {
            if (!(MySession.Current?.Roles?.Contains(Role.ADMIN) ?? false))
                return Forbid();

            await _flask.RestartAsync();
            return Json(new { ok = true });
        }
    }
}
