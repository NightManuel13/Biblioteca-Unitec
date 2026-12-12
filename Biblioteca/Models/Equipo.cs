using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models;

public enum EstadoEquipo
{
    Disponible = 1,
    EnUso = 2,
    EnMantenimiento = 3
}

public class Equipo
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    [Display(Name = "Código")]
    public string Codigo { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string Descripcion { get; set; } = string.Empty;

    public EstadoEquipo Estado { get; set; } = EstadoEquipo.Disponible;

    public bool Activo { get; set; } = true;
}

public class AsignacionEquipo
{
    public int Id { get; set; }

    public int EquipoId { get; set; }
    public Equipo? Equipo { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public DateTime FechaInicio { get; set; } = DateTime.Now;
    public DateTime? FechaFin { get; set; }

    /// RN-06: incidencia al devolver el equipo.
    public string? Incidencia { get; set; }
}
