using Microsoft.AspNetCore.Mvc.Rendering;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.ViewModels
{
    public class AppEmailTemplateEditViewModel
    {
        public int EmailTemplateID { get; set; }

        [CodeRequired]
        [CodeLabel("#EMAILTEMPLATETYPE")]
        public int EmailTemplateTypeID { get; set; }

        [CodeRequired]
        [CodeLabel("#LANGUAGE")]
        [CodeMaxLength(2)]
        public string LanguageID { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#EMAILTEMPLATESUBJECT")]
        [CodeMaxLength(500)]
        public string EmailTemplateSubject { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#EMAILTEMPLATEBODY")]
        public string EmailTemplateBody { get; set; } = string.Empty;

        [CodeLabel("#ISENABLED")]
        public bool isEnabled { get; set; } = true;

        public SelectList? ListOfType { get; set; }
        public SelectList? ListOfLanguage { get; set; }
        public List<SEmailTemplateFieldGroup> ListOfFieldGroup { get; set; } = new();
    }

    public class SEmailTemplateFieldGroup
    {
        public string TableName { get; set; } = string.Empty;
        public List<SEmailTemplateFieldItem> ListOfField { get; set; } = new();
    }

    public class SEmailTemplateFieldItem
    {
        public string FieldName { get; set; } = string.Empty;
        public string FieldDescr { get; set; } = string.Empty;
        public string Placeholder { get; set; } = string.Empty;
    }
}
