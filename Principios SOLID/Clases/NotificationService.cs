using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SOLID.Clases
{
    public class NotificationService
    {

        private readonly INotificationSender _sender;

        public NotificationService(INotificationSender sender)
        {
            _sender = sender;
        }

        public void Notify(NotificationMessage message)
        {
            _sender.Send(message);
        }
    }
}
