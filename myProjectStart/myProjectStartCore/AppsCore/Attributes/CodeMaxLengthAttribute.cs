using System.ComponentModel.DataAnnotations;

namespace myProjectStartCore.AppsCore
{
    public class CodeMaxLengthAttribute : MaxLengthAttribute
    {
        public static string MyErrorMessage = "#MAX-ERROR";

        public CodeMaxLengthAttribute(int length)
            : base(length)
        {
        }

        public override string FormatErrorMessage(string name)
        {
            return string.Format(MyErrorMessage.Translate(), name, Length);
        }
    }
}
