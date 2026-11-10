namespace Ejemplo_LinQ.Servicios
{
    public class EjemplosLinQ
    {
        private List<String> frutas;

        public EjemplosLinQ()
        {
            frutas = new List<String>() { "Manzana", "Pera", "Naranja", "Sandia", "Melon" , "Fresa", "Mango"};
        }

        public List<string> GetStart(string letra)
        {
            var resultado = frutas.Where(f => f.StartsWith(letra)).OrderBy(f => f);
            return resultado.ToList();
        }

        public List<string> GetFirst(string letra)
        {
            var resultado = frutas.FirstOrDefault(f => f.StartsWith(letra));
            return new List<string> { resultado };
        }

        public List<String> GetFrutas()
        {
            return frutas;
        }

    }
}
