using Microsoft.AspNetCore.Mvc.Rendering;
using myProjectStartCore.Models;

namespace myProjectStartCore.ViewModels
{
    public class AppMenuEditViewModel
    {
        public AppMenu AppMenu { get; set; } = new AppMenu();
        public SelectList? AppRoleSelectList { get; set; }
    }
}
