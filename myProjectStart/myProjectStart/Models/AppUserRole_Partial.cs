using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using AppsCore;


namespace myProjectStart.Models
{
    [MetadataType(typeof(AppUserRole_Partial))]
    public partial class AppUserRole : IDataUpdated
    {

    }
    
    public class  AppUserRole_Partial
    {

	[CodeRequired]
	[CodeLabel("#USERROLEASSIGNEDID")]
	public int UserRoleAssignedID{ get; set; }

	[CodeRequired]
	[CodeLabel("#USERID")]
	[CodeMaxLength(50)]
	public string UserID{ get; set; }

	[CodeRequired]
	[CodeLabel("#ROLEID")]
	[CodeMaxLength(10)]
	public string RoleID{ get; set; }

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