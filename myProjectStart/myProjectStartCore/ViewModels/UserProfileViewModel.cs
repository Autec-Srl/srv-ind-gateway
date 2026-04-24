using Microsoft.AspNetCore.Mvc.Rendering;
using myProjectStartCore.Models;

namespace myProjectStartCore.ViewModels
{
    public class UserProfileViewModel
    {
        public AppUser AppUser { get; set; } = new AppUser();
        public SelectList AppLanguageSelectList { get; set; } = null!;
    }
}
