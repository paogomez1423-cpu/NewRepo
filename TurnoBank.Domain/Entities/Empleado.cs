namespace TurnoBank.Domain.Entities;

public class Empleado
{
    public int Id { get; set; }
    public string? UsuarioId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public bool Disponible { get; set; }
}