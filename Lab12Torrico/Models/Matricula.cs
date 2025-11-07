using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab12Torrico.Models
{
    [Table("MATRICULA")]
    public class Matricula
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EstudianteId { get; set; }

        [Required]
        public int CursoId { get; set; }

        [Required]
        public DateTime FechaMatricula { get; set; } = DateTime.Now;

        // Eliminación lógica
        public bool Eliminado { get; set; } = false;

        // Relaciones (Foreign Keys)
        [ForeignKey("EstudianteId")]
        public virtual Estudiante Estudiante { get; set; } = null!;

        [ForeignKey("CursoId")]
        public virtual Curso Curso { get; set; } = null!;
    }
}
