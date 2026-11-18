using EjemploAlumnos.Interfaces;
using EjemploAlumnos.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EjemploAlumnos.Controllers
{
    public class AlumnosController : Controller
    {
        private IRepositorioAlumno _repositorio;

        public AlumnosController(IRepositorioAlumno repositorio)
        {
            this._repositorio = repositorio;
        }


        // Mostrar el formulario
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Resultado(Alumno alumno)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", alumno);
            }

            _repositorio.Añadir(alumno);

            return View(alumno);
        }

        [HttpGet]
        public IActionResult Lista()
        {
            List<Alumno> alumnos = _repositorio.ObtenerTodos();

            return View(alumnos);
        }


        // GET: AlumnosController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AlumnosController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AlumnosController/Create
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

        // GET: AlumnosController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AlumnosController/Edit/5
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

        // GET: AlumnosController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AlumnosController/Delete/5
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
