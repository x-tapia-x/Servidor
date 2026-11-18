using Ex_1ev_GeisonTapia.Exceptions;
using Ex_1ev_GeisonTapia.Interfaces;
using Ex_1ev_GeisonTapia.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Ex_1ev_GeisonTapia.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRepositorioViajes _viajesService;

        // Inyección de dependencias por constructor
        public HomeController(IRepositorioViajes viajesService)
        {
            _viajesService = viajesService;
        }

        public IActionResult Index()
        {
            List<ViajeViewModel> viajes = _viajesService.ObtenerViajes();

            return View(viajes);
        }

        [HttpGet]
        public IActionResult Reservar(int Id)
        {
            return View();
        }

        [HttpPost]
        public IActionResult Reservar(ReservaViajeViewModel Reserva)
        {
            if (Reserva != null && ModelState.IsValid)
            {
                try
                {
                    if (_viajesService.agregarReserva(Reserva))
                    {
                        return RedirectToAction("Index");
                    }
                }
                catch (ViajeNoExisteException ex)
                {
                    ViewData["message"] = ex.Message;
                }
                catch (NoHaySuficientesPlazasException ex)
                {
                    ViewData["message"] = ex.Message;
                }
            }
            return View(Reserva);
        }

        [HttpPost]
        public IActionResult BuscarViaje(string origen, string destino)
        {
            List<ViajeViewModel> viajesEncontrados = _viajesService.BuscarViajes(origen, destino);
            return View(viajesEncontrados);
        }


       

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
