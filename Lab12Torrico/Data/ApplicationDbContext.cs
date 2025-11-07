using Microsoft.EntityFrameworkCore;
using Lab12Torrico.Models;

namespace Lab12Torrico.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Matricula> Matriculas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de relaciones
            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Estudiante)
                .WithMany(e => e.Matriculas)
                .HasForeignKey(m => m.EstudianteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Curso)
                .WithMany(c => c.Matriculas)
                .HasForeignKey(m => m.CursoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Filtros globales para eliminación lógica
            modelBuilder.Entity<Estudiante>().HasQueryFilter(e => !e.Eliminado);
            modelBuilder.Entity<Curso>().HasQueryFilter(c => !c.Eliminado);
            modelBuilder.Entity<Matricula>().HasQueryFilter(m => !m.Eliminado);

            // Índices únicos
            modelBuilder.Entity<Estudiante>()
                .HasIndex(e => e.Codigo)
                .IsUnique();

            modelBuilder.Entity<Curso>()
                .HasIndex(c => c.Codigo)
                .IsUnique();
        }
    }
}
