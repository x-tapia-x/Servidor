using Ejemplo_Servicios.Models;
using Ejemplo_Servicios.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Ejemplo_Servicios.Controllers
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
            return View(miRepo.GetUsuarios());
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
            if (ModelState.IsValid)
            {
                miRepo.Anyadir(usuario);
                return RedirectToAction("Index");
            }
            return View(usuario);

        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            Usuario u=miRepo.GetUsuario(id);
            return View(u);
        }
        [HttpPost]
        public IActionResult Editar(Usuario usuario)
        {
            Usuario u=miRepo.GetUsuario(usuario.Email);
            if (u != null)
                u.Nickname = usuario.Nickname;
       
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
