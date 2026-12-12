using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models;

public class Venta
{
    public int Id { get; set; }
    public int? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;

    [Range(0, 1000000)]
    public decimal Total { get; set; }

    public string? Comprobante { get; set; }

    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
}

public class DetalleVenta
{
    public int Id { get; set; }
    public int VentaId { get; set; }
    public Venta? Venta { get; set; }

    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }

    [Range(1, 10000)]
    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }
}
