using TurnoBank.Application.Models;

namespace TurnoBank.Application.Interfaces;

public interface IClienteService
{
    Task<bool> CedulaRegistradaAsync(string cedula, CancellationToken ct = default);
    Task<ResultadoOperacion> CrearAsync(RegistroCliente registro, CancellationToken ct = default);
    Task<ClienteDto?> ObtenerPorUsuarioAsync(string usuarioId, CancellationToken ct = default);
}