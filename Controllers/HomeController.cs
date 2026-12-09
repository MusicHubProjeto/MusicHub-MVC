using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace MusicHubMVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
