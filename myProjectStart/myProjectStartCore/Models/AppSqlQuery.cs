using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppSqlQuery : IDataUpdated
    {
        [Key]
        [CodeLabel("#SQLQUERYID")]
        public int SqlQueryID { get; set; }

        [CodeRequired]
        [CodeLabel("#SQLQUERYDESCR")]
        [CodeMaxLength(200)]
        public string SqlQueryDescr { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#SQLQUERYTEXT")]
        public string SqlQueryText { get; set; } = string.Empty;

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
