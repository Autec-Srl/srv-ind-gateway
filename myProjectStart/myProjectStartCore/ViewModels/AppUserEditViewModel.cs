using Microsoft.AspNetCore.Mvc.Rendering;
using myProjectStartCore.Models;

namespace myProjectStartCore.ViewModels
{
    public class AppUserEditViewModel
    {
        public AppUser AppUser { get; set; } = new AppUser();
        public SelectList AppLanguageSelectList { get; set; } = null!;
        public SelectList AppCompanySelectList { get; set; } = null!;
    }
}
