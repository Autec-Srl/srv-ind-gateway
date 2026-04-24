using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Filters;

namespace AppsCore
{

    public class CodeAuthorize : AuthorizeAttribute
    {
        string myRole;

        public CodeAuthorize(string Role)
            : base()
        {
            myRole = Role;
        }


        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            var user = httpContext.User;

            if (mySession.Current.Roles == null) return false;
            if (mySession.Current.Roles.Count() == 0) return false;

            var ok = false;
            foreach (var myR in mySession.Current.Roles)
            {
                if (myR == myRole)
                {
                    ok = true;
                    break;
                } 
            }

            if (!ok) return false;

            return base.AuthorizeCore(httpContext);
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            if (filterContext.HttpContext.User.Identity.IsAuthenticated && filterContext.Result is HttpUnauthorizedResult)
            {
                filterContext.Result = new ViewResult { ViewName = "AccessError" };
            }

        }



    }
}