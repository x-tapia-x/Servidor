using Microsoft.AspNetCore.Mvc;
using Practica2_1_1.Models;
using Practica2_1_1.Servicios;
using System.Diagnostics;

namespace Practica2_1_1.Controllers
{
    public class HomeController : Controller
    {
        RepositorioProductos miRepo;
        public HomeController(RepositorioProductos repo)
        {
            miRepo = repo;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
