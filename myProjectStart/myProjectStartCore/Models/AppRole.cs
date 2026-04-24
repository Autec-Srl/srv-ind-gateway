using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppRole : IDataUpdated
    {
        public AppRole()
        {
            AppUserRole = new HashSet<AppUserRole>();
            AppMenu = new HashSet<AppMenu>();
            AppMenuDetail = new HashSet<AppMenuDetail>();
        }

        [Key]
        [CodeRequired]
        [CodeLabel("#ROLEID")]
        [CodeMaxLength(10)]
        public string RoleID { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#ROLEDESCR")]
        [CodeMaxLength(50)]
        public string RoleDescr { get; set; } = string.Empty;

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
        public virtual ICollection<AppMenu> AppMenu { get; set; }
        public virtual ICollection<AppMenuDetail> AppMenuDetail { get; set; }
    }
}
