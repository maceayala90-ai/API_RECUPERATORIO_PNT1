using System.ComponentModel.DataAnnotations;

namespace ProyectoPNT1.Models
{
    public class Pista
    {
        public int Id { get; set; }

        [Display(Name = "Sede")]
        [Required(ErrorMessage = "Debe seleccionar una sede.")]
        public int SedeId { get; set; }
        public Sede? Sede { get; set; }

        [Display(Name = "Número / Nombre de Pista")]
        [Required(ErrorMessage = "El número o nombre de pista es obligatorio.")]
        [StringLength(40)]
        public string NumeroPista { get; set; } = string.Empty;

        [Display(Name = "Longitud (metros)")]
        [Range(50, 1000, ErrorMessage = "La longitud debe estar entre 50 y 1000 metros.")]
        public int LongitudMetros { get; set; } = 400;

        [Display(Name = "Cantidad de Carriles")]
        [Range(1, 12, ErrorMessage = "Debe tener entre 1 y 12 carriles.")]
        public int CantidadCarriles { get; set; } = 8;

        [StringLength(30)]
        public string Estado { get; set; } = "Disponible"; // Disponible, Mantenimiento

        public List<ReservaPista> Reservas { get; set; } = new();
    }
}