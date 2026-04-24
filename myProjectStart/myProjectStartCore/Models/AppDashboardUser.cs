using System.ComponentModel.DataAnnotations;
using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppDashboardUser : IDataUpdated
    {
        [Key]
        public int UserDashboardID { get; set; }

        public int DashboardID { get; set; }

        [CodeMaxLength(50)]
        public string? UserID { get; set; }

        public bool DashboardWrite { get; set; }

        [CodeLabel("#INSERTED")]
        public DateTime Inserted { get; set; }

        [CodeLabel("#INSERTEDBY")]
        public string InsertedBy { get; set; } = string.Empty;

        [CodeLabel("#MODIFIED")]
        public DateTime Modified { get; set; }

        [CodeLabel("#MODIFIEDBY")]
        public string ModifiedBy { get; set; } = string.Empty;

        // Navigation properties
        public virtual AppDashboard? AppDashboard { get; set; }
        public virtual AppUser? AppUser { get; set; }
    }
}
