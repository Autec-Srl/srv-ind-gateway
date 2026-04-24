using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppSettingsUser : IDataUpdated
    {
        public AppSettingsUser()
        {
            AppUserSettings = new HashSet<AppUserSettings>();
        }

        [Key]
        [CodeRequired]
        [CodeLabel("#USERSETTINGID")]
        [CodeMaxLength(50)]
        public string UserSettingID { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#USERSETTINGDESCRIPTION")]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(500)]
        public string UserSettingDescription { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#ISENABLED")]
        public bool isEnabled { get; set; }

        [CodeRequired]
        [CodeLabel("#ROWORDER")]
        public int rowOrder { get; set; }

        [CodeLabel("#INSERTED")]
        public DateTime Inserted { get; set; }

        [CodeLabel("#INSERTEDBY")]
        public string InsertedBy { get; set; } = string.Empty;

        [CodeLabel("#MODIFIED")]
        public DateTime Modified { get; set; }

        [CodeLabel("#MODIFIEDBY")]
        public string ModifiedBy { get; set; } = string.Empty;

        // Navigation properties
        public virtual ICollection<AppUserSettings> AppUserSettings { get; set; }
    }
}
