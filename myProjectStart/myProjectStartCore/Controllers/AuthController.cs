using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;
using myProjectStartCore.Services;
using myProjectStartCore.ViewModels;
using System.Security.Claims;

namespace myProjectStartCore.Controllers
{
    [AllowAnonymous]
    public class AuthController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly ILogger<AuthController> _logger;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext db, IJwtTokenService jwtTokenService, ILogger<AuthController> logger, IWebHostEnvironment env, IConfiguration config)
        {
            _db = db;
            _jwtTokenService = jwtTokenService;
            _logger = logger;
            _env = env;
            _config = config;
        }

        // GET: Auth/Login
        public IActionResult Login()
        {
            // Already logged in — go home
            if (Request.Cookies.ContainsKey("JwtToken") && !string.IsNullOrEmpty(Request.Cookies["JwtToken"]))
                return RedirectToAction("Index", "Home");

            // WindowsAutoLogin: skip the login form and authenticate automatically via Windows
            if (_config.GetValue<bool>("WindowsAutoLogin"))
                return RedirectToAction("WindowsLogin");

            var model = new LoginViewModel();

            if (Request.Query.ContainsKey("rateLimited"))
                model.Error = "Too many login attempts. Please wait a few minutes before trying again.";

            return View(model);
        }

        // POST: Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("login")]
        public IActionResult Login(LoginViewModel model)
        {
            model.Error = "";

            if (string.IsNullOrEmpty(model.username) || string.IsNullOrEmpty(model.password))
            {
                model.Error = "Username and Password are mandatory!!!";
                return View(model);
            }

            // Validate via AD or external (username/password or email/password); returns resolved UserID
            var nlogLogger = NLog.LogManager.GetCurrentClassLogger();
            var (loginOk, resolvedUserId) = CodeUtil.LoginAD(model.username, model.password, _db, nlogLogger);
            if (loginOk && !string.IsNullOrEmpty(resolvedUserId))
            {
                var user = resolvedUserId;

                // Get user from DB
                var appUser = _db.AppUser
                    .Include(u => u.AppUserRole)
                    .FirstOrDefault(x => x.UserID == user);

                if (appUser == null)
                {
                    model.Error = "NotAuthorized";
                    return View(model);
                }

                // Get roles
                var roles = appUser.AppUserRole
                    .Where(r => r.isEnabled)
                    .Select(r => r.RoleID)
                    .ToList();

                if (roles.Count == 0)
                {
                    model.Error = "NotAuthorized";
                    return View(model);
                }

                // Generate JWT token
                var completeName = appUser.CompleteName ?? user;
                var token = _jwtTokenService.GenerateToken(user, completeName, roles);

                // Set JWT cookie
                Response.Cookies.Append("JwtToken", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = Request.IsHttps,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.Now.AddMinutes(480)
                });

                // Initialize session
                MySession.Current?.SetUser(user, false, _db);

                return RedirectToAction("Index", "Home");
            }
            else
            {
                model.Error = "Error in Username or Password";
            }

            return View(model);
        }

        // GET: Auth/WindowsLogin
        [HttpGet]
        public async Task<IActionResult> WindowsLogin()
        {
            // Explicitly trigger Negotiate authentication (bypasses [AllowAnonymous] on class)
            var result = await HttpContext.AuthenticateAsync("Negotiate");

            if (!result.Succeeded)
            {
                // Return 401 with WWW-Authenticate: Negotiate header
                // The browser will resend the request with Windows credentials
                return Challenge("Negotiate");
            }

            var windowsIdentity = result.Principal?.Identity?.Name;
            _logger.LogInformation("Windows login attempt for: {Identity}", windowsIdentity ?? "(null)");

            var windowsAutoLogin = _config.GetValue<bool>("WindowsAutoLogin");

            if (string.IsNullOrEmpty(windowsIdentity))
            {
                return windowsAutoLogin ? View("AccessError") : RedirectToAction("Login");
            }

            // Normalize identity to lowercase (Windows returns uppercase domain e.g. DOM1\user, DB stores dom1\user)
            var normalizedIdentity = windowsIdentity.ToLower();

            // Use raw ADO.NET for DB access after Negotiate auth.
            // EF Core's connection pool deadlocks on the Kestrel connection thread after Negotiate authentication.
            // Raw ADO.NET with an explicit connection string (different pool) works reliably.
            var baseConnStr = HttpContext.RequestServices.GetRequiredService<IConfiguration>()
                .GetConnectionString("DbContext") ?? "";

            string? userCompleteName = null;
            var roles = new List<string>();
            bool userFound = false;

            if (_env.IsDevelopment())
            {
                // SQLite: resolve absolute path for the connection string
                var dbPath = Path.Combine(_env.ContentRootPath, "AppData", "autec.db");
                var sqliteConnStr = $"Data Source={dbPath}";

                using var sqlConn = new Microsoft.Data.Sqlite.SqliteConnection(sqliteConnStr);
                await sqlConn.OpenAsync();

                using (var cmd = sqlConn.CreateCommand())
                {
                    cmd.CommandText = "SELECT UserID, CompleteName FROM AppUser WHERE UserID = @uid";
                    cmd.Parameters.AddWithValue("@uid", normalizedIdentity);
                    cmd.CommandTimeout = 10;
                    using var reader = await cmd.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        userFound = true;
                        userCompleteName = reader.IsDBNull(1) ? normalizedIdentity : reader.GetString(1);
                    }
                }

                if (!userFound)
                {
                    _logger.LogWarning("Windows login: user {Identity} not found in DB", normalizedIdentity);
                    return windowsAutoLogin ? View("AccessError") : RedirectToAction("Login");
                }

                using (var cmd2 = sqlConn.CreateCommand())
                {
                    cmd2.CommandText = "SELECT RoleID FROM AppUserRole WHERE UserID = @uid AND isEnabled = 1";
                    cmd2.Parameters.AddWithValue("@uid", normalizedIdentity);
                    cmd2.CommandTimeout = 10;
                    using var reader2 = await cmd2.ExecuteReaderAsync();
                    while (await reader2.ReadAsync())
                        roles.Add(reader2.GetString(0));
                }

                if (roles.Count == 0)
                {
                    _logger.LogWarning("Windows login: user {Identity} has no enabled roles", normalizedIdentity);
                    return windowsAutoLogin ? View("AccessError") : RedirectToAction("Login");
                }

                var completeName = userCompleteName ?? normalizedIdentity;
                var token = _jwtTokenService.GenerateToken(normalizedIdentity, completeName, roles);

                Response.Cookies.Append("JwtToken", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = Request.IsHttps,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.Now.AddMinutes(480)
                });

                var session = MySession.Current;
                if (session != null)
                {
                    session.WindowsAuthentication = true;
                    session.Username = normalizedIdentity;
                    session.CompleteName = completeName;
                    session.Roles = roles;
                    session.SysText = new List<MySession.SysTextRow>();
                    session.Errors = "";
                    session.MenuUser = null;

                    using var sqlConn2 = new Microsoft.Data.Sqlite.SqliteConnection(sqliteConnStr);
                    await sqlConn2.OpenAsync();

                    using var cmd3 = sqlConn2.CreateCommand();
                    cmd3.CommandText = "SELECT Language, DateFormat, NumberDecimalSeparator, NumberGroupSeparator, TimeAMPM, Email FROM AppUser WHERE UserID = @uid";
                    cmd3.Parameters.AddWithValue("@uid", normalizedIdentity);
                    cmd3.CommandTimeout = 10;
                    using var reader3 = await cmd3.ExecuteReaderAsync();
                    if (await reader3.ReadAsync())
                    {
                        session.Language = reader3.IsDBNull(0) ? "EN" : reader3.GetString(0);
                        session.DateFormat = reader3.IsDBNull(1) ? "dd/MM/yyyy" : reader3.GetString(1);
                        session.NumberDecimalSeparator = reader3.IsDBNull(2) ? "," : reader3.GetString(2);
                        session.NumberGroupSeparator = reader3.IsDBNull(3) ? "." : reader3.GetString(3);
                        session.TimeAMPM = !reader3.IsDBNull(4) && reader3.GetBoolean(4);
                        session.Email = reader3.IsDBNull(5) ? "" : reader3.GetString(5);
                    }

                    using var cmd4 = sqlConn2.CreateCommand();
                    cmd4.CommandText = "SELECT AppName, AppEnvironment FROM App LIMIT 1";
                    cmd4.CommandTimeout = 10;
                    using var reader4 = await cmd4.ExecuteReaderAsync();
                    if (await reader4.ReadAsync())
                    {
                        var appName = reader4.IsDBNull(0) ? "" : reader4.GetString(0);
                        var appEnv = reader4.IsDBNull(1) ? "PROD" : reader4.GetString(1);
                        session.AppTitle = appEnv != "PROD" ? $"{appName} - {appEnv}" : appName;
                    }
                }

                _logger.LogInformation("Windows login successful for: {Identity}", normalizedIdentity);
                Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            }
            else
            {
                // SQL Server: append connection timeout for Negotiate auth reliability
                var sqlServerConnStr = baseConnStr + ";Connection Timeout=5;";

                using var sqlConn = new Microsoft.Data.SqlClient.SqlConnection(sqlServerConnStr);
                await sqlConn.OpenAsync();

                using (var cmd = sqlConn.CreateCommand())
                {
                    cmd.CommandText = "SELECT UserID, CompleteName FROM AppUser WHERE UserID = @uid";
                    cmd.Parameters.AddWithValue("@uid", normalizedIdentity);
                    cmd.CommandTimeout = 10;
                    using var reader = await cmd.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        userFound = true;
                        userCompleteName = reader.IsDBNull(1) ? normalizedIdentity : reader.GetString(1);
                    }
                }

                if (!userFound)
                {
                    _logger.LogWarning("Windows login: user {Identity} not found in DB", normalizedIdentity);
                    return windowsAutoLogin ? View("AccessError") : RedirectToAction("Login");
                }

                using (var cmd2 = sqlConn.CreateCommand())
                {
                    cmd2.CommandText = "SELECT RoleID FROM AppUserRole WHERE UserID = @uid AND isEnabled = 1";
                    cmd2.Parameters.AddWithValue("@uid", normalizedIdentity);
                    cmd2.CommandTimeout = 10;
                    using var reader2 = await cmd2.ExecuteReaderAsync();
                    while (await reader2.ReadAsync())
                        roles.Add(reader2.GetString(0));
                }

                if (roles.Count == 0)
                {
                    _logger.LogWarning("Windows login: user {Identity} has no enabled roles", normalizedIdentity);
                    return windowsAutoLogin ? View("AccessError") : RedirectToAction("Login");
                }

                var completeName = userCompleteName ?? normalizedIdentity;
                var token = _jwtTokenService.GenerateToken(normalizedIdentity, completeName, roles);

                Response.Cookies.Append("JwtToken", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = Request.IsHttps,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.Now.AddMinutes(480)
                });

                var session = MySession.Current;
                if (session != null)
                {
                    session.WindowsAuthentication = true;
                    session.Username = normalizedIdentity;
                    session.CompleteName = completeName;
                    session.Roles = roles;
                    session.SysText = new List<MySession.SysTextRow>();
                    session.Errors = "";
                    session.MenuUser = null;

                    using var sqlConn2 = new Microsoft.Data.SqlClient.SqlConnection(sqlServerConnStr);
                    await sqlConn2.OpenAsync();

                    using var cmd3 = sqlConn2.CreateCommand();
                    cmd3.CommandText = "SELECT Language, DateFormat, NumberDecimalSeparator, NumberGroupSeparator, TimeAMPM, Email FROM AppUser WHERE UserID = @uid";
                    cmd3.Parameters.AddWithValue("@uid", normalizedIdentity);
                    cmd3.CommandTimeout = 10;
                    using var reader3 = await cmd3.ExecuteReaderAsync();
                    if (await reader3.ReadAsync())
                    {
                        session.Language = reader3.IsDBNull(0) ? "EN" : reader3.GetString(0);
                        session.DateFormat = reader3.IsDBNull(1) ? "dd/MM/yyyy" : reader3.GetString(1);
                        session.NumberDecimalSeparator = reader3.IsDBNull(2) ? "," : reader3.GetString(2);
                        session.NumberGroupSeparator = reader3.IsDBNull(3) ? "." : reader3.GetString(3);
                        session.TimeAMPM = !reader3.IsDBNull(4) && reader3.GetBoolean(4);
                        session.Email = reader3.IsDBNull(5) ? "" : reader3.GetString(5);
                    }

                    using var cmd4 = sqlConn2.CreateCommand();
                    cmd4.CommandText = "SELECT TOP 1 AppName, AppEnvironment FROM App";
                    cmd4.CommandTimeout = 10;
                    using var reader4 = await cmd4.ExecuteReaderAsync();
                    if (await reader4.ReadAsync())
                    {
                        var appName = reader4.IsDBNull(0) ? "" : reader4.GetString(0);
                        var appEnv = reader4.IsDBNull(1) ? "PROD" : reader4.GetString(1);
                        session.AppTitle = appEnv != "PROD" ? $"{appName} - {appEnv}" : appName;
                    }
                }

                _logger.LogInformation("Windows login successful for: {Identity}", normalizedIdentity);

                // Clear ALL SQL Server connection pools after Negotiate auth.
                // Negotiate authentication with Kestrel corrupts the connection pool process-wide,
                // causing subsequent EF Core operations to deadlock. Clearing forces fresh connections.
                Microsoft.Data.SqlClient.SqlConnection.ClearAllPools();
            }

            // JavaScript redirect instead of 302 to break the Negotiate-corrupted Kestrel connection.
            // A server-side redirect reuses the same TCP connection, causing EF Core deadlocks
            // when the Layout queries the DB. A JS redirect forces a completely new browser request.
            return Content(
                "<!DOCTYPE html><html><head><meta charset='utf-8'></head><body>" +
                "<script>window.location.replace('/');</script>" +
                "<noscript><meta http-equiv='refresh' content='0;url=/'></noscript>" +
                "</body></html>",
                "text/html");
        }

        // GET: Auth/Logout
        public IActionResult Logout()
        {
            // Clear JWT cookie
            Response.Cookies.Delete("JwtToken");

            // Clear session
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}
