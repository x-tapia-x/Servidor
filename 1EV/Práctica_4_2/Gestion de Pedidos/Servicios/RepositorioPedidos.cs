using Gestion_de_Pedidos.Interfaces;
using Gestion_de_Pedidos.Models;

namespace Gestion_de_Pedidos.Servicios
{
    public class RepositorioPedidos : IRepositorioPedidos
    {
        List<Pedido> pedidos;
        public RepositorioPedidos()
        {
            pedidos = new List<Pedido>()
            {
                new Pedido { Id = 1, Cliente = "Ana García", Producto = "Portátil Pro 15", Cantidad = 1, PrecioUnitario = 1250.00, FechaPedido = new DateTime(2026, 10, 5) },
                new Pedido { Id = 2, Cliente = "Carlos Ruiz", Producto = "Ratón Inalámbrico", Cantidad = 3, PrecioUnitario = 25.50, FechaPedido = new DateTime(2026, 10, 8) },
                new Pedido { Id = 3, Cliente = "Ana García", Producto = "Monitor 27\"", Cantidad = 2, PrecioUnitario = 310.00, FechaPedido = new DateTime(2026, 10, 12) },
                new Pedido { Id = 4, Cliente = "Lucía Fernández", Producto = "Teclado Mecánico", Cantidad = 1, PrecioUnitario = 89.90, FechaPedido = new DateTime(2026, 10, 15) },
                new Pedido { Id = 5, Cliente = "Carlos Ruiz", Producto = "Portátil Pro 15", Cantidad = 2, PrecioUnitario = 1250.00, FechaPedido = new DateTime(2026, 10, 20) },
                new Pedido { Id = 6, Cliente = "David López", Producto = "Auriculares ANC", Cantidad = 4, PrecioUnitario = 145.00, FechaPedido = new DateTime(2026, 11, 2) },
                new Pedido { Id = 7, Cliente = "Lucía Fernández", Producto = "Ratón Inalámbrico", Cantidad = 2, PrecioUnitario = 25.50, FechaPedido = new DateTime(2026, 11, 7) },
                new Pedido { Id = 8, Cliente = "Ana García", Producto = "Teclado Mecánico", Cantidad = 1, PrecioUnitario = 89.90, FechaPedido = new DateTime(2026, 11, 14) }
            };
        }

        public List<Pedido> ObtenerPedidos()
        {
            return pedidos;
        }

        public List<Pedido> PorCliente(string cliente)
        {
            List<Pedido> pdds = pedidos.Where(p => p.Cliente == cliente).ToList();
            return pdds;
        }

        public double SumarVentas()
        {
            double suma = pedidos.Sum(p => p.Cantidad * p.PrecioUnitario);
            return suma;
        }

        public void AgregarPedido(Pedido p)
        {
            pedidos.Add(p);
        }
    }
}
