using System.Diagnostics;
using Biblioteca.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Controllers;

public class HomeController : Controller
{
    private readonly Data.BibliotecaContext _db;

    public HomeController(Data.BibliotecaContext db) => _db = db;

    [Authorize]
    public IActionResult Index()
    {
        ViewData["Libros"] = _db.Libros.Count();
        ViewData["LibrosDisponibles"] = _db.Libros.Count(l => l.CantidadDisponible > 0);
        ViewData["PrestamosActivos"] = _db.PrestamosLibros.Count(p => p.Estado == EstadoPrestamo.Activo);
        ViewData["PrestamosVencidos"] = _db.PrestamosLibros.Count(p =>
            p.Estado == EstadoPrestamo.Activo && p.FechaLimite < DateTime.Now.Date);
        ViewData["EquiposDisponibles"] = _db.Equipos.Count(e => e.Estado == EstadoEquipo.Disponible);
        ViewData["Productos"] = _db.Productos.Count(p => p.Activo);
        ViewData["SolicitudesImpresion"] = _db.SolicitudesImpresion.Count();
        return View();
    }

    public IActionResult Privacy() => View();

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
