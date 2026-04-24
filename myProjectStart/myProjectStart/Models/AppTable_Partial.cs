using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using AppsCore;


namespace myProjectStart.Models
{
    [MetadataType(typeof(AppTable_Partial))]
    public partial class AppTable : IDataUpdated
    {

    }
    
    public class  AppTable_Partial
    {

	[CodeRequired]
	[CodeLabel("#TABLEID")]
	public int TableID{ get; set; }

	[CodeRequired]
	[CodeLabel("#TABLEDESCR")]
	[UIHint("CodeTextEditor")]
	[CodeMaxLength(200)]
	public string TableDescr{ get; set; }

	[CodeLabel("#TABLECODE")]
	[CodeMaxLength(20)]
	public string TableCode{ get; set; }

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