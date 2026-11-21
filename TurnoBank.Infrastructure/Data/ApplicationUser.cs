using Microsoft.AspNetCore.Identity;

namespace TurnoBank.Infrastructure.Data;

public class ApplicationUser : IdentityUser
{
    public string NombreCompleto { get; set; } = string.Empty;
}