using Examen_Ejemplo2.Excepciones;
using Examen_Ejemplo2.Interfaces;
using Examen_Ejemplo2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Examen_Ejemplo2.Controllers
{
    public class FestivalController : Controller
    {
        private readonly IFestivalService _festivalService;

        // Inyección de dependencias por constructor
        public FestivalController(IFestivalService festivalService)
        {
            _festivalService = festivalService;
        }

        // GET: FestivalController
        public ActionResult Index()
        {
            List<EventoViewModel> catalogo = _festivalService.ObtenerCatalogoActual();

            for (int i = 0; i < catalogo.Count; i++) {
                EventoViewModel e = catalogo[i];
                int disponibles = _festivalService.getEntradasDisponibles(e);
                e.TotalEntradasDisponibles = disponibles;
                e.Disponible = disponibles > 0;
            }
            
            return View(catalogo);
        }

        [HttpGet]
        public ActionResult Comprar(int Id)
        {
            // CORREGIR
            EventoViewModel evento = _festivalService.ObtenerCatalogoActual().FirstOrDefault(e => e.Id == Id);
            if (evento == null) return NotFound();

            ViewBag.Evento = evento;

            // Pasamos un Cliente vacío con el eventoId ya asignado
            Entrada entrada = new Entrada { IdEvento = Id };
            return View(entrada);
        }

        [HttpPost]
        public ActionResult Comprar(Entrada Entrada)
        {
            // CORREGIR
            if (Entrada != null && ModelState.IsValid)
            {
                try
                {
                    if (_festivalService.AgregarAsistente(Entrada))
                    {
                        TempData["Mensaje"] = "Todo correcto te esperamos!";
                        return RedirectToAction("Index");
                    }
                }
                catch (CompraEntradaException ex)
                {
                    TempData["Mensaje"]= ex.Message;
                    return RedirectToAction("Index");
                }
            }

            return View(Entrada);
        }

        [HttpGet]
        public ActionResult VerEntrada()
        {
            return View();
        }

        [HttpPost]
        public ActionResult VerEntrada(string DNI)
        {
            List<EntradaViewModel> entradas = _festivalService.ObtenerEntradasPorDNI(DNI);
            return View(entradas);
        }

        [HttpGet]
        public ActionResult BuscarEventos()
        {
            return View();
        }

        [HttpPost]
        public ActionResult BuscarEventos(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            var eventos = _festivalService.ObtenerCatalogoEntreFechas(fechaDesde.Value, fechaHasta.Value);
            ViewData["fechaDesde"] = fechaDesde?.ToString("yyyy-MM-dd");
            ViewData["fechaHasta"] = fechaHasta?.ToString("yyyy-MM-dd");
            return View(eventos);
        }

        // GET: FestivalController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: FestivalController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: FestivalController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: FestivalController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: FestivalController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: FestivalController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: FestivalController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
