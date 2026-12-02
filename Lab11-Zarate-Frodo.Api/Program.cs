using Lab11_Zarate_Frodo.Application;
using Lab11_Zarate_Frodo.Infrastructure.Configuration;
using Lab11_Zarate_Frodo.Api.Services;
using Hangfire;
using Hangfire.PostgreSql;
using Lab11_Zarate_Frodo.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// La configuración local conserva las credenciales fuera del repositorio.
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHangfire(config =>
    config.UsePostgreSqlStorage(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfireServer();
builder.Services.AddTransient<NotificationService>();
builder.Services.AddScoped<TicketReportService>();

// Registrar MediatR y los handlers de Application
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(
        typeof(ApplicationAssemblyMarker).Assembly));

// Registrar PostgreSQL y los repositorios
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Preparar las tablas de esta práctica en una base de datos vacía.
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<TicketeraContext>()
        .Database.EnsureCreatedAsync();
}

var recurringJobManager = app.Services.GetRequiredService<IRecurringJobManager>();
recurringJobManager.AddOrUpdate<NotificationService>(
    "job-notificacion-diaria",
    service => service.SendNotification("usuario_diario"),
    Cron.Daily);
recurringJobManager.AddOrUpdate<TicketReportService>(
    "reporte-diario-tickets",
    service => service.GenerateDailyReport(),
    Cron.Daily);

// Documentación interactiva del laboratorio, también disponible en Render.
app.UseSwagger();
app.UseSwaggerUI();

// Middleware para dashboard de Hangfire
app.UseHangfireDashboard("/hangfire");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapGet("/", () => Results.Redirect("/swagger/index.html"))
    .ExcludeFromDescription();
app.MapControllers();

app.Run();
