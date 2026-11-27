using System.ComponentModel.DataAnnotations;

namespace ProyectoPNT1.Models
{
    public class Entrenador
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(60)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(60)]
        public string Apellido { get; set; } = string.Empty;

        [Display(Name = "N° de Licencia")]
        [Required(ErrorMessage = "La licencia es obligatoria.")]
        [StringLength(30)]
        public string Licencia { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Teléfono")]
        [StringLength(25)]
        public string Telefono { get; set; } = string.Empty;

        public string NombreCompleto => $"{Apellido}, {Nombre}";

        public List<ReservaPista> Reservas { get; set; } = new();
    }
}