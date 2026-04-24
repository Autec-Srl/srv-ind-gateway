using myProjectStartCore.AppsCore;

namespace myProjectStartCore.ViewModels
{
    public class AppTextEditViewModel
    {
        public AppTextEditViewModel()
        {
            AppTextList = new List<AppTextAllLangViewModelItem>();
        }

        [CodeRequired]
        public string TextID { get; set; } = string.Empty;

        [CodeRequired]
        public List<AppTextAllLangViewModelItem> AppTextList { get; set; }

        public List<string> ListOllamaModels { get; set; } = new List<string>();
        public string SelectedOllamaModel { get; set; } = string.Empty;
        public string OllamaPrompt { get; set; } = string.Empty;
    }

    public class AppTextAllLangViewModelItem
    {
        [CodeRequired]
        public string LanguageID { get; set; } = string.Empty;

        public string LanguageDescr { get; set; } = string.Empty;

        [CodeRequired]
        public string TextID { get; set; } = string.Empty;

        [CodeRequired]
        public string TextDescr { get; set; } = string.Empty;
    }
}
