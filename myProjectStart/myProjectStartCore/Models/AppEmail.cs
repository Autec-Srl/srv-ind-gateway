using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppEmail : IDataUpdated
    {
        public AppEmail()
        {
            AppEmailAttachment = new HashSet<AppEmailAttachment>();
        }

        [Key]
        [CodeLabel("#EMAILID")]
        public int EmailID { get; set; }

        [CodeRequired]
        [CodeLabel("#EMAILFROM")]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(300)]
        public string EmailFrom { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#EMAILFROMNAME")]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(300)]
        public string EmailFromName { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#EMAILFROMTO")]
        [UIHint("CodeTextEditor")]
        public string EmailFromTo { get; set; } = string.Empty;

        [CodeLabel("#EMAILFROMCC")]
        [UIHint("CodeTextEditor")]
        public string? EmailFromCC { get; set; }

        [CodeLabel("#EMAILFROMCCN")]
        [UIHint("CodeTextEditor")]
        public string? EmailFromCCN { get; set; }

        [CodeRequired]
        [CodeLabel("#EMAILSUBJECT")]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(500)]
        public string EmailSubject { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#EMAILBODY")]
        [UIHint("CodeTextEditor")]
        public string EmailBody { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#EMAILSENT")]
        public bool EmailSent { get; set; }

        [CodeLabel("#EMAILSENTTIME")]
        [UIHint("CodeDatePicker")]
        public DateTime? EmailSentTime { get; set; }

        [CodeLabel("#EMAILERRORS")]
        [UIHint("CodeTextEditor")]
        public string? EmailErrors { get; set; }

        [CodeLabel("#INSERTED")]
        public DateTime Inserted { get; set; }

        [CodeLabel("#INSERTEDBY")]
        public string InsertedBy { get; set; } = string.Empty;

        [CodeLabel("#MODIFIED")]
        public DateTime Modified { get; set; }

        [CodeLabel("#MODIFIEDBY")]
        public string ModifiedBy { get; set; } = string.Empty;

        // Navigation properties
        public virtual ICollection<AppEmailAttachment> AppEmailAttachment { get; set; }
    }
}
