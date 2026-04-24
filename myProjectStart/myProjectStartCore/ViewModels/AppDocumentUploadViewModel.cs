using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using myProjectStartCore.Models;

namespace myProjectStartCore.ViewModels
{
    public class AppDocumentUploadViewModel
    {
        public int EntityTypeID { get; set; }
        public string EntityID { get; set; } = string.Empty;
        public string? SubFolder { get; set; }
        
        public List<AppDocument> ListOfDocument { get; set; } = new List<AppDocument>();
        public SelectList? StatusList { get; set; }
    }

    public class AppDocumentIndexViewModel
    {
        public int TotalDocuments { get; set; }
        public string TotalSizeFormatted { get; set; } = "0 B";

        public SelectList? EntityTypeList { get; set; }
        public SelectList? StatusList { get; set; }

        public List<AppDocumentStatRow> ListOfStat { get; set; } = new List<AppDocumentStatRow>();
    }

    public class AppDocumentStatRow
    {
        public string EntityTypeDescr { get; set; } = string.Empty;
        public int TotalCount { get; set; }
        public int ActiveCount { get; set; }
        public int AcceptedCount { get; set; }
        public int RejectedCount { get; set; }
        public int ObsoleteCount { get; set; }
        public int DisabledCount { get; set; }
    }
}
