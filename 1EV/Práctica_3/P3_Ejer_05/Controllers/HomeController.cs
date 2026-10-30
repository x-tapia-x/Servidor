using Microsoft.AspNetCore.Mvc;
using P3_Ejer_05.Models;
using P3_Ejer_05.Servicios;
using System.Diagnostics;

namespace P3_Ejer_05.Controllers
{
    public class HomeController : Controller
    {
        private RepositorioAlumnos miRepo;

        public HomeController(RepositorioAlumnos repo)
        {
            miRepo = repo;
        }

        public IActionResult Index()
        {
            return View(miRepo.GetAlumnos());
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
