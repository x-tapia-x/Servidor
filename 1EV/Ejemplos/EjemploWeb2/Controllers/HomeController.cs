using EjemploWeb2.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EjemploWeb2.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            String nombre = "Geison";
            ViewData["edad"] = 22;
            return View("Index", nombre);
        }

        public IActionResult PasoModelos()
        {
            Usuario u = new Usuario()
            {
                UserName = "Geison Tapia",
                Edad = 22
            };
            return View("PasoModelos", u);
        }

        public IActionResult PasoModelos2()
        {
            Usuario u = new Usuario()
            {
                UserName = "Geison Tapia",
                Edad = 22
            };
            return View("PasoModelos2", u);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
