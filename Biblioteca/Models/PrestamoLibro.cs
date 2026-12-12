namespace Biblioteca.Models;

public enum EstadoPrestamo
{
    Activo = 1,
    Devuelto = 2,
    DevueltoConRetraso = 3
}

public class PrestamoLibro
{
    public int Id { get; set; }

    public int LibroId { get; set; }
    public Libro? Libro { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public DateTime FechaPrestamo { get; set; } = DateTime.Now;
    public DateTime FechaLimite { get; set; }
    public DateTime? FechaDevolucion { get; set; }

    public EstadoPrestamo Estado { get; set; } = EstadoPrestamo.Activo;

    public string? Observacion { get; set; }

    /// RN-04: vencido y sin devolver.
    public bool Vencido => Estado == EstadoPrestamo.Activo && FechaLimite.Date < DateTime.Now.Date;
}
