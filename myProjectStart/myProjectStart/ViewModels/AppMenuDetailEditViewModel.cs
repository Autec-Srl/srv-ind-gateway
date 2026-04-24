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
    public class AppMenuDetailEditViewModel
    {
        public AppMenuDetail AppMenuDetail { get; set; }
        public SelectList AppRoleSelectList { get; set; }
    }
}

