using Microsoft.Extensions.DependencyInjection;
using TurnoBank.Application.Interfaces;
using TurnoBank.Application.Services;

namespace TurnoBank.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITurnoService, TurnoService>();
        services.AddScoped<ICatalogoService, CatalogoService>();
        services.AddScoped<IVentanillaService, VentanillaService>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IMisTurnosService, MisTurnosService>();
        services.AddScoped<ICitaService, CitaService>();
        services.AddScoped<IPantallaService, PantallaService>();
        return services;
    }
}
