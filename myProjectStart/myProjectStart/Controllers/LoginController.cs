using AppsCore;
using myProjectStart.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace myProjectStart.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        [AllowAnonymous]

        public ActionResult Index()
        {
            var Model = new LoginViewModel();
            Model.Error = "";
            HttpCookie authCookie = Request.Cookies[FormsAuthentication.FormsCookieName];

            if (authCookie != null)
            {
                FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value);
                string name = ticket.Name;
                AppsCore.mySession.Current.SetUser(name, false);
                return RedirectToAction("Index", "Home");
            }

            return View(Model);
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult Index(LoginViewModel Model)
        {
            Model.Error = "";
            if (Model.username != "" && Model.password != "")
            {
                 
                if (Code_util.Login_AD(Model.username, Model.password))
                {
                    var User = Model.username.ToLower();
                    if (!User.StartsWith("dom1\\")) User = $"dom1\\{User}"; 
                     

                    mySession.Current.SetUser(Model.username,false);
                    if (mySession.Current.Roles.Count() > 0)
                    {
                        FormsAuthenticationTicket tkt;
                        string cookiestr;
                        HttpCookie ck;
                        tkt = new FormsAuthenticationTicket(1, mySession.Current.Username, DateTime.Now, DateTime.Now.AddMinutes(30000), true, "User login");
                        cookiestr = FormsAuthentication.Encrypt(tkt);
                        ck = new HttpCookie(FormsAuthentication.FormsCookieName, cookiestr);
                        ck.Expires = tkt.Expiration;
                        ck.Path = FormsAuthentication.FormsCookiePath;
                        Response.Cookies.Add(ck);


                        return RedirectToAction("Index", "Home");
                    }
                    Model.Error = "NotAuthorized";
                }
                else
                {
                    Model.Error = "Error in Username or Password";
                }
            }
            else
            {

                if (Model.username == "" || Model.password == "") Model.Error = "Username and Password are mandatory!!!";
            }


            return View(Model);
        }



    }

} 