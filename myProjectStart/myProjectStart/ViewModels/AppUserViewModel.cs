using AppsCore;
using myProjectStart.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace myProjectStart.ViewModels
{
    public class AppUserViewModel
    {

        [CodeRequired]
        [CodeLabel("#USERID")]
        public string UserID { get; set; }

        public List<AppUser> Users { set; get; }

        public SelectList UserList { set; get; }
    }
}