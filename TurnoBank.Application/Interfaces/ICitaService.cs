using TurnoBank.Application.Models;

namespace TurnoBank.Application.Interfaces;

public interface ICitaService
{
    Task<List<OpcionDto>> SucursalesAsync(CancellationToken ct = default);
    Task<List<OpcionDto>> ServiciosAsync(int sucursalId, CancellationToken ct = default);
    Task<List<DateTime>> HorariosDisponiblesAsync(int sucursalId, int servicioId, DateOnly fecha, CancellationToken ct = default);
    Task<ResultadoCita> ReservarAsync(int clienteId, int sucursalId, int servicioId, DateTime fechaHora, CancellationToken ct = default);
    Task<List<CitaDto>> MisCitasAsync(int clienteId, CancellationToken ct = default);
    Task<ResultadoCita> CancelarAsync(int clienteId, int citaId, CancellationToken ct = default);
    Task<int> ProcesarAsync(CancellationToken ct = default);
}