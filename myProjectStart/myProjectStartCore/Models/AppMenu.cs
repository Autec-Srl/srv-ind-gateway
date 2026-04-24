using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppMenu : IDataUpdated
    {
        public AppMenu()
        {
            AppMenuDetail = new HashSet<AppMenuDetail>();
        }

        [Key]
        [CodeLabel("#MENUID")]
        public int MenuID { get; set; }

        [CodeRequired]
        [CodeLabel("#MENUDESCR")]
        [CodeMaxLength(50)]
        public string MenuDescr { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#MENUPAGE")]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(200)]
        public string MenuPage { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#MENUCLASS")]
        [CodeMaxLength(50)]
        public string MenuClass { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#MENUORDER")]
        public int MenuOrder { get; set; }

        [CodeRequired]
        [CodeLabel("#ROLEID")]
        [CodeMaxLength(10)]
        public string RoleID { get; set; } = string.Empty;

        [CodeLabel("#ISLINK")]
        public bool isLink { get; set; }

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
        public virtual ICollection<AppMenuDetail> AppMenuDetail { get; set; }
    }
}
