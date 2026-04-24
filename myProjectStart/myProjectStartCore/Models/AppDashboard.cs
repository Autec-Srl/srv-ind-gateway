using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppDashboard : IDataUpdated
    {
        public AppDashboard()
        {
            AppDashboardLog = new HashSet<AppDashboardLog>();
            AppDashboardUser = new HashSet<AppDashboardUser>();
        }

        [Key]
        public int DashboardID { get; set; }

        [CodeMaxLength(200)]
        public string? DashboardName { get; set; }

        [CodeMaxLength(50)]
        public string? DashboardType { get; set; }

        public string? DashboardXml { get; set; }

        public bool GlobalDashboard { get; set; }

        [CodeMaxLength(50)]
        public string? OwnerDashboard { get; set; }

        public int rowOrder { get; set; }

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
        public virtual ICollection<AppDashboardLog> AppDashboardLog { get; set; }
        public virtual ICollection<AppDashboardUser> AppDashboardUser { get; set; }
    }
}
