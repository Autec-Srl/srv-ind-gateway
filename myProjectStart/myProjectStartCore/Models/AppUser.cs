using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppUser : IDataUpdated
    {
        public AppUser()
        {
            AppUserRole = new HashSet<AppUserRole>();
            AppUserSettings = new HashSet<AppUserSettings>();
            AppDashboardUser = new HashSet<AppDashboardUser>();
        }

        [Key]
        [CodeRequired]
        [CodeLabel("#USERID")]
        [CodeMaxLength(50)]
        public string UserID { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#FIRSTNAME")]
        [CodeMaxLength(100)]
        public string Firstname { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#SURNAME")]
        [CodeMaxLength(100)]
        public string Surname { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#COMPLETENAME")]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(200)]
        public string CompleteName { get; set; } = string.Empty;

        [CodeLabel("#EMAIL")]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(300)]
        public string? Email { get; set; }

        [CodeRequired]
        [CodeLabel("#COMPANYID")]
        [CodeMaxLength(10)]
        public string CompanyID { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#LANGUAGE")]
        [CodeMaxLength(5)]
        public string Language { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#DATEFORMAT")]
        [CodeMaxLength(12)]
        public string DateFormat { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#TIMEAMPM")]
        public bool TimeAMPM { get; set; }

        [CodeRequired]
        [CodeLabel("#NUMBERDECIMALSEPARATOR")]
        [CodeMaxLength(5)]
        public string NumberDecimalSeparator { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#NUMBERGROUPSEPARATOR")]
        [CodeMaxLength(5)]
        public string NumberGroupSeparator { get; set; } = string.Empty;

        [CodeLabel("#PASSWORDEXTERNAL")]
        [CodeMaxLength(100)]
        public string? PasswordExternal { get; set; }

        [CodeLabel("#PASSWORDHASH")]
        [CodeMaxLength(256)]
        public string? PasswordHash { get; set; }

        [CodeLabel("#LASTACCESS")]
        [UIHint("CodeDatePicker")]
        public DateTime? LastAccess { get; set; }

        [CodeLabel("#LOCATIONDESCR")]
        [CodeMaxLength(100)]
        public string? LocationDescr { get; set; }

        [CodeLabel("#DEPARTMENTDESCR")]
        [CodeMaxLength(100)]
        public string? DepartmentDescr { get; set; }

        [CodeLabel("#EMPLOYEEJOBDESCRIPTION")]
        [CodeMaxLength(100)]
        public string? EmployeeJobDescription { get; set; }

        [CodeRequired]
        [CodeLabel("#ISENABLED")]
        public bool isEnabled { get; set; }

        [CodeLabel("#INSERTED")]
        public DateTime Inserted { get; set; }

        [CodeLabel("#INSERTEDBY")]
        public string InsertedBy { get; set; } = string.Empty;

        [CodeLabel("#MODIFIED")]
        public DateTime Modified { get; set; }

        [CodeLabel("#MODIFIEDBY")]
        public string ModifiedBy { get; set; } = string.Empty;

        // Navigation properties
        public virtual ICollection<AppUserRole> AppUserRole { get; set; }
        public virtual ICollection<AppUserSettings> AppUserSettings { get; set; }
        public virtual ICollection<AppDashboardUser> AppDashboardUser { get; set; }
        public virtual AppCompany? AppCompany { get; set; }
    }
}
