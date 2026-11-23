using Microsoft.EntityFrameworkCore;
using TurnoBank.Application.Interfaces;
using TurnoBank.Application.Models;
using TurnoBank.Domain.Entities;
using TurnoBank.Domain.Enums;

namespace TurnoBank.Application.Services;

public class CitaService : ICitaService
{
    private readonly IAppDbContext _db;
    private readonly ITurnoService _turnos;

    public CitaService(IAppDbContext db, ITurnoService turnos)
    {
        _db = db;
        _turnos = turnos;
    }

    public async Task<List<OpcionDto>> SucursalesAsync(CancellationToken ct = default) =>
        await _db.Sucursales.AsNoTracking()
            .OrderBy(s => s.Nombre)
            .Select(s => new OpcionDto { Id = s.Id, Nombre = s.Nombre })
            .ToListAsync(ct);

    public async Task<List<OpcionDto>> ServiciosAsync(int sucursalId, CancellationToken ct = default) =>
        await (from ss in _db.SucursalServicios.AsNoTracking()
               join s in _db.Servicios.AsNoTracking() on ss.ServicioId equals s.Id
               where ss.SucursalId == sucursalId
               orderby s.Nombre
               select new OpcionDto { Id = s.Id, Nombre = s.Nombre })
            .ToListAsync(ct);

    private static IEnumerable<DateTime> Franjas(DateOnly fecha)
    {
        var dia = fecha.ToDateTime(TimeOnly.MinValue);
        if (dia.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) yield break;

        var t = dia.Add(CitaReglas.Apertura);
        var fin = dia.Add(CitaReglas.Cierre);
        while (t.AddMinutes(CitaReglas.FranjaMinutos) <= fin)
        {
            yield return t;
            t = t.AddMinutes(CitaReglas.FranjaMinutos);
        }
    }

    public async Task<List<DateTime>> HorariosDisponiblesAsync(
        int sucursalId, int servicioId, DateOnly fecha, CancellationToken ct = default)
    {
        var ahora = DateTime.Now;
        var franjas = Franjas(fecha)
            .Where(h => h >= ahora.AddHours(CitaReglas.AntelacionMinimaHoras)
                     && h <= ahora.AddDays(CitaReglas.AntelacionMaximaDias))
            .ToList();
        if (franjas.Count == 0) return new List<DateTime>();

        var capacidad = await (from vs in _db.VentanillaServicios
                               join v in _db.Ventanillas on vs.VentanillaId equals v.Id
                               where vs.ServicioId == servicioId && v.SucursalId == sucursalId
                               select vs.VentanillaId).Distinct().CountAsync(ct);
        if (capacidad < 1) capacidad = 1;

        var inicio = franjas.First();
        var fin = franjas.Last();

        var ocupadas = await _db.Citas.AsNoTracking()
            .Where(c => c.SucursalId == sucursalId && c.ServicioId == servicioId
                     && c.FechaHora >= inicio && c.FechaHora <= fin
                     && (c.Estado == EstadoCita.Programada || c.Estado == EstadoCita.Confirmada))
            .GroupBy(c => c.FechaHora)
            .Select(g => new { Hora = g.Key, N = g.Count() })
            .ToListAsync(ct);

        var dic = ocupadas.ToDictionary(x => x.Hora, x => x.N);
        return franjas.Where(h => (dic.TryGetValue(h, out var n) ? n : 0) < capacidad).ToList();
    }

    public async Task<ResultadoCita> ReservarAsync(
        int clienteId, int sucursalId, int servicioId, DateTime fechaHora, CancellationToken ct = default)
    {
        var hora = new DateTime(fechaHora.Year, fechaHora.Month, fechaHora.Day, fechaHora.Hour, fechaHora.Minute, 0);
        var ahora = DateTime.Now;

        if (!await _db.Clientes.AnyAsync(c => c.Id == clienteId, ct))
            return ResultadoCita.Error("Cliente no encontrado.");

        if (!await _db.SucursalServicios.AnyAsync(x => x.SucursalId == sucursalId && x.ServicioId == servicioId, ct))
            return ResultadoCita.Error("La sucursal seleccionada no ofrece ese servicio.");

        if (hora < ahora.AddHours(CitaReglas.AntelacionMinimaHoras))
            return ResultadoCita.Error($"La cita debe reservarse con al menos {CitaReglas.AntelacionMinimaHoras} hora de anticipación.");

        if (hora > ahora.AddDays(CitaReglas.AntelacionMaximaDias))
            return ResultadoCita.Error($"Solo puede reservar con un máximo de {CitaReglas.AntelacionMaximaDias} días de anticipación.");

        var activas = await _db.Citas.CountAsync(c => c.ClienteId == clienteId
            && (c.Estado == EstadoCita.Programada || c.Estado == EstadoCita.Confirmada), ct);
        if (activas >= CitaReglas.MaxCitasActivas)
            return ResultadoCita.Error($"Ya tiene {CitaReglas.MaxCitasActivas} citas activas. Cancele una o espere a que se cumpla.");

        if (await _db.Citas.AnyAsync(c => c.ClienteId == clienteId && c.FechaHora == hora
            && (c.Estado == EstadoCita.Programada || c.Estado == EstadoCita.Confirmada), ct))
            return ResultadoCita.Error("Ya tiene una cita reservada a esa hora.");

        var disponibles = await HorariosDisponiblesAsync(sucursalId, servicioId, DateOnly.FromDateTime(hora), ct);
        if (!disponibles.Contains(hora))
            return ResultadoCita.Error("Ese horario ya no está disponible. Elija otro.");

        _db.Citas.Add(new Cita
        {
            ClienteId = clienteId,
            SucursalId = sucursalId,
            ServicioId = servicioId,
            FechaHora = hora,
            Estado = EstadoCita.Programada
        });

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            _db.LimpiarCambios();
            return ResultadoCita.Error("No se pudo guardar la cita. Intente de nuevo.");
        }

        return ResultadoCita.Ok($"Cita reservada para el {hora:dd/MM/yyyy} a las {hora:HH:mm}.");
    }

    public async Task<List<CitaDto>> MisCitasAsync(int clienteId, CancellationToken ct = default)
    {
        var citas = await _db.Citas.AsNoTracking()
            .Where(c => c.ClienteId == clienteId)
            .OrderByDescending(c => c.FechaHora)
            .Select(c => new
            {
                c.Id,
                Sucursal = c.Sucursal.Nombre,
                Servicio = c.Servicio.Nombre,
                c.FechaHora,
                c.Estado
            })
            .ToListAsync(ct);

        var ids = citas.Select(c => c.Id).ToList();
        var turnos = await _db.Turnos.AsNoTracking()
            .Where(t => t.CitaId != null && ids.Contains(t.CitaId.Value))
            .Select(t => new { CitaId = t.CitaId!.Value, t.Numero })
            .ToListAsync(ct);

        var ahora = DateTime.Now;
        return citas.Select(c => new CitaDto
        {
            Id = c.Id,
            Sucursal = c.Sucursal,
            Servicio = c.Servicio,
            FechaHora = c.FechaHora,
            Estado = c.Estado,
            PuedeCancelar = c.Estado == EstadoCita.Programada
                && c.FechaHora - ahora >= TimeSpan.FromHours(CitaReglas.CancelacionHorasMinimas),
            TurnoNumero = turnos.FirstOrDefault(t => t.CitaId == c.Id)?.Numero
        }).ToList();
    }

    public async Task<ResultadoCita> CancelarAsync(int clienteId, int citaId, CancellationToken ct = default)
    {
        var cita = await _db.Citas.FirstOrDefaultAsync(c => c.Id == citaId && c.ClienteId == clienteId, ct);
        if (cita == null) return ResultadoCita.Error("Cita no encontrada.");

        if (cita.Estado != EstadoCita.Programada)
            return ResultadoCita.Error("Solo se pueden cancelar citas programadas.");

        if (cita.FechaHora - DateTime.Now < TimeSpan.FromHours(CitaReglas.CancelacionHorasMinimas))
            return ResultadoCita.Error($"Solo puede cancelar con al menos {CitaReglas.CancelacionHorasMinimas} horas de anticipación.");

        cita.Estado = EstadoCita.Cancelada;
        cita.FechaCancelacion = DateTime.Now;
        cita.MotivoCancelacion = "Cancelada por el cliente.";

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            _db.LimpiarCambios();
            return ResultadoCita.Error("La cita cambió mientras la cancelaba. Actualice la página.");
        }

        return ResultadoCita.Ok("Cita cancelada correctamente.");
    }

    public async Task<int> ProcesarAsync(CancellationToken ct = default)
    {
        var cambios = 0;
        var ahora = DateTime.Now;

        // 1. Activar citas cuya hora llegó
        var pendientes = await _db.Citas.AsNoTracking()
            .Where(c => c.Estado == EstadoCita.Programada && c.FechaHora <= ahora)
            .Select(c => c.Id)
            .ToListAsync(ct);

        foreach (var id in pendientes)
        {
            var cita = await _db.Citas.FirstOrDefaultAsync(c => c.Id == id, ct);
            if (cita == null || cita.Estado != EstadoCita.Programada) continue;

            if (DateTime.Now > cita.FechaHora.AddMinutes(CitaReglas.ToleranciaMinutos))
            {
                cita.Estado = EstadoCita.Ausente;
                cita.MotivoCancelacion = "No fue posible generar el turno dentro de la tolerancia.";
                if (await GuardarAsync(ct)) cambios++;
                continue;
            }

            ResultadoTurno r;
            try
            {
                r = await _turnos.SolicitarTurnoAsync(new SolicitudTurno
                {
                    SucursalId = cita.SucursalId,
                    ServicioId = cita.ServicioId,
                    ClienteId = cita.ClienteId,
                    Canal = CanalOrigen.Cita,
                    Prioridad = PrioridadTurno.Preferencial
                }, ct);
            }
            catch (Exception)
            {
                _db.LimpiarCambios();
                continue;
            }

            if (!r.Exito) continue; // se reintenta en el próximo ciclo hasta agotar la tolerancia

            // El servicio de turnos puede limpiar el contexto: se vuelve a cargar todo.
            var citaActual = await _db.Citas.FirstOrDefaultAsync(c => c.Id == id, ct);
            var turno = await _db.Turnos.FirstOrDefaultAsync(t => t.Id == r.TurnoId, ct);
            if (citaActual == null) continue;

            if (turno != null) turno.CitaId = citaActual.Id;
            citaActual.Estado = EstadoCita.Confirmada;
            if (await GuardarAsync(ct)) cambios++;
        }

        // 2. Sincronizar el estado de las citas con el de su turno
        var confirmadas = await _db.Citas.AsNoTracking()
            .Where(c => c.Estado == EstadoCita.Confirmada)
            .Select(c => c.Id)
            .ToListAsync(ct);

        foreach (var id in confirmadas)
        {
            var estadoTurno = await _db.Turnos.AsNoTracking()
                .Where(t => t.CitaId == id)
                .Select(t => (EstadoTurno?)t.Estado)
                .FirstOrDefaultAsync(ct);
            if (estadoTurno == null) continue;

            EstadoCita? nuevo = estadoTurno switch
            {
                EstadoTurno.Finalizado => EstadoCita.Cumplida,
                EstadoTurno.Ausente => EstadoCita.Ausente,
                EstadoTurno.Cancelado => EstadoCita.Cancelada,
                _ => null
            };
            if (nuevo == null) continue;

            var cita = await _db.Citas.FirstOrDefaultAsync(c => c.Id == id, ct);
            if (cita == null) continue;
            cita.Estado = nuevo.Value;
            if (await GuardarAsync(ct)) cambios++;
        }

        return cambios;
    }

    private async Task<bool> GuardarAsync(CancellationToken ct)
    {
        try
        {
            await _db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException)
        {
            _db.LimpiarCambios();
            return false;
        }
    }
}