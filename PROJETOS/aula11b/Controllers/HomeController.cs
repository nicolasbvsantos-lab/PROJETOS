using Microsoft.AspNetCore.Mvc;
using aula11b.DTO;

namespace aula11.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Login");
    }

    public IActionResult Cadastro()
    {
        return View(new CadastroUsuarioDTO());
    }
}
