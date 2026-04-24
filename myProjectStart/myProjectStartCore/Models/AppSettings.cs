using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppSettings : IDataUpdated
    {
        [Key]
        [CodeRequired]
        [CodeLabel("#SETTINGSID")]
        [CodeMaxLength(30)]
        public string SettingsID { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#SETTINGSDESCR")]
        [CodeMaxLength(100)]
        public string SettingsDescr { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#SETTINGSVALUE")]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(1000)]
        public string SettingsValue { get; set; } = string.Empty;

        [CodeLabel("#INSERTED")]
        public DateTime Inserted { get; set; }

        [CodeLabel("#INSERTEDBY")]
        public string InsertedBy { get; set; } = string.Empty;

        [CodeLabel("#MODIFIED")]
        public DateTime Modified { get; set; }

        [CodeLabel("#MODIFIEDBY")]
        public string ModifiedBy { get; set; } = string.Empty;
    }
}
