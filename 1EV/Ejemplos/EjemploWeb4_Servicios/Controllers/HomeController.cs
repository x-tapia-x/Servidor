using EjemploWeb4_Servicios.Models;
using EjemploWeb4_Servicios.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EjemploWeb4_Servicios.Controllers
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
            List<Usuario> usuarios = miRepo.GetUsuarios();
            return View(usuarios);
        }

        public IActionResult UsuariosTutor()
        {
            TodoViewModel todoViewModel = new TodoViewModel
            {
                Usuarios = miRepo.GetUsuarios(),
                Tutor = miRepo.GetTutor()
            };
            return View(todoViewModel);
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
