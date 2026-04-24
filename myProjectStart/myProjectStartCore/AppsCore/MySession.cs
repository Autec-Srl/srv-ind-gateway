using Microsoft.AspNetCore.Http;
using myProjectStartCore.Data;
using myProjectStartCore.Models;
using System.Text.Json;

namespace myProjectStartCore.AppsCore
{
    public class MySession
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ISession? Session => _httpContextAccessor.HttpContext?.Session;

        public MySession(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // Static accessor for backward compatibility (set from DI)
        private static IHttpContextAccessor? _staticAccessor;
        public static void Configure(IHttpContextAccessor accessor) => _staticAccessor = accessor;

        public static MySession? Current
        {
            get
            {
                if (_staticAccessor?.HttpContext == null) return null;
                return new MySession(_staticAccessor);
            }
        }

        public string AppTitle { get => Get("AppTitle") ?? ""; set => Set("AppTitle", value); }
        public string Language { get => Get("Language") ?? "EN"; set => Set("Language", value); }
        public string CompleteName { get => Get("CompleteName") ?? ""; set => Set("CompleteName", value); }
        public string Username { get => Get("Username") ?? ""; set => Set("Username", value); }
        public string CompanyCode { get => Get("CompanyCode") ?? ""; set => Set("CompanyCode", value); }
        public string DateFormat { get => Get("DateFormat") ?? "dd/MM/yyyy"; set => Set("DateFormat", value); }
        public string Email { get => Get("Email") ?? ""; set => Set("Email", value); }
        public bool TimeAMPM { get => GetBool("TimeAMPM"); set => SetBool("TimeAMPM", value); }
        public string Errors { get => Get("Errors") ?? ""; set => Set("Errors", value); }
        public string? MenuUser { get => Get("MenuUser"); set => Set("MenuUser", value ?? ""); }
        public string NumberDecimalSeparator { get => Get("NumberDecimalSeparator") ?? ","; set => Set("NumberDecimalSeparator", value); }
        public string NumberGroupSeparator { get => Get("NumberGroupSeparator") ?? "."; set => Set("NumberGroupSeparator", value); }
        public bool WindowsAuthentication { get => GetBool("WindowsAuthentication"); set => SetBool("WindowsAuthentication", value); }
        public string TextSearch { get => Get("TextSearch") ?? ""; set => Set("TextSearch", value); }
        public bool OnlyErrors { get => GetBool("OnlyErrors", true); set => SetBool("OnlyErrors", value); }

        public List<string> Roles
        {
            get
            {
                var json = Get("Roles");
                if (string.IsNullOrEmpty(json)) return new List<string>();
                return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            }
            set => Set("Roles", JsonSerializer.Serialize(value));
        }

        public List<SysTextRow> SysText
        {
            get
            {
                var json = Get("SysText");
                if (string.IsNullOrEmpty(json)) return new List<SysTextRow>();
                return JsonSerializer.Deserialize<List<SysTextRow>>(json) ?? new List<SysTextRow>();
            }
            set => Set("SysText", JsonSerializer.Serialize(value));
        }

        public void SetUser(string strName, bool windowsAuth, AppDbContext db)
        {
            if (string.IsNullOrEmpty(strName)) return;

            WindowsAuthentication = windowsAuth;
            Username = strName;
            SysText = new List<SysTextRow>();
            Errors = "";
            AppTitle = db.App.FirstOrDefault()?.AppName ?? "";

            var appEnv = db.App.FirstOrDefault()?.AppEnvironment ?? "PROD";
            if (!appEnv.Equals("PROD"))
            {
                AppTitle += " - " + appEnv;
            }

            DateFormat = "dd/MM/yyyy";
            TimeAMPM = false;
            NumberDecimalSeparator = ",";
            NumberGroupSeparator = ".";
            MenuUser = null;
            Language = "EN";

            var myUser = db.AppUser.FirstOrDefault(x => x.UserID == strName);
            var roles = new List<string>();

            if (myUser != null)
            {
                CompleteName = myUser.CompleteName ?? "";
                TimeAMPM = myUser.TimeAMPM;
                DateFormat = myUser.DateFormat ?? "dd/MM/yyyy";
                NumberDecimalSeparator = myUser.NumberDecimalSeparator ?? ",";
                NumberGroupSeparator = myUser.NumberGroupSeparator ?? ".";
                Language = myUser.Language ?? "EN";
                Email = myUser.Email ?? "";

                var userRoles = db.AppUserRole.Where(r => r.UserID == strName).ToList();
                foreach (var r1 in userRoles)
                {
                    roles.Add(r1.RoleID);
                }
            }

            Roles = roles;
        }

        private string? Get(string key) => Session?.GetString(key);
        private void Set(string key, string value) => Session?.SetString(key, value);
        private bool GetBool(string key, bool defaultVal = false)
        {
            var val = Get(key);
            if (val == null) return defaultVal;
            return val == "1";
        }
        private void SetBool(string key, bool value) => Set(key, value ? "1" : "0");

        public class SysTextRow
        {
            public string Key { get; set; } = "";
            public string Value { get; set; } = "";
        }
    }
}
