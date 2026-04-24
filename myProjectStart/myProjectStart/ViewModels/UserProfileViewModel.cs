using System.Web.Mvc;
using myProjectStart.Models;

namespace myProjectStart.ViewModels
{
    public class UserProfileViewModel
    {
        public AppUser AppUser { get; set; }
        public SelectList AppLanguageSelectList { get; set; }
    }
}
