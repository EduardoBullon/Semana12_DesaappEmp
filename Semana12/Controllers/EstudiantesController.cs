// Ruta: Controllers/EstudiantesController.cs
using Microsoft.AspNetCore.Mvc;
using Semana12.Models;
using Semana12.Request;
using Semana12.Response;
using System.Transactions;

namespace Semana12.Controllers
{
    [ApiController]
    [Route("api/estudiantes")]
    public class EstudiantesController : ControllerBase
    {
        private readonly DemoContext _context;

        public EstudiantesController(DemoContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CrearEstudiante([FromBody] EstudianteRequest request)
        {
            using (var transaction = new TransactionScope())
            {
                var estudiante = new Estudiante
                {
                    Nombres = request.Nombres,
                    Apellidos = request.Apellidos,
                    Email = request.Email,
                    Telefono = request.Telefono,
                    FechaRegistro = DateTime.Now,
                    Activo = true
                };

                _context.Estudiantes.Add(estudiante);
                _context.SaveChanges();
                transaction.Complete();

                return Ok(new { message = "Estudiante creado exitosamente", id = estudiante.IdEstudiante });
            }
        }

        [HttpGet]
        public IActionResult ObtenerEstudiantes()
        {
            var estudiantes = _context.Estudiantes
                .Select(e => new EstudianteResponseV1
                {
                    IdEstudiante = e.IdEstudiante,
                    Nombres = e.Nombres,
                    Apellidos = e.Apellidos,
                    Email = e.Email
                })
                .ToList();

            return Ok(estudiantes);
        }
    }
}
