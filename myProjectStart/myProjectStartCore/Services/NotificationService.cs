using Microsoft.AspNetCore.Mvc;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Services
{
    public interface INotificationService
    {
        void NotificationInformation(string message);
        void NotificationSuccess(string message);
        void NotificationWarning(string message);
        void NotificationError(string message);
    }

    public class NotificationService : INotificationService
    {
        private readonly Controller _controller;

        public NotificationService(Controller controller)
        {
            _controller = controller;
        }

        public void NotificationInformation(string message)
        {
            _controller.TempData["NotificationInfo"] = message;
        }

        public void NotificationSuccess(string message)
        {
            _controller.TempData["NotificationSuccess"] = message;
        }

        public void NotificationWarning(string message)
        {
            _controller.TempData["NotificationWarning"] = message;
        }

        public void NotificationError(string message)
        {
            _controller.TempData["NotificationError"] = message;
        }
    }
}
