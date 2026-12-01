using EjemploWeb4_ServiciosInterfacesCompleto_BBDD.Interfaces;
using EjemploWeb4_ServiciosInterfacesCompleto_BBDD.Models;
using EjemploWeb4_ServiciosInterfacesCompleto_BBDD.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EjemploWeb4_ServiciosInterfacesCompleto_BBDD.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRepositorioUsu miRepo;

        public HomeController(IRepositorioUsu repo)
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

        public IActionResult Primero()
        {
            return View(miRepo.GetFirst());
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
