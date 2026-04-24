using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppUserSettings : IDataUpdated
    {
        [Key]
        public int SettingsUserID { get; set; }

        [CodeMaxLength(50)]
        public string? UserID { get; set; }

        [CodeMaxLength(50)]
        public string? UserSettingID { get; set; }

        [UIHint("CodeTextEditor")]
        [CodeMaxLength(1000)]
        public string? UserSettingValue { get; set; }

        [CodeLabel("#INSERTED")]
        public DateTime Inserted { get; set; }

        [CodeLabel("#INSERTEDBY")]
        public string InsertedBy { get; set; } = string.Empty;

        [CodeLabel("#MODIFIED")]
        public DateTime Modified { get; set; }

        [CodeLabel("#MODIFIEDBY")]
        public string ModifiedBy { get; set; } = string.Empty;

        // Navigation properties
        public virtual AppSettingsUser? AppSettingsUser { get; set; }
        public virtual AppUser? AppUser { get; set; }
    }
}
