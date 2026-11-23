using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace TurnoBank.Infrastructure.Data;

public static class IdentitySeeder
{
    public static async Task SembrarAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var rol in new[] { "Administrador", "Empleado" })
            if (!await roles.RoleExistsAsync(rol))
                await roles.CreateAsync(new IdentityRole(rol));

        await CrearAsync(users, "admin@turnobank.com", "Administrador TurnoBank", "Admin#2026", "Administrador");
        await CrearAsync(users, "empleado@turnobank.com", "Empleado de ventanilla", "Empleado#2026", "Empleado");
    }

    private static async Task CrearAsync(
        UserManager<ApplicationUser> users, string email, string nombre, string clave, string rol)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                NombreCompleto = nombre
            };
            var r = await users.CreateAsync(user, clave);
            if (!r.Succeeded) return;
        }

        if (!await users.IsInRoleAsync(user, rol))
            await users.AddToRoleAsync(user, rol);
    }
}