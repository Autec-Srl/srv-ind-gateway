using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Filters;

namespace AppsCore
{
    public class CodeMaxLengthAttribute : MaxLengthAttribute
    {

        public static String MyErrorMessage = "#MAX-ERROR";//{0} and {1}

        public CodeMaxLengthAttribute(int length)
            : base(length)
        {
            new MaxLengthAttribute(length);
        }

        public override string FormatErrorMessage(string name)
        {
            var s1 = MyErrorMessage.Translate();

            return string.Format(s1, name, Length); 
        }
    }
}