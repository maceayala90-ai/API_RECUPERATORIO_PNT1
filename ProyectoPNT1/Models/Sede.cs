using System.ComponentModel.DataAnnotations;

namespace ProyectoPNT1.Models
{
    public class Sede
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la sede es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [StringLength(150)]
        public string Direccion { get; set; } = string.Empty;

        [Required(ErrorMessage = "La ciudad es obligatoria.")]
        [StringLength(80)]
        public string Ciudad { get; set; } = string.Empty;

        [Display(Name = "Tipo de Superficie")]
        [StringLength(50)]
        public string Superficie { get; set; } = "Tartán";

        public bool Activa { get; set; } = true;

        // Relaciones (1 Sede tiene muchas Pistas y muchos Torneos)
        public List<Pista> Pistas { get; set; } = new();
        public List<Torneo> Torneos { get; set; } = new();
    }
}
