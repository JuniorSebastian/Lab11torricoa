using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab12Torrico.Models
{
    [Table("ESTUDIANTES")]
    public class Estudiante
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Codigo { get; set; } = string.Empty;

        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        // Eliminación lógica
        public bool Eliminado { get; set; } = false;

        // Relación con Matricula
        public virtual ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}
