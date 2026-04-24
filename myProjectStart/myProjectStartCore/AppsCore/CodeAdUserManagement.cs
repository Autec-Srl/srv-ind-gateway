using System.DirectoryServices.AccountManagement;

namespace myProjectStartCore.AppsCore
{
    public class CodeAdUserManagement
    {
        private readonly string sDomain = CodeUtil.AppSettingsGetValue("SDOMAIN");
        private readonly string sDefaultOU = CodeUtil.AppSettingsGetValue("SDEFAULTOU");
        private readonly string sServiceUser = CodeUtil.AppSettingsGetValue("SSERVICEUSER");
        private readonly string sServicePassword = CodeUtil.AppSettingsGetValue("SSERVICEPASSWORD");

        public bool ValidateCredentials(string sUserName, string sPassword)
        {
            PrincipalContext oPrincipalContext = GetPrincipalContext();
            return oPrincipalContext.ValidateCredentials(sUserName, sPassword);
        }

        public bool IsUserExisting(string sUserName)
        {
            return GetUser(sUserName) != null;
        }

        public UserPrincipal? GetUser(string sUserName)
        {
            PrincipalContext oPrincipalContext = GetPrincipalContext();
            return UserPrincipal.FindByIdentity(oPrincipalContext, sUserName);
        }

        public GroupPrincipal? GetGroup(string sGroupName)
        {
            PrincipalContext oPrincipalContext = GetPrincipalContext();
            return GroupPrincipal.FindByIdentity(oPrincipalContext, sGroupName);
        }

        public PrincipalContext GetPrincipalContext()
        {
            return new PrincipalContext(ContextType.Domain, sDomain, sDefaultOU, ContextOptions.SimpleBind, sServiceUser, sServicePassword);
        }

        public PrincipalContext GetPrincipalContext(string sOU)
        {
            return new PrincipalContext(ContextType.Domain, sDomain, sOU, ContextOptions.SimpleBind, sServiceUser, sServicePassword);
        }
    }
}
