using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace myProjectStart.Models
{
    public interface IDataUpdated
    {
        string InsertedBy { get; set; }
        string ModifiedBy { get; set; }
        DateTime Inserted { get; set; }
        DateTime Modified { get; set; }
    }
}