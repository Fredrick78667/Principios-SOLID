// See https://aka.ms/new-console-template for more information
using Principios_SOLID.Clases;

Console.WriteLine("Hello, World!");

static void Main(string[] args)
{
    // Crear el mensaje
    var message = new NotificationMessage
    {
        Recipient = "freddy@example.com",
        Content = "¡Hola Freddy! Tu sistema SOLID está funcionando correctamente."
    };

    // Seleccionar el canal de envío (Email o SMS)
    INotificationSender sender = new EmailSender(); // Puedes cambiar por new SmsSender()

    // Crear el servicio de notificación
    var service = new NotificationService(sender);

    // Enviar la notificación
    service.Notify(message);
}

