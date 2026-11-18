using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GestionFP.Controllers
{
    public class MatriculasController1 : Controller
    {
        // GET: MatriculasController1
        public ActionResult Index()
        {
            return View();
        }

        // GET: MatriculasController1/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: MatriculasController1/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MatriculasController1/Create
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

        // GET: MatriculasController1/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: MatriculasController1/Edit/5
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

        // GET: MatriculasController1/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: MatriculasController1/Delete/5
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
