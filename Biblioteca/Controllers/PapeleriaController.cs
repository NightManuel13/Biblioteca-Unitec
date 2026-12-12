using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Controllers;

[Authorize(Roles = Models.Roles.Todos)]
public class PapeleriaController : Controller
{
    public IActionResult Index() => View();
}
