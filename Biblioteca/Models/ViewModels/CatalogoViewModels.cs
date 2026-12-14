using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models.ViewModels;

public class LibroFiltroViewModel
{
    public string? Texto { get; set; }
    public string? Categoria { get; set; }
    public bool SoloDisponibles { get; set; }
    public List<Libro> Libros { get; set; } = new();
    public List<string> Categorias { get; set; } = new();
}

public class NuevoPrestamoViewModel
{
    [Required(ErrorMessage = "Escriba el carné del usuario.")]
    [Display(Name = "Carné")]
    public string Carne { get; set; } = string.Empty;

    [Required(ErrorMessage = "Seleccione el libro.")]
    [Display(Name = "Libro")]
    public int? LibroId { get; set; }

    [StringLength(200)]
    public string? Observacion { get; set; }

    public List<Libro> LibrosDisponibles { get; set; } = new();
    public int PlazoDias { get; set; } = 3;
}

public class PrestamoListaViewModel
{
    public string Filtro { get; set; } = "activos";
    public string? Texto { get; set; }
    public List<PrestamoLibro> Prestamos { get; set; } = new();
    public int Activos { get; set; }
    public int Vencidos { get; set; }
    public int Historico { get; set; }
}

public class AsignacionEquipoViewModel
{
    [Required(ErrorMessage = "Escriba el carné del usuario.")]
    [Display(Name = "Carné")]
    public string Carne { get; set; } = string.Empty;

    [Required(ErrorMessage = "Seleccione el equipo.")]
    [Display(Name = "Equipo")]
    public int? EquipoId { get; set; }

    public List<Equipo> Disponibles { get; set; } = new();
}

public class ImpresionViewModel
{
    [Required(ErrorMessage = "Escriba el carné del solicitante.")]
    [Display(Name = "Carné")]
    public string Carne { get; set; } = string.Empty;

    [Range(1, 10000, ErrorMessage = "Las páginas deben ser mayores que cero.")]
    [Display(Name = "Páginas")]
    public int Paginas { get; set; } = 1;

    [Range(1, 10000, ErrorMessage = "Las copias deben ser mayores que cero.")]
    [Display(Name = "Copias")]
    public int Copias { get; set; } = 1;

    [Display(Name = "A color")]
    public bool Color { get; set; }

    [Display(Name = "Doble cara")]
    public bool DobleCara { get; set; }

    public List<SolicitudImpresion> Solicitudes { get; set; } = new();
    public TarifaImpresion? Tarifa { get; set; }
}

public class VentaViewModel
{
    [Display(Name = "Carné del cliente (opcional)")]
    public string? Carne { get; set; }

    [StringLength(200)]
    public string? Observacion { get; set; }

    public List<Producto> Productos { get; set; } = new();
    public int[] ProductoIds { get; set; } = Array.Empty<int>();
    public int[] Cantidades { get; set; } = Array.Empty<int>();
}
