using Biblioteca.Data;
using Biblioteca.Models;
using Biblioteca.Models.ViewModels;
using Biblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Controllers;

[Authorize(Roles = Roles.Personal)]
public class PrestamosController : Controller
{
    private readonly BibliotecaContext _db;
    private readonly PrestamoLibroService _prestamos;
    private readonly CarnetService _carne;
    private readonly BitacoraService _bitacora;
    private readonly IConfiguration _config;

    public PrestamosController(BibliotecaContext db, PrestamoLibroService prestamos,
        CarnetService carne, BitacoraService bitacora, IConfiguration config)
    {
        _db = db;
        _prestamos = prestamos;
        _carne = carne;
        _bitacora = bitacora;
        _config = config;
    }

    public async Task<IActionResult> Index(string? texto, string filtro = "activos")
    {
        if (filtro is not ("activos" or "vencidos" or "historico")) filtro = "activos";

        var consulta = _db.PrestamosLibros.AsNoTracking()
            .Include(p => p.Libro)
            .Include(p => p.Usuario)
            .AsQueryable();

        consulta = filtro switch
        {
            "vencidos" => consulta.Where(p => p.Estado == EstadoPrestamo.Activo && p.FechaLimite < DateTime.Now.Date),
            "historico" => consulta.Where(p => p.Estado != EstadoPrestamo.Activo),
            _ => consulta.Where(p => p.Estado == EstadoPrestamo.Activo)
        };

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var t = texto.Trim();
            consulta = consulta.Where(p =>
                (p.Libro != null && p.Libro.Titulo.Contains(t)) ||
                (p.Usuario != null && (p.Usuario.Carne.Contains(t) || p.Usuario.Nombre.Contains(t))));
        }

        var modelo = new PrestamoListaViewModel
        {
            Filtro = filtro,
            Texto = texto,
            Prestamos = await consulta.OrderBy(p => p.FechaLimite).ToListAsync(),
            Activos = await _db.PrestamosLibros.CountAsync(p => p.Estado == EstadoPrestamo.Activo),
            Vencidos = await _db.PrestamosLibros.CountAsync(p =>
                p.Estado == EstadoPrestamo.Activo && p.FechaLimite < DateTime.Now.Date),
            Historico = await _db.PrestamosLibros.CountAsync(p => p.Estado != EstadoPrestamo.Activo)
        };

        return View(modelo);
    }

    public async Task<IActionResult> Nuevo(int? libroId)
    {
        var modelo = new NuevoPrestamoViewModel
        {
            LibroId = libroId,
            PlazoDias = _config.GetValue("Parametros:PlazoPrestamoDias", 3),
            LibrosDisponibles = await _db.Libros.AsNoTracking()
                .Where(l => l.CantidadDisponible > 0)
                .OrderBy(l => l.Titulo)
                .ToListAsync()
        };

        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Nuevo(NuevoPrestamoViewModel modelo)
    {
        modelo.PlazoDias = _config.GetValue("Parametros:PlazoPrestamoDias", 3);
        modelo.LibrosDisponibles = await _db.Libros.AsNoTracking()
            .Where(l => l.CantidadDisponible > 0)
            .OrderBy(l => l.Titulo)
            .ToListAsync();

        if (!ModelState.IsValid) return View(modelo);

        var validacion = await _carne.ValidarAsync(modelo.Carne);
        if (!validacion.Valido)
        {
            ModelState.AddModelError(nameof(NuevoPrestamoViewModel.Carne), validacion.Mensaje);
            return View(modelo);
        }

        var (resultado, prestamo) = await _prestamos.PrestarAsync(
            validacion.Usuario!.Id, modelo.LibroId!.Value, modelo.PlazoDias, modelo.Observacion);

        if (!resultado.Ok)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(modelo);
        }

        await _bitacora.RegistrarAsync("Registrar préstamo",
            $"{validacion.Usuario.Carne} - {prestamo!.Libro?.Titulo}", User.IdUsuario(), User.NombreUsuario(), HttpContext.DireccionIp());

        TempData["Mensaje"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Devolver(int id, string? observacion)
    {
        var resultado = await _prestamos.DevolverAsync(id, observacion);

        if (resultado.Ok)
            await _bitacora.RegistrarAsync("Registrar devolución", $"Préstamo #{id}", User.IdUsuario(), User.NombreUsuario(), HttpContext.DireccionIp());

        TempData[resultado.Ok ? "Mensaje" : "Error"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index), new { filtro = "activos" });
    }
}
