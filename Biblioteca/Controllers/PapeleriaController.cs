using Biblioteca.Data;
using Biblioteca.Models;
using Biblioteca.Models.ViewModels;
using Biblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Controllers;

[Authorize(Roles = Roles.Todos)]
public class PapeleriaController : Controller
{
    private readonly BibliotecaContext _db;
    private readonly VentaService _ventas;
    private readonly BitacoraService _bitacora;

    public PapeleriaController(BibliotecaContext db, VentaService ventas, BitacoraService bitacora)
    {
        _db = db;
        _ventas = ventas;
        _bitacora = bitacora;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Productos"] = await _db.Productos.AsNoTracking()
            .Where(p => p.Activo)
            .OrderBy(p => p.Nombre)
            .ToListAsync();

        ViewData["Ventas"] = await _db.Ventas.AsNoTracking()
            .Include(v => v.Usuario)
            .OrderByDescending(v => v.Fecha)
            .Take(20)
            .ToListAsync();

        return View();
    }

    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Vender()
    {
        var modelo = new VentaViewModel
        {
            Productos = await _db.Productos.AsNoTracking()
                .Where(p => p.Activo && p.Existencias > 0)
                .OrderBy(p => p.Nombre)
                .ToListAsync()
        };

        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Vender(VentaViewModel modelo)
    {
        int? usuarioId = null;

        if (!string.IsNullOrWhiteSpace(modelo.Carne))
        {
            var usuario = await _db.Usuarios.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Carne == modelo.Carne.Trim() || u.Correo == modelo.Carne.Trim());
            usuarioId = usuario?.Id;
        }

        var items = new List<(int ProductoId, int Cantidad)>();
        for (var i = 0; i < modelo.ProductoIds.Length; i++)
        {
            var cantidad = i < modelo.Cantidades.Length ? modelo.Cantidades[i] : 0;
            items.Add((modelo.ProductoIds[i], cantidad));
        }

        var (resultado, ventaId) = await _ventas.RegistrarAsync(usuarioId, items);

        if (!resultado.Ok)
        {
            TempData["Error"] = resultado.Mensaje;
            return RedirectToAction(nameof(Vender));
        }

        await _bitacora.RegistrarAsync("Registrar venta", $"Venta #{ventaId}", User.IdUsuario(), User.NombreUsuario(), HttpContext.DireccionIp());
        TempData["Mensaje"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }
}
