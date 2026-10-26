using EjemploWeb5_Formularios_1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Drawing;

namespace EjemploWeb5_Formularios_1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AboutMe(int Edad, string color)
        {
            string nombre = "Rosa Rodriguez";
            if (Edad > 18)
            {
                ViewData["Edad"] = "Mayor de edad";
            } else
            {
                ViewData["Edad"] = "Menor de edad";
            }
            ViewData["Color"] = color;
            return View("AboutMe",nombre);
        }
        
        /*
        [HttpPost]
        public IActionResult AboutMeFrm(int Nombre, string Email)
        {
            ViewData["Nombre"] = Nombre;
            ViewData["Email"] = Email;
            return View("AboutMe");
        }
        */
                
        [HttpPost]
        public IActionResult AboutMeFrm(Persona p)
        {
            string nombre = p.Nombre;
            if (p.Edad > 18)
            {
                
                ViewData["Edad"] = "Mayor de edad";
            }
            else
            {
                ViewData["Edad"] = "Menor de edad";
            }

            return View("AboutMe", nombre);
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
