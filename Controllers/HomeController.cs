using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace MusicHubMVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var autenticado = User.Identity?.IsAuthenticated == true;

        if (!autenticado)
            return View("IndexSemLogin");

        ViewBag.NomeUsuario = User.FindFirst(ClaimTypes.Name)?.Value
            ?? User.Identity?.Name
            ?? "ouvinte";

        return View("Index");
    }
}
