using System.ComponentModel.DataAnnotations;

namespace ProyectoPNT1.Models
{
    public class Torneo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del torneo es obligatorio.")]
        [StringLength(120)]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = "Sede")]
        [Required(ErrorMessage = "Debe seleccionar una sede.")]
        public int SedeId { get; set; }
        public Sede? Sede { get; set; }

        [Display(Name = "Fecha de Inicio")]
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }

        [Display(Name = "Fecha de Fin")]
        [DataType(DataType.Date)]
        public DateTime FechaFin { get; set; }

        [StringLength(30)]
        public string Estado { get; set; } = "Abierto"; // Abierto, En Curso, Finalizado

        public List<Inscripcion> Inscripciones { get; set; } = new();
    }
}