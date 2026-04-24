using myProjectStart.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace myProjectStart.Controllers
{
    public class isUserAuthController : ApiController
    {
        [HttpGet]
        public List<string> Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;

            id = id.Replace("_", "\\");

            using (var db = new dbContext())
            {
                var User = db.AppUser.SingleOrDefault(x => x.UserID == id);
                if (User == null) return null;
                var ListAuth = User.AppUserRole.Select(x=>x.RoleID).Distinct().ToList();
                return ListAuth;
            }            
        }
    }
}
