using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab12Torrico.Data;
using Lab12Torrico.Models;

namespace Lab12Torrico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudiantesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EstudiantesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Estudiantes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Estudiante>>> GetEstudiantes()
        {
            return await _context.Estudiantes.ToListAsync();
        }

        // GET: api/Estudiantes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Estudiante>> GetEstudiante(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);

            if (estudiante == null)
            {
                return NotFound();
            }

            return estudiante;
        }

        // GET: api/Estudiantes/Papelera
        [HttpGet("Papelera")]
        public async Task<ActionResult<IEnumerable<Estudiante>>> GetEstudiantesPapelera()
        {
            var eliminados = await _context.Estudiantes
                .IgnoreQueryFilters()
                .Where(e => e.Eliminado)
                .ToListAsync();
            return eliminados;
        }

        // POST: api/Estudiantes
        [HttpPost]
        public async Task<ActionResult<Estudiante>> PostEstudiante(Estudiante estudiante)
        {
            _context.Estudiantes.Add(estudiante);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEstudiante), new { id = estudiante.Id }, estudiante);
        }

        // PUT: api/Estudiantes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEstudiante(int id, Estudiante estudiante)
        {
            if (id != estudiante.Id)
            {
                return BadRequest();
            }

            _context.Entry(estudiante).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EstudianteExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Estudiantes/5 (Eliminación lógica)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEstudiante(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante == null)
            {
                return NotFound();
            }

            // Eliminación lógica
            estudiante.Eliminado = true;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/Estudiantes/Restaurar/5
        [HttpPost("Restaurar/{id}")]
        public async Task<IActionResult> RestaurarEstudiante(int id)
        {
            var estudiante = await _context.Estudiantes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(e => e.Id == id && e.Eliminado);

            if (estudiante == null)
            {
                return NotFound();
            }

            estudiante.Eliminado = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Estudiantes/Permanente/5 (Eliminación física)
        [HttpDelete("Permanente/{id}")]
        public async Task<IActionResult> DeleteEstudiantePermanente(int id)
        {
            var estudiante = await _context.Estudiantes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (estudiante == null)
            {
                return NotFound();
            }

            _context.Estudiantes.Remove(estudiante);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EstudianteExists(int id)
        {
            return _context.Estudiantes.Any(e => e.Id == id);
        }
    }
}
