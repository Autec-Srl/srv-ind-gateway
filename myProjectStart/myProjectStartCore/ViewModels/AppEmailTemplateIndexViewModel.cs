using Microsoft.AspNetCore.Mvc.Rendering;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.ViewModels
{
    public class AppEmailTemplateIndexViewModel
    {
        public List<AppEmailTemplateListItem> ListOfTemplate { get; set; } = new();

        [CodeLabel("#EMAILTEMPLATETYPE")]
        public int? FilterTypeID { get; set; }

        [CodeLabel("#LANGUAGE")]
        public string? FilterLanguageID { get; set; }

        public SelectList? ListOfType { get; set; }
        public SelectList? ListOfLanguage { get; set; }
    }

    public class AppEmailTemplateListItem
    {
        public int EmailTemplateID { get; set; }
        public string EmailTemplateTypeDescr { get; set; } = string.Empty;
        public string LanguageID { get; set; } = string.Empty;
        public string LanguageDescr { get; set; } = string.Empty;
        public string EmailTemplateSubject { get; set; } = string.Empty;
        public bool isEnabled { get; set; }
    }
}
