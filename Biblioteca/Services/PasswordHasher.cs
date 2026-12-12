using System.Security.Cryptography;

namespace Biblioteca.Services;

/// Hash de contraseñas con PBKDF2 (requisito no funcional de seguridad).
public static class PasswordHasher
{
    private const int Iteraciones = 100_000;
    private const int TamanoClave = 32;

    public static (string hash, string salt) Crear(string contrasena)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(contrasena, salt, Iteraciones, HashAlgorithmName.SHA256, TamanoClave);
        return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
    }

    public static bool Verificar(string contrasena, string hashBase64, string saltBase64)
    {
        if (string.IsNullOrEmpty(hashBase64) || string.IsNullOrEmpty(saltBase64)) return false;

        var salt = Convert.FromBase64String(saltBase64);
        var esperado = Convert.FromBase64String(hashBase64);
        var calculado = Rfc2898DeriveBytes.Pbkdf2(contrasena, salt, Iteraciones, HashAlgorithmName.SHA256, TamanoClave);

        return CryptographicOperations.FixedTimeEquals(esperado, calculado);
    }
}
