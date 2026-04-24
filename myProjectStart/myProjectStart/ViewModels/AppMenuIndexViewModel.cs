using AppsCore;
using myProjectStart.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace myProjectStart.ViewModels
{
    public class AppMenuIndexViewModel
    {
        public List<AppMenu> AppMenuList { get; set; }
        public SelectList AppRoleSelectList { get; set; }
    }
}

