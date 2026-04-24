using myProjectStartCore.AppsCore;

namespace myProjectStartCore.ViewModels
{
    public class AppEmailIndexViewModel
    {
        public List<AppEmailListItem> ListOfEmail { get; set; } = new();

        [CodeLabel("#DATEFROM")]
        public DateTime FilterDateFrom { get; set; }

        [CodeLabel("#DATETO")]
        public DateTime FilterDateTo { get; set; }

        [CodeLabel("#SEARCH")]
        public string? FilterText { get; set; }
    }

    public class AppEmailListItem
    {
        public int EmailID { get; set; }
        public string EmailFrom { get; set; } = string.Empty;
        public string EmailFromTo { get; set; } = string.Empty;
        public string? EmailFromCC { get; set; }
        public string EmailSubject { get; set; } = string.Empty;
        public bool EmailSent { get; set; }
        public DateTime? EmailSentTime { get; set; }
        public string? EmailErrors { get; set; }
        public DateTime Inserted { get; set; }
        public string InsertedBy { get; set; } = string.Empty;
    }
}
