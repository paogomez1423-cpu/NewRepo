using TurnoBank.Domain.Enums;

namespace TurnoBank.Application.Models;

public class SolicitudTurno
{
    public int SucursalId { get; set; }
    public int ServicioId { get; set; }
    public int? ClienteId { get; set; }
    public string? Cedula { get; set; }
    public string? Telefono { get; set; }
    public CanalOrigen Canal { get; set; }
    public PrioridadTurno Prioridad { get; set; } = PrioridadTurno.Normal;
}
