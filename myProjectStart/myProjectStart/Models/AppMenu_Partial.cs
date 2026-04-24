using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using AppsCore;


namespace myProjectStart.Models
{
    [MetadataType(typeof(AppMenu_Partial))]
    public partial class AppMenu : IDataUpdated
    {

    }

    public class AppMenu_Partial
    {

        [CodeRequired]
        [CodeLabel("#MENUID")]
        public int MenuID { get; set; }

        [CodeRequired]
        [CodeLabel("#MENUDESCR")]
        [CodeMaxLength(50)]
        public string MenuDescr { get; set; }

        [CodeRequired]
        [CodeLabel("#MENUPAGE")]
        [UIHint("CodeTextEditor")]
        [CodeMaxLength(200)]
        public string MenuPage { get; set; }

        [CodeRequired]
        [CodeLabel("#MENUCLASS")]
        [CodeMaxLength(50)]
        public string MenuClass { get; set; }

        [CodeRequired]
        [CodeLabel("#MENUORDER")]
        public int MenuOrder { get; set; }

        [CodeRequired]
        [CodeLabel("#ROLEID")]
        [CodeMaxLength(10)]
        public string RoleID { get; set; }

        [CodeLabel("#ISLINK")]
        public bool isLink { get; set; }

        [CodeLabel("#INSERTED")]
        public System.DateTime Inserted { get; set; }

        [CodeLabel("#INSERTEDBY")]
        public string InsertedBy { get; set; }

        [CodeLabel("#MODIFIED")]
        public System.DateTime Modified { get; set; }

        [CodeLabel("#MODIFIEDBY")]
        public string ModifiedBy { get; set; }


    }
}