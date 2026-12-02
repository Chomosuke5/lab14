using Hangfire;
using Microsoft.AspNetCore.Mvc;
using Lab11_Zarate_Frodo.Api.Services;

namespace Lab11_Zarate_Frodo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly IBackgroundJobClient _backgroundJobClient;

    public NotificationsController(IBackgroundJobClient backgroundJobClient)
    {
        _backgroundJobClient = backgroundJobClient;
    }

    [HttpPost("fire-and-forget")]
    public IActionResult Enqueue()
    {
        var jobId = _backgroundJobClient.Enqueue<NotificationService>(
            service => service.SendNotification("usuario1"));

        return Accepted(new { Message = "Notificación encolada", JobId = jobId });
    }

    [HttpPost("delayed")]
    public IActionResult Schedule()
    {
        var jobId = _backgroundJobClient.Schedule<NotificationService>(
            service => service.SendNotification("usuario2"),
            TimeSpan.FromMinutes(10));

        return Accepted(new { Message = "Notificación programada para dentro de 10 minutos", JobId = jobId });
    }

    [HttpPost("retry-test")]
    public IActionResult EnqueueRetryTest()
    {
        var jobId = _backgroundJobClient.Enqueue<NotificationService>(
            service => service.SendFailingNotification("usuario_error"));

        return Accepted(new
        {
            Message = "Job de prueba encolado; Hangfire realizará hasta 3 reintentos automáticos.",
            JobId = jobId
        });
    }
}
