using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TurnoBank.Application.Interfaces;
using TurnoBank.Application.Models;
using TurnoBank.Domain.Enums;
using TurnoBank.Infrastructure.Data;

namespace TurnoBank.Portal.Controllers;

[Authorize]
public class TurnosController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly IClienteService _clientes;
    private readonly ICatalogoService _catalogo;
    private readonly ITurnoService _turnos;
    private readonly IMisTurnosService _misTurnos;

    public TurnosController(UserManager<ApplicationUser> users, IClienteService clientes,
        ICatalogoService catalogo, ITurnoService turnos, IMisTurnosService misTurnos)
    {
        _users = users;
        _clientes = clientes;
        _catalogo = catalogo;
        _turnos = turnos;
        _misTurnos = misTurnos;
    }

    private async Task<ClienteDto?> ClienteActualAsync()
    {
        var id = _users.GetUserId(User);
        return id is null ? null : await _clientes.ObtenerPorUsuarioAsync(id);
    }

    public async Task<IActionResult> Index()
    {
        var c = await ClienteActualAsync();
        if (c is null) return RedirectToAction("Index", "Inicio");
        return View(await _misTurnos.ObtenerActivosAsync(c.Id));
    }

    public async Task<IActionResult> Nuevo() =>
        View(await _catalogo.ObtenerSucursalesAsync());

    public async Task<IActionResult> Servicios(int sucursalId)
    {
        var sucursal = await _catalogo.ObtenerSucursalAsync(sucursalId);
        if (sucursal is null) return RedirectToAction(nameof(Nuevo));

        ViewBag.Sucursal = sucursal;
        return View(await _catalogo.ObtenerServiciosAsync(sucursalId));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Solicitar(int sucursalId, int servicioId)
    {
        var c = await ClienteActualAsync();
        if (c is null) return RedirectToAction("Index", "Inicio");

        var r = await _turnos.SolicitarTurnoAsync(new SolicitudTurno
        {
            SucursalId = sucursalId,
            ServicioId = servicioId,
            ClienteId = c.Id,
            Cedula = c.Cedula,
            Telefono = c.Telefono,
            Canal = CanalOrigen.Portal,
            Prioridad = c.EsPreferencial ? PrioridadTurno.Preferencial : PrioridadTurno.Normal
        });

        if (!r.Exito)
        {
            TempData["error"] = r.Mensaje;
            return RedirectToAction(nameof(Servicios), new { sucursalId });
        }

        TempData["ok"] = $"Tu turno es {r.Numero}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(int id)
    {
        var c = await ClienteActualAsync();
        if (c is null) return RedirectToAction("Index", "Inicio");

        var r = await _misTurnos.CancelarAsync(c.Id, id);
        TempData[r.Exito ? "ok" : "error"] = r.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Historial()
    {
        var c = await ClienteActualAsync();
        if (c is null) return RedirectToAction("Index", "Inicio");
        return View(await _misTurnos.ObtenerHistorialAsync(c.Id));
    }
}