using System.Security.Claims;

namespace Biblioteca.Services;

/// Datos del usuario conectado, para la bitácora (RN-11).
public static class UsuarioExtensions
{
    public static int? IdUsuario(this ClaimsPrincipal usuario) =>
        int.TryParse(usuario.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : null;

    public static string NombreUsuario(this ClaimsPrincipal usuario) =>
        usuario.Identity?.Name ?? "Sistema";

    public static string? DireccionIp(this HttpContext contexto) =>
        contexto.Connection.RemoteIpAddress?.ToString();
}
