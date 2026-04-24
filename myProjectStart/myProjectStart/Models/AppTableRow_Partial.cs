using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using AppsCore;


namespace myProjectStart.Models
{
    [MetadataType(typeof(AppTableRow_Partial))]
    public partial class AppTableRow : IDataUpdated
    {

    }
    
    public class  AppTableRow_Partial
    {

	[CodeRequired]
	[CodeLabel("#TABLEROWID")]
	public int TableRowID{ get; set; }

	[CodeRequired]
	[CodeLabel("#TABLEID")]
	public int TableID{ get; set; }

	[CodeRequired]
	[CodeLabel("#TABLEROWVALUE")]
	[CodeMaxLength(50)]
	public string TableRowValue{ get; set; }

	[CodeRequired]
	[CodeLabel("#TABLEROWDESCR")]
	[UIHint("CodeTextEditor")]
	[CodeMaxLength(500)]
	public string TableRowDescr{ get; set; }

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