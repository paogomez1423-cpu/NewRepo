using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TurnoBank.Application.Interfaces;

namespace TurnoBank.Portal.Controllers;

[AllowAnonymous]
public class PantallaController : Controller
{
    private readonly IPantallaService _pantalla;
    private readonly ICitaService _citas;

    public PantallaController(IPantallaService pantalla, ICitaService citas)
    {
        _pantalla = pantalla;
        _citas = citas;
    }

    public async Task<IActionResult> Index(int? sucursalId)
    {
        if (sucursalId == null)
            return View("Elegir", await _citas.SucursalesAsync());

        var datos = await _pantalla.ObtenerAsync(sucursalId.Value);
        if (datos == null) return NotFound();

        ViewBag.SucursalId = sucursalId.Value;
        return View(datos);
    }

    [HttpGet]
    public async Task<IActionResult> Datos(int sucursalId)
    {
        var datos = await _pantalla.ObtenerAsync(sucursalId);
        return datos == null ? NotFound() : Json(datos);
    }
}