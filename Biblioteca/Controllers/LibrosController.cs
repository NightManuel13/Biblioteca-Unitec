using Biblioteca.Data;
using Biblioteca.Models;
using Biblioteca.Models.ViewModels;
using Biblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Controllers;

[Authorize(Roles = Roles.Todos)]
public class LibrosController : Controller
{
    private readonly BibliotecaContext _db;
    private readonly BitacoraService _bitacora;

    public LibrosController(BibliotecaContext db, BitacoraService bitacora)
    {
        _db = db;
        _bitacora = bitacora;
    }

    public async Task<IActionResult> Index(string? texto, string? categoria, bool soloDisponibles)
    {
        var consulta = _db.Libros.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var t = texto.Trim();
            consulta = consulta.Where(l => l.Titulo.Contains(t) || l.Autor.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(categoria))
            consulta = consulta.Where(l => l.Categoria == categoria);

        if (soloDisponibles)
            consulta = consulta.Where(l => l.CantidadDisponible > 0);

        var modelo = new LibroFiltroViewModel
        {
            Texto = texto,
            Categoria = categoria,
            SoloDisponibles = soloDisponibles,
            Libros = await consulta.OrderBy(l => l.Titulo).ToListAsync(),
            Categorias = await _db.Libros.AsNoTracking()
                .Where(l => l.Categoria != null && l.Categoria != "")
                .Select(l => l.Categoria!)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync()
        };

        return View(modelo);
    }

    [Authorize(Roles = Roles.Personal)]
    public IActionResult Crear() => View(new Libro { CantidadTotal = 1, CantidadDisponible = 1 });

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Crear(Libro libro)
    {
        if (libro.CantidadDisponible > libro.CantidadTotal)
            ModelState.AddModelError(nameof(Libro.CantidadDisponible), "Los ejemplares disponibles no pueden superar el total.");

        if (!ModelState.IsValid) return View(libro);

        _db.Libros.Add(libro);
        await _db.SaveChangesAsync();

        await _bitacora.RegistrarAsync("Registrar libro", libro.Titulo, User.IdUsuario(), User.NombreUsuario(), HttpContext.DireccionIp());
        TempData["Mensaje"] = $"Libro «{libro.Titulo}» registrado.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Editar(int id)
    {
        var libro = await _db.Libros.FindAsync(id);
        if (libro is null) return NotFound();
        return View(libro);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Editar(int id, Libro libro)
    {
        if (id != libro.Id) return BadRequest();

        var actual = await _db.Libros.FindAsync(id);
        if (actual is null) return NotFound();

        var prestados = await _db.PrestamosLibros.CountAsync(p => p.LibroId == id && p.Estado == EstadoPrestamo.Activo);

        if (libro.CantidadTotal < prestados)
            ModelState.AddModelError(nameof(Libro.CantidadTotal), $"Hay {prestados} préstamos activos. El total no puede ser menor.");

        if (libro.CantidadDisponible > libro.CantidadTotal)
            ModelState.AddModelError(nameof(Libro.CantidadDisponible), "Los ejemplares disponibles no pueden superar el total.");

        if (!ModelState.IsValid) return View(libro);

        actual.Titulo = libro.Titulo;
        actual.Autor = libro.Autor;
        actual.Categoria = libro.Categoria;
        actual.Anio = libro.Anio;
        actual.CantidadTotal = libro.CantidadTotal;
        actual.CantidadDisponible = libro.CantidadDisponible;

        await _db.SaveChangesAsync();

        await _bitacora.RegistrarAsync("Editar libro", actual.Titulo, User.IdUsuario(), User.NombreUsuario(), HttpContext.DireccionIp());
        TempData["Mensaje"] = $"Libro «{actual.Titulo}» actualizado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var libro = await _db.Libros.FindAsync(id);
        if (libro is null) return NotFound();

        var tienePrestamos = await _db.PrestamosLibros.AnyAsync(p => p.LibroId == id);
        if (tienePrestamos)
        {
            TempData["Error"] = $"No se puede eliminar «{libro.Titulo}»: tiene préstamos registrados.";
            return RedirectToAction(nameof(Index));
        }

        _db.Libros.Remove(libro);
        await _db.SaveChangesAsync();

        await _bitacora.RegistrarAsync("Eliminar libro", libro.Titulo, User.IdUsuario(), User.NombreUsuario(), HttpContext.DireccionIp());
        TempData["Mensaje"] = $"Libro «{libro.Titulo}» eliminado.";
        return RedirectToAction(nameof(Index));
    }
}
