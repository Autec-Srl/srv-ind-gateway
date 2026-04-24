using myProjectStartCore.Models;

namespace myProjectStartCore.ViewModels
{
    public class UserRolesViewModel
    {
        public string UserID { get; set; } = string.Empty;
        public AppUser myUser { get; set; } = new AppUser();
        public string myRolesInfo { get; set; } = string.Empty;
        public List<AppUserRole> AssignedRoles { get; set; } = new List<AppUserRole>();
        public List<AppRole> AppRole { get; set; } = new List<AppRole>();
    }
}
