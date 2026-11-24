using Microsoft.EntityFrameworkCore;
using TurnoBank.Application.Interfaces;
using TurnoBank.Application.Models;
using TurnoBank.Domain.Enums;

namespace TurnoBank.Application.Services;

public class PantallaService : IPantallaService
{
    private readonly IAppDbContext _db;

    public PantallaService(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<PantallaDto?> ObtenerAsync(int sucursalId, CancellationToken ct = default)
    {
        var sucursal = await _db.Sucursales.AsNoTracking()
            .Where(s => s.Id == sucursalId)
            .Select(s => s.Nombre)
            .FirstOrDefaultAsync(ct);
        if (sucursal == null) return null;

        // Solo turnos recientes, para ignorar restos de pruebas de días anteriores.
        var desde = DateTime.UtcNow.AddHours(-16);

        var llamados = await _db.Turnos.AsNoTracking()
            .Where(t => t.SucursalId == sucursalId
                     && (t.Estado == EstadoTurno.Llamado || t.Estado == EstadoTurno.EnAtencion)
                     && t.FechaLlamado != null && t.FechaLlamado >= desde)
            .OrderByDescending(t => t.FechaLlamado)
            .Take(6)
            .Select(t => new LlamadoDto
            {
                Numero = t.Numero,
                Ventanilla = t.Ventanilla == null ? "" : t.Ventanilla.Nombre,
                Servicio = t.Servicio.Nombre,
                Estado = t.Estado == EstadoTurno.Llamado ? "Llamando" : "En atención",
                Llamados = t.CantidadLlamados
            })
            .ToListAsync(ct);

        var espera = _db.Turnos.AsNoTracking()
            .Where(t => t.SucursalId == sucursalId
                     && t.Estado == EstadoTurno.EnEspera
                     && t.FechaCreacion >= desde);

        var siguientes = await espera
            .OrderByDescending(t => t.Prioridad)
            .ThenBy(t => t.FechaCreacion)
            .Take(8)
            .Select(t => t.Numero)
            .ToListAsync(ct);

        var total = await espera.CountAsync(ct);

        return new PantallaDto
        {
            Sucursal = sucursal,
            Llamados = llamados,
            Siguientes = siguientes,
            TotalEnEspera = total
        };
    }
}