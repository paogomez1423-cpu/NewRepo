using TurnoBank.Domain.Enums;

namespace TurnoBank.Domain.Entities;

public class Turno
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public int Consecutivo { get; set; }
    public DateOnly Fecha { get; set; }

    public int SucursalId { get; set; }
    public Sucursal Sucursal { get; set; } = null!;
    public int ServicioId { get; set; }
    public Servicio Servicio { get; set; } = null!;

    public int? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public string? CedulaCliente { get; set; }
    public string? TelefonoCliente { get; set; }

    public CanalOrigen Canal { get; set; }
    public PrioridadTurno Prioridad { get; set; } = PrioridadTurno.Normal;
    public EstadoTurno Estado { get; set; } = EstadoTurno.EnEspera;

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaLlamado { get; set; }
    public DateTime? FechaInicioAtencion { get; set; }
    public DateTime? FechaFin { get; set; }
    public int CantidadLlamados { get; set; }

    public int? VentanillaId { get; set; }
    public Ventanilla? Ventanilla { get; set; }
    public int? EmpleadoId { get; set; }
    public Empleado? Empleado { get; set; }
    public int? CitaId { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}