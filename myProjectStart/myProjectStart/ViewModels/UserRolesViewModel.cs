using myProjectStart.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace myProjectStart.ViewModels
{
    public class UserRolesViewModel
    {
        public string UserID { set; get; }
        public AppUser myUser { set; get; }
        public string myRolesInfo { set; get; }
        public List<AppUserRole> AssignedRoles { set; get; }
        public List<AppRole> AppRole { set; get; }
    }
}