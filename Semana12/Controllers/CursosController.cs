// Ruta: Controllers/CursosController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Semana12.Models;
using Semana12.Request;
using Semana12.Response;
using System.Transactions;

namespace Semana12.Controllers
{
    [ApiController]
    [Route("api/cursos")]
    public class CursosController : ControllerBase
    {
        private readonly DemoContext _context;

        public CursosController(DemoContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CrearCurso([FromBody] CursoRequest request)
        {
            using (var transaction = new TransactionScope())
            {
                var instructor = _context.Instructores.FirstOrDefault(i => i.IdInstructor == request.IdInstructor);
                if (instructor == null)
                    return BadRequest(new { message = "Instructor no encontrado" });

                var curso = new Curso
                {
                    Nombre = request.Nombre,
                    Descripcion = request.Descripcion,
                    Precio = request.Precio,
                    DuracionHoras = request.DuracionHoras,
                    IdInstructor = request.IdInstructor,
                    Activo = true
                };

                _context.Cursos.Add(curso);
                _context.SaveChanges();
                transaction.Complete();

                return Ok(new { message = "Curso creado exitosamente", id = curso.IdCurso });
            }
        }

        [HttpGet]
        public IActionResult ObtenerCursos()
        {
            var cursos = _context.Cursos
                .Include(c => c.Instructor)
                .Select(c => new CursoResponseV1
                {
                    IdCurso = c.IdCurso,
                    Nombre = c.Nombre,
                    Precio = c.Precio,
                    NombreInstructor = c.Instructor.Nombres + " " + c.Instructor.Apellidos
                })
                .ToList();

            return Ok(cursos);
        }
    }
}
