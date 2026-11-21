namespace TurnoBank.Domain.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string? UsuarioId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Cedula { get; set; }
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public bool EsPreferencial { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
}