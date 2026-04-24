using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using myProjectStart.Models;
using myProjectStart.Services;
using AppsCore;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Web.Security;
using myProjectStart.ViewModels;

namespace myProjectStart.Controllers
{
    [CodeAuthorize(Role.USER)]
    public class HomeController : Controller
    {
        private dbContext db = new dbContext();

        private INotificationService _notificationService;

        public HomeController()
        {
            _notificationService = new NotificationService(this);
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult UserProfile()
        {
            var ListLang = db.AppLanguage.OrderBy(x => x.LanguageID).ToList();
            foreach(var l1 in ListLang) { l1.LanguageDescr = l1.LanguageDescr.Translate(); }
            
            var Model = new UserProfileViewModel
            {
                AppUser = db.AppUser.Single(y => y.UserID == mySession.Current.Username),
                AppLanguageSelectList = new SelectList(ListLang, "LanguageID", "LanguageDescr")
            };

            return View(Model);
        }

        [HttpPost]
        public ActionResult UserProfile(UserProfileViewModel Model)
        {
            var ModelUpdate = db.AppUser.Single(c => c.UserID == Model.AppUser.UserID);
            ModelUpdate.Language = Model.AppUser.Language;
            ModelUpdate.Modified = DateTime.Now;
            ModelUpdate.ModifiedBy = mySession.Current.Username;

            db.SaveChanges();

            mySession.Current.SysText.Clear();
            mySession.Current.MenuUser = null;
            mySession.Current.Language = Model.AppUser.Language;

            var ListLang = db.AppLanguage.OrderBy(x => x.LanguageID).ToList();
            foreach (var l1 in ListLang) { l1.LanguageDescr = l1.LanguageDescr.Translate(); }
            
            Model.AppLanguageSelectList = new SelectList(ListLang, "LanguageID", "LanguageDescr");
            Model.AppUser = ModelUpdate;

            return View(Model);
        }

        [OutputCache(Duration = 3600, VaryByParam = "UserID")]
        public ActionResult GetUserImage(string UserID)
        {

            var model = db.AppUser.FirstOrDefault(x => x.UserID == UserID);

            var _BackgroundColours = new List<string> { "75AF90", "FFC39E", "89B6FF", "75AF7C", "779FFF" };

            var avatarString = "";
            if (model != null)
            {

                avatarString = $"{((model.Firstname ?? "") + " ")[0]}{((model.Surname ?? "") + " ")[0]}".ToUpper();

            }

            var randomIndex = new Random().Next(0, _BackgroundColours.Count - 1);
            var bgColour = _BackgroundColours[randomIndex];

            var bmp = new Bitmap(250, 250);
            var sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;

            var font = new System.Drawing.Font("Tahoma", 92, FontStyle.Bold, GraphicsUnit.Pixel);
            var graphics = Graphics.FromImage(bmp);

            graphics.Clear((Color)new ColorConverter().ConvertFromString("#" + bgColour));
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            graphics.DrawString(avatarString, font, new SolidBrush(Color.WhiteSmoke), new RectangleF(0, 0, 250, 250), sf);
            graphics.Flush();

            var ms = new MemoryStream();
            //bmp.Save(ms, ImageFormat.Png);
            return new ImageResult(bmp, bmp.Width, bmp.Height);

        }


        public ActionResult Logout()
        {
            mySession.Current.MenuUser = null;
            mySession.Current.Roles.Clear();
            Session.Clear();
            FormsAuthentication.SignOut();
            return Redirect("/Home");
        }

        // GET: Error
        public ActionResult Error()
        {
            return View();
        }

    }
}