using Microsoft.AspNetCore.Mvc;
using Portafolio.Models;
using System.Diagnostics;

namespace Portafolio.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            Portafolio.Models.Portafolio
                prtf = new Portafolio.Models.Portafolio()
            {
                P = new Persona()
                {
                    // Propiedades de Persona
                    Nombre = "Geison",
                    Edad = 22,
                    Foto = "https://www.w3schools.com/howto/img_avatar.png"
                },
                Proyectos = new List<Proyecto>()
                {
                    new Proyecto() { 
                        Titulo = "Sistema Web", 
                        Descripcion = "Trabajo desde el desarrollo, pruebas automáticas y puesta en produccion con entrega continua.", 
                        Stack= new List<string>()
                        {
                            "ASP.NET Core", 
                            "SQL Server"
                        }, 
                        Experiencia= new List<string>(){ 
                            "Web APIs",
                            "ASP.NET Core MVC",
                            "Entity Framework Core",
                            "Blazor",
                            "Dapper",
                            "Queries Espaciales",
                            "Principios SOLID"
                        } 
                    },
                    new Proyecto() { 
                        Titulo = "App Móvil", 
                        Descripcion = "Puedo crear front-ends robustos los cuales cumplen con los requirimientos del negocio.",
                        Stack=new List<string>()
                        {
                            "React",
                            "Angular",
                            "Blazor"
                        },
                        Experiencia= new List<string>(){
                            "React Hooks",
                            "Angular Material",
                            "Blazor WASM",
                            "jQUERY",
                            "Pruebas automáticas",
                            "Leaflet",
                            "Markdown"
                        }
                    }
                }
            };

            return View(prtf);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
