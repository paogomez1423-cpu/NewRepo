namespace TurnoBank.Domain.Entities;

public class Ventanilla
{
    public int Id { get; set; }
    public int SucursalId { get; set; }
    public Sucursal Sucursal { get; set; } = null!;
    public string Nombre { get; set; } = string.Empty;
    public bool Activa { get; set; } = true;

    public ICollection<VentanillaServicio> Servicios { get; set; } = new List<VentanillaServicio>();
}
