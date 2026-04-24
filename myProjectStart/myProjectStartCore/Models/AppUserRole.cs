using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppUserRole : IDataUpdated
    {
        [Key]
        [CodeRequired]
        [CodeLabel("#USERROLEASSIGNEDID")]
        public int UserRoleAssignedID { get; set; }

        [CodeRequired]
        [CodeLabel("#USERID")]
        [CodeMaxLength(50)]
        public string UserID { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#ROLEID")]
        [CodeMaxLength(10)]
        public string RoleID { get; set; } = string.Empty;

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
        public virtual AppRole? AppRole { get; set; }
        public virtual AppUser? AppUser { get; set; }
    }
}
