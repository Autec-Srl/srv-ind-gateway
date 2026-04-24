using myProjectStartCore.AppsCore;
using myProjectStartCore.Models;

namespace myProjectStartCore.ViewModels
{
    public class AppUserViewModel
    {
        public List<AppUser> Users { get; set; } = new List<AppUser>();

        // Search fields
        [CodeLabel("#SEARCHNAME")]
        public string SearchName { get; set; } = string.Empty;

        public List<string> SelectedRoleList { get; set; } = new List<string>();
        public List<AppRole> AllRoleList { get; set; } = new List<AppRole>();
    }
}
