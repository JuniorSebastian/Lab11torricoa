using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab12Torrico.Models
{
    [Table("CURSO")]
    public class Curso
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Codigo { get; set; } = string.Empty;

        public int Creditos { get; set; }

        // Eliminación lógica
        public bool Eliminado { get; set; } = false;

        // Relación con Matricula
        public virtual ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}
