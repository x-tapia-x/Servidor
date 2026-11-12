using GestorDeTareasPersonales_PorAtributos.Models;
using GestorDeTareasPersonales_PorAtributos.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GestorDeTareasPersonales_PorAtributos.Controllers
{
    public class HomeController : Controller
    {
        RepositorioTareas miRepo;
        public HomeController(RepositorioTareas repo)
        {
            miRepo = repo;
        }

        public IActionResult Index()
        {
            return View(miRepo.GetTareas());
        }

        public IActionResult CambiarEstado(int id)
        {
            // 1. Llamamos al servicio para cambiar el estado
           miRepo.CambiarEstado(id);

            // 2. Volvemos a cargar la vista del listado (Index) para ver el cambio
            return RedirectToAction("Index");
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
