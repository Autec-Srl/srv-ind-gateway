using myProjectStartCore.Models;

namespace myProjectStartCore.ViewModels
{
    public class DashboardViewModel
    {
        public bool EditNow { get; set; }
        public string DashboardID { get; set; } = string.Empty;
        public List<AppDashboard> DashboardList { get; set; } = new List<AppDashboard>();
    }
}
