using Microsoft.AspNetCore.Mvc;
using MiPortafolio2.Models;
using MiPortafolio2.Servicios;
using System.Diagnostics;

namespace MiPortafolio2.Controllers
{
    public class HomeController : Controller
    {
        RepositorioPersona miRepo;
        public HomeController(RepositorioPersona repo)
        {
            miRepo = repo;
        }

        public IActionResult Index()
        {
            Portafolio portafolio = miRepo.GetPortafolio();
            return View(portafolio);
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
