using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab12Torrico.Data;
using Lab12Torrico.Models;

namespace Lab12Torrico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatriculasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MatriculasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Matriculas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetMatriculas()
        {
            var matriculas = await _context.Matriculas
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                .Select(m => new
                {
                    m.Id,
                    m.EstudianteId,
                    EstudianteNombre = m.Estudiante.Nombre,
                    EstudianteCodigo = m.Estudiante.Codigo,
                    m.CursoId,
                    CursoNombre = m.Curso.Nombre,
                    CursoCodigo = m.Curso.Codigo,
                    m.FechaMatricula,
                    m.Eliminado
                })
                .ToListAsync();
            
            return Ok(matriculas);
        }

        // GET: api/Matriculas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetMatricula(int id)
        {
            var matricula = await _context.Matriculas
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                .Where(m => m.Id == id)
                .Select(m => new
                {
                    m.Id,
                    m.EstudianteId,
                    EstudianteNombre = m.Estudiante.Nombre,
                    EstudianteCodigo = m.Estudiante.Codigo,
                    m.CursoId,
                    CursoNombre = m.Curso.Nombre,
                    CursoCodigo = m.Curso.Codigo,
                    m.FechaMatricula,
                    m.Eliminado
                })
                .FirstOrDefaultAsync();

            if (matricula == null)
            {
                return NotFound();
            }

            return matricula;
        }

        // GET: api/Matriculas/Papelera
        [HttpGet("Papelera")]
        public async Task<ActionResult<IEnumerable<object>>> GetMatriculasPapelera()
        {
            var eliminados = await _context.Matriculas
                .IgnoreQueryFilters()
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                .Where(m => m.Eliminado)
                .Select(m => new
                {
                    m.Id,
                    m.EstudianteId,
                    EstudianteNombre = m.Estudiante.Nombre,
                    EstudianteCodigo = m.Estudiante.Codigo,
                    m.CursoId,
                    CursoNombre = m.Curso.Nombre,
                    CursoCodigo = m.Curso.Codigo,
                    m.FechaMatricula,
                    m.Eliminado
                })
                .ToListAsync();
            return Ok(eliminados);
        }

        // GET: api/Matriculas/Estudiante/5
        [HttpGet("Estudiante/{estudianteId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetMatriculasPorEstudiante(int estudianteId)
        {
            var matriculas = await _context.Matriculas
                .Include(m => m.Curso)
                .Where(m => m.EstudianteId == estudianteId)
                .Select(m => new
                {
                    m.Id,
                    m.CursoId,
                    CursoNombre = m.Curso.Nombre,
                    CursoCodigo = m.Curso.Codigo,
                    m.FechaMatricula
                })
                .ToListAsync();

            return Ok(matriculas);
        }

        // GET: api/Matriculas/Curso/5
        [HttpGet("Curso/{cursoId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetMatriculasPorCurso(int cursoId)
        {
            var matriculas = await _context.Matriculas
                .Include(m => m.Estudiante)
                .Where(m => m.CursoId == cursoId)
                .Select(m => new
                {
                    m.Id,
                    m.EstudianteId,
                    EstudianteNombre = m.Estudiante.Nombre,
                    EstudianteCodigo = m.Estudiante.Codigo,
                    m.FechaMatricula
                })
                .ToListAsync();

            return Ok(matriculas);
        }

        // POST: api/Matriculas
        [HttpPost]
        public async Task<ActionResult<Matricula>> PostMatricula(Matricula matricula)
        {
            // Validar que el estudiante existe
            var estudiante = await _context.Estudiantes.FindAsync(matricula.EstudianteId);
            if (estudiante == null)
            {
                return BadRequest("El estudiante no existe.");
            }

            // Validar que el curso existe
            var curso = await _context.Cursos.FindAsync(matricula.CursoId);
            if (curso == null)
            {
                return BadRequest("El curso no existe.");
            }

            // Validar que no existe una matrícula duplicada
            var existe = await _context.Matriculas
                .AnyAsync(m => m.EstudianteId == matricula.EstudianteId && m.CursoId == matricula.CursoId);

            if (existe)
            {
                return BadRequest("El estudiante ya está matriculado en este curso.");
            }

            _context.Matriculas.Add(matricula);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMatricula), new { id = matricula.Id }, matricula);
        }

        // PUT: api/Matriculas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMatricula(int id, Matricula matricula)
        {
            if (id != matricula.Id)
            {
                return BadRequest();
            }

            _context.Entry(matricula).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MatriculaExists(id))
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

        // DELETE: api/Matriculas/5 (Eliminación lógica)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMatricula(int id)
        {
            var matricula = await _context.Matriculas.FindAsync(id);
            if (matricula == null)
            {
                return NotFound();
            }

            // Eliminación lógica
            matricula.Eliminado = true;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/Matriculas/Restaurar/5
        [HttpPost("Restaurar/{id}")]
        public async Task<IActionResult> RestaurarMatricula(int id)
        {
            var matricula = await _context.Matriculas
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(m => m.Id == id && m.Eliminado);

            if (matricula == null)
            {
                return NotFound();
            }

            matricula.Eliminado = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Matriculas/Permanente/5 (Eliminación física)
        [HttpDelete("Permanente/{id}")]
        public async Task<IActionResult> DeleteMatriculaPermanente(int id)
        {
            var matricula = await _context.Matriculas
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (matricula == null)
            {
                return NotFound();
            }

            _context.Matriculas.Remove(matricula);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MatriculaExists(int id)
        {
            return _context.Matriculas.Any(e => e.Id == id);
        }
    }
}
