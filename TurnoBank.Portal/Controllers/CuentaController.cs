using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TurnoBank.Application.Interfaces;
using TurnoBank.Application.Models;
using TurnoBank.Infrastructure.Data;
using TurnoBank.Portal.Models;

namespace TurnoBank.Portal.Controllers;

public class CuentaController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly IClienteService _clientes;

    public CuentaController(UserManager<ApplicationUser> users,
        SignInManager<ApplicationUser> signIn, IClienteService clientes)
    {
        _users = users;
        _signIn = signIn;
        _clientes = clientes;
    }

    [HttpGet]
    public IActionResult Registro() => View(new RegistroViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Registro(RegistroViewModel m)
    {
        if (!ModelState.IsValid) return View(m);

        var cedula = m.Cedula.Trim();
        if (await _clientes.CedulaRegistradaAsync(cedula))
        {
            ModelState.AddModelError(nameof(m.Cedula), "Esta cédula ya tiene una cuenta.");
            return View(m);
        }

        var user = new ApplicationUser
        {
            UserName = m.Email.Trim(),
            Email = m.Email.Trim(),
            NombreCompleto = m.Nombre.Trim()
        };

        var result = await _users.CreateAsync(user, m.Password);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
            return View(m);
        }

        var cliente = await _clientes.CrearAsync(new RegistroCliente
        {
            UsuarioId = user.Id,
            Nombre = m.Nombre.Trim(),
            Cedula = cedula,
            Telefono = m.Telefono,
            Email = user.Email!
        });

        if (!cliente.Exito)
        {
            await _users.DeleteAsync(user);
            ModelState.AddModelError(string.Empty, cliente.Mensaje);
            return View(m);
        }

        await _signIn.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Inicio");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel m, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return View(m);

        var r = await _signIn.PasswordSignInAsync(
            m.Email.Trim(), m.Password,false , lockoutOnFailure: true);

        if (r.Succeeded)
            return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? Redirect(returnUrl)
                : RedirectToAction("Index", "Inicio");

        ModelState.AddModelError(string.Empty, r.IsLockedOut
            ? "Cuenta bloqueada temporalmente por intentos fallidos."
            : "Correo o contraseña incorrectos.");
        return View(m);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Salir()
    {
        await _signIn.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }
}
