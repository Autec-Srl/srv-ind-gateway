using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppEmailAttachment : IDataUpdated
    {
        [Key]
        public int AttachmentID { get; set; }

        [CodeRequired]
        public int EmailID { get; set; }

        [CodeRequired]
        [CodeMaxLength(100)]
        public string AttachmentName { get; set; } = string.Empty;

        [CodeRequired]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(500)]
        public string AttachmentPath { get; set; } = string.Empty;

        [CodeLabel("#INSERTED")]
        public DateTime Inserted { get; set; }

        [CodeLabel("#INSERTEDBY")]
        public string InsertedBy { get; set; } = string.Empty;

        [CodeLabel("#MODIFIED")]
        public DateTime Modified { get; set; }

        [CodeLabel("#MODIFIEDBY")]
        public string ModifiedBy { get; set; } = string.Empty;

        // Navigation properties
        public virtual AppEmail? AppEmail { get; set; }
    }
}
