using TurnoBank.Domain.Enums;

namespace TurnoBank.Application.Models;

public class ResultadoOperacion
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = string.Empty;

    public static ResultadoOperacion Ok(string mensaje) => new() { Exito = true, Mensaje = mensaje };
    public static ResultadoOperacion Error(string mensaje) => new() { Exito = false, Mensaje = mensaje };
}

public record VentanillaDto(int Id, string Nombre);

public record TurnoEnCursoDto(
    int Id, string Numero, string Servicio,
    EstadoTurno Estado, PrioridadTurno Prioridad, int Llamados);

public record TurnoEsperaDto(
    string Numero, string Servicio, PrioridadTurno Prioridad, DateTime FechaCreacion);

public class PanelVentanillaDto
{
    public int VentanillaId { get; set; }
    public int SucursalId { get; set; }
    public string Ventanilla { get; set; } = string.Empty;
    public string Sucursal { get; set; } = string.Empty;
    public string? Empleado { get; set; }
    public bool EmpleadoDisponible { get; set; }
    public TurnoEnCursoDto? TurnoActual { get; set; }
    public int TotalEnEspera { get; set; }
    public List<TurnoEsperaDto> Proximos { get; set; } = new();
}