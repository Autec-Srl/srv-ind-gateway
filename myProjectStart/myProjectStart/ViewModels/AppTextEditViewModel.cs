using AppsCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace myProjectStart.ViewModels
{
    public class AppTextEditViewModel
    {
        public AppTextEditViewModel()
        {
            AppTextList = new List<AppTextAllLangViewModelItem>();
        }
        [CodeRequired]
        public string TextID { get; set; }

        [CodeRequired]
        public List<AppTextAllLangViewModelItem> AppTextList { get; set; }
    }

    public class AppTextAllLangViewModelItem
    {
        [CodeRequired]
        public string LanguageID { get; set; }
        public string LanguageDescr { get; set; }
        [CodeRequired]
        public string TextID { get; set; }
        [CodeRequired]
        public string TextDescr { get; set; }
    }
}