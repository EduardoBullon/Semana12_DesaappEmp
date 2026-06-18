// Ruta: Controllers/MatriculasController.cs
using Microsoft.AspNetCore.Mvc;
using Semana12.Models;
using Semana12.Request;
using Semana12.Response;
using System.Transactions;

namespace Semana12.Controllers
{
    [ApiController]
    [Route("api/matriculas")]
    public class MatriculasController : ControllerBase
    {
        private readonly DemoContext _context;

        public MatriculasController(DemoContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CrearMatricula([FromBody] MatriculaRequest request)
        {
            using (var transaction = new TransactionScope())
            {
                var estudiante = _context.Estudiantes.FirstOrDefault(e => e.IdEstudiante == request.IdEstudiante);
                if (estudiante == null)
                    return BadRequest(new { message = "Estudiante no encontrado" });

                var curso = _context.Cursos.FirstOrDefault(c => c.IdCurso == request.IdCurso);
                if (curso == null)
                    return BadRequest(new { message = "Curso no encontrado" });

                var matricula = new Matricula
                {
                    IdEstudiante = request.IdEstudiante,
                    IdCurso = request.IdCurso,
                    FechaMatricula = DateTime.Now,
                    Estado = "Activa",
                    MontoTotal = curso.Precio
                };

                _context.Matriculas.Add(matricula);
                _context.SaveChanges();
                transaction.Complete();

                return Ok(new { message = "Matrícula creada exitosamente", id = matricula.IdMatricula });
            }
        }

        [HttpGet]
        public IActionResult ObtenerMatriculas()
        {
            var matriculas = _context.Matriculas
                .Select(m => new MatriculaResponseV1
                {
                    IdMatricula = m.IdMatricula,
                    FechaMatricula = m.FechaMatricula,
                    Estado = m.Estado,
                    MontoTotal = m.MontoTotal
                })
                .ToList();

            return Ok(matriculas);
        }
    }
}
