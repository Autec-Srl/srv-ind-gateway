using System.Collections.Generic;
using System.Web.Mvc;
using myProjectStart.Models;

namespace myProjectStart.ViewModels
{
    public class AppUserEditViewModel
    {
        public AppUser AppUser { get; set; }
        public SelectList AppLanguageSelectList { get; set; }
    }
}
