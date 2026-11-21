namespace TurnoBank.Domain.Entities;

public class ContadorTurno
{
    public int SucursalId { get; set; }
    public int ServicioId { get; set; }
    public DateOnly Fecha { get; set; }
    public int UltimoConsecutivo { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}