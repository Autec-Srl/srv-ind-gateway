namespace myProjectStartCore.ViewModels
{
    public class HomeShortcutItem
    {
        public string Title { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }

    public class HomeIndexViewModel
    {
        public List<HomeShortcutItem> Shortcuts { get; set; } = new List<HomeShortcutItem>();
    }
}
