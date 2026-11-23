using Microsoft.EntityFrameworkCore;
using TurnoBank.Application.Interfaces;
using TurnoBank.Application.Models;
using TurnoBank.Domain.Entities;
using TurnoBank.Domain.Enums;

namespace TurnoBank.Application.Services;

public class VentanillaService : IVentanillaService
{
    private readonly IAppDbContext _db;

    public VentanillaService(IAppDbContext db) => _db = db;

    private static DateOnly Hoy => DateOnly.FromDateTime(DateTime.Now);

    public Task<List<VentanillaDto>> ObtenerVentanillasAsync(int sucursalId, CancellationToken ct = default) =>
        _db.Ventanillas.AsNoTracking()
            .Where(v => v.SucursalId == sucursalId && v.Activa)
            .OrderBy(v => v.Nombre)
            .Select(v => new VentanillaDto(v.Id, v.Nombre))
            .ToListAsync(ct);

    public async Task<PanelVentanillaDto?> ObtenerPanelAsync(int ventanillaId, CancellationToken ct = default)
    {
        var v = await _db.Ventanillas.AsNoTracking().Include(x => x.Sucursal)
            .FirstOrDefaultAsync(x => x.Id == ventanillaId && x.Activa, ct);
        if (v is null) return null;

        var empleado = await ObtenerEmpleadoAsync(ventanillaId, ct);
        var servicios = await ObtenerServiciosIdsAsync(ventanillaId, ct);
        var hoy = Hoy;

        var actual = await _db.Turnos.AsNoTracking().Include(t => t.Servicio)
            .Where(t => t.VentanillaId == ventanillaId
                && (t.Estado == EstadoTurno.Llamado || t.Estado == EstadoTurno.EnAtencion))
            .FirstOrDefaultAsync(ct);

        var enEspera = _db.Turnos.AsNoTracking().Where(t =>
            t.Estado == EstadoTurno.EnEspera && t.Fecha == hoy
            && t.SucursalId == v.SucursalId && t.VentanillaId == null
            && servicios.Contains(t.ServicioId));

        var total = await enEspera.CountAsync(ct);
        var proximos = await enEspera
            .OrderByDescending(t => t.Prioridad)
            .ThenBy(t => t.FechaCreacion).ThenBy(t => t.Id)
            .Take(5)
            .Select(t => new TurnoEsperaDto(t.Numero, t.Servicio.Nombre, t.Prioridad, t.FechaCreacion))
            .ToListAsync(ct);

        return new PanelVentanillaDto
        {
            VentanillaId = v.Id,
            SucursalId = v.SucursalId,
            Ventanilla = v.Nombre,
            Sucursal = v.Sucursal.Nombre,
            Empleado = empleado?.Nombre,
            EmpleadoDisponible = empleado is not null && empleado.Activo && empleado.Disponible,
            TurnoActual = actual is null ? null : new TurnoEnCursoDto(
                actual.Id, actual.Numero, actual.Servicio.Nombre,
                actual.Estado, actual.Prioridad, actual.CantidadLlamados),
            TotalEnEspera = total,
            Proximos = proximos
        };
    }

    public async Task<ResultadoOperacion> LlamarSiguienteAsync(int ventanillaId, CancellationToken ct = default)
    {
        var v = await _db.Ventanillas.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == ventanillaId && x.Activa, ct);
        if (v is null) return ResultadoOperacion.Error("La ventanilla no está disponible.");

        var empleado = await ObtenerEmpleadoAsync(ventanillaId, ct);
        if (empleado is null || !empleado.Activo || !empleado.Disponible)
            return ResultadoOperacion.Error("La ventanilla no tiene un empleado disponible.");

        var enCurso = await _db.Turnos.AsNoTracking().AnyAsync(t =>
            t.VentanillaId == ventanillaId
            && (t.Estado == EstadoTurno.Llamado || t.Estado == EstadoTurno.EnAtencion), ct);
        if (enCurso)
            return ResultadoOperacion.Error("Finalice o marque como ausente el turno actual antes de llamar al siguiente.");

        var servicios = await ObtenerServiciosIdsAsync(ventanillaId, ct);
        if (servicios.Count == 0)
            return ResultadoOperacion.Error("La ventanilla no tiene servicios asignados.");

        var hoy = Hoy;

        for (var intento = 0; intento < 5; intento++)
        {
            var candidato = await _db.Turnos
                .Where(t => t.Estado == EstadoTurno.EnEspera && t.Fecha == hoy
                    && t.SucursalId == v.SucursalId && t.VentanillaId == null
                    && servicios.Contains(t.ServicioId))
                .OrderByDescending(t => t.Prioridad)
                .ThenBy(t => t.FechaCreacion).ThenBy(t => t.Id)
                .FirstOrDefaultAsync(ct);

            if (candidato is null)
                return ResultadoOperacion.Error("No hay turnos en espera para esta ventanilla.");

            candidato.Estado = EstadoTurno.Llamado;
            candidato.VentanillaId = ventanillaId;
            candidato.EmpleadoId = empleado.Id;
            candidato.FechaLlamado = DateTime.UtcNow;
            candidato.CantidadLlamados = 1;
            Registrar(candidato, EstadoTurno.EnEspera, $"Llamado desde {v.Nombre}");

            try
            {
                await _db.SaveChangesAsync(ct);
                return ResultadoOperacion.Ok($"Turno {candidato.Numero} llamado.");
            }
            catch (DbUpdateConcurrencyException)
            {
                // Otra ventanilla tomó ese turno primero: se descarta y se elige el siguiente
                _db.LimpiarCambios();
            }
        }

        return ResultadoOperacion.Error("No fue posible asignar el turno. Intente de nuevo.");
    }

    public async Task<ResultadoOperacion> VolverALlamarAsync(int ventanillaId, CancellationToken ct = default)
    {
        var t = await ObtenerActualAsync(ventanillaId, ct);
        if (t is null || t.Estado != EstadoTurno.Llamado)
            return ResultadoOperacion.Error("No hay un turno llamado para repetir.");

        var max = await ObtenerEnteroAsync("MaxLlamadosAusencia", 2, ct);
        if (t.CantidadLlamados >= max)
            return ResultadoOperacion.Error($"Ya se llamó {t.CantidadLlamados} veces. Marque al cliente como ausente.");

        var faltan = SegundosRestantes(t, await ObtenerEnteroAsync("MinutosEntreLlamados", 2, ct));
        if (faltan > 0)
            return ResultadoOperacion.Error($"Espere {faltan} segundos para volver a llamar.");

        t.CantidadLlamados++;
        t.FechaLlamado = DateTime.UtcNow;
        Registrar(t, t.Estado, $"Llamado {t.CantidadLlamados}");
        return await GuardarAsync($"Turno {t.Numero} llamado de nuevo ({t.CantidadLlamados}).", ct);
    }

    public async Task<ResultadoOperacion> MarcarAusenteAsync(int ventanillaId, CancellationToken ct = default)
    {
        var t = await ObtenerActualAsync(ventanillaId, ct);
        if (t is null || t.Estado != EstadoTurno.Llamado)
            return ResultadoOperacion.Error("No hay un turno llamado.");

        var max = await ObtenerEnteroAsync("MaxLlamadosAusencia", 2, ct);
        if (t.CantidadLlamados < max)
            return ResultadoOperacion.Error($"Debe llamar al cliente {max} veces antes de marcarlo ausente.");

        var faltan = SegundosRestantes(t, await ObtenerEnteroAsync("MinutosEntreLlamados", 2, ct));
        if (faltan > 0)
            return ResultadoOperacion.Error($"Espere {faltan} segundos antes de marcarlo ausente.");

        var anterior = t.Estado;
        t.Estado = EstadoTurno.Ausente;
        t.FechaFin = DateTime.UtcNow;
        Registrar(t, anterior, "Cliente ausente");
        return await GuardarAsync($"Turno {t.Numero} marcado como ausente.", ct);
    }

    public async Task<ResultadoOperacion> IniciarAtencionAsync(int ventanillaId, CancellationToken ct = default)
    {
        var t = await ObtenerActualAsync(ventanillaId, ct);
        if (t is null || t.Estado != EstadoTurno.Llamado)
            return ResultadoOperacion.Error("No hay un turno llamado para atender.");

        var anterior = t.Estado;
        t.Estado = EstadoTurno.EnAtencion;
        t.FechaInicioAtencion = DateTime.UtcNow;
        Registrar(t, anterior, "Inicio de atención");
        return await GuardarAsync($"Atendiendo turno {t.Numero}.", ct);
    }

    public async Task<ResultadoOperacion> FinalizarAsync(int ventanillaId, CancellationToken ct = default)
    {
        var t = await ObtenerActualAsync(ventanillaId, ct);
        if (t is null || t.Estado != EstadoTurno.EnAtencion)
            return ResultadoOperacion.Error("No hay un turno en atención para finalizar.");

        var anterior = t.Estado;
        t.Estado = EstadoTurno.Finalizado;
        t.FechaFin = DateTime.UtcNow;
        Registrar(t, anterior, "Atención finalizada");
        return await GuardarAsync($"Turno {t.Numero} finalizado.", ct);
    }

    // ---- Auxiliares ----

    private Task<Turno?> ObtenerActualAsync(int ventanillaId, CancellationToken ct) =>
        _db.Turnos.Where(t => t.VentanillaId == ventanillaId
            && (t.Estado == EstadoTurno.Llamado || t.Estado == EstadoTurno.EnAtencion))
            .FirstOrDefaultAsync(ct);

    private Task<Empleado?> ObtenerEmpleadoAsync(int ventanillaId, CancellationToken ct) =>
        _db.AsignacionesEmpleado.AsNoTracking()
            .Where(a => a.VentanillaId == ventanillaId && a.Fin == null)
            .Select(a => a.Empleado)
            .FirstOrDefaultAsync(ct);

    private Task<List<int>> ObtenerServiciosIdsAsync(int ventanillaId, CancellationToken ct) =>
        _db.VentanillaServicios.AsNoTracking()
            .Where(x => x.VentanillaId == ventanillaId)
            .Select(x => x.ServicioId)
            .ToListAsync(ct);

    private async Task<int> ObtenerEnteroAsync(string clave, int defecto, CancellationToken ct)
    {
        var valor = await _db.Parametros.AsNoTracking()
            .Where(p => p.Clave == clave).Select(p => p.Valor)
            .FirstOrDefaultAsync(ct);
        return int.TryParse(valor, out var n) ? n : defecto;
    }

    private static int SegundosRestantes(Turno t, int minutosEspera)
    {
        var ultimo = t.FechaLlamado ?? DateTime.UtcNow.AddDays(-1);
        var restante = TimeSpan.FromMinutes(minutosEspera) - (DateTime.UtcNow - ultimo);
        return restante > TimeSpan.Zero ? (int)Math.Ceiling(restante.TotalSeconds) : 0;
    }

    private void Registrar(Turno t, EstadoTurno anterior, string detalle) =>
        _db.HistorialTurnos.Add(new HistorialTurno
        {
            TurnoId = t.Id,
            EstadoAnterior = anterior,
            EstadoNuevo = t.Estado,
            EmpleadoId = t.EmpleadoId,
            Detalle = detalle
        });

    private async Task<ResultadoOperacion> GuardarAsync(string mensaje, CancellationToken ct)
    {
        try
        {
            await _db.SaveChangesAsync(ct);
            return ResultadoOperacion.Ok(mensaje);
        }
        catch (DbUpdateConcurrencyException)
        {
            _db.LimpiarCambios();
            return ResultadoOperacion.Error("El turno fue modificado por otra persona. Actualice la pantalla.");
        }
    }
}