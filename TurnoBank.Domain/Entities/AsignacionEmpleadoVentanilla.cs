namespace TurnoBank.Domain.Entities;

public class AsignacionEmpleadoVentanilla
{
    public int Id { get; set; }
    public int EmpleadoId { get; set; }
    public Empleado Empleado { get; set; } = null!;
    public int VentanillaId { get; set; }
    public Ventanilla Ventanilla { get; set; } = null!;
    public DateTime Inicio { get; set; }
    public DateTime? Fin { get; set; }
}