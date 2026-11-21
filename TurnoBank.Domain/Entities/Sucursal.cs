namespace TurnoBank.Domain.Entities;

public class Sucursal
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public TimeOnly HoraApertura { get; set; } = new(8, 0);
    public TimeOnly HoraCierre { get; set; } = new(16, 0);
    public bool Activa { get; set; } = true;

    public ICollection<SucursalServicio> Servicios { get; set; } = new List<SucursalServicio>();
    public ICollection<Ventanilla> Ventanillas { get; set; } = new List<Ventanilla>();
}