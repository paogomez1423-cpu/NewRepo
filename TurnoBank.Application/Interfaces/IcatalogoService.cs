using TurnoBank.Application.Models;

namespace TurnoBank.Application.Interfaces;

public interface ICatalogoService
{
    Task<List<SucursalDto>> ObtenerSucursalesAsync(CancellationToken ct = default);
    Task<SucursalDto?> ObtenerSucursalAsync(int id, CancellationToken ct = default);
    Task<List<ServicioDto>> ObtenerServiciosAsync(int sucursalId, CancellationToken ct = default);
    Task<ServicioDto?> ObtenerServicioAsync(int id, CancellationToken ct = default);
    Task<ResultadoTurno?> ObtenerComprobanteAsync(int turnoId, CancellationToken ct = default);
}