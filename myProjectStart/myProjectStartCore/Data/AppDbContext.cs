using Microsoft.EntityFrameworkCore;
using myProjectStartCore.Models;

namespace myProjectStartCore.Data
{
    public class AppDbContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor httpContextAccessor)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public DbSet<App> App { get; set; }
        public DbSet<AppCompany> AppCompany { get; set; }
        public DbSet<AppUser> AppUser { get; set; }
        public DbSet<AppRole> AppRole { get; set; }
        public DbSet<AppUserRole> AppUserRole { get; set; }
        public DbSet<AppMenu> AppMenu { get; set; }
        public DbSet<AppMenuDetail> AppMenuDetail { get; set; }
        public DbSet<AppLanguage> AppLanguage { get; set; }
        public DbSet<AppText> AppText { get; set; }
        public DbSet<AppSettings> AppSettings { get; set; }
        public DbSet<AppSettingsUser> AppSettingsUser { get; set; }
        public DbSet<AppTable> AppTable { get; set; }
        public DbSet<AppTableRow> AppTableRow { get; set; }
        public DbSet<AppEmail> AppEmail { get; set; }
        public DbSet<AppEmailAttachment> AppEmailAttachment { get; set; }
        public DbSet<AppDashboard> AppDashboard { get; set; }
        public DbSet<AppDashboardLog> AppDashboardLog { get; set; }
        public DbSet<AppDashboardUser> AppDashboardUser { get; set; }
        public DbSet<AppUserSettings> AppUserSettings { get; set; }
        public DbSet<SEmailTemplateType> SEmailTemplateType { get; set; }
        public DbSet<SEmailTemplateField> SEmailTemplateField { get; set; }
        public DbSet<AppEmailTemplate> AppEmailTemplate { get; set; }
        public DbSet<AppSqlQuery> AppSqlQuery { get; set; }
        public DbSet<SDocumentStatus> SDocumentStatus { get; set; }
        public DbSet<SEntityType> SEntityType { get; set; }
        public DbSet<AppDocument> AppDocument { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // AppCompany
            modelBuilder.Entity<AppCompany>(entity =>
            {
                entity.HasKey(e => e.CompanyID);
                entity.Property(e => e.CompanyID).HasMaxLength(10);
                entity.Property(e => e.CompanyDescr).HasMaxLength(100);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
            });

            // App
            modelBuilder.Entity<App>(entity =>
            {
                entity.HasKey(e => e.AppID);
                entity.Property(e => e.AppID).HasMaxLength(50);
                entity.Property(e => e.AppName).HasMaxLength(100);
                entity.Property(e => e.AppDataPath).HasMaxLength(300);
                entity.Property(e => e.AppEnvironment).HasMaxLength(5);
                entity.Property(e => e.UsernameJob).HasMaxLength(50);
                entity.Property(e => e.EmailFrom).HasMaxLength(200);
                entity.Property(e => e.EmailAlert).HasMaxLength(200);
                entity.Property(e => e.SmtpServer).HasMaxLength(50);
                entity.Property(e => e.SmtpUsername).HasMaxLength(50);
                entity.Property(e => e.SmtpPassword).HasMaxLength(50);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
            });

            // AppUser
            modelBuilder.Entity<AppUser>(entity =>
            {
                entity.HasKey(e => e.UserID);
                entity.Property(e => e.UserID).HasMaxLength(50);
                entity.Property(e => e.Firstname).HasMaxLength(100);
                entity.Property(e => e.Surname).HasMaxLength(100);
                entity.Property(e => e.CompleteName).HasMaxLength(200);
                entity.Property(e => e.Email).HasMaxLength(300);
                entity.Property(e => e.CompanyID).HasMaxLength(10);
                entity.Property(e => e.Language).HasMaxLength(5);
                entity.Property(e => e.DateFormat).HasMaxLength(12);
                entity.Property(e => e.NumberDecimalSeparator).HasMaxLength(5);
                entity.Property(e => e.NumberGroupSeparator).HasMaxLength(5);
                entity.Property(e => e.PasswordExternal).HasMaxLength(100);
                entity.Property(e => e.PasswordHash).HasMaxLength(256);
                entity.Property(e => e.LocationDescr).HasMaxLength(100);
                entity.Property(e => e.DepartmentDescr).HasMaxLength(100);
                entity.Property(e => e.EmployeeJobDescription).HasMaxLength(100);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
                entity.HasOne(e => e.AppCompany)
                      .WithMany(c => c.AppUser)
                      .HasForeignKey(e => e.CompanyID)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // AppRole
            modelBuilder.Entity<AppRole>(entity =>
            {
                entity.HasKey(e => e.RoleID);
                entity.Property(e => e.RoleID).HasMaxLength(10);
                entity.Property(e => e.RoleDescr).HasMaxLength(50);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
            });

            // AppUserRole
            modelBuilder.Entity<AppUserRole>(entity =>
            {
                entity.HasKey(e => e.UserRoleAssignedID);
                entity.Property(e => e.UserRoleAssignedID).ValueGeneratedOnAdd();
                entity.Property(e => e.UserID).HasMaxLength(50);
                entity.Property(e => e.RoleID).HasMaxLength(10);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
                entity.HasOne(e => e.AppUser).WithMany(u => u.AppUserRole).HasForeignKey(e => e.UserID);
                entity.HasOne(e => e.AppRole).WithMany(r => r.AppUserRole).HasForeignKey(e => e.RoleID);
            });

            // AppMenu
            modelBuilder.Entity<AppMenu>(entity =>
            {
                entity.HasKey(e => e.MenuID);
                entity.Property(e => e.MenuID).ValueGeneratedOnAdd();
                entity.Property(e => e.MenuDescr).HasMaxLength(50);
                entity.Property(e => e.MenuPage).HasMaxLength(200);
                entity.Property(e => e.MenuClass).HasMaxLength(50);
                entity.Property(e => e.RoleID).HasMaxLength(10);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
                entity.HasOne(e => e.AppRole).WithMany(r => r.AppMenu).HasForeignKey(e => e.RoleID);
            });

            // AppMenuDetail
            modelBuilder.Entity<AppMenuDetail>(entity =>
            {
                entity.HasKey(e => e.SubMenuID);
                entity.Property(e => e.SubMenuID).ValueGeneratedOnAdd();
                entity.Property(e => e.SubMenuDescr).HasMaxLength(50);
                entity.Property(e => e.SubMenuPage).HasMaxLength(200);
                entity.Property(e => e.SubMenuClass).HasMaxLength(50);
                entity.Property(e => e.RoleID).HasMaxLength(10);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
                entity.Property(e => e.ShowOnHome).HasDefaultValue(false);
                entity.HasOne(e => e.AppMenu).WithMany(m => m.AppMenuDetail).HasForeignKey(e => e.MenuID);
                entity.HasOne(e => e.AppRole).WithMany(r => r.AppMenuDetail).HasForeignKey(e => e.RoleID);
            });

            // AppLanguage
            modelBuilder.Entity<AppLanguage>(entity =>
            {
                entity.HasKey(e => e.LanguageID);
                entity.Property(e => e.LanguageID).HasMaxLength(2);
                entity.Property(e => e.LanguageDescr).HasMaxLength(50);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
            });

            // AppText - composite key
            modelBuilder.Entity<AppText>(entity =>
            {
                entity.HasKey(e => new { e.TextID, e.LanguageID });
                entity.Property(e => e.TextID).HasMaxLength(50);
                entity.Property(e => e.LanguageID).HasMaxLength(2);
                entity.Property(e => e.TextDescr).HasMaxLength(4000);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
                entity.HasOne(e => e.AppLanguage).WithMany(l => l.AppText).HasForeignKey(e => e.LanguageID);
            });

            // AppSettings
            modelBuilder.Entity<AppSettings>(entity =>
            {
                entity.HasKey(e => e.SettingsID);
                entity.Property(e => e.SettingsID).HasMaxLength(30);
                entity.Property(e => e.SettingsDescr).HasMaxLength(100);
                entity.Property(e => e.SettingsValue).HasMaxLength(1000);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
            });

            // AppSettingsUser
            modelBuilder.Entity<AppSettingsUser>(entity =>
            {
                entity.HasKey(e => e.UserSettingID);
                entity.Property(e => e.UserSettingID).HasMaxLength(50);
                entity.Property(e => e.UserSettingDescription).HasMaxLength(500);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
            });

            // AppTable
            modelBuilder.Entity<AppTable>(entity =>
            {
                entity.HasKey(e => e.TableID);
                entity.Property(e => e.TableID).ValueGeneratedOnAdd();
                entity.Property(e => e.TableDescr).HasMaxLength(200);
                entity.Property(e => e.TableCode).HasMaxLength(20);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
            });

            // AppTableRow
            modelBuilder.Entity<AppTableRow>(entity =>
            {
                entity.HasKey(e => e.TableRowID);
                entity.Property(e => e.TableRowID).ValueGeneratedOnAdd();
                entity.Property(e => e.TableRowValue).HasMaxLength(50);
                entity.Property(e => e.TableRowDescr).HasMaxLength(500);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
                entity.HasOne(e => e.AppTable).WithMany(t => t.AppTableRow).HasForeignKey(e => e.TableID);
            });

            // AppEmail
            modelBuilder.Entity<AppEmail>(entity =>
            {
                entity.HasKey(e => e.EmailID);
                entity.Property(e => e.EmailID).ValueGeneratedOnAdd();
                entity.Property(e => e.EmailFrom).HasMaxLength(300);
                entity.Property(e => e.EmailFromName).HasMaxLength(300);
                entity.Property(e => e.EmailSubject).HasMaxLength(500);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
            });

            // AppEmailAttachment
            modelBuilder.Entity<AppEmailAttachment>(entity =>
            {
                entity.HasKey(e => e.AttachmentID);
                entity.Property(e => e.AttachmentID).ValueGeneratedOnAdd();
                entity.Property(e => e.AttachmentName).HasMaxLength(100);
                entity.Property(e => e.AttachmentPath).HasMaxLength(500);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
                entity.HasOne(e => e.AppEmail).WithMany(em => em.AppEmailAttachment).HasForeignKey(e => e.EmailID);
            });

            // AppDashboard
            modelBuilder.Entity<AppDashboard>(entity =>
            {
                entity.HasKey(e => e.DashboardID);
                entity.Property(e => e.DashboardID).ValueGeneratedOnAdd();
                entity.Property(e => e.DashboardName).HasMaxLength(200);
                entity.Property(e => e.DashboardType).HasMaxLength(50);
                entity.Property(e => e.OwnerDashboard).HasMaxLength(50);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
            });

            // AppDashboardLog
            modelBuilder.Entity<AppDashboardLog>(entity =>
            {
                entity.HasKey(e => e.SaveLogID);
                entity.Property(e => e.SaveLogID).ValueGeneratedOnAdd();
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
                entity.HasOne(e => e.AppDashboard).WithMany(d => d.AppDashboardLog).HasForeignKey(e => e.DashboardID);
            });

            // AppDashboardUser
            modelBuilder.Entity<AppDashboardUser>(entity =>
            {
                entity.HasKey(e => e.UserDashboardID);
                entity.Property(e => e.UserDashboardID).ValueGeneratedOnAdd();
                entity.Property(e => e.UserID).HasMaxLength(50);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
                entity.HasOne(e => e.AppDashboard).WithMany(d => d.AppDashboardUser).HasForeignKey(e => e.DashboardID);
                entity.HasOne(e => e.AppUser).WithMany(u => u.AppDashboardUser).HasForeignKey(e => e.UserID);
            });

            // AppUserSettings
            modelBuilder.Entity<AppUserSettings>(entity =>
            {
                entity.HasKey(e => e.SettingsUserID);
                entity.Property(e => e.SettingsUserID).ValueGeneratedOnAdd();
                entity.Property(e => e.UserID).HasMaxLength(50);
                entity.Property(e => e.UserSettingID).HasMaxLength(50);
                entity.Property(e => e.UserSettingValue).HasMaxLength(1000);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
                entity.HasOne(e => e.AppSettingsUser).WithMany(s => s.AppUserSettings).HasForeignKey(e => e.UserSettingID);
                entity.HasOne(e => e.AppUser).WithMany(u => u.AppUserSettings).HasForeignKey(e => e.UserID);
            });

            // SEmailTemplateType — SQL Server table is s_EmailTemplateType (s_ prefix convention)
            modelBuilder.Entity<SEmailTemplateType>(entity =>
            {
                entity.ToTable("s_EmailTemplateType");
                entity.HasKey(e => e.EmailTemplateTypeID);
                entity.Property(e => e.EmailTemplateTypeID).ValueGeneratedOnAdd();
                entity.Property(e => e.EmailTemplateTypeDescr).HasMaxLength(100);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
            });

            // SEmailTemplateField — SQL Server table is s_EmailTemplateField (s_ prefix convention)
            modelBuilder.Entity<SEmailTemplateField>(entity =>
            {
                entity.ToTable("s_EmailTemplateField");
                entity.HasKey(e => e.EmailTemplateFieldID);
                entity.Property(e => e.EmailTemplateFieldID).ValueGeneratedOnAdd();
                entity.Property(e => e.FieldTable).HasMaxLength(100);
                entity.Property(e => e.FieldName).HasMaxLength(100);
                entity.Property(e => e.FieldDescr).HasMaxLength(200);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
            });

            // AppSqlQuery
            modelBuilder.Entity<AppSqlQuery>(entity =>
            {
                entity.HasKey(e => e.SqlQueryID);
                entity.Property(e => e.SqlQueryID).ValueGeneratedOnAdd();
                entity.Property(e => e.SqlQueryDescr).HasMaxLength(200);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
            });

            // AppEmailTemplate
            modelBuilder.Entity<AppEmailTemplate>(entity =>
            {
                entity.HasKey(e => e.EmailTemplateID);
                entity.Property(e => e.EmailTemplateID).ValueGeneratedOnAdd();
                entity.Property(e => e.LanguageID).HasMaxLength(2);
                entity.Property(e => e.EmailTemplateSubject).HasMaxLength(500);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
                entity.HasOne(e => e.SEmailTemplateType).WithMany(t => t.AppEmailTemplate).HasForeignKey(e => e.EmailTemplateTypeID);
                entity.HasOne(e => e.AppLanguage).WithMany().HasForeignKey(e => e.LanguageID);
            });
            // SDocumentStatus
            modelBuilder.Entity<SDocumentStatus>(entity =>
            {
                entity.ToTable("s_DocumentStatus");
                entity.HasKey(e => e.ID);
                entity.Property(e => e.ID).ValueGeneratedOnAdd();
                entity.Property(e => e.Descr).HasMaxLength(50);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
            });

            // SEntityType
            modelBuilder.Entity<SEntityType>(entity =>
            {
                entity.ToTable("s_EntityType");
                entity.HasKey(e => e.ID);
                entity.Property(e => e.ID).ValueGeneratedOnAdd();
                entity.Property(e => e.Descr).HasMaxLength(100);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);
            });

            // AppDocument
            modelBuilder.Entity<AppDocument>(entity =>
            {
                entity.ToTable("AppDocument");
                entity.HasKey(e => e.DocumentID);
                entity.Property(e => e.DocumentID).ValueGeneratedOnAdd();
                entity.Property(e => e.FileName).HasMaxLength(255);
                entity.Property(e => e.StoredFileName).HasMaxLength(255);
                entity.Property(e => e.SubFolder).HasMaxLength(200);
                entity.Property(e => e.DocumentLabel).HasMaxLength(100);
                entity.Property(e => e.MimeType).HasMaxLength(100);
                entity.Property(e => e.EntityID).HasMaxLength(100);
                entity.Property(e => e.InsertedBy).HasMaxLength(50);
                entity.Property(e => e.ModifiedBy).HasMaxLength(50);

                // Foreign Keys
                entity.HasOne(e => e.DocumentStatus)
                      .WithMany()
                      .HasForeignKey(e => e.DocumentStatusID)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.EntityType)
                      .WithMany()
                      .HasForeignKey(e => e.EntityTypeID)
                      .OnDelete(DeleteBehavior.Restrict);

                // Index for fast lookups by entity
                entity.HasIndex(e => new { e.EntityTypeID, e.EntityID, e.isEnabled });
            });
        }

        public override int SaveChanges()
        {
            ApplyAuditFields();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAuditFields();
            return await base.SaveChangesAsync(cancellationToken);
        }

        public int SaveWithoutSession()
        {
            return base.SaveChanges();
        }

        private void ApplyAuditFields()
        {
            var currentTime = DateTime.Now;
            string? userName = null;

            // Try to get username from session
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session != null)
            {
                userName = session.GetString("Username");
            }

            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is IDataUpdated && (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                var entity = (IDataUpdated)entry.Entity;

                if (entry.State == EntityState.Added)
                {
                    entity.InsertedBy = userName ?? "system";
                    entity.Inserted = currentTime;
                }

                entity.ModifiedBy = userName ?? "system";
                entity.Modified = currentTime;
            }
        }
    }
}
