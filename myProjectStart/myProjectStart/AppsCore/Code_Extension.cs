using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

namespace AppsCore
{
    public static class Code_Extension
    {
        public static String Translate(this string MyString)
        {
            return Code_util.Translate(MyString, mySession.Current.Language, true);
        }


        public static string ToStringApp(this DateTime? date)
        {
            if (date.HasValue)
            {
                return date.Value.ToString(mySession.Current.DateFormat);
            }

            return (string.Empty);
        }

        public static string ToStringApp(this DateTime date)
        {
            return date.ToString(mySession.Current.DateFormat);
        }

        public static string ToStringTimeApp(this DateTime? date)
        {
            if (date.HasValue)
            {
                var format = mySession.Current.DateFormat + " HH:mm:ss";
                return date.Value.ToString(format);
            }

            return (string.Empty);
        }

        public static string ToStringApp(this decimal? num, int decimalDigits, bool group)
        {
            if (!num.HasValue)
                return string.Empty;

            return num.Value.ToStringApp(decimalDigits, group);
        }

        public static string ToStringApp(this decimal num, int decimalDigits, bool group)
        {
            var nfi = new NumberFormatInfo { NumberGroupSeparator = mySession.Current.NumberGroupSeparator, NumberDecimalSeparator = mySession.Current.NumberDecimalSeparator, NumberDecimalDigits = decimalDigits };
            if (group)
                return string.Format(nfi, String.Format("{{0:N{0}}}", decimalDigits), num);

            return string.Format(nfi, String.Format("{{0:F{0}}}", decimalDigits), num);

        }

        public static string ToStringDateTimeApp(this DateTime date)
        {
            return $"{date.ToStringApp()} {date.ToTimeStringApp()}";
        }

        public static string ToTimeStringApp(this DateTime date)
        {

            if (mySession.Current.TimeAMPM)
            {   
                return date.ToString("hh:mm tt", CultureInfo.CreateSpecificCulture("en"));  
            }

            return date.ToString("HH.mm");

        }

        public static string ToTimeStringApp(this DateTime? date)
        {
            if (date.HasValue)
            {
                if (mySession.Current.TimeAMPM)
                {
                    return date.Value.ToString("hh:mm tt", CultureInfo.CreateSpecificCulture("en"));  
                }
                else
                {
                    return date.Value.ToString("HH.mm");
                }               
            }

            return (string.Empty);
        }
       

	  

    }


}