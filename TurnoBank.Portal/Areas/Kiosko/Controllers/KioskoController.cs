using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TurnoBank.Application.Interfaces;
using TurnoBank.Application.Models;
using TurnoBank.Domain.Enums;
using TurnoBank.Portal.Models;

namespace TurnoBank.Portal.Areas.Kiosko.Controllers;

[Area("Kiosko")]
[AllowAnonymous]
public class KioskoController : Controller
{
    private readonly ICatalogoService _catalogo;
    private readonly ITurnoService _turnos;

    public KioskoController(ICatalogoService catalogo, ITurnoService turnos)
    {
        _catalogo = catalogo;
        _turnos = turnos;
    }

    public async Task<IActionResult> Index() =>
        View(await _catalogo.ObtenerSucursalesAsync());

    public async Task<IActionResult> Servicios(int sucursalId)
    {
        var sucursal = await _catalogo.ObtenerSucursalAsync(sucursalId);
        if (sucursal is null) return RedirectToAction(nameof(Index));

        ViewBag.Sucursal = sucursal;
        return View(await _catalogo.ObtenerServiciosAsync(sucursalId));
    }

    public async Task<IActionResult> Datos(int sucursalId, int servicioId)
    {
        var sucursal = await _catalogo.ObtenerSucursalAsync(sucursalId);
        var servicio = await _catalogo.ObtenerServicioAsync(servicioId);
        if (sucursal is null || servicio is null) return RedirectToAction(nameof(Index));

        return View(new DatosViewModel
        {
            SucursalId = sucursalId,
            ServicioId = servicioId,
            SucursalNombre = sucursal.Nombre,
            ServicioNombre = servicio.Nombre
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Solicitar(DatosViewModel m)
    {
        if (!ModelState.IsValid) return View(nameof(Datos), m);

        var r = await _turnos.SolicitarTurnoAsync(new SolicitudTurno
        {
            SucursalId = m.SucursalId,
            ServicioId = m.ServicioId,
            Cedula = m.Cedula,
            Telefono = m.Telefono,
            Prioridad = m.Prioridad,
            Canal = CanalOrigen.Kiosko
        });

        if (!r.Exito)
        {
            ModelState.AddModelError(string.Empty, r.Mensaje ?? "No se pudo generar el turno.");
            return View(nameof(Datos), m);
        }

        return RedirectToAction(nameof(Comprobante), new { id = r.TurnoId });
    }

    public async Task<IActionResult> Comprobante(int id)
    {
        var r = await _catalogo.ObtenerComprobanteAsync(id);
        return r is null ? RedirectToAction(nameof(Index)) : View(r);
    }
}