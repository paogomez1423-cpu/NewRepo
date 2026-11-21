namespace TurnoBank.Domain.Entities;

public class VentanillaServicio
{
    public int VentanillaId { get; set; }
    public Ventanilla Ventanilla { get; set; } = null!;
    public int ServicioId { get; set; }
    public Servicio Servicio { get; set; } = null!;
}
