// Ruta: Models/Curso.cs
namespace Semana12.Models
{
    public class Curso
    {
        public int IdCurso { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int DuracionHoras { get; set; }
        public int IdInstructor { get; set; }
        public Instructor Instructor { get; set; }
        public bool Activo { get; set; } = true;
    }
}
