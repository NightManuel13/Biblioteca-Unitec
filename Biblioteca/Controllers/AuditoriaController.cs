using System.Text;
using Biblioteca.Data;
using Biblioteca.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Controllers;

[Authorize(Roles = Roles.Administrador + "," + Roles.Auditor)]
public class AuditoriaController : Controller
{
    private readonly BibliotecaContext _db;

    public AuditoriaController(BibliotecaContext db) => _db = db;

    public async Task<IActionResult> Index(string? usuario, string? accion, DateTime? desde, DateTime? hasta)
    {
        ViewData["Usuario"] = usuario;
        ViewData["Accion"] = accion;
        ViewData["Desde"] = desde?.ToString("yyyy-MM-dd");
        ViewData["Hasta"] = hasta?.ToString("yyyy-MM-dd");
        ViewData["Acciones"] = await _db.Bitacora.AsNoTracking()
            .Select(b => b.Accion).Distinct().OrderBy(a => a).ToListAsync();

        return View(await Filtrar(usuario, accion, desde, hasta).Take(200).ToListAsync());
    }

    public async Task<IActionResult> Exportar(string? usuario, string? accion, DateTime? desde, DateTime? hasta)
    {
        var registros = await Filtrar(usuario, accion, desde, hasta).ToListAsync();

        var csv = new StringBuilder();
        csv.AppendLine("Fecha;Usuario;Accion;Detalle;IP");
        foreach (var b in registros)
            csv.AppendLine($"{b.Fecha:dd/MM/yyyy HH:mm};{b.Usuario};{b.Accion};{b.Detalle};{b.Ip}");

        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
        return File(bytes, "text/csv", $"bitacora-{DateTime.Now:yyyyMMdd-HHmm}.csv");
    }

    private IQueryable<Bitacora> Filtrar(string? usuario, string? accion, DateTime? desde, DateTime? hasta)
    {
        var consulta = _db.Bitacora.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(usuario))
            consulta = consulta.Where(b => b.Usuario.Contains(usuario.Trim()));

        if (!string.IsNullOrWhiteSpace(accion))
            consulta = consulta.Where(b => b.Accion == accion);

        if (desde.HasValue)
            consulta = consulta.Where(b => b.Fecha >= desde.Value.Date);

        if (hasta.HasValue)
            consulta = consulta.Where(b => b.Fecha < hasta.Value.Date.AddDays(1));

        return consulta.OrderByDescending(b => b.Fecha);
    }
}
