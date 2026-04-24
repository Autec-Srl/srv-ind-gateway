using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class App : IDataUpdated
    {
        [Key]
        [CodeRequired]
        [CodeLabel("#APPID")]
        [CodeMaxLength(50)]
        public string AppID { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#APPNAME")]
        [CodeMaxLength(100)]
        public string AppName { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#APPDATAPATH")]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(300)]
        public string AppDataPath { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#APPENVIRONMENT")]
        [CodeMaxLength(5)]
        public string AppEnvironment { get; set; } = string.Empty;

        [CodeLabel("#USERNAMEJOB")]
        [CodeMaxLength(50)]
        public string? UsernameJob { get; set; }

        [CodeLabel("#EMAILFROM")]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(200)]
        public string? EmailFrom { get; set; }

        [CodeLabel("#EMAILALERT")]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(200)]
        public string? EmailAlert { get; set; }

        [CodeLabel("#SMTPSERVER")]
        [CodeMaxLength(50)]
        public string? SmtpServer { get; set; }

        [CodeLabel("#SMTPPORT")]
        public int? SmtpPort { get; set; }

        [CodeLabel("#SMTPUSERNAME")]
        [CodeMaxLength(50)]
        public string? SmtpUsername { get; set; }

        [CodeLabel("#SMTPPASSWORD")]
        [CodeMaxLength(50)]
        public string? SmtpPassword { get; set; }

        [CodeLabel("#EMAILTEMPLATE")]
        [UIHint("CodeTextEditor")]
        public string? EmailTemplate { get; set; }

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
