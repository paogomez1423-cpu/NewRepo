using TurnoBank.Application.Models;

namespace TurnoBank.Application.Interfaces;

public interface ITurnoService
{
    Task<ResultadoTurno> SolicitarTurnoAsync(SolicitudTurno solicitud, CancellationToken ct = default);
}
