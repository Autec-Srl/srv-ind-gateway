using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myProjectStart.Models;

namespace AppsCore
{
    class Code_UserSettings
    {

        public static string User_GetValue(string UserID, string UserSettingID)
        {
            string Result = "";
            using (var db = new dbContext())
            {
                var e1 = db.AppUserSettings.SingleOrDefault(c => c.UserSettingID.Equals(UserSettingID) && c.UserID.Equals(UserID));
                if (e1 != null) Result = e1.UserSettingValue;
            }
            return Result;
        }

        public static void User_SaveValue(string UserID, string UserSettingID, string UserSettingValue)
        {

            using (var db = new dbContext())
            {
                var e1 = db.AppUserSettings.SingleOrDefault(c => c.UserSettingID.Equals(UserSettingID) && c.UserID.Equals(UserID));
                if (e1 != null)
                {
                    e1.UserSettingValue = UserSettingValue;
                    e1.Modified = DateTime.Now;
                    e1.ModifiedBy = mySession.Current.Username;
                    db.SaveChanges();
                }
                else
                {
                    e1.UserID = UserID;
                    e1.UserSettingID = UserSettingID;
                    e1.UserSettingValue = UserSettingValue;
                    e1.Inserted = DateTime.Now;
                    e1.InsertedBy = mySession.Current.Username;
                    e1.Modified = DateTime.Now;
                    e1.ModifiedBy = mySession.Current.Username;
                    db.AppUserSettings.Add(e1);
                    db.SaveChanges();
                }
            }

        }

    }
}
