using System.ComponentModel.DataAnnotations;

namespace EjemploWeb2.Models
{
    public class Usuario
    {
        [Key]
        public string? UserName { get; set; }
        public int Edad { get; set; }
        public string? Password { get; set; }
    }
}
