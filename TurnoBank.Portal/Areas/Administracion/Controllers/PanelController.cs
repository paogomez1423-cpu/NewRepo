using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TurnoBank.Application.Interfaces;

namespace TurnoBank.Portal.Areas.Administracion.Controllers;

[Area("Administracion")]
[Authorize(Roles = "Administrador")]
public class PanelController : Controller
{
    private readonly IAppDbContext _db;

    public PanelController(IAppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var inicioHoyUtc = DateTime.Today.ToUniversalTime();

        ViewBag.Sucursales = await _db.Sucursales.CountAsync(s => s.Activa);
        ViewBag.Servicios = await _db.Servicios.CountAsync(s => s.Activo);
        ViewBag.Ventanillas = await _db.Ventanillas.CountAsync(v => v.Activa);
        ViewBag.Empleados = await _db.Empleados.CountAsync(e => e.Activo);
        ViewBag.TurnosHoy = await _db.Turnos.CountAsync(t => t.FechaCreacion >= inicioHoyUtc);

        return View();
    }
}