using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppTable : IDataUpdated
    {
        public AppTable()
        {
            AppTableRow = new HashSet<AppTableRow>();
        }

        [Key]
        [CodeLabel("#TABLEID")]
        public int TableID { get; set; }

        [CodeRequired]
        [CodeLabel("#TABLEDESCR")]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(200)]
        public string TableDescr { get; set; } = string.Empty;

        [CodeLabel("#TABLECODE")]
        [CodeMaxLength(20)]
        public string? TableCode { get; set; }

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
        public virtual ICollection<AppTableRow> AppTableRow { get; set; }
    }
}
