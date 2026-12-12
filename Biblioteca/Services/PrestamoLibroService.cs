using Biblioteca.Data;
using Biblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Services;

/// Reglas de préstamo y devolución de libros (RN-02, RN-03, RN-04).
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
}
