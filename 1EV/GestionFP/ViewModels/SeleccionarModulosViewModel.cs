using GestionFP.Models;
using System.ComponentModel.DataAnnotations;

namespace GestionFP.ViewModels
{
    public class SeleccionarModulosViewModel
    {
        public int AlumnoId { get; set; }

        public int CicloId { get; set; }

        public string CursoAcademico { get; set; }

        public DateOnly FechaMatricula { get; set; }

        public Modalidad Modalidad { get; set; }

        // Módulos disponibles del ciclo elegido.
        public List<ModuloProfesional> ModulosDisponibles { get; set; }
            = new List<ModuloProfesional>();

        // IDs de los módulos que marca el usuario.
        [Required(ErrorMessage = "Selecciona al menos un módulo.")]
        public List<int> ModulosSeleccionados { get; set; }
            = new List<int>();
    }
}
