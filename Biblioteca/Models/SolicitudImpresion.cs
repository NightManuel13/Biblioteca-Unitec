using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models;

public enum EstadoImpresion
{
    Pendiente = 1,
    EnProceso = 2,
    Completada = 3,
    Cancelada = 4
}

public class SolicitudImpresion
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    [Range(1, 10000)]
    public int Paginas { get; set; } = 1;

    [Range(1, 10000)]
    public int Copias { get; set; } = 1;

    public bool Color { get; set; }
    public bool DobleCara { get; set; }

    /// RN-07: costo calculado por servicio.
    public decimal Costo { get; set; }

    public bool Pagado { get; set; }
    public EstadoImpresion Estado { get; set; } = EstadoImpresion.Pendiente;
    public string? Incidencia { get; set; }

    public DateTime Fecha { get; set; } = DateTime.Now;
}

public class TarifaImpresion
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Nombre { get; set; } = "Tarifa general";

    [Range(0, 1000)]
    public decimal PrecioPaginaBlancoNegro { get; set; }

    [Range(0, 1000)]
    public decimal PrecioPaginaColor { get; set; }

    [Range(0, 1000)]
    public decimal PrecioPaginaBlancoNegroDobleCara { get; set; }

    [Range(0, 1000)]
    public decimal PrecioPaginaColorDobleCara { get; set; }

    public bool Activa { get; set; } = true;
}
