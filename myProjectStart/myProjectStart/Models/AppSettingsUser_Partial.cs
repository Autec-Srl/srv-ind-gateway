using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using AppsCore;


namespace myProjectStart.Models
{
    [MetadataType(typeof(AppSettingsUser_Partial))]
    public partial class AppSettingsUser : IDataUpdated
    {

    }
    
    public class  AppSettingsUser_Partial
    {

	[CodeRequired]
	[CodeLabel("#USERSETTINGID")]
	[CodeMaxLength(50)]
	public string UserSettingID{ get; set; }

	[CodeRequired]
	[CodeLabel("#USERSETTINGDESCRIPTION")]
	[UIHint("CodeTextEditor")]
	[CodeMaxLength(500)]
	public string UserSettingDescription{ get; set; }

	[CodeRequired]
	[CodeLabel("#ISENABLED")] 
	public Boolean isEnabled{ get; set; }

	[CodeRequired]
	[CodeLabel("#ROWORDER")]
	public int rowOrder{ get; set; }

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