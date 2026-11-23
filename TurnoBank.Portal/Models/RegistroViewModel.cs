using System.ComponentModel.DataAnnotations;

namespace TurnoBank.Portal.Models;

public class RegistroViewModel
{
    [Required(ErrorMessage = "Ingrese su nombre."), StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese su cédula."), StringLength(20)]
    [RegularExpression(@"^[0-9\-]+$", ErrorMessage = "La cédula solo admite números.")]
    public string Cedula { get; set; } = string.Empty;

    [StringLength(20)]
    [RegularExpression(@"^[0-9\-\+ ]*$", ErrorMessage = "El teléfono solo admite números.")]
    public string? Telefono { get; set; }

    [Required(ErrorMessage = "Ingrese su correo."), EmailAddress(ErrorMessage = "Correo no válido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese una contraseña."), DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
    public string ConfirmarPassword { get; set; } = string.Empty;
}
