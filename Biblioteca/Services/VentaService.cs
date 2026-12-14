using Biblioteca.Data;
using Biblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Services;

/// Venta de papelería con descuento de inventario (RN-10).
public class VentaService
{
    private readonly BibliotecaContext _db;

    public VentaService(BibliotecaContext db) => _db = db;

    public async Task<(ResultadoOperacion Resultado, int VentaId)> RegistrarAsync(
        int? usuarioId, IReadOnlyList<(int ProductoId, int Cantidad)> items)
    {
        var lineas = items.Where(i => i.Cantidad > 0).ToList();
        if (lineas.Count == 0)
            return (ResultadoOperacion.Error("Agregue al menos un producto con cantidad mayor que cero."), 0);

        var venta = new Venta
        {
            UsuarioId = usuarioId,
            Fecha = DateTime.Now,
            Comprobante = $"VTA-{DateTime.Now:yyyyMMddHHmmss}"
        };

        foreach (var linea in lineas)
        {
            var producto = await _db.Productos.FirstOrDefaultAsync(p => p.Id == linea.ProductoId);
            if (producto is null || !producto.Activo)
                return (ResultadoOperacion.Error("Uno de los productos ya no está disponible."), 0);

            if (producto.Existencias < linea.Cantidad)
                return (ResultadoOperacion.Error(
                    $"No hay existencias de «{producto.Nombre}». Disponible: {producto.Existencias}."), 0);

            producto.Existencias -= linea.Cantidad;
            venta.Detalles.Add(new DetalleVenta
            {
                ProductoId = producto.Id,
                Cantidad = linea.Cantidad,
                PrecioUnitario = producto.Precio
            });
            venta.Total += producto.Precio * linea.Cantidad;
        }

        _db.Ventas.Add(venta);
        await _db.SaveChangesAsync();

        return (ResultadoOperacion.Exito(
            $"Venta {venta.Comprobante} registrada por C$ {venta.Total:N2}."), venta.Id);
    }
}
