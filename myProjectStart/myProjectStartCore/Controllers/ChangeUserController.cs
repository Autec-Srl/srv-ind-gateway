using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Services;
using myProjectStartCore.ViewModels;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.ADMIN)]
    public class ChangeUserController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IJwtTokenService _jwtTokenService;

        public ChangeUserController(AppDbContext db, IJwtTokenService jwtTokenService)
        {
            _db = db;
            _jwtTokenService = jwtTokenService;
        }

        public IActionResult Index()
        {
            var userList = _db.AppUser
                .Where(x => x.isEnabled)
                .OrderBy(x => x.CompleteName)
                .Select(x => new { x.UserID, x.CompleteName })
                .ToList();

            var model = new ChangeUserViewModel
            {
                Users = new SelectList(userList, "UserID", "CompleteName")
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(ChangeUserViewModel model)
        {
            if (string.IsNullOrEmpty(model.username)) return RedirectToAction("Index");

            var appUser = _db.AppUser
                .Include(u => u.AppUserRole)
                .FirstOrDefault(x => x.UserID == model.username);

            if (appUser == null) return RedirectToAction("Index");

            // Get the target user's roles
            var roles = appUser.AppUserRole
                .Where(r => r.isEnabled)
                .Select(r => r.RoleID)
                .ToList();

            // Generate a new JWT token for the target user
            var completeName = appUser.CompleteName ?? model.username;
            var token = _jwtTokenService.GenerateToken(model.username, completeName, roles);

            // Replace the JWT cookie
            Response.Cookies.Append("JwtToken", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.Now.AddMinutes(480)
            });

            // Re-initialize the session with the target user's data
            MySession.Current!.SetUser(model.username, MySession.Current.WindowsAuthentication, _db);

            return RedirectToAction("Index", "Home");
        }
    }
}
