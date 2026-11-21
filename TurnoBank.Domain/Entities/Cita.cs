using TurnoBank.Domain.Enums;

namespace TurnoBank.Domain.Entities;

public class Cita
{
    public int Id { get; set; }

    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public int SucursalId { get; set; }
    public Sucursal Sucursal { get; set; } = null!;
    public int ServicioId { get; set; }
    public Servicio Servicio { get; set; } = null!;

    public DateTime FechaHora { get; set; }
    public EstadoCita Estado { get; set; } = EstadoCita.Programada;

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaCancelacion { get; set; }
    public string? MotivoCancelacion { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}