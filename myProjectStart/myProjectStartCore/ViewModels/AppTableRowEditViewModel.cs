using myProjectStartCore.Models;

namespace myProjectStartCore.ViewModels
{
    public class AppTableRowEditViewModel
    {
        public AppTableRow AppTableRow { get; set; } = new AppTableRow();
        public int TableID { get; set; }
        public string TableDescr { get; set; } = string.Empty;
    }
}
