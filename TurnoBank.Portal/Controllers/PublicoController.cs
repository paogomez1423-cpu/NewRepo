using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TurnoBank.Application.Interfaces;
using TurnoBank.Application.Models;

namespace TurnoBank.Portal.Controllers;

[AllowAnonymous]
public class PublicoController : Controller
{
    private readonly ICatalogoService _catalogo;

    public PublicoController(ICatalogoService catalogo) => _catalogo = catalogo;

    public async Task<IActionResult> Servicios()
    {
        var resultado = new List<(SucursalDto Sucursal, List<ServicioDto> Servicios)>();
        foreach (var s in await _catalogo.ObtenerSucursalesAsync())
            resultado.Add((s, await _catalogo.ObtenerServiciosAsync(s.Id)));

        return View(resultado);
    }
}
