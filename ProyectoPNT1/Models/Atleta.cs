using System.ComponentModel.DataAnnotations;

namespace ProyectoPNT1.Models
{
    public class Atleta
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(60)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(60)]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El DNI es obligatorio.")]
        [StringLength(15)]
        public string Dni { get; set; } = string.Empty;

        [Display(Name = "Fecha de Nacimiento")]
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        [StringLength(20)]
        public string Genero { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es obligatorio.")]
        [EmailAddress(ErrorMessage = "Formato de email inválido.")]
        public string Email { get; set; } = string.Empty;

        // Propiedad útil para mostrar en listas desplegables
        public string NombreCompleto => $"{Apellido}, {Nombre} ({Dni})";

        public List<Inscripcion> Inscripciones { get; set; } = new();
        public List<ReservaPista> Reservas { get; set; } = new();
    }
}