using myProjectStartCore.Models;

namespace myProjectStartCore.ViewModels
{
    public class AppTextViewModel
    {
        public string Search { get; set; } = string.Empty;
        public bool OnlyErrors { get; set; } = true;
        public List<AppText> ListText { get; set; } = new List<AppText>();
        public List<string> ListOllamaModels { get; set; } = new List<string>();
        public string SelectedOllamaModel { get; set; } = string.Empty;
        public string OllamaPrompt { get; set; } = string.Empty;
    }
}
