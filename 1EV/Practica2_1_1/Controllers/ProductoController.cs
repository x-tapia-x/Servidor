using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Practica2_1_1.Models;
using Practica2_1_1.Servicios;

namespace MiPortafolio2.Controllers
{
    public class ProductoController : Controller
    {
        // GET: Producto
        RepositorioProductos miRepo;
        public ProductoController(RepositorioProductos repo)
        {
            miRepo = repo;
        }

        // Justificación: No se deben instanciar ni almacenar listas directamente en las acciones del controlador 
        // porque viola el Principio de Responsabilidad Única (SRP). El controlador solo debe encargarse de recibir 
        // la petición, coordinar con la capa de datos/servicio y retornar la vista. Crear o almacenar datos aquí 
        // acopla el código, impide la reutilización de datos en otros controladores y dificulta las pruebas unitarias.
        public ActionResult Index()
        {
            // MAL: Crear la lista manualmente dentro de la acción
            /*
            List<Producto> productos = new List<Producto>()
            {
                new Producto { Id = 1, Nombre = "Portátil", Precio = 850 }
            };
            */
            // BIEN: La acción solo le pide los datos al servicio
            List<Producto> productos = miRepo.getProductos();

            return View(productos);
        }

        // GET: Producto/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Producto/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Producto/Create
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

        // GET: Producto/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Producto/Edit/5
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

        // GET: Producto/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Producto/Delete/5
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
