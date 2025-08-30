using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SOLID.Clases
{
    public class EmailSender : INotificationSender
    {

        public void Send(NotificationMessage message)
        {
            Console.WriteLine($"[Email] Para: {message.Recipient} - Mensaje: {message.Content}");
        }

    }
}
