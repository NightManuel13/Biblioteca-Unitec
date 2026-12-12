using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models;

public class Libro
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Titulo { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string Autor { get; set; } = string.Empty;

    [StringLength(60)]
    public string? Categoria { get; set; }

    [StringLength(20)]
    public string? Anio { get; set; }

    [Range(0, 9999)]
    public int CantidadTotal { get; set; }

    /// Ejemplares libres para prestar (RN-02).
    [Range(0, 9999)]
    public int CantidadDisponible { get; set; }

    public bool Disponible => CantidadDisponible > 0;
}
