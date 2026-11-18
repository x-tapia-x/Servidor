using GestionFP.Models;

namespace GestionFP.ViewModels
{
    public class MatriculaDetalleViewModel
    {
        public Matricula Matricula { get; set; }

        public Alumno Alumno { get; set; }

        public CicloFormativo Ciclo { get; set; }

        public List<ModuloProfesional> Modulos { get; set; }
            = new List<ModuloProfesional>();
    }
}
