using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppLanguage : IDataUpdated
    {
        public AppLanguage()
        {
            AppText = new HashSet<AppText>();
        }

        [Key]
        [CodeRequired]
        [CodeLabel("#LANGUAGEID")]
        [CodeMaxLength(2)]
        public string LanguageID { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#LANGUAGEDESCR")]
        [CodeMaxLength(50)]
        public string LanguageDescr { get; set; } = string.Empty;

        [CodeLabel("#INSERTED")]
        public DateTime Inserted { get; set; }

        [CodeLabel("#INSERTEDBY")]
        public string InsertedBy { get; set; } = string.Empty;

        [CodeLabel("#MODIFIED")]
        public DateTime Modified { get; set; }

        [CodeLabel("#MODIFIEDBY")]
        public string ModifiedBy { get; set; } = string.Empty;

        // Navigation properties
        public virtual ICollection<AppText> AppText { get; set; }
    }
}
