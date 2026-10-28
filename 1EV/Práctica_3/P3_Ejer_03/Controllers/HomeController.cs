using Microsoft.AspNetCore.Mvc;
using P3_Ejer_03.Models;
using System.Diagnostics;

namespace P3_Ejer_03.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult PerfilUsuario(Usuario u)
        {
            return View("PerfilUsuario",u);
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
