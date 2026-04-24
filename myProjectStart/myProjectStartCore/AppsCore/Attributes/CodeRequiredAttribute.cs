using System.ComponentModel.DataAnnotations;

namespace myProjectStartCore.AppsCore
{
    public class CodeRequiredAttribute : RequiredAttribute
    {
        public override string FormatErrorMessage(string name)
        {
            return "#MANDATORY-FIELD".Translate();
        }
    }
}
