namespace myProjectStartCore.ViewModels
{
    public class DbBrowserViewModel
    {
        public List<string> Tables { get; set; } = new();
        public string? SelectedTable { get; set; }
        public List<DbColumnInfo> ColumnInfo { get; set; } = new();
        public List<string> Columns => ColumnInfo.Select(c => c.Name).ToList();
        public string? PrimaryKeyColumn => ColumnInfo.FirstOrDefault(c => c.IsPrimaryKey)?.Name;
        public List<Dictionary<string, object?>> Rows { get; set; } = new();
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 100;
        public int TotalCount { get; set; } = -1;
        public int TotalPages => TotalCount > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;
        public string? Search { get; set; }
    }
}
