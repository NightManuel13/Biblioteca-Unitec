using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required, StringLength(20)]
    [Display(Name = "Carné")]
    public string Carne { get; set; } = string.Empty;

    [Required, StringLength(120)]
    [Display(Name = "Nombre completo")]
    public string Nombre { get; set; } = string.Empty;

    [EmailAddress, StringLength(120)]
    public string? Correo { get; set; }

    public Rol Rol { get; set; } = Rol.Estudiante;

    /// Si el carné está activo (RN-01).
    public bool Activo { get; set; } = true;

    public string ContrasenaHash { get; set; } = string.Empty;
    public string ContrasenaSalt { get; set; } = string.Empty;

    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public ICollection<PrestamoLibro> Prestamos { get; set; } = new List<PrestamoLibro>();
}
