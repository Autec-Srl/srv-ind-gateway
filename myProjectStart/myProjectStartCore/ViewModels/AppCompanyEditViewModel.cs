using myProjectStartCore.Models;

namespace myProjectStartCore.ViewModels
{
    public class AppCompanyEditViewModel
    {
        public AppCompany AppCompany { get; set; } = new AppCompany();
        public bool IsNew { get; set; }
    }
}
