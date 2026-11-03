using LogiTrack.Models;
using LogiTrack.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace LogiTrack.Controllers
{
    public class HomeController : Controller
    {
        private RepositorioClientes miRepoClientes;
        private RepositorioEnvios miRepoEnvios;
        private RepositorioUbicaciones miRepoUbicaciones;

        public HomeController(RepositorioClientes repoClientes, RepositorioEnvios repoEnvios, RepositorioUbicaciones repoUbicaciones)
        {
            miRepoClientes = repoClientes;
            miRepoEnvios = repoEnvios;
            miRepoUbicaciones = repoUbicaciones;
        }
        public IActionResult Index()
        {
            List<Cliente> clientes= miRepoClientes.GetClientes();
            List<Ubicacion> ubicaciones = miRepoUbicaciones.GetUbicaciones();
            List<Envio> envios = miRepoEnvios.GetEnvios();

            TodoViewModel todoViewModel = new TodoViewModel
            {
                Envios = envios,
                Ubicaciones = ubicaciones,
                Clientes = clientes
            };
            return View("Index",todoViewModel);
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
