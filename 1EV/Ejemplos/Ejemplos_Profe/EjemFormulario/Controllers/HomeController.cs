using EjemFormulario.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EjemFormulario.Controllers
{
    public class HomeController : Controller
    {
        
        public IActionResult Index()
        {

            return View();
        }


        public IActionResult Contact(ContactModelView c)
        {

           return View (c);
            
          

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
