using Lab11_Zarate_Frodo.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Lab11_Zarate_Frodo.Api.Services;

public class TicketReportService(TicketeraContext context)
{
    public async Task GenerateDailyReport()
    {
        var totalTickets = await context.Tickets.CountAsync();

        Console.WriteLine(
            $"Reporte diario generado: {totalTickets} tickets registrados. Fecha: {DateTime.Now}");
    }
}
