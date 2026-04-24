using System.Globalization;

namespace myProjectStartCore.AppsCore
{
    public static class CodeExtension
    {
        public static string Translate(this string MyString)
        {
            return CodeUtil.Translate(MyString, MySession.Current?.Language ?? "EN", true);
        }

        public static string ToStringApp(this DateTime? date)
        {
            if (date.HasValue)
            {
                return date.Value.ToString(MySession.Current?.DateFormat ?? "dd/MM/yyyy");
            }

            return string.Empty;
        }

        public static string ToStringApp(this DateTime date)
        {
            return date.ToString(MySession.Current?.DateFormat ?? "dd/MM/yyyy");
        }

        public static string ToStringTimeApp(this DateTime? date)
        {
            if (date.HasValue)
            {
                var format = (MySession.Current?.DateFormat ?? "dd/MM/yyyy") + " HH:mm:ss";
                return date.Value.ToString(format);
            }

            return string.Empty;
        }

        public static string ToStringApp(this decimal? num, int decimalDigits, bool group)
        {
            if (!num.HasValue)
                return string.Empty;

            return num.Value.ToStringApp(decimalDigits, group);
        }

        public static string ToStringApp(this decimal num, int decimalDigits, bool group)
        {
            var nfi = new NumberFormatInfo
            {
                NumberGroupSeparator = MySession.Current?.NumberGroupSeparator ?? ".",
                NumberDecimalSeparator = MySession.Current?.NumberDecimalSeparator ?? ",",
                NumberDecimalDigits = decimalDigits
            };

            if (group)
                return string.Format(nfi, $"{{0:N{decimalDigits}}}", num);

            return string.Format(nfi, $"{{0:F{decimalDigits}}}", num);
        }

        public static string ToStringDateTimeApp(this DateTime date)
        {
            return $"{date.ToStringApp()} {date.ToTimeStringApp()}";
        }

        public static string ToTimeStringApp(this DateTime date)
        {
            if (MySession.Current?.TimeAMPM == true)
            {
                return date.ToString("hh:mm tt", CultureInfo.CreateSpecificCulture("en"));
            }

            return date.ToString("HH.mm");
        }

        public static string ToTimeStringApp(this DateTime? date)
        {
            if (date.HasValue)
            {
                if (MySession.Current?.TimeAMPM == true)
                {
                    return date.Value.ToString("hh:mm tt", CultureInfo.CreateSpecificCulture("en"));
                }
                else
                {
                    return date.Value.ToString("HH.mm");
                }
            }

            return string.Empty;
        }
    }
}
