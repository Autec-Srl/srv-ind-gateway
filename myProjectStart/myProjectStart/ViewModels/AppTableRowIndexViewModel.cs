using System.Collections.Generic;
using myProjectStart.Models;

namespace myProjectStart.ViewModels
{
    public class AppTableRowIndexViewModel
    {
        public IEnumerable<AppTableRow> AppTableRowList { get; set; }
        public int TableID { get; set; }
        public string TableDescr { get; set; }
    }
}
