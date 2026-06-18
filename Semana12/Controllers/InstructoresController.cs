// Ruta: Controllers/InstructoresController.cs
using Microsoft.AspNetCore.Mvc;
using Semana12.Models;
using Semana12.Request;
using Semana12.Response;
using System.Transactions;

namespace Semana12.Controllers
{
    [ApiController]
    [Route("api/instructores")]
    public class InstructoresController : ControllerBase
    {
        private readonly DemoContext _context;

        public InstructoresController(DemoContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CrearInstructor([FromBody] InstructorRequest request)
        {
            using (var transaction = new TransactionScope())
            {
                var instructor = new Instructor
                {
                    Nombres = request.Nombres,
                    Apellidos = request.Apellidos,
                    Especialidad = request.Especialidad,
                    Email = request.Email,
                    Activo = true
                };

                _context.Instructores.Add(instructor);
                _context.SaveChanges();
                transaction.Complete();

                return Ok(new { message = "Instructor creado exitosamente", id = instructor.IdInstructor });
            }
        }

        [HttpGet]
        public IActionResult ObtenerInstructores()
        {
            var instructores = _context.Instructores
                .Select(i => new InstructorResponseV1
                {
                    IdInstructor = i.IdInstructor,
                    NombreCompleto = i.Nombres + " " + i.Apellidos
                })
                .ToList();

            return Ok(instructores);
        }
    }
}
