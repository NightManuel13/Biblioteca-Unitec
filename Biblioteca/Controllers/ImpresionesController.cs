using Biblioteca.Data;
using Biblioteca.Models;
using Biblioteca.Models.ViewModels;
using Biblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Controllers;

[Authorize(Roles = Roles.Todos)]
public class ImpresionesController : Controller
{
    private readonly BibliotecaContext _db;
    private readonly ImpresionService _impresiones;
    private readonly CarnetService _carne;
    private readonly BitacoraService _bitacora;

    public ImpresionesController(BibliotecaContext db, ImpresionService impresiones,
        CarnetService carne, BitacoraService bitacora)
    {
        _db = db;
        _impresiones = impresiones;
        _carne = carne;
        _bitacora = bitacora;
    }

    public async Task<IActionResult> Index()
    {
        var modelo = new ImpresionViewModel
        {
            Tarifa = await _impresiones.TarifaActivaAsync(),
            Solicitudes = await _db.SolicitudesImpresion.AsNoTracking()
                .Include(s => s.Usuario)
                .OrderByDescending(s => s.Fecha)
                .Take(100)
                .ToListAsync()
        };

        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Nueva(ImpresionViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Revise los datos de la solicitud.";
            return RedirectToAction(nameof(Index));
        }

        var validacion = await _carne.ValidarAsync(modelo.Carne);
        if (!validacion.Valido)
        {
            TempData["Error"] = validacion.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        var (resultado, solicitud) = await _impresiones.CrearAsync(
            validacion.Usuario!.Id, modelo.Paginas, modelo.Copias, modelo.Color, modelo.DobleCara);

        if (resultado.Ok)
            await _bitacora.RegistrarAsync("Registrar impresión",
                $"Solicitud #{solicitud!.Id} - {validacion.Usuario.Carne}", User.IdUsuario(), User.NombreUsuario(), HttpContext.DireccionIp());

        TempData[resultado.Ok ? "Mensaje" : "Error"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Pagar(int id)
    {
        var resultado = await _impresiones.RegistrarPagoAsync(id);

        if (resultado.Ok)
            await _bitacora.RegistrarAsync("Registrar pago de impresión", $"Solicitud #{id}", User.IdUsuario(), User.NombreUsuario(), HttpContext.DireccionIp());

        TempData[resultado.Ok ? "Mensaje" : "Error"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Estado(int id, EstadoImpresion estado)
    {
        var resultado = await _impresiones.CambiarEstadoAsync(id, estado);

        if (resultado.Ok)
            await _bitacora.RegistrarAsync("Cambiar estado de impresión", $"Solicitud #{id}: {estado}", User.IdUsuario(), User.NombreUsuario(), HttpContext.DireccionIp());

        TempData[resultado.Ok ? "Mensaje" : "Error"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }
}
