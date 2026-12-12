using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Escriba el carné o usuario.")]
    [Display(Name = "Carné o usuario")]
    public string Carne { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escriba la contraseña.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Contrasena { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
