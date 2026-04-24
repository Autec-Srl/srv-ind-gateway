using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using AppsCore;


namespace myProjectStart.Models
{
    [MetadataType(typeof(AppText_Partial))]
    public partial class AppText : IDataUpdated
    {

    }
    
    public class  AppText_Partial
    {

	[CodeRequired]
	[CodeLabel("#TEXTID")]
	[CodeMaxLength(50)]
	public string TextID{ get; set; }

	[CodeRequired]
	[CodeLabel("#LANGUAGEID")]
	[CodeMaxLength(2)]
	public string LanguageID{ get; set; }

	[CodeRequired]
	[CodeLabel("#TEXTDESCR")]
	[UIHint("CodeTextEditor")]
	[CodeMaxLength(4000)]
	public string TextDescr{ get; set; }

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