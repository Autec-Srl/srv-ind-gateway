using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using AppsCore;


namespace myProjectStart.Models
{
    [MetadataType(typeof(AppUserSettings_Partial))]
    public partial class AppUserSettings : IDataUpdated
    {

    }
    
    public class  AppUserSettings_Partial
    {

	[CodeRequired]
	[CodeLabel("#SETTINGSUSERID")]
	public int SettingsUserID{ get; set; }

	[CodeRequired]
	[CodeLabel("#USERID")]
	[CodeMaxLength(50)]
	public string UserID{ get; set; }

	[CodeRequired]
	[CodeLabel("#USERSETTINGID")]
	[CodeMaxLength(50)]
	public string UserSettingID{ get; set; }

	[CodeRequired]
	[CodeLabel("#USERSETTINGVALUE")]
	[UIHint("CodeTextEditor")]
	[CodeMaxLength(1000)]
	public string UserSettingValue{ get; set; }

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