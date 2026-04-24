using System.ComponentModel;

namespace myProjectStartCore.AppsCore
{
    public class CodeLabelAttribute : DisplayNameAttribute
    {
        private readonly string _Name;

        public CodeLabelAttribute(string resourceKey)
        {
            _Name = resourceKey;
        }

        public override string DisplayName
        {
            get
            {
                return _Name.Translate();
            }
        }
    }
}
