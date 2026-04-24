using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Web;
using myProjectStart.Models;
using myProjectStart.Services;
using myProjectStart.ViewModels;

namespace AppsCore
{
    public class mySession
    {

        private mySession()
        {
            System.Security.Principal.WindowsPrincipal p = System.Threading.Thread.CurrentPrincipal as System.Security.Principal.WindowsPrincipal;
            if (p != null)
                SetUser(p.Identity.Name.ToLower(), true);
        }


        public void SetUser(string strName, bool windowsAuth)
        {
            if (strName.Equals(""))
                return;

            WindowsAuthentication = windowsAuth;

            try
            {
                Username = strName;
                SysText = new List<SysTextRow>();
                Errors = "";
                AppTitle = Code_util.GetAPPDescr();

                if (!Code_util.GetEnvironment().Equals("PROD"))
                {
                    AppTitle += " - " + Code_util.GetEnvironment();
                }

                DateFormat = "dd/MM/yyyy";
                TimeAMPM = false;
                NumberDecimalSeparator = ",";
                NumberGroupSeparator = ".";
                MenuUser = null;
                Language = "EN";


                using (var db = new dbContext())
                {
                    var myUser = db.AppUser.SingleOrDefault(x => x.UserID.Equals(strName));

                    Roles = new List<string>();
                  
                    if (myUser != null)
                    {
                        CompleteName = myUser.CompleteName;
                        TimeAMPM = myUser.TimeAMPM;
                        DateFormat = myUser.DateFormat;
                        NumberDecimalSeparator = myUser.NumberDecimalSeparator;
                        NumberGroupSeparator = myUser.NumberGroupSeparator;
                        Language = myUser.Language;
                        email = myUser.Email;

                        foreach (var r1 in myUser.AppUserRole)
                        {
                            Roles.Add(r1.RoleID);
                        }

                    }
                    else
                    {
                        /*
                        //Da togliere se tutti possono usare l'app

                        CompleteName = "...";
                        TimeAMPM = true;
                        DateFormat = "dd/MM/yyyy";
                        NumberDecimalSeparator = ",";
                        NumberGroupSeparator = ".";
                        Language = "IT";

                        Roles.Add("USER");

                        var URL = $"{Code_util.AppSettingsGetValue("PeopleUrl")}home/getuserdata?userid={strName}";
                        var output = WebRequestHelper.MakeRequest<List<UserApi>>(URL);
                        if (output != null && output.Count() > 0)
                        {
                            var uu = output.First();
                            CompleteName = uu.UserCompleteName;
                            TimeAMPM = uu.TimeAMPM;
                            DateFormat = uu.DateFormat;
                            NumberDecimalSeparator = uu.NumberDecimalSeparator;
                            NumberGroupSeparator = uu.NumberGroupSeparator;
                            Language = uu.LanguageID;
                        }
                        else
                        {
                            NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();
                            logger.Fatal($"AppsUser New user : {Username}");
                        }*/
                    }
                }


            }
            catch (Exception ex)
            { 
                Errors = ex.Message;
            }
        }

        // Gets the current session. 
        public static mySession Current
        {
            get
            {
                mySession session = (mySession)HttpContext.Current.Session["__mySession__"];
                if (session == null)
                {
                    session = new mySession();
                    HttpContext.Current.Session["__mySession__"] = session;
                }
                return session;
            }
        }


        public string AppTitle { get; set; }
        public string Language { get; set; }
        public string CompleteName { get; set; }
        public string Username { get; set; }
        public string CompanyCode { get; set; }
        public string DateFormat { get; set; }
        public List<string> Roles { get; set; }
        public string email { get; set; }
        public bool TimeAMPM { get; set; }
        public string Errors { get; set; }
        public string MenuUser { get; set; }
        public string NumberDecimalSeparator { get; set; }
        public string NumberGroupSeparator { get; set; }
        public bool WindowsAuthentication { set; get; }

        public string TextSearch { set; get; }
        public bool OnlyErrors { set; get; } = true;
        public List<SysTextRow> SysText { get; set; }

        [Serializable]
        public class SysTextRow
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }

    }


}