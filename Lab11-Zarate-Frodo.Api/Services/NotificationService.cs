using Hangfire;

namespace Lab11_Zarate_Frodo.Api.Services;

public class NotificationService
{
    public void SendNotification(string user)
    {
        Console.WriteLine($"Notificación enviada a {user} en {DateTime.Now}");
    }

    [AutomaticRetry(Attempts = 3, OnAttemptsExceeded = AttemptsExceededAction.Fail)]
    public void SendFailingNotification(string user)
    {
        Console.WriteLine($"Intento de notificación para {user} en {DateTime.Now}");
        throw new InvalidOperationException("Error simulado para comprobar los reintentos de Hangfire.");
    }
}
