using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using AppsCore;


namespace myProjectStart.Models
{
    [MetadataType(typeof(AppEmailAttachment_Partial))]
    public partial class AppEmailAttachment : IDataUpdated
    {

    }
    
    public class  AppEmailAttachment_Partial
    {

	[CodeRequired]
	[CodeLabel("#ATTACHMENTID")]
	public int AttachmentID{ get; set; }

	[CodeRequired]
	[CodeLabel("#EMAILID")]
	public int EmailID{ get; set; }

	[CodeRequired]
	[CodeLabel("#ATTACHMENTNAME")]
	[CodeMaxLength(100)]
	public string AttachmentName{ get; set; }

	[CodeRequired]
	[CodeLabel("#ATTACHMENTPATH")]
	[UIHint("CodeTextEditor")]
	[CodeMaxLength(500)]
	public string AttachmentPath{ get; set; }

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