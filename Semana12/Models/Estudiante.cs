// Ruta: Models/Estudiante.cs
namespace Semana12.Models
{
    public class Estudiante
    {
        public int IdEstudiante { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; } = true;
    }
}
