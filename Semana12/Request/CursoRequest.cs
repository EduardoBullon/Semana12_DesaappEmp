// Ruta: Request/CursoRequest.cs
namespace Semana12.Request
{
    public class CursoRequest
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int DuracionHoras { get; set; }
        public int IdInstructor { get; set; }
    }
}
