using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using AppsCore;


namespace myProjectStart.Models
{
    [MetadataType(typeof(AppEmail_Partial))]
    public partial class AppEmail : IDataUpdated
    {

    }
    
    public class  AppEmail_Partial
    {

	[CodeRequired]
	[CodeLabel("#EMAILID")]
	public int EmailID{ get; set; }

	[CodeRequired]
	[CodeLabel("#EMAILFROM")]
	[UIHint("CodeTextEditor")]
	[CodeMaxLength(300)]
	public string EmailFrom{ get; set; }

	[CodeRequired]
	[CodeLabel("#EMAILFROMNAME")]
	[UIHint("CodeTextEditor")]
	[CodeMaxLength(300)]
	public string EmailFromName{ get; set; }

	[CodeRequired]
	[CodeLabel("#EMAILFROMTO")]
	[UIHint("CodeTextEditor")]
	public string EmailFromTo{ get; set; }

	[CodeLabel("#EMAILFROMCC")]
	[UIHint("CodeTextEditor")]
	public string EmailFromCC{ get; set; }

	[CodeLabel("#EMAILFROMCCN")]
	[UIHint("CodeTextEditor")]
	public string EmailFromCCN{ get; set; }

	[CodeRequired]
	[CodeLabel("#EMAILSUBJECT")]
	[UIHint("CodeTextEditor")]
	[CodeMaxLength(500)]
	public string EmailSubject{ get; set; }

	[CodeRequired]
	[CodeLabel("#EMAILBODY")]
	[UIHint("CodeTextEditor")]
	public string EmailBody{ get; set; }

	[CodeRequired]
	[CodeLabel("#EMAILSENT")]
	public Boolean EmailSent{ get; set; }

	[CodeLabel("#EMAILSENTTIME")]
	[UIHint("CodeDatePicker")]
	public Nullable<System.DateTime> EmailSentTime{ get; set; }

	[CodeLabel("#EMAILERRORS")]
	[UIHint("CodeTextEditor")]
	public string EmailErrors{ get; set; }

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