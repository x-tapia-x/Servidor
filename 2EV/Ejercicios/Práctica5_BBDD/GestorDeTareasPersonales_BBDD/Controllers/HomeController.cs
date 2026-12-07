using GestorDeTareasPersonales_BBDD.Models;
using GestorDeTareasPersonales_BBDD.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GestorDeTareasPersonales_BBDD.Controllers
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
            var tareas = miRepo.GetTareas();
            return View(tareas);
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
