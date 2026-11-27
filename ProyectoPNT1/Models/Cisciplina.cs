using System.ComponentModel.DataAnnotations;

namespace ProyectoPNT1.Models
{
    public class Disciplina
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la prueba es obligatorio.")]
        [StringLength(80)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La categoría es obligatoria.")]
        [StringLength(50)]
        public string Categoria { get; set; } = string.Empty; // Ej: Velocidad, Fondo, Saltos

        [Display(Name = "Unidad de Medida")]
        [StringLength(30)]
        public string TipoMarca { get; set; } = "Tiempo"; // Tiempo o Distancia

        public List<Inscripcion> Inscripciones { get; set; } = new();
    }
}