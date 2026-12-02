using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Lab11_Zarate_Frodo.Domain.Repositories;
using Lab11_Zarate_Frodo.Infrastructure.Adapters;
using Lab11_Zarate_Frodo.Infrastructure.Context;

namespace Lab11_Zarate_Frodo.Infrastructure.Configuration;

public static class InfrastructureServicesExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "No se encontró DefaultConnection.");

        services.AddDbContext<TicketeraContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped(
            typeof(IGenericRepository<>),
            typeof(GenericRepository<>));

        return services;
    }
}
