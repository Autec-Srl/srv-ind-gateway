using Microsoft.AspNetCore.Mvc.Rendering;
using myProjectStartCore.Models;

namespace myProjectStartCore.ViewModels
{
    public class AppMenuIndexViewModel
    {
        public List<AppMenu> AppMenuList { get; set; } = new List<AppMenu>();
        public SelectList AppRoleSelectList { get; set; } = null!;
    }
}
