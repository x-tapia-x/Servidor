using System.ComponentModel.DataAnnotations;

namespace GestionFP.Models
{
    public class ModuloProfesional
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del módulo es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Range(1, 2, ErrorMessage = "El curso debe ser 1 o 2.")]
        public int Curso { get; set; }

        [Range(1, 2000, ErrorMessage = "Las horas deben ser mayores que cero.")]
        public int Horas { get; set; }
    }
}
