using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using AppsCore;


namespace myProjectStart.Models
{
    [MetadataType(typeof(App_Partial))]
    public partial class App : IDataUpdated
    {

    }
    
    public class  App_Partial
    {

	[CodeRequired]
	[CodeLabel("#APPID")]
	[CodeMaxLength(50)]
	public string AppID{ get; set; }

	[CodeRequired]
	[CodeLabel("#APPNAME")]
	[CodeMaxLength(100)]
	public string AppName{ get; set; }

	[CodeRequired]
	[CodeLabel("#APPDATAPATH")]
	[UIHint("CodeTextEditor")]
	[CodeMaxLength(300)]
	public string AppDataPath{ get; set; }

	[CodeRequired]
	[CodeLabel("#APPENVIRONMENT")]
	[CodeMaxLength(5)]
	public string AppEnvironment{ get; set; }

	[CodeLabel("#USERNAMEJOB")]
	[CodeMaxLength(50)]
	public string UsernameJob{ get; set; }

	[CodeLabel("#EMAILFROM")]
	[UIHint("CodeTextEditor")]
	[CodeMaxLength(200)]
	public string EmailFrom{ get; set; }

	[CodeLabel("#EMAILALERT")]
	[UIHint("CodeTextEditor")]
	[CodeMaxLength(200)]
	public string EmailAlert{ get; set; }

	[CodeLabel("#SMTPSERVER")]
	[CodeMaxLength(50)]
	public string SmtpServer{ get; set; }

	[CodeLabel("#SMTPPORT")]
	public Nullable<int> SmtpPort{ get; set; }

	[CodeLabel("#SMTPUSERNAME")]
	[CodeMaxLength(50)]
	public string SmtpUsername{ get; set; }

	[CodeLabel("#SMTPPASSWORD")]
	[CodeMaxLength(50)]
	public string SmtpPassword{ get; set; }

	[CodeLabel("#EMAILTEMPLATE")]
	[UIHint("CodeTextEditor")]
	public string EmailTemplate{ get; set; }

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