namespace TurnoBank.Application.Models;

public record ClienteDto(
    int Id, string Nombre, string? Cedula, string? Telefono, string? Email, bool EsPreferencial);

public class RegistroCliente
{
    public string UsuarioId { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Cedula { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string Email { get; set; } = string.Empty;
}
