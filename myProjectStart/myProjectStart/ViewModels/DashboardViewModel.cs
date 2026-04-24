using myProjectStart.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace myProjectStart.ViewModels
{
  

    public class DashboardViewModel
    {
        public bool EditNow { get; set; }

        public string DashboardID { set; get; }

        public List<AppDashboard> DashboardList { get; set; }
    }
}