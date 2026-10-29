using Microsoft.AspNetCore.Mvc;
using P3_Ejer_05.Models;
using System.Diagnostics;

namespace P3_Ejer_05.Controllers
{
    public class HomeController : Controller
    {
        private RepositorioUsuarios miRepo;

        public HomeController(RepositorioUsuarios repo)
        {
            miRepo = repo;
        }

        public IActionResult Index()
        {
            return View(miRepo.GetUsuarios());
        }

        public IActionResult Crear()
        {
            return View();
        }

        public IActionResult Editar()
        {
            return View();
        }

        public IActionResult Ver()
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
