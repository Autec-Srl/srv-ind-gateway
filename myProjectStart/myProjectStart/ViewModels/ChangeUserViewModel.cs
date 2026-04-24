using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace myProjectStart.ViewModels
{
    public class ChangeUserViewModel
    {
        public string username { set; get; }

        public SelectList Users { set; get; }
    }
}