using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models;

public class Producto
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(60)]
    public string? Categoria { get; set; }

    [Range(0, 100000)]
    public decimal Precio { get; set; }

    [Range(0, 100000)]
    public int Existencias { get; set; }

    public bool Activo { get; set; } = true;
}
