namespace Biblioteca.Models;

/// Bitácora de operaciones (RN-11).
public class Bitacora
{
    public int Id { get; set; }
    public int? UsuarioId { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public string? Detalle { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public string? Ip { get; set; }
}
