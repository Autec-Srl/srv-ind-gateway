using myProjectStartCore.Data;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Models
{
    public class AppCompany : IDataUpdated
    {
        public AppCompany()
        {
            AppUser = new HashSet<AppUser>();
        }

        [CodeRequired]
        [CodeLabel("#COMPANYID")]
        [CodeMaxLength(10)]
        public string CompanyID { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#COMPANYDESCR")]
        [CodeMaxLength(100)]
        public string CompanyDescr { get; set; } = string.Empty;

        [CodeRequired]
        [CodeLabel("#ISENABLED")]
        public bool isEnabled { get; set; }

        [CodeLabel("#INSERTED")]
        public DateTime Inserted { get; set; }

        [CodeLabel("#INSERTEDBY")]
        public string InsertedBy { get; set; } = string.Empty;

        [CodeLabel("#MODIFIED")]
        public DateTime Modified { get; set; }

        [CodeLabel("#MODIFIEDBY")]
        public string ModifiedBy { get; set; } = string.Empty;

        // Navigation properties
        public virtual ICollection<AppUser> AppUser { get; set; }
    }
}
