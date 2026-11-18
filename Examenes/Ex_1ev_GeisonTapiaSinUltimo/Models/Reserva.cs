using System.ComponentModel.DataAnnotations;

namespace Ex_1ev_GeisonTapia.Models
{
    public class Reserva
    {
        [Required(ErrorMessage = "El {0} es obligatorio.")]
        public string? Dni{ get; set; }

        [Required(ErrorMessage = "El {0} es obligatorio.")]
        public string? Nombre{ get; set; }

        [Range(1,100,ErrorMessage = "El {0} es obligatorio.")]
        public int PlazasReservadas { get; set; }
        public decimal ImporteTotal { get; set; }
    }
}
