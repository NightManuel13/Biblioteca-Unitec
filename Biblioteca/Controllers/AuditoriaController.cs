using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Controllers;

[Authorize(Roles = Models.Roles.Administrador + "," + Models.Roles.Auditor)]
public class AuditoriaController : Controller
{
    public IActionResult Index() => View();
}
