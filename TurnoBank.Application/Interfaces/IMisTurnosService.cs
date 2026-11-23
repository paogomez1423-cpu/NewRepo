using TurnoBank.Application.Models;

namespace TurnoBank.Application.Interfaces;

public interface IMisTurnosService
{
    Task<List<MiTurnoDto>> ObtenerActivosAsync(int clienteId, CancellationToken ct = default);
    Task<List<HistorialItemDto>> ObtenerHistorialAsync(int clienteId, CancellationToken ct = default);
    Task<ResultadoOperacion> CancelarAsync(int clienteId, int turnoId, CancellationToken ct = default);
}