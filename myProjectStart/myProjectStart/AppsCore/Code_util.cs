using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using myProjectStart.Models;
using System.Text;
using System.Web;
using System.Net;
using System.IO;

namespace AppsCore
{
    static public class Code_util
    {

        public static string GetAPPDescr()
        {
            using (var db = new dbContext())
            {
                return db.App.First().AppName;
            }
        }

        public static string GetAPP()
        {
            using (var db = new dbContext())
            {
                return db.App.First().AppID;
            }
        }

        public static string GetAPPDATA()
        {
            using (var db = new dbContext())
            {
                return db.App.First().AppDataPath;
            }
        }

        public static string GetEnvironment()
        {
            using (var db = new dbContext())
            {
                return db.App.First().AppEnvironment;
            }
        }
        public static string GetUserGeneric()
        {
            using (var db = new dbContext())
            {
                return db.App.First().UsernameJob;
            }
        }
        public static string AppSettingsGetValue(string Code)
        {
            string Result = "";

            using (var db = new dbContext())
            {

                var e1 = db.AppSettings.SingleOrDefault(c => c.SettingsID.Equals(Code));
                if (e1 != null) Result = e1.SettingsValue;

            }

            return Result;
        }

        public static bool Isnumeric_Decimal(string Str)
        {
            Decimal Num;
            bool isNum = Decimal.TryParse(Str, out Num);
            if (isNum) return true;
            return false;
        }

        public static bool Isnumeric_int(string Str)
        {
            int Num;
            bool isNum = int.TryParse(Str, out Num);
            if (isNum) return true;
            return false;
        }

        public static bool IsDate(Object obj)
        {
            string strDate = obj.ToString();
            try
            {
                DateTime dt = DateTime.Parse(strDate);
                if (dt != DateTime.MinValue && dt != DateTime.MaxValue)
                    return true;
                return false;
            }
            catch
            {
                return false;
            }
        }

        public static DateTime ConvertToDate(string dateString)
        {
            DateTime result;
            CultureInfo provider = CultureInfo.InvariantCulture;

            result = DateTime.ParseExact(dateString, mySession.Current.DateFormat, provider);

            return result;
        }

        public static DateTime ConvertToDate(string dateString, string SpecificFormat)
        {
            DateTime result;
            CultureInfo provider = CultureInfo.InvariantCulture;
            result = DateTime.ParseExact(dateString, SpecificFormat, provider);
            return result;
        }

        public static Decimal ConvertDecimal(string s1)
        {
            Decimal Result;
            try
            {

                NumberFormatInfo ni = null;
                CultureInfo ci = CultureInfo.InstalledUICulture;
                ni = (NumberFormatInfo)ci.NumberFormat.Clone();
                ni.NumberDecimalSeparator = mySession.Current.NumberDecimalSeparator;
                Result = decimal.Parse(s1, ni);
            }
            catch
            {
                Result = 0;
            }
            return Result;
        }

        public static string GLangWS(string TextID, string Language)
        {
            string valore = TextID;

            if (Language.Equals(""))
                return valore;

            if (TextID.Trim().Length > 0)
                if (valore.Substring(0, 1) == "#")
                {
                    valore = $" #{TextID}-{Language}";

                    using (var db = new dbContext())
                    {
                        var row = db.AppText.SingleOrDefault(c => c.TextID.Equals(TextID) && c.LanguageID.Equals(Language));

                        if (row == null)
                        {
                            InsertMessages(TextID, $"_{TextID}_errX");
                        }
                        else
                        {
                            valore = row.TextDescr;

                        }
                    }
                }
            return valore;
        }

        public static string Translate(string TextID, string LanguageID, bool useSession)
        {
            string valore = TextID;

            if (LanguageID == null) LanguageID = "EN";

            if (string.IsNullOrEmpty(LanguageID))
            {
                return TextID;
            }

            if (TextID.Trim().Length > 0)
                if (valore.Substring(0, 1) == "#")
                {
                    valore = $" #{TextID}-{LanguageID}";

                    if (useSession)
                    {
                        var sessionTrad = mySession.Current.SysText.FirstOrDefault(w => w.Key == TextID.ToUpper());
                        if (sessionTrad != null)
                        {
                            return sessionTrad.Value;
                        }
                    }

                    using (var db = new dbContext())
                    {
                        var row = db.AppText.SingleOrDefault(c => c.TextID == TextID && c.LanguageID == LanguageID);
                        if (row == null)
                        {
                            string testo = String.Format("_{0}_errX", TextID);
                            mySession.Current.SysText.Add(new mySession.SysTextRow { Key = TextID, Value = testo });

                            var newSysText = new mySession.SysTextRow { Key = TextID, Value = testo };
                            var listSysText = mySession.Current.SysText;
                            listSysText.Add(newSysText);

                            InsertMessages(TextID, String.Format("_{0}_errX", TextID));
                        }
                        else
                        {
                            valore = row.TextDescr;
                            if (useSession)
                            {
                                var newSysText = new mySession.SysTextRow { Key = row.TextID, Value = row.TextDescr };
                                var listSysText = mySession.Current.SysText;
                                listSysText.Add(newSysText);
                                mySession.Current.SysText = listSysText;
                            }
                        }
                    }
                }
            return valore;
        }

        public static void InsertMessages(string TextID, string TextDescr)
        {
            using (var db = new dbContext())
            {
                foreach (var Lang in db.AppLanguage)
                {
                    var row = db.AppText.SingleOrDefault(c => c.TextID.Equals(TextID) && c.LanguageID.Equals(Lang.LanguageID));
                    if (row == null) InsertMessage(Lang.LanguageID, TextID, TextDescr);
                }
            }
        }

        public static void InsertMessage(String LanguageID, String TextID, String TextDescr)
        {
            try
            {
                using (var db = new dbContext())
                {
                    var s1 = new AppText();
                    s1.TextID = TextID;
                    s1.LanguageID = LanguageID;
                    s1.TextDescr = TextDescr;
                    s1.Inserted = DateTime.Now;
                    s1.InsertedBy = mySession.Current.Username;
                    s1.Modified = DateTime.Now;
                    s1.ModifiedBy = mySession.Current.Username;
                    db.AppText.Add(s1);
                    db.SaveChanges();
                }
            }
            catch (Exception EX)
            {
                var ERR = EX.Message;
            }
        }

        public static string GetMenu()
        {
            if (mySession.Current.MenuUser == null)
                mySession.Current.MenuUser = GetMenu(mySession.Current.Roles, mySession.Current.Language);

            return mySession.Current.MenuUser;
        }


        public static string GetMenu(List<string> Roles, string language)
        {
            var sb = new StringBuilder();
            var MM = new List<AppMenu>();
            var MD = new List<AppMenuDetail>();
            var DD = 0;
            using (var db = new dbContext())
            {
                //TODO:Filtro per ruolo
                foreach (var RoleID in mySession.Current.Roles)
                {
                    if (db.AppMenu.Count(x => x.RoleID == RoleID) > 0)
                    {
                        MM.AddRange(db.AppMenu.Where(x => x.RoleID == RoleID).OrderBy(c => c.MenuOrder).ToList());
                    }
                    if (db.AppMenuDetail.Count(x => x.RoleID == RoleID) > 0)
                    {
                        MD.AddRange(db.AppMenuDetail.Where(x => x.RoleID == RoleID).ToList());
                    }
                }
            }

            foreach (var v1 in MM.OrderBy(x => x.MenuOrder))
            {
                if (MD.Count(c => c.MenuID == v1.MenuID) == 0)
                {
                    var Descr = HttpContext.Current.Server.HtmlEncode(Code_util.Translate(v1.MenuDescr, language, true));
                    //Menu Singolo
                    sb.Append("<li class='nav-item active'>");

                    sb.Append($"<a class='nav-link' href=\"{v1.MenuPage}\"><i class=\"{v1.MenuClass}\"></i>&nbsp<span>{Descr}</span></a>");
                    sb.Append("</li>");

                }
                else
                {
                    //Dropmenu


                    string Descr = HttpContext.Current.Server.HtmlEncode(Code_util.Translate(v1.MenuDescr, language, false));
                    sb.Append("<li class='nav-item dropdown' >");
                    sb.Append($"<a href='{v1.MenuPage}' class='nav-link dropdown-toggle' id='dropdown{DD}' data-toggle='dropdown' role='button' aria-expanded='false'><i class='{v1.MenuClass}'></i> {Descr} <span class='caret'></span></a>");
                    sb.Append($"<div class='dropdown-menu' aria-labelledby='dropdown{DD}'>");

                    foreach (var m1 in MD.Where(c => c.MenuID == v1.MenuID).OrderBy(c => c.SubMenuOrder))
                    {
                        var st = "";
                        if (m1.ShowMenuLine)
                        {
                            st = "style='border-top:1px solid #eee;margin-top:3px;padding-top:3px;'";
                        }
                        var DescrSB = HttpContext.Current.Server.HtmlEncode(Code_util.Translate(m1.SubMenuDescr, language, true));
                        sb.Append($"<a href='{m1.SubMenuPage}'  class='dropdown-item' {st} ><i class='fa {m1.SubMenuClass}'></i><span>&nbsp{DescrSB}</span></a>");
                    }
                    sb.Append("</div>");
                    sb.Append("</li>");

                }
                DD++;//Contatore menu
            }


            return sb.ToString();
        }


        public static bool Login_AD(string username, string password)
        {
            NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

            try
            {
                if ((username ?? "").Length < 3) return false;
                if ((password ?? "").Length < 6) return false;
                //Verifico nelle tabelle locali
                using (var db = new dbContext())
                {
                    var uu = db.AppUser.FirstOrDefault(x => x.UserID == username && x.PasswordExternal == password);
                    if (uu != null)
                    {
                        logger.Info($"Login Valid {username} by Table");
                        return true;
                    }
                }

                //Verifico AD
                var AD = new Code_AD_User_Management();
                if (AD.ValidateCredentials(username, password))
                {
                    logger.Info($"Login Valid {username} by AD");
                    return true;
                }
            }
            catch (Exception ex)
            {
                logger.Fatal($"Login ERROR {username} " + ex.Message);
            }            
            logger.Info($"Login not valid {username} " );
            return false;
        }


        public static byte[] GetByteArrayFromFile(string MyFile)
        {
            FileStream pdffilestream = new FileStream(MyFile, FileMode.Open, FileAccess.Read);
            int len = (int)pdffilestream.Length;
            Byte[] documentcontents = new Byte[len];
            pdffilestream.Read(documentcontents, 0, len);
            pdffilestream.Close();
            return documentcontents;
        }

        public static System.Drawing.Image byteArrayToImage(byte[] byteArrayIn)
        {
            MemoryStream ms = new MemoryStream(byteArrayIn);
            System.Drawing.Image returnImage = System.Drawing.Image.FromStream(ms);
            return returnImage;
        }

        public static System.Drawing.Image ScaleImage(System.Drawing.Image image, int maxWidth, int maxHeight)
        {
            var ratioX = (double)maxWidth / image.Width;
            var ratioY = (double)maxHeight / image.Height;
            var ratio = Math.Min(ratioX, ratioY);

            var newWidth = (int)(image.Width * ratio);
            var newHeight = (int)(image.Height * ratio);

            var newImage = new System.Drawing.Bitmap(newWidth, newHeight);
            System.Drawing.Graphics.FromImage(newImage).DrawImage(image, 0, 0, newWidth, newHeight);
            return newImage;
        }


        public static string GetUserComplete(string UserID)
        {

            using (var db = new dbContext())
            {
                var uu = db.AppUser.SingleOrDefault(x => x.UserID == UserID);
                if (uu != null) return uu.CompleteName;
            }
            return UserID;
        }




    }

}