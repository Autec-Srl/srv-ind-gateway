using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class SDocumentStatus : IDataUpdated
    {
        [Key]
        public int ID { get; set; }

        [CodeRequired]
        [CodeLabel("#DESCR")]
        [CodeMaxLength(50)]
        public string Descr { get; set; } = string.Empty;

        [CodeRequired]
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
