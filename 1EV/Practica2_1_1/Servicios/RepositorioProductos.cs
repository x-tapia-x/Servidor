using Practica2_1_1.Models;

namespace Practica2_1_1.Servicios
{
    public class RepositorioProductos
    {
        List<Producto> productos;
        public RepositorioProductos()
        {
            productos = new List<Producto>()
            {
                new Producto()
                {
                    Id = 1,
                    Nombre = "Manzana",
                    Precio = 2.0
                },
                new Producto()
                {
                    Id = 2,
                    Nombre = "Uva",
                    Precio = 3.1
                },
                new Producto()
                {
                    Id = 3,
                    Nombre = "Pera",
                    Precio = 3.1
                },
                new Producto()
                {
                    Id = 4,
                    Nombre = "Naranja",
                    Precio = 2.5
                },
                new Producto()
                {
                    Id = 5,
                    Nombre = "Sandía",
                    Precio = 4.0
                },
                new Producto()
                {
                    Id = 6,
                    Nombre = "Melón",
                    Precio = 3.5
                },
                new Producto(){
                    Id = 7,
                    Nombre = "Plátano",
                    Precio = 1.5
                }
            };
        }

        public List<Producto> getProductos()
        {
            return productos;
        }
    }
}
