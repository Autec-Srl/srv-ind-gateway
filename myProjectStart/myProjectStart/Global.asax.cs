using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;


namespace myProjectStart
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        { 
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }

        protected void Application_Error()
        {

#if !DEBUG
            Exception ex = Server.GetLastError();
            NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();


            HttpContext con = HttpContext.Current;
            var page = con.Request.Url.ToString();

            string error = "";
            error += $"User:{AppsCore.mySession.Current.Username}\n";
            error += $"Page:{page}\n";

            var dbEx = ex as System.Data.Entity.Validation.DbEntityValidationException;
            if (dbEx == null && ex.InnerException != null)
            {
                dbEx = ex.InnerException as System.Data.Entity.Validation.DbEntityValidationException;
            }

            if (dbEx != null)
            {
                if (dbEx.EntityValidationErrors.Count() > 0)
                {
                    error += "DbEntityValidationException:\n";
                }
                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        error += $"Property: {validationError.PropertyName} Error: {validationError.ErrorMessage}\n";
                    }
                }
                error += "\n<hr>\n";
            }
            error += "Error:\n" + ex;

            AppsCore.mySession.Current.Errors = error;

            logger.Fatal(ex, error);

            // Clear the error from the server
            Server.ClearError();

            Response.Redirect("/home/error");
#endif
        }
    }
}
