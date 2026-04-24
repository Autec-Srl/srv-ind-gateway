using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppDocument : IDataUpdated
    {
        [Key]
        public int DocumentID { get; set; }

        [CodeRequired]
        [CodeLabel("#FILENAME")]
        [CodeMaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [CodeRequired]
        [CodeMaxLength(255)]
        public string StoredFileName { get; set; } = string.Empty;

        [CodeMaxLength(200)]
        public string? SubFolder { get; set; }

        [CodeLabel("#DOCUMENTLABEL")]
        [CodeMaxLength(100)]
        public string? DocumentLabel { get; set; }

        [CodeLabel("#DOCUMENTSTATUS")]
        public int? DocumentStatusID { get; set; }

        [CodeLabel("#FILESIZE")]
        public long FileSize { get; set; }

        [CodeMaxLength(100)]
        public string? MimeType { get; set; }

        [CodeRequired]
        [CodeLabel("#ENTITYTYPE")]
        public int EntityTypeID { get; set; }

        [CodeRequired]
        [CodeMaxLength(100)]
        public string EntityID { get; set; } = string.Empty;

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
        [ForeignKey("DocumentStatusID")]
        public virtual SDocumentStatus? DocumentStatus { get; set; }

        [ForeignKey("EntityTypeID")]
        public virtual SEntityType? EntityType { get; set; }
    }
}
