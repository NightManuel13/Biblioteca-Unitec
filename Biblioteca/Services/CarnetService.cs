using Biblioteca.Data;
using Biblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Services;

public record ResultadoCarnet(bool Valido, string Mensaje, Usuario? Usuario = null);

/// Validación del carné del estudiante o docente (RN-01).
public class CarnetService
{
    private readonly BibliotecaContext _db;

    public CarnetService(BibliotecaContext db) => _db = db;

    public async Task<ResultadoCarnet> ValidarAsync(string carne)
    {
        var usuario = await _db.Usuarios.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Carne == carne.Trim());

        if (usuario is null)
            return new ResultadoCarnet(false, "El carné no está registrado en el sistema.");

        if (!usuario.Activo)
            return new ResultadoCarnet(false, "El carné no está activo. Consulte en administración.", usuario);

        var conMora = await _db.PrestamosLibros.AsNoTracking()
            .AnyAsync(p => p.UsuarioId == usuario.Id
                           && p.Estado == EstadoPrestamo.Activo
                           && p.FechaLimite < DateTime.Now.Date);

        if (conMora)
            return new ResultadoCarnet(false, "El estudiante tiene un préstamo vencido pendiente.", usuario);

        return new ResultadoCarnet(true, "Carné válido.", usuario);
    }
}
