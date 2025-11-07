using Microsoft.AspNetCore.Mvc;
using Lab12Torrico.Data;
using Microsoft.EntityFrameworkCore;

namespace Lab12Torrico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Home
        [HttpGet]
        public ActionResult<object> GetHome()
        {
            return Ok(new
            {
                mensaje = "Bienvenido a la API de Gestión Académica - Lab12Torrico",
                baseDeDatos = "Lab12TorricoDB en LAB1502-018\\SQLEXPRESS",
                endpoints = new
                {
                    estudiantes = new
                    {
                        obtenerTodos = "GET /api/Estudiantes",
                        obtenerPorId = "GET /api/Estudiantes/{id}",
                        papelera = "GET /api/Estudiantes/Papelera",
                        crear = "POST /api/Estudiantes",
                        actualizar = "PUT /api/Estudiantes/{id}",
                        eliminar = "DELETE /api/Estudiantes/{id}",
                        restaurar = "POST /api/Estudiantes/Restaurar/{id}",
                        eliminarPermanente = "DELETE /api/Estudiantes/Permanente/{id}"
                    },
                    cursos = new
                    {
                        obtenerTodos = "GET /api/Cursos",
                        obtenerPorId = "GET /api/Cursos/{id}",
                        papelera = "GET /api/Cursos/Papelera",
                        crear = "POST /api/Cursos",
                        actualizar = "PUT /api/Cursos/{id}",
                        eliminar = "DELETE /api/Cursos/{id}",
                        restaurar = "POST /api/Cursos/Restaurar/{id}",
                        eliminarPermanente = "DELETE /api/Cursos/Permanente/{id}"
                    },
                    matriculas = new
                    {
                        obtenerTodos = "GET /api/Matriculas",
                        obtenerPorId = "GET /api/Matriculas/{id}",
                        papelera = "GET /api/Matriculas/Papelera",
                        porEstudiante = "GET /api/Matriculas/Estudiante/{estudianteId}",
                        porCurso = "GET /api/Matriculas/Curso/{cursoId}",
                        crear = "POST /api/Matriculas",
                        actualizar = "PUT /api/Matriculas/{id}",
                        eliminar = "DELETE /api/Matriculas/{id}",
                        restaurar = "POST /api/Matriculas/Restaurar/{id}",
                        eliminarPermanente = "DELETE /api/Matriculas/Permanente/{id}"
                    },
                    estadisticas = "GET /api/Home/Estadisticas",
                    inicializarDatos = "POST /api/Home/InicializarDatos"
                }
            });
        }

        // GET: api/Home/Estadisticas
        [HttpGet("Estadisticas")]
        public async Task<ActionResult<object>> GetEstadisticas()
        {
            var totalEstudiantes = await _context.Estudiantes.CountAsync();
            var estudiantesEliminados = await _context.Estudiantes.IgnoreQueryFilters().CountAsync(e => e.Eliminado);

            var totalCursos = await _context.Cursos.CountAsync();
            var cursosEliminados = await _context.Cursos.IgnoreQueryFilters().CountAsync(c => c.Eliminado);

            var totalMatriculas = await _context.Matriculas.CountAsync();
            var matriculasEliminadas = await _context.Matriculas.IgnoreQueryFilters().CountAsync(m => m.Eliminado);

            return Ok(new
            {
                estudiantes = new
                {
                    activos = totalEstudiantes,
                    eliminados = estudiantesEliminados,
                    total = totalEstudiantes + estudiantesEliminados
                },
                cursos = new
                {
                    activos = totalCursos,
                    eliminados = cursosEliminados,
                    total = totalCursos + cursosEliminados
                },
                matriculas = new
                {
                    activas = totalMatriculas,
                    eliminadas = matriculasEliminadas,
                    total = totalMatriculas + matriculasEliminadas
                }
            });
        }

        // POST: api/Home/InicializarDatos
        [HttpPost("InicializarDatos")]
        public async Task<ActionResult<object>> InicializarDatos()
        {
            // Verificar si ya hay datos
            var tieneEstudiantes = await _context.Estudiantes.AnyAsync();
            var tieneCursos = await _context.Cursos.AnyAsync();

            if (tieneEstudiantes || tieneCursos)
            {
                return BadRequest("La base de datos ya contiene datos. Elimine los datos existentes antes de inicializar.");
            }

            // Crear estudiantes de ejemplo
            var estudiantes = new[]
            {
                new { Nombre = "Juan Pérez", Codigo = "EST001", Email = "juan.perez@tecsup.edu.pe" },
                new { Nombre = "María García", Codigo = "EST002", Email = "maria.garcia@tecsup.edu.pe" },
                new { Nombre = "Carlos López", Codigo = "EST003", Email = "carlos.lopez@tecsup.edu.pe" },
                new { Nombre = "Ana Martínez", Codigo = "EST004", Email = "ana.martinez@tecsup.edu.pe" },
                new { Nombre = "Pedro Sánchez", Codigo = "EST005", Email = "pedro.sanchez@tecsup.edu.pe" }
            };

            foreach (var est in estudiantes)
            {
                _context.Estudiantes.Add(new Models.Estudiante
                {
                    Nombre = est.Nombre,
                    Codigo = est.Codigo,
                    Email = est.Email
                });
            }

            // Crear cursos de ejemplo
            var cursos = new[]
            {
                new { Nombre = "Programación I", Codigo = "PRO101", Creditos = 4 },
                new { Nombre = "Base de Datos", Codigo = "BD201", Creditos = 5 },
                new { Nombre = "Desarrollo Web", Codigo = "WEB301", Creditos = 4 },
                new { Nombre = "Estructuras de Datos", Codigo = "ED202", Creditos = 5 },
                new { Nombre = "Redes y Comunicaciones", Codigo = "RC301", Creditos = 4 }
            };

            foreach (var cur in cursos)
            {
                _context.Cursos.Add(new Models.Curso
                {
                    Nombre = cur.Nombre,
                    Codigo = cur.Codigo,
                    Creditos = cur.Creditos
                });
            }

            await _context.SaveChangesAsync();

            // Crear matrículas de ejemplo
            var estudiantesCreados = await _context.Estudiantes.ToListAsync();
            var cursosCreados = await _context.Cursos.ToListAsync();

            // Matricular algunos estudiantes en varios cursos
            var matriculas = new[]
            {
                new { EstudianteId = estudiantesCreados[0].Id, CursoId = cursosCreados[0].Id },
                new { EstudianteId = estudiantesCreados[0].Id, CursoId = cursosCreados[1].Id },
                new { EstudianteId = estudiantesCreados[1].Id, CursoId = cursosCreados[0].Id },
                new { EstudianteId = estudiantesCreados[1].Id, CursoId = cursosCreados[2].Id },
                new { EstudianteId = estudiantesCreados[2].Id, CursoId = cursosCreados[1].Id },
                new { EstudianteId = estudiantesCreados[2].Id, CursoId = cursosCreados[3].Id },
                new { EstudianteId = estudiantesCreados[3].Id, CursoId = cursosCreados[2].Id },
                new { EstudianteId = estudiantesCreados[4].Id, CursoId = cursosCreados[4].Id }
            };

            foreach (var mat in matriculas)
            {
                _context.Matriculas.Add(new Models.Matricula
                {
                    EstudianteId = mat.EstudianteId,
                    CursoId = mat.CursoId,
                    FechaMatricula = DateTime.Now.AddDays(-new Random().Next(1, 30))
                });
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Datos inicializados correctamente",
                estudiantesCreados = estudiantes.Length,
                cursosCreados = cursos.Length,
                matriculasCreadas = matriculas.Length
            });
        }
    }
}
