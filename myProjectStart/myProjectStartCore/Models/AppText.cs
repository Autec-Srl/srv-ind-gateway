using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppText : IDataUpdated
    {
        // Note: Composite key (TextID + LanguageID) is configured via FluentAPI, not [Key] attribute
        [CodeRequired]
        [CodeLabel("#TEXTID")]
        [CodeMaxLength(50)]
        public string TextID { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#LANGUAGEID")]
        [CodeMaxLength(2)]
        public string LanguageID { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#TEXTDESCR")]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(4000)]
        public string TextDescr { get; set; } = string.Empty;

        [CodeLabel("#INSERTED")]
        public DateTime Inserted { get; set; }

        [CodeLabel("#INSERTEDBY")]
        public string InsertedBy { get; set; } = string.Empty;

        [CodeLabel("#MODIFIED")]
        public DateTime Modified { get; set; }

        [CodeLabel("#MODIFIEDBY")]
        public string ModifiedBy { get; set; } = string.Empty;

        // Navigation properties
        public virtual AppLanguage? AppLanguage { get; set; }
    }
}
