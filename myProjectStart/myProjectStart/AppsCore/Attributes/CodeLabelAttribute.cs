using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace AppsCore
{
    public class CodeLabelAttribute : DisplayNameAttribute
    {

        public CodeLabelAttribute(string resourceKey)
        {
            _Name = resourceKey;
        }
         
        private string _Name { get; set; }

        public override string DisplayName
        {
            get
            {
                return _Name.Translate();
            }
         
        }
    }
}