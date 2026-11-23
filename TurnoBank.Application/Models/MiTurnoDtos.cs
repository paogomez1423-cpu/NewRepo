using TurnoBank.Domain.Enums;

namespace TurnoBank.Application.Models;

public record MiTurnoDto(
    int Id, string Numero, string Sucursal, string Servicio,
    EstadoTurno Estado, PrioridadTurno Prioridad, DateTime FechaCreacion,
    int PersonasDelante, string? Ventanilla);

public record HistorialItemDto(
    string Numero, string Sucursal, string Servicio, EstadoTurno Estado, DateTime Fecha);