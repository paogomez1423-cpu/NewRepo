using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TurnoBank.Application.Interfaces;
using TurnoBank.Infrastructure.Data;

namespace TurnoBank.Portal.Controllers;

[Authorize]
public class InicioController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly IClienteService _clientes;

    public InicioController(UserManager<ApplicationUser> users, IClienteService clientes)
    {
        _users = users;
        _clientes = clientes;
    }

    public async Task<IActionResult> Index()
    {
        if (User.IsInRole("Empleado") || User.IsInRole("Administrador"))
            return RedirectToAction("Index", "Ventanilla", new { area = "Operaciones" });

        var id = _users.GetUserId(User);
        var cliente = id is null ? null : await _clientes.ObtenerPorUsuarioAsync(id);
        return View(cliente);
    }
}