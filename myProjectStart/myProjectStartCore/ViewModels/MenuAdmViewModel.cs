using myProjectStartCore.Models;

namespace myProjectStartCore.ViewModels
{
    public class MenuAdmViewModel
    {
        public List<AppRole> Roles { get; set; } = new List<AppRole>();
        public List<AppMenu> myMenu { get; set; } = new List<AppMenu>();
    }
}
