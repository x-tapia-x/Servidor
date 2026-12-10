using AlquilerDePeliculas.Models;
using AlquilerDePeliculas.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AlquilerDePeliculas.Controllers
{
    public class HomeController : Controller
    {
        RepositorioPeliculas miRepo;
        public HomeController(RepositorioPeliculas repo)
        {
            miRepo = repo;
        }
        public IActionResult Index()
        {
            var peliculas = miRepo.GetPeliculas();
            return View(peliculas);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Editar(int Id)
        {
            var pelicula = miRepo.buscarPelicula(Id);
            return View(pelicula);
        }

        [HttpPost]
        public IActionResult Editar(Pelicula pelicula)
        {
            if (ModelState.IsValid)
            {
                // Guardar cambios en la base de datos
                // miRepo.ActualizarPelicula(pelicula);
                return RedirectToAction("Index");
            }
            return View(pelicula);
        }

        [HttpGet]
        public IActionResult Detalles(int Id)
        {
            var pelicula = miRepo.buscarPelicula(Id);
            return View(pelicula);
        }

        [HttpGet]
        public IActionResult Eliminar(int Id)
        {
            var pelicula = miRepo.buscarPelicula(Id);
            if (pelicula == null)
            {
                return NotFound();
            }
            if (miRepo.EliminarPelicula(Id))
            {
                TempData["Mensaje"] = "Película eliminada correctamente.";
                return RedirectToAction("Index");
            }

            // Si NO procede la eliminación, guardamos el error y nos quedamos en la vista actual
            TempData["Error"] = "No se pudo eliminar la película.";

            // esto con NotFound no va a pasar
            string? urlActual = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(urlActual))
            {
                return Redirect(urlActual); // Vuelve exactamente a Details o Index, donde estuviera
            }

            return RedirectToAction("Index");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
