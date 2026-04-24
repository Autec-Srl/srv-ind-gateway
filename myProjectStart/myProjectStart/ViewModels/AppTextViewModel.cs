using myProjectStart.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace myProjectStart.ViewModels
{
    public class AppTextViewModel
    {
        public string Search { set; get; }

        public bool OnlyErrors { set; get; }

        public List<AppText> ListText { set; get; }
    }
}