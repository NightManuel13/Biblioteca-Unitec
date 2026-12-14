using Biblioteca.Data;
using Biblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Services;

/// Costo y control de las solicitudes de impresión (RN-07, RN-08, RN-09).
public class ImpresionService
{
    private readonly BibliotecaContext _db;

    public ImpresionService(BibliotecaContext db) => _db = db;

    public async Task<TarifaImpresion?> TarifaActivaAsync() =>
        await _db.TarifasImpresion.AsNoTracking().FirstOrDefaultAsync(t => t.Activa);

    public decimal CalcularCosto(TarifaImpresion? tarifa, int paginas, int copias, bool color, bool dobleCara)
    {
        if (tarifa is null) return 0m;

        var precio = (color, dobleCara) switch
        {
            (false, false) => tarifa.PrecioPaginaBlancoNegro,
            (false, true) => tarifa.PrecioPaginaBlancoNegroDobleCara,
            (true, false) => tarifa.PrecioPaginaColor,
            (true, true) => tarifa.PrecioPaginaColorDobleCara
        };

        return precio * paginas * copias;
    }

    public async Task<(ResultadoOperacion Resultado, SolicitudImpresion? Solicitud)> CrearAsync(
        int usuarioId, int paginas, int copias, bool color, bool dobleCara)
    {
        if (paginas < 1 || copias < 1)
            return (ResultadoOperacion.Error("Las páginas y las copias deben ser mayores que cero."), null);

        if (!await _db.Usuarios.AnyAsync(u => u.Id == usuarioId && u.Activo))
            return (ResultadoOperacion.Error("El carné no está registrado o no está activo."), null);

        var tarifa = await TarifaActivaAsync();
        if (tarifa is null)
            return (ResultadoOperacion.Error("No hay una tarifa de impresión activa. Consulte al administrador."), null);

        var solicitud = new SolicitudImpresion
        {
            UsuarioId = usuarioId,
            Paginas = paginas,
            Copias = copias,
            Color = color,
            DobleCara = dobleCara,
            Costo = CalcularCosto(tarifa, paginas, copias, color, dobleCara),
            Pagado = false,
            Estado = EstadoImpresion.Pendiente,
            Fecha = DateTime.Now
        };

        _db.SolicitudesImpresion.Add(solicitud);
        await _db.SaveChangesAsync();

        return (ResultadoOperacion.Exito(
            $"Solicitud #{solicitud.Id} registrada. Cobrar C$ {solicitud.Costo:N2} antes de imprimir."), solicitud);
    }

    public async Task<ResultadoOperacion> RegistrarPagoAsync(int id)
    {
        var solicitud = await _db.SolicitudesImpresion.FirstOrDefaultAsync(s => s.Id == id);
        if (solicitud is null) return ResultadoOperacion.Error("La solicitud no existe.");
        if (solicitud.Estado == EstadoImpresion.Cancelada)
            return ResultadoOperacion.Error("La solicitud está cancelada.");
        if (solicitud.Pagado) return ResultadoOperacion.Error("La solicitud ya está pagada.");

        solicitud.Pagado = true;
        await _db.SaveChangesAsync();
        return ResultadoOperacion.Exito($"Pago de la solicitud #{id} registrado.");
    }

    /// RN-08: no se imprime sin pago confirmado.
    public async Task<ResultadoOperacion> CambiarEstadoAsync(int id, EstadoImpresion nuevoEstado)
    {
        var solicitud = await _db.SolicitudesImpresion.FirstOrDefaultAsync(s => s.Id == id);
        if (solicitud is null) return ResultadoOperacion.Error("La solicitud no existe.");
        if (solicitud.Estado == EstadoImpresion.Completada)
            return ResultadoOperacion.Error("La solicitud ya está completada.");
        if (solicitud.Estado == EstadoImpresion.Cancelada && nuevoEstado != EstadoImpresion.Cancelada)
            return ResultadoOperacion.Error("La solicitud está cancelada.");

        if ((nuevoEstado == EstadoImpresion.EnProceso || nuevoEstado == EstadoImpresion.Completada) && !solicitud.Pagado)
            return ResultadoOperacion.Error("Primero debe registrar el pago de la solicitud (RN-08).");

        solicitud.Estado = nuevoEstado;
        await _db.SaveChangesAsync();
        return ResultadoOperacion.Exito($"Solicitud #{id}: estado {nuevoEstado}.");
    }
}
