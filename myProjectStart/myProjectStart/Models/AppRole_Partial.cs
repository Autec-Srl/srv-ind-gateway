using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using AppsCore;


namespace myProjectStart.Models
{
    [MetadataType(typeof(AppRole_Partial))]
    public partial class AppRole : IDataUpdated
    {

    }
    
    public class  AppRole_Partial
    {

	[CodeRequired]
	[CodeLabel("#ROLEID")]
	[CodeMaxLength(10)]
	public string RoleID{ get; set; }

	[CodeRequired]
	[CodeLabel("#ROLEDESCR")]
	[CodeMaxLength(50)]
	public string RoleDescr{ get; set; }

	[CodeRequired]
	[CodeLabel("#ISENABLED")] 
	public Boolean isEnabled{ get; set; }

	[CodeLabel("#INSERTED")]
	public System.DateTime Inserted{ get; set; }

	[CodeLabel("#INSERTEDBY")]
	public string InsertedBy{ get; set; }

	[CodeLabel("#MODIFIED")]
	public System.DateTime Modified{ get; set; }

	[CodeLabel("#MODIFIEDBY")]
	public string ModifiedBy{ get; set; }

    
	}
}