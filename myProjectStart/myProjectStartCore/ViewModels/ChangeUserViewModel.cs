using Microsoft.AspNetCore.Mvc.Rendering;

namespace myProjectStartCore.ViewModels
{
    public class ChangeUserViewModel
    {
        public string username { get; set; } = string.Empty;
        public SelectList Users { get; set; } = null!;
    }
}
