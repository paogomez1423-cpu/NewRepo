using Microsoft.EntityFrameworkCore;
using TurnoBank.Application.Interfaces;
using TurnoBank.Application.Models;
using TurnoBank.Domain.Entities;
using TurnoBank.Domain.Enums;

namespace TurnoBank.Application.Services;

public class MisTurnosService : IMisTurnosService
{
    private readonly IAppDbContext _db;

    public MisTurnosService(IAppDbContext db) => _db = db;

    public async Task<List<MiTurnoDto>> ObtenerActivosAsync(int clienteId, CancellationToken ct = default)
    {
        var activos = await _db.Turnos.AsNoTracking()
            .Include(t => t.Sucursal).Include(t => t.Servicio).Include(t => t.Ventanilla)
            .Where(t => t.ClienteId == clienteId
                && (t.Estado == EstadoTurno.EnEspera
                    || t.Estado == EstadoTurno.Llamado
                    || t.Estado == EstadoTurno.EnAtencion))
            .OrderBy(t => t.FechaCreacion)
            .ToListAsync(ct);

        var lista = new List<MiTurnoDto>();
        foreach (var t in activos)
        {
            var delante = 0;
            if (t.Estado == EstadoTurno.EnEspera)
            {
                delante = await _db.Turnos.AsNoTracking().CountAsync(o =>
                    o.SucursalId == t.SucursalId && o.ServicioId == t.ServicioId
                    && o.Fecha == t.Fecha && o.Estado == EstadoTurno.EnEspera
                    && o.Id != t.Id
                    && (o.Prioridad > t.Prioridad
                        || (o.Prioridad == t.Prioridad && o.FechaCreacion < t.FechaCreacion)), ct);
            }

            lista.Add(new MiTurnoDto(
                t.Id, t.Numero, t.Sucursal.Nombre, t.Servicio.Nombre,
                t.Estado, t.Prioridad, t.FechaCreacion.ToLocalTime(),
                delante, t.Ventanilla?.Nombre));
        }
        return lista;
    }

    public Task<List<HistorialItemDto>> ObtenerHistorialAsync(int clienteId, CancellationToken ct = default) =>
        _db.Turnos.AsNoTracking()
            .Where(t => t.ClienteId == clienteId)
            .OrderByDescending(t => t.FechaCreacion)
            .Take(50)
            .Select(t => new HistorialItemDto(
                t.Numero, t.Sucursal.Nombre, t.Servicio.Nombre, t.Estado, t.FechaCreacion))
            .ToListAsync(ct);

    public async Task<ResultadoOperacion> CancelarAsync(int clienteId, int turnoId, CancellationToken ct = default)
    {
        var t = await _db.Turnos.FirstOrDefaultAsync(x => x.Id == turnoId && x.ClienteId == clienteId, ct);
        if (t is null)
            return ResultadoOperacion.Error("No se encontró el turno.");
        if (t.Estado != EstadoTurno.EnEspera)
            return ResultadoOperacion.Error("Solo se puede cancelar un turno que aún está en espera.");

        t.Estado = EstadoTurno.Cancelado;
        t.FechaFin = DateTime.UtcNow;
        _db.HistorialTurnos.Add(new HistorialTurno
        {
            TurnoId = t.Id,
            EstadoAnterior = EstadoTurno.EnEspera,
            EstadoNuevo = EstadoTurno.Cancelado,
            Detalle = "Cancelado por el cliente desde el portal"
        });

        try
        {
            await _db.SaveChangesAsync(ct);
            return ResultadoOperacion.Ok($"Turno {t.Numero} cancelado.");
        }
        catch (DbUpdateConcurrencyException)
        {
            _db.LimpiarCambios();
            return ResultadoOperacion.Error("El turno ya fue llamado y no se puede cancelar.");
        }
    }
}