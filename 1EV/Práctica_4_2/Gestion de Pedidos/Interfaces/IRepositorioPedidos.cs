using Gestion_de_Pedidos.Models;

namespace Gestion_de_Pedidos.Interfaces
{
    public interface IRepositorioPedidos
    {
        public List<Pedido> ObtenerPedidos();

        public List<Pedido> PorCliente(string cliente);

        public double SumarVentas();

        public void AgregarPedido(Pedido p);

    }
}
