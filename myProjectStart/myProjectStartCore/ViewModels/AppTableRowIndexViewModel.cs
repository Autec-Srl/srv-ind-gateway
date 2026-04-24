using myProjectStartCore.Models;

namespace myProjectStartCore.ViewModels
{
    public class AppTableRowIndexViewModel
    {
        public IEnumerable<AppTableRow> AppTableRowList { get; set; } = new List<AppTableRow>();
        public int TableID { get; set; }
        public string TableDescr { get; set; } = string.Empty;
    }
}
