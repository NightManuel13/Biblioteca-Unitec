namespace Biblioteca.Models;

/// Roles del sistema (Tabla 9 del expediente).
public enum Rol
{
    Administrador = 1,
    Bibliotecario = 2,
    Estudiante = 3,
    Docente = 4,
    Auditor = 5
}

public static class Roles
{
    public const string Administrador = nameof(Rol.Administrador);
    public const string Bibliotecario = nameof(Rol.Bibliotecario);
    public const string Estudiante = nameof(Rol.Estudiante);
    public const string Docente = nameof(Rol.Docente);
    public const string Auditor = nameof(Rol.Auditor);

    public const string Personal = Administrador + "," + Bibliotecario;
    public const string SoloLectura = Estudiante + "," + Docente + "," + Auditor;
    public const string Todos = Administrador + "," + Bibliotecario + "," + Estudiante + "," + Docente + "," + Auditor;
}
