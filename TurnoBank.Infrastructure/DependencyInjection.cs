using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TurnoBank.Application.Interfaces;
using TurnoBank.Infrastructure.Data;

namespace TurnoBank.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<TurnoBankDbContext>(o =>
            o.UseSqlServer(connectionString));
        services.AddScoped<IAppDbContext>(sp =>
            sp.GetRequiredService<TurnoBankDbContext>());
        return services;
    }
}