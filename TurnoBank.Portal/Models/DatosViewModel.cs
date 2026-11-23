using System.ComponentModel.DataAnnotations;
using TurnoBank.Domain.Enums;

namespace TurnoBank.Portal.Models;

public class DatosViewModel
{
    public int SucursalId { get; set; }
    public int ServicioId { get; set; }
    public string? SucursalNombre { get; set; }
    public string? ServicioNombre { get; set; }

    [StringLength(20)]
    [RegularExpression(@"^[0-9\-]*$", ErrorMessage = "La cédula solo admite números.")]
    public string? Cedula { get; set; }

    [StringLength(20)]
    [RegularExpression(@"^[0-9\-\+ ]*$", ErrorMessage = "El teléfono solo admite números.")]
    public string? Telefono { get; set; }

    public PrioridadTurno Prioridad { get; set; } = PrioridadTurno.Normal;
}
