namespace TurnoBank.Domain.Entities;

public class SucursalServicio
{
    public int SucursalId { get; set; }
    public Sucursal Sucursal { get; set; } = null!;
    public int ServicioId { get; set; }
    public Servicio Servicio { get; set; } = null!;
    public bool Activo { get; set; } = true;
}
