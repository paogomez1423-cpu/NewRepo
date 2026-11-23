using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TurnoBank.Application.Interfaces;
using TurnoBank.Infrastructure.Data;

namespace TurnoBank.Portal.Controllers;

[Authorize]
public class CitasController : Controller
{
    private readonly ICitaService _citas;
    private readonly IClienteService _clientes;
    private readonly UserManager<ApplicationUser> _users;

    public CitasController(ICitaService citas, IClienteService clientes, UserManager<ApplicationUser> users)
    {
        _citas = citas;
        _clientes = clientes;
        _users = users;
    }

    private async Task<int?> ClienteIdAsync()
    {
        var usuarioId = _users.GetUserId(User);
        if (usuarioId == null) return null;
        var cliente = await _clientes.ObtenerPorUsuarioAsync(usuarioId);
        return cliente?.Id;
    }

    public async Task<IActionResult> Index()
    {
        var clienteId = await ClienteIdAsync();
        if (clienteId == null) return RedirectToAction("Index", "Inicio");

        return View(await _citas.MisCitasAsync(clienteId.Value));
    }

    [HttpGet]
    public async Task<IActionResult> Nueva()
    {
        var clienteId = await ClienteIdAsync();
        if (clienteId == null) return RedirectToAction("Index", "Inicio");

        return View(await _citas.SucursalesAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Servicios(int sucursalId) =>
        Json(await _citas.ServiciosAsync(sucursalId));

    [HttpGet]
    public async Task<IActionResult> Horarios(int sucursalId, int servicioId, string fecha)
    {
        if (!DateOnly.TryParseExact(fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var f))
            return Json(Array.Empty<string>());

        var horas = await _citas.HorariosDisponiblesAsync(sucursalId, servicioId, f);
        return Json(horas.Select(h => h.ToString("HH:mm")));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reservar(int sucursalId, int servicioId, string fecha, string hora)
    {
        var clienteId = await ClienteIdAsync();
        if (clienteId == null) return RedirectToAction("Index", "Inicio");

        if (!DateTime.TryParseExact($"{fecha} {hora}", "yyyy-MM-dd HH:mm",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var fechaHora))
        {
            TempData["Error"] = "Fecha u hora inválida.";
            return RedirectToAction(nameof(Nueva));
        }

        var r = await _citas.ReservarAsync(clienteId.Value, sucursalId, servicioId, fechaHora);
        if (!r.Exito)
        {
            TempData["Error"] = r.Mensaje;
            return RedirectToAction(nameof(Nueva));
        }

        TempData["Ok"] = r.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(int id)
    {
        var clienteId = await ClienteIdAsync();
        if (clienteId == null) return RedirectToAction("Index", "Inicio");

        var r = await _citas.CancelarAsync(clienteId.Value, id);
        TempData[r.Exito ? "Ok" : "Error"] = r.Mensaje;
        return RedirectToAction(nameof(Index));
    }
}