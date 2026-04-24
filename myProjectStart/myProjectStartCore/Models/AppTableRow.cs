using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppTableRow : IDataUpdated
    {
        [Key]
        [CodeLabel("#TABLEROWID")]
        public int TableRowID { get; set; }

        [CodeRequired]
        [CodeLabel("#TABLEID")]
        public int TableID { get; set; }

        [CodeRequired]
        [CodeLabel("#TABLEROWVALUE")]
        [CodeMaxLength(50)]
        public string TableRowValue { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#TABLEROWDESCR")]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(500)]
        public string TableRowDescr { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#ISENABLED")]
        public bool isEnabled { get; set; }

        [CodeLabel("#INSERTED")]
        public DateTime Inserted { get; set; }

        [CodeLabel("#INSERTEDBY")]
        public string InsertedBy { get; set; } = string.Empty;

        [CodeLabel("#MODIFIED")]
        public DateTime Modified { get; set; }

        [CodeLabel("#MODIFIEDBY")]
        public string ModifiedBy { get; set; } = string.Empty;

        // Navigation properties
        public virtual AppTable? AppTable { get; set; }
    }
}
