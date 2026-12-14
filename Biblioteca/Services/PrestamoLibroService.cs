using Biblioteca.Data;
using Biblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Services;

/// Reglas de préstamo y devolución de libros (RN-01, RN-02, RN-03, RN-04).
public class PrestamoLibroService
{
    private readonly BibliotecaContext _db;

    public PrestamoLibroService(BibliotecaContext db) => _db = db;

    public async Task<bool> TienePrestamosVencidosAsync(int usuarioId) =>
        await _db.PrestamosLibros.AsNoTracking()
            .AnyAsync(p => p.UsuarioId == usuarioId
                           && p.Estado == EstadoPrestamo.Activo
                           && p.FechaLimite < DateTime.Now.Date);

    /// Préstamos activos de un libro, para mostrar el estado en el catálogo.
    public async Task<int> ContarActivosPorLibroAsync(int libroId) =>
        await _db.PrestamosLibros.AsNoTracking()
            .CountAsync(p => p.LibroId == libroId && p.Estado == EstadoPrestamo.Activo);

    /// Registra el préstamo: valida carné (RN-01), stock (RN-02) y fija la fecha límite (RN-03).
    public async Task<(ResultadoOperacion Resultado, PrestamoLibro? Prestamo)> PrestarAsync(
        int usuarioId, int libroId, int plazoDias, string? observacion = null)
    {
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioId);
        if (usuario is null)
            return (ResultadoOperacion.Error("El usuario no existe."), null);

        if (!usuario.Activo)
            return (ResultadoOperacion.Error("El carné no está activo."), null);

        if (await TienePrestamosVencidosAsync(usuarioId))
            return (ResultadoOperacion.Error("El usuario tiene un préstamo vencido pendiente. No se puede prestar."), null);

        var libro = await _db.Libros.FirstOrDefaultAsync(l => l.Id == libroId);
        if (libro is null)
            return (ResultadoOperacion.Error("El libro no existe."), null);

        if (libro.CantidadDisponible <= 0)
            return (ResultadoOperacion.Error($"No hay ejemplares disponibles de «{libro.Titulo}»."), null);

        var prestamo = new PrestamoLibro
        {
            LibroId = libro.Id,
            UsuarioId = usuario.Id,
            FechaPrestamo = DateTime.Now,
            FechaLimite = DateTime.Now.Date.AddDays(Math.Max(plazoDias, 1)),
            Estado = EstadoPrestamo.Activo,
            Observacion = observacion
        };

        libro.CantidadDisponible--;
        prestamo.Libro = libro;
        prestamo.Usuario = usuario;
        _db.PrestamosLibros.Add(prestamo);
        await _db.SaveChangesAsync();

        return (ResultadoOperacion.Exito(
            $"Préstamo registrado. Devolver antes del {prestamo.FechaLimite:dd/MM/yyyy}."), prestamo);
    }

    /// Registra la devolución y devuelve el ejemplar al inventario (RN-02, RN-04).
    public async Task<ResultadoOperacion> DevolverAsync(int prestamoId, string? observacion = null)
    {
        var prestamo = await _db.PrestamosLibros
            .Include(p => p.Libro)
            .Include(p => p.Usuario)
            .FirstOrDefaultAsync(p => p.Id == prestamoId);

        if (prestamo is null)
            return ResultadoOperacion.Error("El préstamo no existe.");

        if (prestamo.Estado != EstadoPrestamo.Activo)
            return ResultadoOperacion.Error("Este préstamo ya fue devuelto.");

        var atrasado = prestamo.FechaLimite.Date < DateTime.Now.Date;
        prestamo.FechaDevolucion = DateTime.Now;
        prestamo.Estado = atrasado ? EstadoPrestamo.DevueltoConRetraso : EstadoPrestamo.Devuelto;

        if (!string.IsNullOrWhiteSpace(observacion))
            prestamo.Observacion = observacion.Trim();

        if (prestamo.Libro is not null && prestamo.Libro.CantidadDisponible < prestamo.Libro.CantidadTotal)
            prestamo.Libro.CantidadDisponible++;

        await _db.SaveChangesAsync();

        var nombre = prestamo.Libro?.Titulo ?? "el libro";
        return atrasado
            ? ResultadoOperacion.Exito($"Devolución de «{nombre}» registrada con retraso.")
            : ResultadoOperacion.Exito($"Devolución de «{nombre}» registrada.");
    }
}
