using TurnoBank.Application.Models;

namespace TurnoBank.Application.Interfaces;

public interface IVentanillaService
{
    Task<List<VentanillaDto>> ObtenerVentanillasAsync(int sucursalId, CancellationToken ct = default);
    Task<PanelVentanillaDto?> ObtenerPanelAsync(int ventanillaId, CancellationToken ct = default);
    Task<ResultadoOperacion> LlamarSiguienteAsync(int ventanillaId, CancellationToken ct = default);
    Task<ResultadoOperacion> VolverALlamarAsync(int ventanillaId, CancellationToken ct = default);
    Task<ResultadoOperacion> IniciarAtencionAsync(int ventanillaId, CancellationToken ct = default);
    Task<ResultadoOperacion> FinalizarAsync(int ventanillaId, CancellationToken ct = default);
    Task<ResultadoOperacion> MarcarAusenteAsync(int ventanillaId, CancellationToken ct = default);
}