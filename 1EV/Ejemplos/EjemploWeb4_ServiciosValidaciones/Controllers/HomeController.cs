using EjemploWeb4_ServiciosInterfacesCompleto_BBDD.Interfaces;
using EjemploWeb4_ServiciosInterfacesCompleto_BBDD.Models;
using EjemploWeb4_ServiciosInterfacesCompleto_BBDD.Servicios;
using EjemploWeb4_ServiciosInterfacesCompleto_BBDD.Models;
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

        [HttpGet]
        public IActionResult AddUsuario()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddUsuario(Usuario usuario)
        {
            miRepo.Anyadir(usuario);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            Usuario u = miRepo.GetUsuario(id);
            return View(u);
        }

        [HttpPost]
        public IActionResult Editar(Usuario usuario)
        {
            Usuario u= miRepo.GetUsuario(usuario.Email);
            if (u != null)
            {
                u.Nickname = usuario.Nickname;
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            Usuario u = miRepo.GetUsuario(id);
            if (u != null)
            {
                miRepo.Eliminar(u);
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult CambiarContrasenya(int id)
        {
            Usuario u = miRepo.GetUsuario(id);
            CambioContrasenyaViewModel model = new CambioContrasenyaViewModel() {
                Email = u.Email
            };
            if (u != null)
            {
                // Lógica para cambiar la contraseña del usuario
                // Por ejemplo, podrías redirigir a una vista donde se pueda ingresar la nueva contraseña
                return View("CambiarContrasenya", model); // Asegúrate de tener una vista correspondiente para cambiar la contraseña
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult CambiarContrasenya(CambioContrasenyaViewModel modelPassword)
        {
            Usuario u = miRepo.GetUsuario(modelPassword.Email);
            if (u== null)
            {
                return NotFound();
                // no va pasar porque está basandose en el email que ya existe, pero por si acaso
            }
            if (modelPassword.OldPassword != u.Password)
            {
                ModelState.AddModelError("OldPassword", "La contraseña actual no es correcta.");
                return View(modelPassword);
            }
            if(modelPassword.NewPassword != modelPassword.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Las nuevas contraseñas no coinciden");
                return View(modelPassword);
            }
            u.Password = modelPassword.NewPassword;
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
