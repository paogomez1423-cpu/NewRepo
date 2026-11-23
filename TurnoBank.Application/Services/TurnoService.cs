using Microsoft.EntityFrameworkCore;
using TurnoBank.Application.Interfaces;
using TurnoBank.Application.Models;
using TurnoBank.Domain.Entities;
using TurnoBank.Domain.Enums;

namespace TurnoBank.Application.Services;

public class TurnoService : ITurnoService
{
    private readonly IAppDbContext _db;

    public TurnoService(IAppDbContext db) => _db = db;

    public async Task<ResultadoTurno> SolicitarTurnoAsync(
        SolicitudTurno s, CancellationToken ct = default)
    {
        var sucursal = await _db.Sucursales.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == s.SucursalId && x.Activa, ct);
        if (sucursal is null)
            return ResultadoTurno.Error("La sucursal no está disponible.");

        var servicio = await _db.Servicios.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == s.ServicioId && x.Activo, ct);
        if (servicio is null)
            return ResultadoTurno.Error("El servicio no está disponible.");

        var ofrecido = await _db.SucursalServicios.AsNoTracking().AnyAsync(x =>
            x.SucursalId == s.SucursalId && x.ServicioId == s.ServicioId && x.Activo, ct);
        if (!ofrecido)
            return ResultadoTurno.Error("Esta sucursal no ofrece ese servicio.");

        var cedula = string.IsNullOrWhiteSpace(s.Cedula) ? null : s.Cedula.Trim();
        var telefono = string.IsNullOrWhiteSpace(s.Telefono) ? null : s.Telefono.Trim();
        var clienteId = s.ClienteId;

        var activos = new[] { EstadoTurno.EnEspera, EstadoTurno.Llamado, EstadoTurno.EnAtencion };
        var duplicado = await _db.Turnos.AsNoTracking().AnyAsync(t =>
            t.SucursalId == s.SucursalId && t.ServicioId == s.ServicioId
            && activos.Contains(t.Estado)
            && ((clienteId != null && t.ClienteId == clienteId)
                || (cedula != null && t.CedulaCliente == cedula)), ct);
        if (duplicado)
            return ResultadoTurno.Error("Ya tienes un turno activo para este servicio en esta sucursal.");

        var hoy = DateOnly.FromDateTime(DateTime.Now);

        for (var intento = 0; intento < 5; intento++)
        {
            await using var tx = await _db.BeginTransactionAsync(ct);
            try
            {
                var contador = await _db.ContadoresTurno.FirstOrDefaultAsync(c =>
                    c.SucursalId == s.SucursalId && c.ServicioId == s.ServicioId
                    && c.Fecha == hoy, ct);

                if (contador is null)
                {
                    contador = new ContadorTurno
                    {
                        SucursalId = s.SucursalId,
                        ServicioId = s.ServicioId,
                        Fecha = hoy,
                        UltimoConsecutivo = 0
                    };
                    _db.ContadoresTurno.Add(contador);
                }

                contador.UltimoConsecutivo++;

                var turno = new Turno
                {
                    Numero = $"{servicio.Prefijo}-{contador.UltimoConsecutivo:000}",
                    Consecutivo = contador.UltimoConsecutivo,
                    Fecha = hoy,
                    SucursalId = s.SucursalId,
                    ServicioId = s.ServicioId,
                    ClienteId = clienteId,
                    CedulaCliente = cedula,
                    TelefonoCliente = telefono,
                    Canal = s.Canal,
                    Prioridad = s.Prioridad,
                    Estado = EstadoTurno.EnEspera,
                    FechaCreacion = DateTime.UtcNow
                };
                _db.Turnos.Add(turno);
                await _db.SaveChangesAsync(ct);

                _db.HistorialTurnos.Add(new HistorialTurno
                {
                    TurnoId = turno.Id,
                    EstadoAnterior = null,
                    EstadoNuevo = EstadoTurno.EnEspera,
                    Detalle = $"Turno creado desde {s.Canal}"
                });
                await _db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);

                var delante = await _db.Turnos.AsNoTracking().CountAsync(t =>
                    t.SucursalId == s.SucursalId && t.ServicioId == s.ServicioId
                    && t.Fecha == hoy && t.Estado == EstadoTurno.EnEspera
                    && t.Id != turno.Id
                    && (t.Prioridad > turno.Prioridad
                        || (t.Prioridad == turno.Prioridad
                            && t.FechaCreacion < turno.FechaCreacion)), ct);

                return new ResultadoTurno
                {
                    Exito = true,
                    TurnoId = turno.Id,
                    Numero = turno.Numero,
                    Sucursal = sucursal.Nombre,
                    Servicio = servicio.Nombre,
                    Prioridad = turno.Prioridad,
                    FechaCreacion = turno.FechaCreacion.ToLocalTime(),
                    PersonasDelante = delante
                };
            }
            catch (DbUpdateException)
            {
                // Otro cliente tomó el mismo consecutivo: se deshace y se reintenta
                await tx.RollbackAsync(ct);
                _db.LimpiarCambios();
            }
        }

        return ResultadoTurno.Error("No fue posible generar el turno. Intenta de nuevo.");
    }
}
