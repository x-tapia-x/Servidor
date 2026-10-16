using EjemploWeb3_PasandoListas.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EjemploWeb3_PasandoListas.Controllers
{
    public class HomeController : Controller
    {
        private List<Usuario> usuarios;
        private Tutor t;
        private TodoViewModel todoViewModel;

        public HomeController()
        {
            usuarios = new List<Usuario>()
            {
                new Usuario()
                {
                    Nickname = "rosaro",
                    Name = "Rosa Rodriguez",
                    Password = "passwrosa",
                    Email = "rosa@gmail.com"

                },
                new Usuario()
                {
                    Nickname = "juanito",
                    Name = "Juan Pérez",
                    Password = "passwjuan",
                    Email = "juan@gmail.com"

                }
            };
            t = new Tutor()
            {
                Name = "Rosa",
                Email = "nada@gmail.com",
                Especialidad = "DAW"
            };

            todoViewModel = new TodoViewModel
            {
                Usuarios = usuarios,
                Tutor = t
            };
        }

        public IActionResult Index()
        {
            return View(usuarios);
        }

        public IActionResult UsuariosTutor()
        {

            return View("verTodo", todoViewModel);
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
