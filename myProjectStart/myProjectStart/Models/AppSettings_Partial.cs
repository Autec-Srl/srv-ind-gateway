using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using AppsCore;


namespace myProjectStart.Models
{
    [MetadataType(typeof(AppSettings_Partial))]
    public partial class AppSettings : IDataUpdated
    {

    }
    
    public class  AppSettings_Partial
    {

	[CodeRequired]
	[CodeLabel("#SETTINGSID")]
	[CodeMaxLength(30)]
	public string SettingsID{ get; set; }

	[CodeRequired]
	[CodeLabel("#SETTINGSDESCR")]
	[CodeMaxLength(100)]
	public string SettingsDescr{ get; set; }

	[CodeRequired]
	[CodeLabel("#SETTINGSVALUE")]
	[UIHint("CodeTextEditor")]
	[CodeMaxLength(1000)]
	public string SettingsValue{ get; set; }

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