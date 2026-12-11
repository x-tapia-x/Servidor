using EjemploWeb4_BBDD_Cifrado.Interfaces;
using EjemploWeb4_BBDD_Cifrado.Models;
using EjemploWeb4_BBDD_Cifrado.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EjemploWeb4_BBDD_Cifrado.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRepositorioUsu miRepo;

        public HomeController(IRepositorioUsu repo)
        {
            miRepo = repo;
        }

        public async Task<IActionResult> Index()
        {
            List<Usuario> usuarios = await miRepo.GetUsuarios();
            return View(usuarios);
        }

        public async Task<IActionResult> UsuariosTutor()
        {
            TodoViewModel todoViewModel = new TodoViewModel
            {
                Usuarios = await miRepo.GetUsuarios(),
                Tutor = miRepo.GetTutor()
            };
            return View(todoViewModel);
        }

        [HttpGet]
        public IActionResult AddUsuario()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddUsuario(Usuario usuario)
        {
            if(ModelState.IsValid == false)
            {
                return View(usuario);
            }
            await miRepo.Anyadir(usuario);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult LogIn()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> LogIn(LogInViewModel logIn)
        {
            if (!ModelState.IsValid)
            {
                return View(logIn);
            }
            bool isUser= await miRepo.LogInUser(logIn);
            if(isUser)
            {
                TempData["mensajeExito"] = "Usuario logeado correctamente";
                return RedirectToAction("Index");
            }
            else
            {
                ViewData["mensajeError"] = "Usuario o contraseña incorrectos";
                return View(logIn);
            }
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
            if(miRepo.EditarNickname(usuario.Email, usuario.Nickname) == null)
            {
                return NotFound();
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
            if (modelPassword.OldPassword != u.PasswordHash)
            {
                ModelState.AddModelError("OldPassword", "La contraseña actual no es correcta.");
                return View(modelPassword);
            }
            if(modelPassword.NewPassword != modelPassword.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Las nuevas contraseñas no coinciden");
                return View(modelPassword);
            }
            u.PasswordHash = modelPassword.NewPassword;
            return RedirectToAction("Index");
        }

       
    }
}
