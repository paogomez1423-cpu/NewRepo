using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TurnoBank.Application.Interfaces;
using TurnoBank.Domain.Entities;

namespace TurnoBank.Portal.Areas.Administracion.Controllers;

[Area("Administracion")]
[Authorize(Roles = "Administrador")]
public class SucursalesController : Controller
{
    private readonly IAppDbContext _db;

    public SucursalesController(IAppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var lista = await _db.Sucursales
            .Include(s => s.Ventanillas)
            .Include(s => s.Servicios)
            .OrderBy(s => s.Nombre)
            .ToListAsync();
        return View(lista);
    }

    [HttpGet]
    public IActionResult Crear() => View(new Sucursal());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(
        [Bind("Nombre,Direccion,HoraApertura,HoraCierre,Activa")] Sucursal modelo)
    {
        await Validar(modelo, null);
        if (!ModelState.IsValid) return View(modelo);

        _db.Sucursales.Add(modelo);
        await _db.SaveChangesAsync();
        TempData["Ok"] = $"Sucursal «{modelo.Nombre}» creada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var s = await _db.Sucursales.FindAsync(id);
        if (s is null) return NotFound();
        return View(s);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id,
        [Bind("Id,Nombre,Direccion,HoraApertura,HoraCierre,Activa")] Sucursal modelo)
    {
        if (id != modelo.Id) return BadRequest();

        var s = await _db.Sucursales.FindAsync(id);
        if (s is null) return NotFound();

        await Validar(modelo, id);
        if (!ModelState.IsValid) return View(modelo);

        s.Nombre = modelo.Nombre.Trim();
        s.Direccion = modelo.Direccion.Trim();
        s.HoraApertura = modelo.HoraApertura;
        s.HoraCierre = modelo.HoraCierre;
        s.Activa = modelo.Activa;
        await _db.SaveChangesAsync();

        TempData["Ok"] = $"Sucursal «{s.Nombre}» actualizada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id)
    {
        var s = await _db.Sucursales.FindAsync(id);
        if (s is null) return NotFound();

        s.Activa = !s.Activa;
        await _db.SaveChangesAsync();
        TempData["Ok"] = s.Activa
            ? $"Sucursal «{s.Nombre}» activada."
            : $"Sucursal «{s.Nombre}» desactivada.";
        return RedirectToAction(nameof(Index));
    }

    private async Task Validar(Sucursal m, int? idActual)
    {
        m.Nombre = (m.Nombre ?? "").Trim();

        if (m.HoraCierre <= m.HoraApertura)
            ModelState.AddModelError(nameof(m.HoraCierre),
                "La hora de cierre debe ser posterior a la de apertura.");

        var existe = await _db.Sucursales.AnyAsync(s =>
            s.Nombre == m.Nombre && (idActual == null || s.Id != idActual));
        if (existe)
            ModelState.AddModelError(nameof(m.Nombre), "Ya existe una sucursal con ese nombre.");
    }
}