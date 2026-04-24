using Microsoft.EntityFrameworkCore;
using myProjectStartCore.Models;
using myProjectStartCore.Services;

namespace myProjectStartCore.Data
{
    /// <summary>
    /// Initializes SQLite database and seeds data from per-table JSON files in SQL/ folder.
    /// Only used in Development environment (SQLite). Production uses SQL Server migrations.
    /// </summary>
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context, string contentRootPath)
        {
            context.Database.EnsureCreated();

            if (context.App.Any())
                return;

            var sqlFolder = Path.Combine(contentRootPath, "SQL");
            var hasJsonFiles = Directory.Exists(sqlFolder)
                && Directory.GetFiles(sqlFolder, "*.json").Length > 0;

            if (hasJsonFiles)
            {
                JsonDataSeeder.Seed(context, contentRootPath);
            }
            else
            {
                SeedViaCode(context);
                return;
            }

            // Ensure admin has PasswordHash for immediate login (script uses legacy PasswordExternal)
            var admin = context.AppUser.FirstOrDefault(u => u.UserID == "admin");
            if (admin != null && string.IsNullOrEmpty(admin.PasswordHash) && !string.IsNullOrEmpty(admin.PasswordExternal))
            {
                admin.PasswordHash = PasswordHashHelper.HashPassword(admin.PasswordExternal);
                admin.PasswordExternal = null;
                context.SaveWithoutSession();
            }
        }

        /// <summary>
        /// Fallback: seeds minimal data via C# objects when JSON files are not found.
        /// </summary>
        private static void SeedViaCode(AppDbContext context)
        {
            var now = DateTime.Now;
            var system = "system";

            context.App.Add(new App
            {
                AppID = "MYAPP",
                AppName = "myProjectStartCore",
                AppDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "myProjectStartCore"),
                AppEnvironment = "DEV",
                UsernameJob = "system",
                EmailFrom = "noreply@company.com",
                EmailAlert = "admin@company.com",
                SmtpServer = "smtp.company.com",
                SmtpPort = 25,
                EmailTemplate = "<html><body>#BODY</body></html>",
                Inserted = now,
                InsertedBy = system,
                Modified = now,
                ModifiedBy = system
            });

            context.AppLanguage.AddRange(
                new AppLanguage { LanguageID = "EN", LanguageDescr = "English", Inserted = now, InsertedBy = system, Modified = now, ModifiedBy = system },
                new AppLanguage { LanguageID = "IT", LanguageDescr = "Italiano", Inserted = now, InsertedBy = system, Modified = now, ModifiedBy = system }
            );

            context.AppRole.AddRange(
                new AppRole { RoleID = "ADMIN", RoleDescr = "Administrator", isEnabled = true, Inserted = now, InsertedBy = system, Modified = now, ModifiedBy = system },
                new AppRole { RoleID = "SUPERVISOR", RoleDescr = "Supervisor", isEnabled = true, Inserted = now, InsertedBy = system, Modified = now, ModifiedBy = system },
                new AppRole { RoleID = "USER", RoleDescr = "User", isEnabled = true, Inserted = now, InsertedBy = system, Modified = now, ModifiedBy = system }
            );

            context.SaveChanges();

            var adminPasswordHash = PasswordHashHelper.HashPassword("admin123");
            context.AppUser.Add(new AppUser
            {
                UserID = "admin",
                Firstname = "Admin",
                Surname = "User",
                CompleteName = "Admin User",
                Email = "admin@company.com",
                CompanyID = "COMP1",
                Language = "EN",
                DateFormat = "dd/MM/yyyy",
                TimeAMPM = false,
                NumberDecimalSeparator = ",",
                NumberGroupSeparator = ".",
                PasswordHash = adminPasswordHash,
                isEnabled = true,
                Inserted = now,
                InsertedBy = system,
                Modified = now,
                ModifiedBy = system
            });

            context.SaveChanges();

            foreach (var roleId in new[] { "ADMIN", "SUPERVISOR", "USER" })
            {
                context.AppUserRole.Add(new AppUserRole
                {
                    UserID = "admin",
                    RoleID = roleId,
                    isEnabled = true,
                    Inserted = now,
                    InsertedBy = system,
                    Modified = now,
                    ModifiedBy = system
                });
            }

            context.AppSettings.AddRange(
                new AppSettings { SettingsID = "PictureUrl", SettingsDescr = "User Picture URL", SettingsValue = "", Inserted = now, InsertedBy = system, Modified = now, ModifiedBy = system },
                new AppSettings { SettingsID = "AppIcon", SettingsDescr = "Application Icon URL", SettingsValue = "/img/logo.png", Inserted = now, InsertedBy = system, Modified = now, ModifiedBy = system }
            );

            context.SaveChanges();
        }
    }
}
