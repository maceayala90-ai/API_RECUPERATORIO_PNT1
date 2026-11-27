using System.ComponentModel.DataAnnotations;

namespace ProyectoPNT1.Models
{
    public class ReservaPista
    {
        public int Id { get; set; }

        [Display(Name = "Pista")]
        [Required]
        public int PistaId { get; set; }
        public Pista? Pista { get; set; }

        [Display(Name = "Atleta")]
        [Required]
        public int AtletaId { get; set; }
        public Atleta? Atleta { get; set; }

        [Display(Name = "Entrenador a Cargo")]
        public int? EntrenadorId { get; set; }
        public Entrenador? Entrenador { get; set; }

        [Display(Name = "Inicio del Turno")]
        public DateTime FechaHoraInicio { get; set; }

        [Display(Name = "Fin del Turno")]
        public DateTime FechaHoraFin { get; set; }

        [StringLength(200)]
        public string? Observaciones { get; set; }
    }
}