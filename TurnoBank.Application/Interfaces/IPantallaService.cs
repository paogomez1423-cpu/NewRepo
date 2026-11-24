using TurnoBank.Application.Models;

namespace TurnoBank.Application.Interfaces;

public interface IPantallaService
{
    Task<PantallaDto?> ObtenerAsync(int sucursalId, CancellationToken ct = default);
}