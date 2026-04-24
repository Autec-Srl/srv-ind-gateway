using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using AppsCore;

namespace myProjectStart.Services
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
        private Controller _controller;


        public NotificationService(Controller controller)
        {
            _controller = controller;
        }

        public void NotificationInformation(string message)
        {
            _controller.TempData["NotificationInformation"] = message.Translate();
        }

        public void NotificationSuccess(string message)
        {
            _controller.TempData["NotificationSuccess"] = message.Translate();
        }

        public void NotificationWarning(string message)
        {
            _controller.TempData["NotificationWarning"] = message.Translate();
        }

        public void NotificationError(string message)
        {
            _controller.TempData["NotificationError"] = message.Translate();
        }
    }
}
