using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Controllers;

[Authorize(Roles = Models.Roles.Todos)]
public class ImpresionesController : Controller
{
    public IActionResult Index() => View();
}
