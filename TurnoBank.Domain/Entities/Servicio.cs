namespace TurnoBank.Domain.Entities;

public class Servicio
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Prefijo { get; set; } = string.Empty;
    public int DuracionEstimadaMinutos { get; set; } = 10;
    public int DuracionFranjaMinutos { get; set; } = 20;
    public bool Activo { get; set; } = true;
}
