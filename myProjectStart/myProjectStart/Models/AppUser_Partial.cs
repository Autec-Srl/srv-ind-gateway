using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using AppsCore;


namespace myProjectStart.Models
{
    [MetadataType(typeof(AppUser_Partial))]
    public partial class AppUser : IDataUpdated
    {

    }
    
    public class  AppUser_Partial
    {

	[CodeRequired]
	[CodeLabel("#USERID")]
	[CodeMaxLength(50)]
	public string UserID{ get; set; }

	[CodeRequired]
	[CodeLabel("#FIRSTNAME")]
	[CodeMaxLength(100)]
	public string Firstname{ get; set; }

	[CodeRequired]
	[CodeLabel("#SURNAME")]
	[CodeMaxLength(100)]
	public string Surname{ get; set; }

	[CodeRequired]
	[CodeLabel("#COMPLETENAME")]
	[UIHint("CodeTextEditor")]
	[CodeMaxLength(200)]
	public string CompleteName{ get; set; }

	[CodeLabel("#EMAIL")]
	[UIHint("CodeTextEditor")]
	[CodeMaxLength(300)]
	public string Email{ get; set; }

	[CodeRequired]
	[CodeLabel("#COMPANYID")]
	[CodeMaxLength(10)]
	public string CompanyID{ get; set; }

	[CodeRequired]
	[CodeLabel("#LANGUAGE")]
	[CodeMaxLength(5)]
	public string Language{ get; set; }

	[CodeRequired]
	[CodeLabel("#DATEFORMAT")]
	[CodeMaxLength(12)]
	public string DateFormat{ get; set; }

	[CodeRequired]
	[CodeLabel("#TIMEAMPM")]
	public Boolean TimeAMPM{ get; set; }

	[CodeRequired]
	[CodeLabel("#NUMBERDECIMALSEPARATOR")]
	[CodeMaxLength(5)]
	public string NumberDecimalSeparator{ get; set; }

	[CodeRequired]
	[CodeLabel("#NUMBERGROUPSEPARATOR")]
	[CodeMaxLength(5)]
	public string NumberGroupSeparator{ get; set; }

	[CodeLabel("#PASSWORDEXTERNAL")]
	[CodeMaxLength(100)]
	public string PasswordExternal{ get; set; }

	[CodeLabel("#LASTACCESS")]
	[UIHint("CodeDatePicker")]
	public Nullable<System.DateTime> LastAccess{ get; set; }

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