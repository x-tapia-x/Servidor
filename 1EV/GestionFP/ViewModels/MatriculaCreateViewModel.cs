using GestionFP.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GestionFP.ViewModels
{
    public class MatriculaCreateViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un alumno.")]
        public int AlumnoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un ciclo.")]
        public int CicloId { get; set; }

        [Required(ErrorMessage = "El curso académico es obligatorio.")]
        [RegularExpression(@"^\d{4}/\d{4}$",
            ErrorMessage = "Utiliza el formato 2026/2027.")]
        public string CursoAcademico { get; set; }

        public DateOnly FechaMatricula { get; set; }
            = DateOnly.FromDateTime(DateTime.Today);

        public Modalidad Modalidad { get; set; }

        // Listas para rellenar los desplegables.
        public List<SelectListItem> Alumnos { get; set; }
            = new List<SelectListItem>();

        public List<SelectListItem> Ciclos { get; set; }
            = new List<SelectListItem>();
    
}
}
