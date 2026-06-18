using Microsoft.EntityFrameworkCore;

namespace Semana12.Models
{
    public class DemoContext : DbContext
    {
        public DemoContext(DbContextOptions<DemoContext> options) : base(options) { }

        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Instructor> Instructores { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Matricula> Matriculas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Definir Llaves Primarias
            modelBuilder.Entity<Estudiante>().HasKey(e => e.IdEstudiante);
            modelBuilder.Entity<Instructor>().HasKey(i => i.IdInstructor);
            modelBuilder.Entity<Curso>().HasKey(c => c.IdCurso);
            modelBuilder.Entity<Matricula>().HasKey(m => m.IdMatricula);

            // 2. CONFIGURACIÓN EXPLÍCITA DE LLAVES FORÁNEAS
            modelBuilder.Entity<Curso>()
                .HasOne(c => c.Instructor)
                .WithMany()
                .HasForeignKey(c => c.IdInstructor);

            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Estudiante)
                .WithMany()
                .HasForeignKey(m => m.IdEstudiante);

            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Curso)
                .WithMany()
                .HasForeignKey(m => m.IdCurso);

            // 3. Filtros Globales (Eliminación Lógica)
            modelBuilder.Entity<Estudiante>().HasQueryFilter(e => e.Activo);
            modelBuilder.Entity<Instructor>().HasQueryFilter(i => i.Activo);
            modelBuilder.Entity<Curso>().HasQueryFilter(c => c.Activo);

            // 4. Precisiones decimales (Para el dinero)
            modelBuilder.Entity<Curso>().Property(c => c.Precio).HasPrecision(18, 2);
            modelBuilder.Entity<Matricula>().Property(m => m.MontoTotal).HasPrecision(18, 2);
        }
    }
}
