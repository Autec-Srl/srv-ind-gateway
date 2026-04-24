namespace myProjectStartCore.ViewModels
{
    public class SLookupIndexViewModel
    {
        public List<SLookupTableItem> ListOfTable { get; set; } = new();
    }

    public class SLookupTableItem
    {
        public string TableName { get; set; } = string.Empty;
        public string DescriptionKey { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string IndexAction { get; set; } = string.Empty;
        public int TotalCount { get; set; }
        public int EnabledCount { get; set; }
    }
}
