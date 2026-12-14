using Biblioteca.Data;
using Biblioteca.Models;
using Biblioteca.Models.ViewModels;
using Biblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Controllers;

[Authorize(Roles = Roles.Todos)]
public class EquiposController : Controller
{
    private readonly BibliotecaContext _db;
    private readonly EquipoService _equipos;
    private readonly CarnetService _carne;
    private readonly BitacoraService _bitacora;

    public EquiposController(BibliotecaContext db, EquipoService equipos, CarnetService carne, BitacoraService bitacora)
    {
        _db = db;
        _equipos = equipos;
        _carne = carne;
        _bitacora = bitacora;
    }

    public async Task<IActionResult> Index(string? mensaje)
    {
        ViewData["Equipos"] = await _db.Equipos.AsNoTracking().OrderBy(e => e.Codigo).ToListAsync();
        ViewData["Asignaciones"] = await _db.AsignacionesEquipos.AsNoTracking()
            .Include(a => a.Equipo)
            .Include(a => a.Usuario)
            .Where(a => a.FechaFin == null)
            .OrderBy(a => a.FechaInicio)
            .ToListAsync();

        return View(new AsignacionEquipoViewModel
        {
            Disponibles = await _db.Equipos.AsNoTracking()
                .Where(e => e.Activo && e.Estado == EstadoEquipo.Disponible)
                .OrderBy(e => e.Codigo)
                .ToListAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Asignar(AsignacionEquipoViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            var errores = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            TempData["Error"] = string.IsNullOrWhiteSpace(errores) ? "Revise el carné y el equipo." : errores;
            return RedirectToAction(nameof(Index));
        }

        var validacion = await _carne.ValidarAsync(modelo.Carne);
        if (!validacion.Valido)
        {
            TempData["Error"] = validacion.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        var resultado = await _equipos.AsignarAsync(validacion.Usuario!.Id, modelo.EquipoId!.Value);

        if (resultado.Ok)
            await _bitacora.RegistrarAsync("Asignar equipo", $"{validacion.Usuario.Carne} - {modelo.EquipoId}", User.IdUsuario(), User.NombreUsuario(), HttpContext.DireccionIp());

        TempData[resultado.Ok ? "Mensaje" : "Error"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Devolver(int id, string? incidencia, bool mantenimiento)
    {
        var resultado = await _equipos.DevolverAsync(id, incidencia, mantenimiento);

        if (resultado.Ok)
            await _bitacora.RegistrarAsync("Devolver equipo", $"Asignación #{id}", User.IdUsuario(), User.NombreUsuario(), HttpContext.DireccionIp());

        TempData[resultado.Ok ? "Mensaje" : "Error"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = Roles.Personal)]
    public IActionResult Crear() => View(new Equipo());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Crear(Equipo equipo)
    {
        if (!ModelState.IsValid) return View(equipo);

        var repetido = await _db.Equipos.AnyAsync(e => e.Codigo == equipo.Codigo);
        if (repetido)
        {
            ModelState.AddModelError(nameof(Equipo.Codigo), "Ya existe un equipo con ese código.");
            return View(equipo);
        }

        _db.Equipos.Add(equipo);
        await _db.SaveChangesAsync();

        await _bitacora.RegistrarAsync("Registrar equipo", equipo.Codigo, User.IdUsuario(), User.NombreUsuario(), HttpContext.DireccionIp());
        TempData["Mensaje"] = $"Equipo {equipo.Codigo} registrado.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Editar(int id)
    {
        var equipo = await _db.Equipos.FindAsync(id);
        if (equipo is null) return NotFound();
        return View(equipo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Editar(int id, Equipo equipo)
    {
        if (id != equipo.Id) return BadRequest();
        if (!ModelState.IsValid) return View(equipo);

        var actual = await _db.Equipos.FindAsync(id);
        if (actual is null) return NotFound();

        if (await _db.Equipos.AnyAsync(e => e.Codigo == equipo.Codigo && e.Id != id))
        {
            ModelState.AddModelError(nameof(Equipo.Codigo), "Ya existe un equipo con ese código.");
            return View(equipo);
        }

        actual.Codigo = equipo.Codigo;
        actual.Descripcion = equipo.Descripcion;
        actual.Estado = equipo.Estado;
        actual.Activo = equipo.Activo;

        await _db.SaveChangesAsync();

        await _bitacora.RegistrarAsync("Editar equipo", actual.Codigo, User.IdUsuario(), User.NombreUsuario(), HttpContext.DireccionIp());
        TempData["Mensaje"] = $"Equipo {actual.Codigo} actualizado.";
        return RedirectToAction(nameof(Index));
    }
}
