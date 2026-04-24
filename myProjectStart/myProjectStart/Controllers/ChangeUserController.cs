using AppsCore;
using myProjectStart.Services;
using myProjectStart.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace myProjectStart.Controllers
{
    [CodeAuthorize(Role.ADMIN)]
    public class ChangeUserController : Controller
    {
        public ActionResult Index()
        {
            var Model = new ChangeUserViewModel();
            var URL = $"{Code_util.AppSettingsGetValue("PeopleUrl")}home/getallusers";
            var output = WebRequestHelper.MakeRequest<List<UserApi>>(URL);

            Model.Users = new SelectList(output.Where(x => x.UserTypeID == 1 || x.UserTypeID == 2).OrderBy(x => x.UserCompleteName), "UserID", "UserCompleteName");
            return View(Model);
        }
        [HttpPost]
        public ActionResult Index(ChangeUserViewModel Model)
        {
            mySession.Current.SetUser(Model.username, mySession.Current.WindowsAuthentication);
            return RedirectToAction("Index", "Home");
        }
    }
}