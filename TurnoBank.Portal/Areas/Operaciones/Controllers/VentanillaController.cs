using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TurnoBank.Application.Interfaces;
using TurnoBank.Application.Models;

namespace TurnoBank.Portal.Areas.Operaciones.Controllers;

[Area("Operaciones")]
[Authorize(Roles = "Empleado,Administrador")]
public class VentanillaController : Controller
{
    private readonly ICatalogoService _catalogo;
    private readonly IVentanillaService _ventanillas;

    public VentanillaController(ICatalogoService catalogo, IVentanillaService ventanillas)
    {
        _catalogo = catalogo;
        _ventanillas = ventanillas;
    }

    public async Task<IActionResult> Index() =>
        View(await _catalogo.ObtenerSucursalesAsync());

    public async Task<IActionResult> Ventanillas(int sucursalId)
    {
        var sucursal = await _catalogo.ObtenerSucursalAsync(sucursalId);
        if (sucursal is null) return RedirectToAction(nameof(Index));

        ViewBag.Sucursal = sucursal;
        return View(await _ventanillas.ObtenerVentanillasAsync(sucursalId));
    }

    public async Task<IActionResult> Panel(int id)
    {
        var panel = await _ventanillas.ObtenerPanelAsync(id);
        return panel is null ? RedirectToAction(nameof(Index)) : View(panel);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Accion(int id, string accion)
    {
        var r = accion switch
        {
            "llamar" => await _ventanillas.LlamarSiguienteAsync(id),
            "repetir" => await _ventanillas.VolverALlamarAsync(id),
            "iniciar" => await _ventanillas.IniciarAtencionAsync(id),
            "finalizar" => await _ventanillas.FinalizarAsync(id),
            "ausente" => await _ventanillas.MarcarAusenteAsync(id),
            _ => ResultadoOperacion.Error("Acción no válida.")
        };

        TempData[r.Exito ? "ok" : "error"] = r.Mensaje;
        return RedirectToAction(nameof(Panel), new { id });
    }
}