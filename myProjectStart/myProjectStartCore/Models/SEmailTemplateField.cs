using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class SEmailTemplateField : IDataUpdated
    {
        [Key]
        [CodeLabel("#EMAILTEMPLATEFIELDID")]
        public int EmailTemplateFieldID { get; set; }

        [CodeRequired]
        [CodeLabel("#FIELDTABLE")]
        [CodeMaxLength(100)]
        public string FieldTable { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#FIELDNAME")]
        [CodeMaxLength(100)]
        public string FieldName { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#FIELDDESCR")]
        [CodeMaxLength(200)]
        public string FieldDescr { get; set; } = string.Empty;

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
    }
}
