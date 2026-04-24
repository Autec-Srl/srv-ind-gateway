namespace myProjectStartCore.ViewModels
{
    public class DbManagerViewModel
    {
        public List<string> Tables { get; set; } = new();
        public string? SelectedTable { get; set; }
        public List<string> Fields { get; set; } = new();
        public string? FilterField { get; set; }
        public string? FilterValue { get; set; }
        public int RecordCount { get; set; } = 100;
        public string? EncryptedUrl { get; set; }
        public string? Error { get; set; }
        public string? ResultJson { get; set; }
    }
}
