using Microsoft.EntityFrameworkCore;
using TurnoBank.Application.Interfaces;
using TurnoBank.Application.Models;
using TurnoBank.Domain.Entities;

namespace TurnoBank.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IAppDbContext _db;

    public ClienteService(IAppDbContext db) => _db = db;

    public Task<bool> CedulaRegistradaAsync(string cedula, CancellationToken ct = default) =>
        _db.Clientes.AsNoTracking()
            .AnyAsync(c => c.Cedula == cedula && c.UsuarioId != null, ct);

    public async Task<ResultadoOperacion> CrearAsync(RegistroCliente r, CancellationToken ct = default)
    {
        if (await CedulaRegistradaAsync(r.Cedula, ct))
            return ResultadoOperacion.Error("Esta cédula ya tiene una cuenta.");

        _db.Clientes.Add(new Cliente
        {
            UsuarioId = r.UsuarioId,
            Nombre = r.Nombre,
            Cedula = r.Cedula,
            Telefono = string.IsNullOrWhiteSpace(r.Telefono) ? null : r.Telefono.Trim(),
            Email = r.Email
        });

        try
        {
            await _db.SaveChangesAsync(ct);
            return ResultadoOperacion.Ok("Cuenta creada.");
        }
        catch (DbUpdateException)
        {
            _db.LimpiarCambios();
            return ResultadoOperacion.Error("No fue posible crear el perfil del cliente.");
        }
    }

    public Task<ClienteDto?> ObtenerPorUsuarioAsync(string usuarioId, CancellationToken ct = default) =>
        _db.Clientes.AsNoTracking()
            .Where(c => c.UsuarioId == usuarioId)
            .Select(c => new ClienteDto(c.Id, c.Nombre, c.Cedula, c.Telefono, c.Email, c.EsPreferencial))
            .FirstOrDefaultAsync(ct);
}