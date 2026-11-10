using Ejemplo_LinQ.Models;
using Ejemplo_LinQ.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Ejemplo_LinQ.Controllers
{
    public class HomeController : Controller
    {
        private EjemplosLinQ datos;
        public HomeController(EjemplosLinQ datos)
        {
            this.datos = datos;
        }
        public IActionResult Index()
        {
            List<string> frutas = datos.GetStart("M");
            return View(frutas);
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
