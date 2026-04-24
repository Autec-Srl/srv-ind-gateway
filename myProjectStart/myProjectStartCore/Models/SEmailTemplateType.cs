using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class SEmailTemplateType : IDataUpdated
    {
        public SEmailTemplateType()
        {
            AppEmailTemplate = new HashSet<AppEmailTemplate>();
        }

        [Key]
        [CodeLabel("#EMAILTEMPLATETYPEID")]
        public int EmailTemplateTypeID { get; set; }

        [CodeRequired]
        [CodeLabel("#EMAILTEMPLATETYPEDESCR")]
        [CodeMaxLength(100)]
        public string EmailTemplateTypeDescr { get; set; } = string.Empty;

        [CodeLabel("#ROWORDER")]
        public int RowOrder { get; set; }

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
        public virtual ICollection<AppEmailTemplate> AppEmailTemplate { get; set; }
    }
}
