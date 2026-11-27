using System.ComponentModel.DataAnnotations;

namespace ProyectoPNT1.Models
{
    public class Inscripcion
    {
        public int Id { get; set; }

        [Display(Name = "Torneo")]
        [Required]
        public int TorneoId { get; set; }
        public Torneo? Torneo { get; set; }

        [Display(Name = "Atleta")]
        [Required]
        public int AtletaId { get; set; }
        public Atleta? Atleta { get; set; }

        [Display(Name = "Disciplina")]
        [Required]
        public int DisciplinaId { get; set; }
        public Disciplina? Disciplina { get; set; }

        [Display(Name = "N° Dorsal")]
        [Range(1, 9999)]
        public int NumeroDorsal { get; set; }

        [Display(Name = "Carril Asignado")]
        [Range(1, 12)]
        public int? CarrilAsignado { get; set; }

        [Display(Name = "Marca Obtenida")]
        [StringLength(30)]
        public string? MarcaObtenida { get; set; }

        [Display(Name = "Fecha de Inscripción")]
        public DateTime FechaInscripcion { get; set; } = DateTime.Now;
    }
}