using Biblioteca.Data;
using Biblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Services;

/// Asignación y devolución de equipos (RN-05, RN-06).
public class EquipoService
{
    private readonly BibliotecaContext _db;

    public EquipoService(BibliotecaContext db) => _db = db;

    public async Task<ResultadoOperacion> AsignarAsync(int usuarioId, int equipoId)
    {
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioId);
        if (usuario is null) return ResultadoOperacion.Error("El usuario no existe.");
        if (!usuario.Activo) return ResultadoOperacion.Error("El carné no está activo.");

        if (await _db.PrestamosLibros.AnyAsync(p => p.UsuarioId == usuarioId
                                                    && p.Estado == EstadoPrestamo.Activo
                                                    && p.FechaLimite < DateTime.Now.Date))
            return ResultadoOperacion.Error("El usuario tiene un préstamo vencido pendiente.");

        var equipo = await _db.Equipos.FirstOrDefaultAsync(e => e.Id == equipoId);
        if (equipo is null) return ResultadoOperacion.Error("El equipo no existe.");
        if (!equipo.Activo) return ResultadoOperacion.Error("El equipo está dado de baja.");
        if (equipo.Estado != EstadoEquipo.Disponible)
            return ResultadoOperacion.Error($"El equipo {equipo.Codigo} no está disponible ahora.");

        _db.AsignacionesEquipos.Add(new AsignacionEquipo
        {
            EquipoId = equipo.Id,
            UsuarioId = usuario.Id,
            FechaInicio = DateTime.Now
        });

        equipo.Estado = EstadoEquipo.EnUso;
        await _db.SaveChangesAsync();

        return ResultadoOperacion.Exito($"Equipo {equipo.Codigo} asignado a {usuario.Nombre}.");
    }

    /// Devuelve el equipo: disponible o a mantenimiento si hubo incidencia (RN-06).
    public async Task<ResultadoOperacion> DevolverAsync(int asignacionId, string? incidencia, bool enviarAMantenimiento)
    {
        var asignacion = await _db.AsignacionesEquipos
            .Include(a => a.Equipo)
            .Include(a => a.Usuario)
            .FirstOrDefaultAsync(a => a.Id == asignacionId);

        if (asignacion is null) return ResultadoOperacion.Error("La asignación no existe.");
        if (asignacion.FechaFin is not null) return ResultadoOperacion.Error("Este equipo ya fue devuelto.");

        asignacion.FechaFin = DateTime.Now;
        asignacion.Incidencia = string.IsNullOrWhiteSpace(incidencia) ? null : incidencia.Trim();

        if (asignacion.Equipo is not null)
            asignacion.Equipo.Estado = enviarAMantenimiento || !string.IsNullOrWhiteSpace(asignacion.Incidencia)
                ? EstadoEquipo.EnMantenimiento
                : EstadoEquipo.Disponible;

        await _db.SaveChangesAsync();

        var estado = asignacion.Equipo?.Estado == EstadoEquipo.EnMantenimiento ? "a mantenimiento" : "disponible";
        return ResultadoOperacion.Exito($"Equipo {asignacion.Equipo?.Codigo} devuelto. Estado: {estado}.");
    }
}
