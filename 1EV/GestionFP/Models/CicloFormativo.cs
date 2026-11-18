using System.ComponentModel.DataAnnotations;

namespace GestionFP.Models
{
    public class CicloFormativo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del ciclo es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Las siglas son obligatorias.")]
        [StringLength(10)]
        public string Siglas { get; set; }

        [Required(ErrorMessage = "La familia profesional es obligatoria.")]
        [StringLength(100)]
        public string FamiliaProfesional { get; set; }

        [Range(1, 3000)]
        public int DuracionHoras { get; set; }

        public List<ModuloProfesional> Modulos { get; set; } = new List<ModuloProfesional>();
    }
}
