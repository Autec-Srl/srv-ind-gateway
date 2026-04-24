using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace myProjectStart.ViewModels
{
    public class LoginViewModel
    {
        public string username { set; get; }
        public string password { set; get; }
        public string Error { set; get; }
    }
}