using TurnoBank.Application.Interfaces;

namespace TurnoBank.Portal.Services;

public class CitaProcesadorHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<CitaProcesadorHostedService> _log;

    public CitaProcesadorHostedService(IServiceScopeFactory scopes, ILogger<CitaProcesadorHostedService> log)
    {
        _scopes = scopes;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopes.CreateScope();
                    var citas = scope.ServiceProvider.GetRequiredService<ICitaService>();
                    await citas.ProcesarAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "Error al procesar las citas.");
                }

                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            // La aplicación se está cerrando.
        }
    }
}