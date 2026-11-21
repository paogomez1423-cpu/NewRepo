using TurnoBank.Domain.Enums;

namespace TurnoBank.Domain.Entities;

public class HistorialTurno
{
    public int Id { get; set; }
    public int TurnoId { get; set; }
    public Turno Turno { get; set; } = null!;
    public EstadoTurno? EstadoAnterior { get; set; }
    public EstadoTurno EstadoNuevo { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public int? EmpleadoId { get; set; }
    public string? Detalle { get; set; }
}