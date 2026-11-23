using TurnoBank.Domain.Enums;

namespace TurnoBank.Application.Models;

public class ResultadoTurno
{
    public bool Exito { get; set; }
    public string? Mensaje { get; set; }

    public int TurnoId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public string Sucursal { get; set; } = string.Empty;
    public string Servicio { get; set; } = string.Empty;
    public PrioridadTurno Prioridad { get; set; }
    public DateTime FechaCreacion { get; set; }
    public int PersonasDelante { get; set; }

    public static ResultadoTurno Error(string mensaje) =>
        new() { Exito = false, Mensaje = mensaje };
}
