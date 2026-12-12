using System.Security.Claims;
using Biblioteca.Models;
using Biblioteca.Models.ViewModels;
using Biblioteca.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Controllers;

public class AccountController : Controller
{
    private readonly Data.BibliotecaContext _db;
    private readonly BitacoraService _bitacora;

    public AccountController(Data.BibliotecaContext db, BitacoraService bitacora)
    {
        _db = db;
        _bitacora = bitacora;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel modelo)
    {
        if (!ModelState.IsValid) return View(modelo);

        var clave = modelo.Carne.Trim();
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Carne == clave || u.Correo == clave);

        if (usuario is null || !PasswordHasher.Verificar(modelo.Contrasena, usuario.ContrasenaHash, usuario.ContrasenaSalt))
        {
            ModelState.AddModelError(string.Empty, "Carné o contraseña incorrectos.");
            return View(modelo);
        }

        if (!usuario.Activo)
        {
            ModelState.AddModelError(string.Empty, "El usuario no está activo. Consulte al administrador.");
            return View(modelo);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Nombre),
            new(ClaimTypes.Role, usuario.Rol.ToString()),
            new("Carne", usuario.Carne)
        };

        var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identidad));

        await _bitacora.RegistrarAsync("Inicio de sesión", $"Rol: {usuario.Rol}", usuario.Id, usuario.Nombre,
            HttpContext.Connection.RemoteIpAddress?.ToString());

        if (!string.IsNullOrEmpty(modelo.ReturnUrl) && Url.IsLocalUrl(modelo.ReturnUrl))
            return Redirect(modelo.ReturnUrl);

        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _bitacora.RegistrarAsync("Cierre de sesión");
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    public IActionResult AccesoDenegado() => View();
}
