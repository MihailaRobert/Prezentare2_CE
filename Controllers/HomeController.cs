using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Filme.Models;

namespace Filme.Controllers;

public class HomeController : Controller


// Logger-ul folosit pentru a scrie mesaje în consola serverului (util pentru debugging/erori)
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    //  Pagina principală (fără View)
    public IActionResult Index()
    {
        return Content(" Aplicația rulează corect! Accesează /api/filme pentru a vedea datele din baza de date SQLite.");
    }

    //  Pagina Privacy (fără View)
    public IActionResult Privacy()
    {
        return Content(" Pagina Privacy — aplicația este funcțională, dar fără View asociat.");
    }
}
