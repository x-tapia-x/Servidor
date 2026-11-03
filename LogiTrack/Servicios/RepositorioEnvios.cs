using LogiTrack.Models;
namespace LogiTrack.Servicios
{
    public class RepositorioEnvios
    {
        private List<Envio> envios;

        public RepositorioEnvios()
        {
            envios = new List<Envio>(){};
        }


        public List<Envio> GetEnvios()
        {
            return envios;
        }

        public void AddEnvio(Envio envio)
        {
            envios.Add(envio);
        }
    }
}

