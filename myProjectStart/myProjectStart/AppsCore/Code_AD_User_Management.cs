using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using System.DirectoryServices.AccountManagement;
using System.Data;
using System.Configuration;

namespace AppsCore
{
    [DirectoryRdnPrefix("CN")]
    [DirectoryObjectClass("User")]
    public class ExtendedUser : UserPrincipal
    {
        // Inplement the constructor using the base class constructor.  
        public ExtendedUser(PrincipalContext context)
            : base(context)
        {
        }

        // Implement the constructor with initialization parameters.     

        public ExtendedUser(PrincipalContext context,
                             string samAccountName,
                             string password,
                             bool enabled)
            : base(context, samAccountName, password, enabled)
        {

        }

        [DirectoryProperty("jpegPhoto")]

        public byte[] JpegPhoto
        {
            get { return (byte[])ExtensionGet("jpegPhoto")[0]; }
            set { ExtensionSet("jpegPhoto", value); }
        }


        [DirectoryProperty("thumbnailPhoto")]

        public byte[] thumbnailPhoto
        {
            get { return (byte[])ExtensionGet("thumbnailPhoto")[0]; }
            set { ExtensionSet("thumbnailPhoto", value); }
        }



        [DirectoryProperty("Office")]

        public string physicalDeliveryOfficeName
        {

            get
            {
                string result = "";
                if (ExtensionGet("physicalDeliveryOfficeName").Length > 0)
                    result = (string)ExtensionGet("physicalDeliveryOfficeName")[0];
                return result;
            }
            set { ExtensionSet("physicalDeliveryOfficeName", value); }
        }


        [DirectoryProperty("Title")]

        public string Title
        {

            get
            {
                string result = "";
                if (ExtensionGet("Title").Length > 0)
                    result = (string)ExtensionGet("Title")[0];
                return result;
            }
            set { ExtensionSet("Title", value); }
        }


        [DirectoryProperty("SN")]

        public string SN
        {

            get
            {
                string result = "";
                if (ExtensionGet("SN").Length > 0)
                    result = (string)ExtensionGet("SN")[0];
                return result;
            }
            set { ExtensionSet("SN", value); }
        }


        [DirectoryProperty("givenName")]

        public string givenName
        {

            get
            {
                string result = "";
                if (ExtensionGet("givenName").Length > 0)
                    result = (string)ExtensionGet("givenName")[0];
                return result;
            }
            set { ExtensionSet("givenName", value); }
        }





        [DirectoryProperty("company")]

        public string company
        {

            get
            {
                string result = "";
                if (ExtensionGet("company").Length > 0)
                    result = (string)ExtensionGet("company")[0];
                return result;
            }
            set { ExtensionSet("company", value); }
        }


        [DirectoryProperty("Pager")] //CDC Number

        public string Pager
        {
            get
            {
                string result = "";
                if (ExtensionGet("Pager").Length > 0)
                    result = (string)ExtensionGet("Pager")[0];
                return result;
            }
            set { ExtensionSet("Pager", value); }
        }


        [DirectoryProperty("Department")]

        public string Department
        {
            get
            {
                string result = "";
                if (ExtensionGet("Department").Length > 0)
                    result = (string)ExtensionGet("Department")[0];
                return result;
            }
            set { ExtensionSet("Department", value); }
        }

        [DirectoryProperty("homephone")] //Badge Number

        public string homephone
        {
            get
            {
                string result = "";
                if (ExtensionGet("homephone").Length > 0)
                    result = (string)ExtensionGet("homephone")[0];
                return result;
            }
            set
            {
                ExtensionSet("homephone", value);
            }
        }

        [DirectoryProperty("mobile")]

        public string mobile
        {
            get
            {
                string result = "";
                if (ExtensionGet("mobile").Length > 0)
                    result = (string)ExtensionGet("mobile")[0];
                return result;
            }
            set { ExtensionSet("mobile", value); }
        }

        [DirectoryProperty("telephoneNumber")]

        public string telephoneNumber
        {
            get
            {
                string result = "";
                if (ExtensionGet("telephoneNumber").Length > 0)
                    result = (string)ExtensionGet("telephoneNumber")[0];
                return result;
            }
            set { ExtensionSet("telephoneNumber", value); }
        }

        [DirectoryProperty("postalCode")]

        public string postalCode
        {
            get
            {
                string result = "";
                if (ExtensionGet("postalCode").Length > 0)
                    result = (string)ExtensionGet("postalCode")[0];
                return result;
            }
            set { ExtensionSet("postalCode", value); }
        }

        [DirectoryProperty("streetAddress")]

        public string streetAddress
        {
            get
            {
                string result = "";
                if (ExtensionGet("streetAddress").Length > 0)
                    result = (string)ExtensionGet("streetAddress")[0];
                return result;
            }
            set { ExtensionSet("streetAddress", value); }
        }

        [DirectoryProperty("l")]

        public string l
        {
            get
            {
                string result = "";
                if (ExtensionGet("l").Length > 0)
                    result = (string)ExtensionGet("l")[0];
                return result;
            }
            set { ExtensionSet("l", value); }
        }

        [DirectoryProperty("st")]

        public string st
        {
            get
            {
                string result = "";
                if (ExtensionGet("st").Length > 0)
                    result = (string)ExtensionGet("st")[0];
                return result;
            }
            set { ExtensionSet("st", value); }
        }

        [DirectoryProperty("location")]

        public string location
        {
            get
            {
                string result = "";
                if (ExtensionGet("location").Length > 0)
                    result = (string)ExtensionGet("location")[0];
                return result;
            }
            set { ExtensionSet("location", value); }
        }

        [DirectoryProperty("manager")]

        public string manager
        {
            get
            {
                string result = "";
                if (ExtensionGet("manager").Length > 0)
                    result = (string)ExtensionGet("manager")[0];
                return result;
            }
            set { ExtensionSet("manager", value); }
        }

        // Implement the overloaded search method FindByIdentity. 
        public static new ExtendedUser FindByIdentity(PrincipalContext context, string identityValue)
        {
            return (ExtendedUser)FindByIdentityWithType(context, typeof(ExtendedUser), identityValue);
        }

        // Implement the overloaded search method FindByIdentity.  
        public static new ExtendedUser FindByIdentity(PrincipalContext context, IdentityType identityType, string identityValue)
        {
            return (ExtendedUser)FindByIdentityWithType(context, typeof(ExtendedUser), identityType, identityValue);
        }

    }


    public class Code_AD_User_Management
    {

        #region Variables

        private string sDomain = Code_util.AppSettingsGetValue("SDOMAIN");
        private string sDefaultOU = Code_util.AppSettingsGetValue("SDEFAULTOU");
        private string sServiceUser = Code_util.AppSettingsGetValue("SSERVICEUSER");
        private string sServicePassword = Code_util.AppSettingsGetValue("SSERVICEPASSWORD");

        #endregion
        #region Validate Methods

        /// <summary>
        /// Validates the username and password of a given user
        /// </summary>
        /// <param name="sUserName">The username to validate</param>
        /// <param name="sPassword">The password of the username to validate</param>
        /// <returns>Returns True of user is valid</returns>
        public bool ValidateCredentials(string sUserName, string sPassword)
        {
            PrincipalContext oPrincipalContext = GetPrincipalContext();
            return oPrincipalContext.ValidateCredentials(sUserName, sPassword);

        }

        /// <summary>
        /// Checks if the User Account is Expired
        /// </summary>
        /// <param name="sUserName">The username to check</param>
        /// <returns>Returns true if Expired</returns>
        public bool IsUserExpired(string sUserName)
        {
            UserPrincipal oUserPrincipal = GetUser(sUserName);
            if (oUserPrincipal.AccountExpirationDate != null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// Checks if user exsists on AD
        /// </summary>
        /// <param name="sUserName">The username to check</param>
        /// <returns>Returns true if username Exists</returns>
        public bool IsUserExisiting(string sUserName)
        {
            if (GetUser(sUserName) == null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// Checks if user accoung is locked
        /// </summary>
        /// <param name="sUserName">The username to check</param>
        /// <returns>Retruns true of Account is locked</returns>
        public bool IsAccountLocked(string sUserName)
        {
            UserPrincipal oUserPrincipal = GetUser(sUserName);
            return oUserPrincipal.IsAccountLockedOut();
        }
        #endregion

        #region Search Methods

        /// <summary>
        /// Gets a certain user on Active Directory
        /// </summary>
        /// <param name="sUserName">The username to get</param>
        /// <returns>Returns the UserPrincipal Object</returns>
        public UserPrincipal GetUser(string sUserName)
        {
            PrincipalContext oPrincipalContext = GetPrincipalContext();

            UserPrincipal oUserPrincipal = UserPrincipal.FindByIdentity(oPrincipalContext, sUserName);
            return oUserPrincipal;
        }

        /// <summary>
        /// Gets a certain group on Active Directory
        /// </summary>
        /// <param name="sGroupName">The group to get</param>
        /// <returns>Returns the GroupPrincipal Object</returns>
        public GroupPrincipal GetGroup(string sGroupName)
        {
            PrincipalContext oPrincipalContext = GetPrincipalContext();

            GroupPrincipal oGroupPrincipal = GroupPrincipal.FindByIdentity(oPrincipalContext, sGroupName);
            return oGroupPrincipal;
        }

        #endregion

        #region User Account Methods

        /// <summary>
        /// Sets the user password
        /// </summary>
        /// <param name="sUserName">The username to set</param>
        /// <param name="sNewPassword">The new password to use</param>
        /// <param name="sMessage">Any output messages</param>
        public void SetUserPassword(string sUserName, string sNewPassword, out string sMessage)
        {
            try
            {
                UserPrincipal oUserPrincipal = GetUser(sUserName);
                oUserPrincipal.SetPassword(sNewPassword);
                sMessage = "";
            }
            catch (Exception ex)
            {
                sMessage = ex.Message;
            }

        }

        /// <summary>
        /// Enables a disabled user account
        /// </summary>
        /// <param name="sUserName">The username to enable</param>
        public void EnableUserAccount(string sUserName)
        {
            UserPrincipal oUserPrincipal = GetUser(sUserName);
            oUserPrincipal.Enabled = true;
            oUserPrincipal.Save();
        }

        /// <summary>
        /// Force disbaling of a user account
        /// </summary>
        /// <param name="sUserName">The username to disable</param>
        public void DisableUserAccount(string sUserName)
        {
            UserPrincipal oUserPrincipal = GetUser(sUserName);
            oUserPrincipal.Enabled = false;
            oUserPrincipal.Save();
        }

        /// <summary>
        /// Force expire password of a user
        /// </summary>
        /// <param name="sUserName">The username to expire the password</param>
        public void ExpireUserPassword(string sUserName)
        {
            UserPrincipal oUserPrincipal = GetUser(sUserName);
            oUserPrincipal.ExpirePasswordNow();
            oUserPrincipal.Save();

        }

        /// <summary>
        /// Unlocks a locked user account
        /// </summary>
        /// <param name="sUserName">The username to unlock</param>
        public void UnlockUserAccount(string sUserName)
        {
            UserPrincipal oUserPrincipal = GetUser(sUserName);
            oUserPrincipal.UnlockAccount();
            oUserPrincipal.Save();
        }

        /// <summary>
        /// Creates a new user on Active Directory
        /// </summary>
        /// <param name="sOU">The OU location you want to save your user</param>
        /// <param name="sUserName">The username of the new user</param>
        /// <param name="sPassword">The password of the new user</param>
        /// <param name="sGivenName">The given name of the new user</param>
        /// <param name="sSurname">The surname of the new user</param>
        /// <returns>returns the UserPrincipal object</returns>
        public UserPrincipal CreateNewUser(string sOU, string sUserName, string sPassword, string sGivenName, string sSurname)
        {
            if (!IsUserExisiting(sUserName))
            {
                PrincipalContext oPrincipalContext = GetPrincipalContext(sOU);

                UserPrincipal oUserPrincipal = new UserPrincipal(oPrincipalContext, sUserName, sPassword, true /*Enabled or not*/);

                //User Log on Name
                oUserPrincipal.UserPrincipalName = sUserName;
                oUserPrincipal.GivenName = sGivenName;
                oUserPrincipal.Surname = sSurname;
                oUserPrincipal.Save();

                return oUserPrincipal;
            }
            else
            {
                return GetUser(sUserName);
            }
        }

        /// <summary>
        /// Deletes a user in Active Directory
        /// </summary>
        /// <param name="sUserName">The username you want to delete</param>
        /// <returns>Returns true if successfully deleted</returns>
        public bool DeleteUser(string sUserName)
        {
            try
            {
                UserPrincipal oUserPrincipal = GetUser(sUserName);

                oUserPrincipal.Delete();
                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Group Methods

        /// <summary>
        /// Creates a new group in Active Directory
        /// </summary>
        /// <param name="sOU">The OU location you want to save your new Group</param>
        /// <param name="sGroupName">The name of the new group</param>
        /// <param name="sDescription">The description of the new group</param>
        /// <param name="oGroupScope">The scope of the new group</param>
        /// <param name="bSecurityGroup">True is you want this group to be a security group, false if you want this as a distribution group</param>
        /// <returns>Retruns the GroupPrincipal object</returns>
        public GroupPrincipal CreateNewGroup(string sOU, string sGroupName, string sDescription, GroupScope oGroupScope, bool bSecurityGroup)
        {
            PrincipalContext oPrincipalContext = GetPrincipalContext(sOU);

            GroupPrincipal oGroupPrincipal = new GroupPrincipal(oPrincipalContext, sGroupName);
            oGroupPrincipal.Description = sDescription;
            oGroupPrincipal.GroupScope = oGroupScope;
            oGroupPrincipal.IsSecurityGroup = bSecurityGroup;
            oGroupPrincipal.Save();

            return oGroupPrincipal;
        }

        /// <summary>
        /// Adds the user for a given group
        /// </summary>
        /// <param name="sUserName">The user you want to add to a group</param>
        /// <param name="sGroupName">The group you want the user to be added in</param>
        /// <returns>Returns true if successful</returns>
        public bool AddUserToGroup(string sUserName, string sGroupName)
        {
            try
            {
                UserPrincipal oUserPrincipal = GetUser(sUserName);
                GroupPrincipal oGroupPrincipal = GetGroup(sGroupName);
                if (oUserPrincipal != null && oGroupPrincipal != null)
                {
                    if (!IsUserGroupMember(sUserName, sGroupName))
                    {
                        oGroupPrincipal.Members.Add(oUserPrincipal);
                        oGroupPrincipal.Save();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Removes user from a given group
        /// </summary>
        /// <param name="sUserName">The user you want to remove from a group</param>
        /// <param name="sGroupName">The group you want the user to be removed from</param>
        /// <returns>Returns true if successful</returns>
        public bool RemoveUserFromGroup(string sUserName, string sGroupName)
        {
            try
            {
                UserPrincipal oUserPrincipal = GetUser(sUserName);
                GroupPrincipal oGroupPrincipal = GetGroup(sGroupName);
                if (oUserPrincipal != null && oGroupPrincipal != null)
                {
                    if (IsUserGroupMember(sUserName, sGroupName))
                    {
                        oGroupPrincipal.Members.Remove(oUserPrincipal);
                        oGroupPrincipal.Save();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if user is a member of a given group
        /// </summary>
        /// <param name="sUserName">The user you want to validate</param>
        /// <param name="sGroupName">The group you want to check the membership of the user</param>
        /// <returns>Returns true if user is a group member</returns>
        public bool IsUserGroupMember(string sUserName, string sGroupName)
        {
            UserPrincipal oUserPrincipal = GetUser(sUserName);
            GroupPrincipal oGroupPrincipal = GetGroup(sGroupName);

            if (oUserPrincipal != null && oGroupPrincipal != null)
            {
                return oGroupPrincipal.Members.Contains(oUserPrincipal);
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Gets a list of the users group memberships
        /// </summary>
        /// <param name="sUserName">The user you want to get the group memberships</param>
        /// <returns>Returns an arraylist of group memberships</returns>
        public ArrayList GetUserGroups(string sUserName)
        {
            ArrayList myItems = new ArrayList();
            UserPrincipal oUserPrincipal = GetUser(sUserName);

            PrincipalSearchResult<Principal> oPrincipalSearchResult = oUserPrincipal.GetGroups();

            foreach (Principal oResult in oPrincipalSearchResult)
            {
                myItems.Add(oResult.Name);
            }
            return myItems;
        }

        /// <summary>
        /// Gets a list of the users authorization groups
        /// </summary>
        /// <param name="sUserName">The user you want to get authorization groups</param>
        /// <returns>Returns an arraylist of group authorization memberships</returns>
        public ArrayList GetUserAuthorizationGroups(string sUserName)
        {
            ArrayList myItems = new ArrayList();
            UserPrincipal oUserPrincipal = GetUser(sUserName);

            PrincipalSearchResult<Principal> oPrincipalSearchResult = oUserPrincipal.GetAuthorizationGroups();

            foreach (Principal oResult in oPrincipalSearchResult)
            {
                myItems.Add(oResult.Name);
            }
            return myItems;
        }

        /// <summary>
        /// Gets a list of the users authorization groups
        /// </summary>
        /// <param name="sUserName">The user you want to get authorization groups</param>
        /// <returns>Returns an arraylist of group authorization memberships</returns>
        public ArrayList GetUserinaGroup(string groupname)
        {
            ArrayList myItems = new ArrayList();
            try
            {
                PrincipalContext oPrincipalContext = GetPrincipalContext();


                using (var group = GroupPrincipal.FindByIdentity(oPrincipalContext, groupname))
                {
                    var users = group.GetMembers(true); // recursively enumerate
                    foreach (var user in users)
                    {
                        myItems.Add(Code_util.AppSettingsGetValue("SDOMAINUSER") + user.SamAccountName.ToLower());
                    }

                }
            }
            catch
                (Exception ex)
            {
                myItems.Add("ERROR:" + ex.Message);

            }
            return myItems;
        }


        #endregion

        #region Helper Methods

        /// <summary>
        /// Gets the base principal context
        /// </summary>
        /// <returns>Retruns the PrincipalContext object</returns>
        public PrincipalContext GetPrincipalContext()
        {
            //Buono: PrincipalContext oPrincipalContext = new PrincipalContext(ContextType.Domain, sDomain);

            PrincipalContext oPrincipalContext = new PrincipalContext(ContextType.Domain, sDomain, sDefaultOU, ContextOptions.SimpleBind, sServiceUser, sServicePassword);
            return oPrincipalContext;
        }

        /// <summary>
        /// Gets the principal context on specified OU
        /// </summary>
        /// <param name="sOU">The OU you want your Principal Context to run on</param>
        /// <returns>Retruns the PrincipalContext object</returns>
        public PrincipalContext GetPrincipalContext(string sOU)
        {
            PrincipalContext oPrincipalContext = new PrincipalContext(ContextType.Domain, sDomain, sOU, ContextOptions.SimpleBind, sServiceUser, sServicePassword);
            return oPrincipalContext;
        }





        #endregion



        public ExtendedUser GetExtendedUser(string user)
        {

            // Creating the PrincipalContext 
            PrincipalContext oPrincipalContext = GetPrincipalContext();

            //ExtendedUser userPrincipal = ExtendedUser.FindByIdentity(oPrincipalContext, IdentityType.SamAccountName, user);

            ExtendedUser userPx = ExtendedUser.FindByIdentity(oPrincipalContext, IdentityType.SamAccountName, user);

            return userPx;
        }



    }


    public class AD_info
    {
        static string GetRow(string s1, string v1)
        {
            string Result = "";
            try
            {
                Result = "<tr>" +
                         "<td class='tablecellTopRight' style='width:250px;'>" + s1 + "</td>" +
                         "<td>" + v1 + "</td>" +
                         "</tr>";
            }
            catch (Exception ex)
            {
                Result = "<tr>" +
                         "<td class='tablecellTopRight' style='width:250px;'>" + s1 + "</td>" +
                         "<td>ERROR:" + ex.Message + "</td>" +
                         "</tr>";
            }
            return Result;
        }

        public static string Infouser(string User_ID)
        {
            string Result = "";
            try
            {
                Code_AD_User_Management m1 = new Code_AD_User_Management();
                ExtendedUser p1 = m1.GetExtendedUser(User_ID);
                if (p1 != null)
                {
                    string hh = "";
                    hh = hh + GetRow("User_ID:", p1.SamAccountName);
                    hh = hh + GetRow("DisplayName:", p1.DisplayName);
                    hh = hh + GetRow("Title:", p1.Title);
                    hh = hh + GetRow("Description:", p1.Description);

                    hh = hh + GetRow("Name:", p1.Name);
                    hh = hh + GetRow("Surname:", p1.Surname);
                    hh = hh + GetRow("MiddleName:", p1.MiddleName);
                    hh = hh + GetRow("DistinguishedName:", p1.DistinguishedName);

                    hh = hh + GetRow("GivenName:", p1.GivenName);
                    hh = hh + GetRow("UserPrincipalName:", p1.UserPrincipalName);
                    hh = hh + GetRow("EmailAddress:", p1.EmailAddress);

                    hh = hh + GetRow("Office:", p1.physicalDeliveryOfficeName);
                    hh = hh + GetRow("Pager:", p1.Pager);

                    hh = hh + GetRow("Department:", p1.Department);
                    hh = hh + GetRow("Home:", p1.homephone);

                    hh = hh + GetRow("mobile:", p1.mobile);
                    hh = hh + GetRow("telephoneNumber:", p1.telephoneNumber);

                    hh = hh + GetRow("postalCode:", p1.postalCode);
                    hh = hh + GetRow("streetAddress:", p1.streetAddress);
                    hh = hh + GetRow("City:", p1.l);
                    hh = hh + GetRow("Provincia:", p1.st);
                    hh = hh + GetRow("location:", p1.location);

                    hh = hh + GetRow("Manager:", p1.manager);

                    hh = hh + GetRow("AccountExpirationDate:", p1.AccountExpirationDate.ToString());
                    hh = hh + GetRow("AccountLockoutTime:", p1.AccountLockoutTime.ToString());
                    hh = hh + GetRow("AdvancedSearchFilter:", p1.AdvancedSearchFilter.ToString());
                    hh = hh + GetRow("BadLogonCount:", p1.BadLogonCount.ToString());
                    hh = hh + GetRow("Certificates:", p1.Certificates.ToString());

                    hh = hh + GetRow("EmployeeId:", p1.EmployeeId);
                    hh = hh + GetRow("Enabled:", p1.Enabled.ToString());

                    hh = hh + GetRow("HomeDirectory:", p1.HomeDirectory);
                    hh = hh + GetRow("HomeDrive:", p1.HomeDrive);
                    hh = hh + GetRow("LastBadPasswordAttempt:", p1.LastBadPasswordAttempt.ToString());
                    hh = hh + GetRow("LastLogon:", p1.LastLogon.ToString());
                    hh = hh + GetRow("LastPasswordSet:", p1.LastPasswordSet.ToString());

                    hh = hh + GetRow("PasswordNeverExpires:", p1.PasswordNeverExpires.ToString());

                    hh = hh + GetRow("PasswordNotRequired:", p1.PasswordNotRequired.ToString());
                    if (p1.PermittedLogonTimes != null)
                        hh = hh + GetRow("PermittedLogonTimes:", p1.PermittedLogonTimes.ToString());
                    if (p1.PermittedWorkstations != null)
                        hh = hh + GetRow("PermittedWorkstations:", p1.PermittedWorkstations.ToString());

                    hh = hh + GetRow("ScriptPath:", p1.ScriptPath);
                    hh = hh + GetRow("Sid:", p1.Sid.ToString());

                    hh = hh + GetRow("SmartcardLogonRequired:", p1.SmartcardLogonRequired.ToString());

                    hh = hh + GetRow("UserCannotChangePassword:", p1.UserCannotChangePassword.ToString());
                    if (p1.VoiceTelephoneNumber != null)
                        hh = hh + GetRow("VoiceTelephoneNumber:", p1.VoiceTelephoneNumber);

                    Result = "<table>" + hh + "</table>";
                }
                else
                {

                    Result = "User not Found:" + User_ID;
                }
            }
            catch (Exception ex)
            {
                Result += "<br>" + ex.Message.Replace("\n", "<br>");
            }

            return Result;
        }

    }
}