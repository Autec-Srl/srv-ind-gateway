using Microsoft.AspNetCore.Mvc.Rendering;
using myProjectStartCore.Models;

namespace myProjectStartCore.ViewModels
{
    public class AppMenuDetailEditViewModel
    {
        public AppMenuDetail AppMenuDetail { get; set; } = new AppMenuDetail();
        public SelectList? AppRoleSelectList { get; set; }
    }
}
