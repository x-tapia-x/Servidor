using Gestion_de_Pedidos.Interfaces;
using Gestion_de_Pedidos.Models;
using Gestion_de_Pedidos.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gestion_de_Pedidos.Controllers
{
    public class PedidosController : Controller
    {

        private readonly IRepositorioPedidos _repositorioPedidos;

        // Inyección de dependencias por constructor
        public PedidosController(IRepositorioPedidos repo)
        {
            _repositorioPedidos = repo;
        }


        // GET: PedidosController
        public ActionResult Index()
        {
            var pdds = _repositorioPedidos.ObtenerPedidos();
            ViewBag.ventas = _repositorioPedidos.SumarVentas();
            return View(pdds);
        }

        [HttpGet]
        public ActionResult PedidosCliente(string cliente)
        {
            var pdds = _repositorioPedidos.PorCliente(cliente);
            return View(pdds);
        }

        [HttpGet]
        public ActionResult InsertarPedido()
        {
            return View();
        }

        [HttpPost]
        public ActionResult InsertarPedido(Pedido p)
        {
            _repositorioPedidos.AgregarPedido(p);
            return RedirectToAction("Index");
        }


        // GET: PedidosController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: PedidosController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PedidosController/Create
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

        // GET: PedidosController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: PedidosController/Edit/5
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

        // GET: PedidosController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PedidosController/Delete/5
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
