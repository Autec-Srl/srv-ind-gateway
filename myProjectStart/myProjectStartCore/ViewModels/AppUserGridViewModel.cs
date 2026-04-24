using myProjectStartCore.Models;

namespace myProjectStartCore.ViewModels
{
    public class AppUserGridViewModel
    {
        public List<string> SelectedUserIdList { get; set; } = new();
        public List<string> SelectedRoleIdList { get; set; } = new();

        public List<AppUser> AllUserList { get; set; } = new();
        public List<AppRole> AllRoleList { get; set; } = new();

        public List<AppUser> FilteredUsers { get; set; } = new();

        /// <summary>UserID → set of enabled RoleIDs</summary>
        public Dictionary<string, HashSet<string>> UserRoleMap { get; set; } = new();
    }
}
