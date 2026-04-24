using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AppsCore
{
    public class CodeRequiredAttribute : RequiredAttribute
    {
        public CodeRequiredAttribute()
        {
            this.ErrorMessage = "#MANDATORY-FIELD".Translate();
        }
    }
}