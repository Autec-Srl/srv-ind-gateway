using myProjectStartCore.Models;

namespace myProjectStartCore.ViewModels
{
    public class AppEditViewModel
    {
        public App App { get; set; } = new App();
        public bool Reload { get; set; }
    }
}
