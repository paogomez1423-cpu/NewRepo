using Microsoft.EntityFrameworkCore;
using TurnoBank.Application.Interfaces;
using TurnoBank.Application.Models;
using TurnoBank.Domain.Enums;

namespace TurnoBank.Application.Services;

public class CatalogoService : ICatalogoService
{
    private readonly IAppDbContext _db;

    public CatalogoService(IAppDbContext db) => _db = db;

    public Task<List<SucursalDto>> ObtenerSucursalesAsync(CancellationToken ct = default) =>
        _db.Sucursales.AsNoTracking()
            .Where(s => s.Activa)
            .OrderBy(s => s.Nombre)
            .Select(s => new SucursalDto(s.Id, s.Nombre, s.Direccion))
            .ToListAsync(ct);

    public Task<SucursalDto?> ObtenerSucursalAsync(int id, CancellationToken ct = default) =>
        _db.Sucursales.AsNoTracking()
            .Where(s => s.Id == id && s.Activa)
            .Select(s => new SucursalDto(s.Id, s.Nombre, s.Direccion))
            .FirstOrDefaultAsync(ct);

    public Task<List<ServicioDto>> ObtenerServiciosAsync(int sucursalId, CancellationToken ct = default) =>
        _db.SucursalServicios.AsNoTracking()
            .Where(x => x.SucursalId == sucursalId && x.Activo && x.Servicio.Activo)
            .OrderBy(x => x.Servicio.Nombre)
            .Select(x => new ServicioDto(
                x.Servicio.Id, x.Servicio.Nombre, x.Servicio.Prefijo,
                x.Servicio.DuracionEstimadaMinutos))
            .ToListAsync(ct);

    public Task<ServicioDto?> ObtenerServicioAsync(int id, CancellationToken ct = default) =>
        _db.Servicios.AsNoTracking()
            .Where(s => s.Id == id && s.Activo)
            .Select(s => new ServicioDto(s.Id, s.Nombre, s.Prefijo, s.DuracionEstimadaMinutos))
            .FirstOrDefaultAsync(ct);

    public async Task<ResultadoTurno?> ObtenerComprobanteAsync(int turnoId, CancellationToken ct = default)
    {
        var t = await _db.Turnos.AsNoTracking()
            .Include(x => x.Sucursal)
            .Include(x => x.Servicio)
            .FirstOrDefaultAsync(x => x.Id == turnoId, ct);
        if (t is null) return null;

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

        return new ResultadoTurno
        {
            Exito = true,
            TurnoId = t.Id,
            Numero = t.Numero,
            Sucursal = t.Sucursal.Nombre,
            Servicio = t.Servicio.Nombre,
            Prioridad = t.Prioridad,
            FechaCreacion = t.FechaCreacion.ToLocalTime(),
            PersonasDelante = delante
        };
    }
}