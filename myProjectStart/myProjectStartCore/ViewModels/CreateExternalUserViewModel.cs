using Microsoft.AspNetCore.Mvc.Rendering;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.ViewModels
{
    public class CreateExternalUserViewModel
    {
        [CodeRequired]
        [CodeLabel("#FIRSTNAME")]
        public string Firstname { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#SURNAME")]
        public string Surname { get; set; } = string.Empty;

        [CodeLabel("#EMAIL")]
        public string? Email { get; set; }

        [CodeRequired]
        [CodeLabel("#PASSWORD")]
        public string Password { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#CONFIRMPASSWORD")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#LANGUAGE")]
        public string Language { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#COMPANYID")]
        public string CompanyID { get; set; } = "EXT";

        public SelectList? AppLanguageSelectList { get; set; }
    }
}
