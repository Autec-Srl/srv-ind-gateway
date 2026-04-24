using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppMenuDetail : IDataUpdated
    {
        [Key]
        [CodeLabel("#SUBMENUID")]
        public int SubMenuID { get; set; }

        [CodeRequired]
        [CodeLabel("#MENUID")]
        public int MenuID { get; set; }

        [CodeRequired]
        [CodeLabel("#SUBMENUDESCR")]
        [CodeMaxLength(50)]
        public string SubMenuDescr { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#SUBMENUPAGE")]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(200)]
        public string SubMenuPage { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#SUBMENUCLASS")]
        [CodeMaxLength(50)]
        public string SubMenuClass { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#SUBMENUORDER")]
        public int SubMenuOrder { get; set; }

        [CodeRequired]
        [CodeLabel("#SHOWMENULINE")]
        public bool ShowMenuLine { get; set; }

        [CodeRequired]
        [CodeLabel("#ROLEID")]
        [CodeMaxLength(10)]
        public string RoleID { get; set; } = string.Empty;

        [CodeLabel("#ISLINK")]
        public bool isLink { get; set; }

        [CodeLabel("#SHOWONHOME")]
        public bool ShowOnHome { get; set; }

        [CodeLabel("#INSERTED")]
        public DateTime Inserted { get; set; }

        [CodeLabel("#INSERTEDBY")]
        public string InsertedBy { get; set; } = string.Empty;

        [CodeLabel("#MODIFIED")]
        public DateTime Modified { get; set; }

        [CodeLabel("#MODIFIEDBY")]
        public string ModifiedBy { get; set; } = string.Empty;

        // Navigation properties
        public virtual AppMenu? AppMenu { get; set; }
        public virtual AppRole? AppRole { get; set; }
    }
}
