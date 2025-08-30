using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios_SOLID.Clases
{
    public class SmsSender : INotificationSender
    {
        public void Send(NotificationMessage message)
        {
            Console.WriteLine($"[SMS] Para: {message.Recipient} - Mensaje: {message.Content}");
            {
            }
        }
    }
}