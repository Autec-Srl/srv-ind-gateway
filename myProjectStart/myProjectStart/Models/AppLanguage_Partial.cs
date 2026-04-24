using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using AppsCore;


namespace myProjectStart.Models
{
    [MetadataType(typeof(AppLanguage_Partial))]
    public partial class AppLanguage : IDataUpdated
    {

    }
    
    public class  AppLanguage_Partial
    {

	[CodeRequired]
	[CodeLabel("#LANGUAGEID")]
	[CodeMaxLength(2)]
	public string LanguageID{ get; set; }

	[CodeRequired]
	[CodeLabel("#LANGUAGEDESCR")]
	[CodeMaxLength(50)]
	public string LanguageDescr{ get; set; }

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