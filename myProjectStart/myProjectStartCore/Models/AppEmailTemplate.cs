using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppEmailTemplate : IDataUpdated
    {
        [Key]
        [CodeLabel("#EMAILTEMPLATEID")]
        public int EmailTemplateID { get; set; }

        [CodeRequired]
        [CodeLabel("#EMAILTEMPLATETYPE")]
        public int EmailTemplateTypeID { get; set; }

        [CodeRequired]
        [CodeLabel("#LANGUAGE")]
        [CodeMaxLength(2)]
        public string LanguageID { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#EMAILTEMPLATESUBJECT")]
        [CodeMaxLength(500)]
        public string EmailTemplateSubject { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#EMAILTEMPLATEBODY")]
        public string EmailTemplateBody { get; set; } = string.Empty;

        [CodeLabel("#ISENABLED")]
        public bool isEnabled { get; set; } = true;

        [CodeLabel("#INSERTED")]
        public DateTime Inserted { get; set; }

        [CodeLabel("#INSERTEDBY")]
        public string InsertedBy { get; set; } = string.Empty;

        [CodeLabel("#MODIFIED")]
        public DateTime Modified { get; set; }

        [CodeLabel("#MODIFIEDBY")]
        public string ModifiedBy { get; set; } = string.Empty;

        // Navigation properties
        public virtual SEmailTemplateType? SEmailTemplateType { get; set; }
        public virtual AppLanguage? AppLanguage { get; set; }
    }
}
