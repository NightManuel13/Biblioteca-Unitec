using Biblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Data;

public class BibliotecaContext : DbContext
{
    public BibliotecaContext(DbContextOptions<BibliotecaContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Bitacora> Bitacora => Set<Bitacora>();
    public DbSet<Libro> Libros => Set<Libro>();
    public DbSet<PrestamoLibro> PrestamosLibros => Set<PrestamoLibro>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetalleVentas => Set<DetalleVenta>();
    public DbSet<Equipo> Equipos => Set<Equipo>();
    public DbSet<AsignacionEquipo> AsignacionesEquipos => Set<AsignacionEquipo>();
    public DbSet<SolicitudImpresion> SolicitudesImpresion => Set<SolicitudImpresion>();
    public DbSet<TarifaImpresion> TarifasImpresion => Set<TarifaImpresion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Carne)
            .IsUnique();

        modelBuilder.Entity<Producto>().Property(p => p.Precio).HasPrecision(10, 2);
        modelBuilder.Entity<Venta>().Property(v => v.Total).HasPrecision(10, 2);
        modelBuilder.Entity<DetalleVenta>().Property(d => d.PrecioUnitario).HasPrecision(10, 2);
        modelBuilder.Entity<SolicitudImpresion>().Property(s => s.Costo).HasPrecision(10, 2);
        modelBuilder.Entity<TarifaImpresion>().Property(t => t.PrecioPaginaBlancoNegro).HasPrecision(10, 2);
        modelBuilder.Entity<TarifaImpresion>().Property(t => t.PrecioPaginaColor).HasPrecision(10, 2);
        modelBuilder.Entity<TarifaImpresion>().Property(t => t.PrecioPaginaBlancoNegroDobleCara).HasPrecision(10, 2);
        modelBuilder.Entity<TarifaImpresion>().Property(t => t.PrecioPaginaColorDobleCara).HasPrecision(10, 2);
    }
}
