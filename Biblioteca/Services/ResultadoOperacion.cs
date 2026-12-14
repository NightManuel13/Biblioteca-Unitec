namespace Biblioteca.Services;

/// Resultado de una operación de negocio: si funcionó y el mensaje para el usuario.
public record ResultadoOperacion(bool Ok, string Mensaje)
{
    public static ResultadoOperacion Exito(string mensaje) => new(true, mensaje);
    public static ResultadoOperacion Error(string mensaje) => new(false, mensaje);
}
