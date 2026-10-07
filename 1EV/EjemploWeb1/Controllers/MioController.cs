using Microsoft.AspNetCore.Mvc;

namespace EjemploWeb1.Controllers
{
    public class MioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
