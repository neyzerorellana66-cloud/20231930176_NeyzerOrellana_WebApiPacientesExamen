using Microsoft.AspNetCore.Mvc;
using _20231930176_NeyzerOrellana_WebApiPacientesExamen.Data;
using _20231930176_NeyzerOrellana_WebApiPacientesExamen.Models;

namespace _20231930176_NeyzerOrellana_WebApiPacientesExamen.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PacientesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.Pacientes.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var paciente = _context.Pacientes.Find(id);
            if (paciente == null) return NotFound();
            return Ok(paciente);
        }

        [HttpPost]
        public IActionResult Post(Paciente paciente)
        {
            _context.Pacientes.Add(paciente);
            _context.SaveChanges();
            return Ok();
        }

        [HttpPut]
        public IActionResult Put(Paciente paciente)
        {
            _context.Pacientes.Update(paciente);
            _context.SaveChanges();
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var paciente = _context.Pacientes.Find(id);
            if (paciente == null) return NotFound();

            _context.Pacientes.Remove(paciente);
            _context.SaveChanges();
            return Ok();
        }
    }
}