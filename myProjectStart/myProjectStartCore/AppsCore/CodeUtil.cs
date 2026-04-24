using Microsoft.Extensions.DependencyInjection;
using myProjectStartCore.Data;
using myProjectStartCore.Models;
using myProjectStartCore.Services;
using NLog;
using System.Globalization;
using System.Net;
using System.Text;

namespace myProjectStartCore.AppsCore
{
    public static class CodeUtil
    {
        private static IServiceProvider? _serviceProvider;
        public static void Configure(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

        private static AppDbContext GetDbContext()
        {
            if (_serviceProvider == null)
                throw new InvalidOperationException("CodeUtil must be configured with IServiceProvider. Call CodeUtil.Configure(serviceProvider) in Program.cs");

            var scope = _serviceProvider.CreateScope();
            return scope.ServiceProvider.GetRequiredService<AppDbContext>();
        }

        public static string GetAPPDescr()
        {
            // Return from session if available (avoids DB call, prevents EF Core deadlock after Negotiate auth)
            var sessionTitle = MySession.Current?.AppTitle;
            if (!string.IsNullOrEmpty(sessionTitle)) return sessionTitle;

            using var db = GetDbContext();
            return db.App.FirstOrDefault()?.AppName ?? "";
        }

        public static string GetAPP()
        {
            using var db = GetDbContext();
            return db.App.FirstOrDefault()?.AppID ?? "";
        }

        public static string GetAPPDATA()
        {
            using var db = GetDbContext();
            return db.App.FirstOrDefault()?.AppDataPath ?? "";
        }

        public static string GetEnvironment()
        {
            using var db = GetDbContext();
            return db.App.FirstOrDefault()?.AppEnvironment ?? "PROD";
        }

        public static string GetUserGeneric()
        {
            using var db = GetDbContext();
            return db.App.FirstOrDefault()?.UsernameJob ?? "system";
        }

        public static string AppSettingsGetValue(string Code)
        {
            using var db = GetDbContext();
            var e1 = db.AppSettings.FirstOrDefault(c => c.SettingsID == Code);
            return e1?.SettingsValue ?? "";
        }

        public static bool IsNumericDecimal(string Str) => decimal.TryParse(Str, out _);
        public static bool IsNumericInt(string Str) => int.TryParse(Str, out _);

        public static bool IsDate(object obj)
        {
            try
            {
                var dt = DateTime.Parse(obj.ToString()!);
                return dt != DateTime.MinValue && dt != DateTime.MaxValue;
            }
            catch
            {
                return false;
            }
        }

        public static DateTime ConvertToDate(string dateString)
        {
            return DateTime.ParseExact(dateString, MySession.Current?.DateFormat ?? "dd/MM/yyyy", CultureInfo.InvariantCulture);
        }

        public static DateTime ConvertToDate(string dateString, string specificFormat)
        {
            return DateTime.ParseExact(dateString, specificFormat, CultureInfo.InvariantCulture);
        }

        public static decimal ConvertDecimal(string s1)
        {
            try
            {
                var ni = (NumberFormatInfo)CultureInfo.InstalledUICulture.NumberFormat.Clone();
                ni.NumberDecimalSeparator = MySession.Current?.NumberDecimalSeparator ?? ",";
                return decimal.Parse(s1, ni);
            }
            catch
            {
                return 0;
            }
        }

        public static string Translate(string TextID, string LanguageID, bool useSession)
        {
            string valore = TextID;
            if (string.IsNullOrEmpty(LanguageID)) LanguageID = "EN";
            if (string.IsNullOrEmpty(TextID)) return TextID;

            if (TextID.Trim().Length > 0 && TextID.Trim().StartsWith("#"))
            {
                valore = $" #{TextID}-{LanguageID}";

                if (useSession && MySession.Current != null)
                {
                    var sessionTrad = MySession.Current.SysText.FirstOrDefault(w => w.Key == TextID.ToUpper());
                    if (sessionTrad != null) return sessionTrad.Value;
                }

                using var db = GetDbContext();
                var row = db.AppText.FirstOrDefault(c => c.TextID == TextID && c.LanguageID == LanguageID);
                if (row == null)
                {
                    string testo = $"_{TextID}_errX";
                    if (useSession && MySession.Current != null)
                    {
                        var list = MySession.Current.SysText;
                        list.Add(new MySession.SysTextRow { Key = TextID, Value = testo });
                        MySession.Current.SysText = list;
                    }
                    InsertMessages(TextID, testo);
                }
                else
                {
                    valore = row.TextDescr ?? valore;
                    if (useSession && MySession.Current != null)
                    {
                        var list = MySession.Current.SysText;
                        list.Add(new MySession.SysTextRow { Key = row.TextID, Value = row.TextDescr ?? "" });
                        MySession.Current.SysText = list;
                    }
                }
            }
            return valore;
        }

        public static void InsertMessages(string TextID, string TextDescr)
        {
            using var db = GetDbContext();
            foreach (var lang in db.AppLanguage.ToList())
            {
                var row = db.AppText.FirstOrDefault(c => c.TextID == TextID && c.LanguageID == lang.LanguageID);
                if (row == null) InsertMessage(lang.LanguageID, TextID, TextDescr);
            }
        }

        public static void InsertMessage(string LanguageID, string TextID, string TextDescr)
        {
            try
            {
                using var db = GetDbContext();
                var s1 = new AppText
                {
                    TextID = TextID,
                    LanguageID = LanguageID,
                    TextDescr = TextDescr,
                    Inserted = DateTime.Now,
                    InsertedBy = MySession.Current?.Username ?? "system",
                    Modified = DateTime.Now,
                    ModifiedBy = MySession.Current?.Username ?? "system"
                };
                db.AppText.Add(s1);
                db.SaveWithoutSession();
            }
            catch { }
        }

        public static string GetMenu()
        {
            if (MySession.Current == null) return "";
            if (string.IsNullOrEmpty(MySession.Current.MenuUser))
                MySession.Current.MenuUser = GetMenu(MySession.Current.Roles, MySession.Current.Language);
            return MySession.Current.MenuUser ?? "";
        }

        public static string GetMenu(List<string> Roles, string language)
        {
            var sb = new StringBuilder();
            var MM = new List<AppMenu>();
            var MD = new List<AppMenuDetail>();
            var DD = 0;

            using var db = GetDbContext();
            foreach (var RoleID in Roles)
            {
                MM.AddRange(db.AppMenu.Where(x => x.RoleID == RoleID).OrderBy(c => c.MenuOrder).ToList());
                MD.AddRange(db.AppMenuDetail.Where(x => x.RoleID == RoleID).ToList());
            }

            foreach (var v1 in MM.OrderBy(x => x.MenuOrder))
            {
                if (!MD.Any(c => c.MenuID == v1.MenuID) || v1.isLink)
                {
                    var Descr = WebUtility.HtmlEncode(Translate(v1.MenuDescr ?? "", language, true));
                    sb.Append("<li class='nav-item active'>");
                    sb.Append($"<a class='nav-link' href=\"{v1.MenuPage}\"><i class=\"{v1.MenuClass}\"></i>&nbsp;<span>{Descr}</span></a>");
                    sb.Append("</li>");
                }
                else
                {
                    string Descr = WebUtility.HtmlEncode(Translate(v1.MenuDescr ?? "", language, false));
                    sb.Append("<li class='nav-item dropdown'>");
                    sb.Append($"<a href='{v1.MenuPage}' class='nav-link dropdown-toggle' id='dropdown{DD}' data-bs-toggle='dropdown' role='button' aria-expanded='false'><i class='{v1.MenuClass}'></i> {Descr} <span class='caret'></span></a>");
                    sb.Append($"<div class='dropdown-menu' aria-labelledby='dropdown{DD}'>");

                    foreach (var m1 in MD.Where(c => c.MenuID == v1.MenuID).OrderBy(c => c.SubMenuOrder))
                    {
                        var st = "";
                        if (m1.ShowMenuLine) st = "style='border-top:1px solid #eee;margin-top:3px;padding-top:3px;'";
                        var DescrSB = WebUtility.HtmlEncode(Translate(m1.SubMenuDescr ?? "", language, true));
                        sb.Append($"<a href='{m1.SubMenuPage}' class='dropdown-item' {st}><i class='{m1.SubMenuClass}'></i><span>&nbsp;{DescrSB}</span></a>");
                    }
                    sb.Append("</div>");
                    sb.Append("</li>");
                }
                DD++;
            }

            return sb.ToString();
        }

        /// <summary>
        /// Validates login: supports username/password (AD or external) and email/password (external only).
        /// Returns (true, resolvedUserId) on success so the caller can use the correct UserID for JWT/session.
        /// </summary>
        public static (bool success, string? userId) LoginAD(string usernameOrEmail, string password, AppDbContext db, Logger logger)
        {
            try
            {
                if ((usernameOrEmail ?? "").Trim().Length < 3) return (false, null);
                if ((password ?? "").Length < 6) return (false, null);

                var input = usernameOrEmail.Trim();
                var isEmail = input.Contains('@');

                if (isEmail)
                {
                    // Email login: only external users (with PasswordHash)
                    var uu = db.AppUser.FirstOrDefault(x => x.Email != null && x.Email.Trim().ToLowerInvariant() == input.ToLowerInvariant());
                    if (uu == null)
                    {
                        logger.Info($"Login not valid (email not found) {input}");
                        return (false, null);
                    }
                    if (string.IsNullOrEmpty(uu.PasswordHash))
                    {
                        logger.Info($"Login not valid (email user has no local password) {input}");
                        return (false, null);
                    }
                    if (PasswordHashHelper.VerifyPassword(password, uu.PasswordHash))
                    {
                        logger.Info($"Login Valid {uu.UserID} by Email/Table");
                        return (true, uu.UserID);
                    }
                    logger.Info($"Login not valid (wrong password) {input}");
                    return (false, null);
                }

                // Username login: try by UserID (exact then dom1\ prefix for AD)
                var userIdCandidate = input.ToLowerInvariant();
                var uuByUser = db.AppUser.FirstOrDefault(x => x.UserID == userIdCandidate);
                if (uuByUser == null)
                    uuByUser = db.AppUser.FirstOrDefault(x => x.UserID == "dom1\\" + userIdCandidate);

                if (uuByUser != null)
                {
                    // External user with hashed password
                    if (!string.IsNullOrEmpty(uuByUser.PasswordHash))
                    {
                        if (PasswordHashHelper.VerifyPassword(password, uuByUser.PasswordHash))
                        {
                            logger.Info($"Login Valid {uuByUser.UserID} by Table");
                            return (true, uuByUser.UserID);
                        }
                        logger.Info($"Login not valid (wrong password) {input}");
                        return (false, null);
                    }
                    // Legacy: plain PasswordExternal (migrate to hash on successful login)
                    if (!string.IsNullOrEmpty(uuByUser.PasswordExternal) && uuByUser.PasswordExternal == password)
                    {
                        try
                        {
                            uuByUser.PasswordHash = PasswordHashHelper.HashPassword(password);
                            uuByUser.PasswordExternal = null;
                            db.SaveChanges();
                        }
                        catch { /* ignore upgrade failure */ }
                        logger.Info($"Login Valid {uuByUser.UserID} by Table (legacy, upgraded to hash)");
                        return (true, uuByUser.UserID);
                    }
                    // AD user: validate with AD (use stored UserID for AD call, e.g. dom1\user)
                    var ad = new CodeAdUserManagement();
                    if (ad.ValidateCredentials(uuByUser.UserID, password))
                    {
                        logger.Info($"Login Valid {uuByUser.UserID} by AD");
                        return (true, uuByUser.UserID);
                    }
                    if (uuByUser.UserID != input && ad.ValidateCredentials(input, password))
                    {
                        logger.Info($"Login Valid {uuByUser.UserID} by AD (username)");
                        return (true, uuByUser.UserID);
                    }
                    logger.Info($"Login not valid (AD failed) {input}");
                    return (false, null);
                }

                // User not in DB: try AD (e.g. first-time or legacy)
                var ad2 = new CodeAdUserManagement();
                if (ad2.ValidateCredentials(input, password))
                {
                    var resolvedUserId = input.ToLowerInvariant();
                    if (!resolvedUserId.StartsWith("dom1\\"))
                        resolvedUserId = "dom1\\" + resolvedUserId;
                    logger.Info($"Login Valid {resolvedUserId} by AD");
                    return (true, resolvedUserId);
                }
            }
            catch (Exception ex)
            {
                logger.Fatal($"Login ERROR {usernameOrEmail} " + ex.Message);
            }
            logger.Info($"Login not valid {usernameOrEmail}");
            return (false, null);
        }

        public static string GetUserComplete(string UserID)
        {
            using var db = GetDbContext();
            var uu = db.AppUser.FirstOrDefault(x => x.UserID == UserID);
            return uu?.CompleteName ?? UserID;
        }

        public static string GetUserImage(string UserID)
        {
            return $"/Home/GetUserImage?UserID={UserID}";
        }
    }
}
