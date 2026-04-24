namespace myProjectStartCore.ViewModels
{
    public class GridToggleRoleRequest
    {
        public string UserID { get; set; } = string.Empty;
        public string RoleID { get; set; } = string.Empty;
        public bool Enabled { get; set; }
    }
}
