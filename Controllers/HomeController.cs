using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MusicHubMVC.Models;

namespace MusicHubMVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

   
}
