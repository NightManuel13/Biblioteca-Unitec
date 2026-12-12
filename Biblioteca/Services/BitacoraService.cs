using Biblioteca.Data;
using Biblioteca.Models;

namespace Biblioteca.Services;

/// Registro de operaciones en la bitácora (RN-11).
public class BitacoraService
{
    private readonly BibliotecaContext _db;

    public BitacoraService(BibliotecaContext db) => _db = db;

    public async Task RegistrarAsync(string accion, string? detalle = null, int? usuarioId = null,
        string usuario = "Sistema", string? ip = null)
    {
        _db.Bitacora.Add(new Bitacora
        {
            UsuarioId = usuarioId,
            Usuario = usuario,
            Accion = accion,
            Detalle = detalle,
            Ip = ip
        });
        await _db.SaveChangesAsync();
    }
}
