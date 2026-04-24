using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using AppsCore;


namespace myProjectStart.Models
{
    [MetadataType(typeof(AppMenuDetail_Partial))]
    public partial class AppMenuDetail : IDataUpdated
    {

    }
    
    public class  AppMenuDetail_Partial
    {

	[CodeRequired]
	[CodeLabel("#SUBMENUID")]
	public int SubMenuID{ get; set; }

	[CodeRequired]
	[CodeLabel("#MENUID")]
	public int MenuID{ get; set; }

	[CodeRequired]
	[CodeLabel("#SUBMENUDESCR")]
	[CodeMaxLength(50)]
	public string SubMenuDescr{ get; set; }

	[CodeRequired]
	[CodeLabel("#SUBMENUPAGE")]
	[UIHint("CodeTextEditor")]
	[CodeMaxLength(200)]
	public string SubMenuPage{ get; set; }

	[CodeRequired]
	[CodeLabel("#SUBMENUCLASS")]
	[CodeMaxLength(50)]
	public string SubMenuClass{ get; set; }

	[CodeRequired]
	[CodeLabel("#SUBMENUORDER")]
	public int SubMenuOrder{ get; set; }

	[CodeRequired]
	[CodeLabel("#SHOWMENULINE")]	
	public Boolean ShowMenuLine{ get; set; }

	[CodeRequired]
	[CodeLabel("#ROLEID")]
	[CodeMaxLength(10)]
	public string RoleID{ get; set; }

	[CodeLabel("#ISLINK")]
	public bool isLink{ get; set; }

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