using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ControlEscolarBaseDeDatos.Api.Data;
using ControlEscolarBaseDeDatos.Api.Models;
using ControlEscolarBaseDeDatos.Api.DTOs;

namespace ControlEscolarBaseDeDatos.Api.Controllers
{
    // CAMBIAMOS LA RUTA AQUÍ PARA QUE COINCIDA CON LA WEB (api/alumnos)
    [Route("api/alumnos")]
    [ApiController]
    public class AlumnosControles : ControllerBase
    {
        private readonly ControlEscolarDbContext _context;

        public AlumnosControles(ControlEscolarDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAlumnos()
        {
            var alumnos = await _context.Alumnos
                .Include(a => a.DatosPersonales)
                .Include(a => a.Carrera)
                .Where(a => a.Estatus)
                .Select(a => new
                {
                    idAlumno = a.IdAlumno,
                    matricula = a.Matricula,
                    nombreCompleto = a.DatosPersonales != null
                        ? (a.DatosPersonales.Nombre + " " + a.DatosPersonales.ApellidoPaterno + " " + a.DatosPersonales.ApellidoMaterno).Trim()
                        : "Sin Nombre",
                    nombreCarrera = a.Carrera != null ? a.Carrera.Nombre : "Sin Carrera",
                    estatus = a.Estatus ? "Activo" : "Inactivo"
                })
                .ToListAsync();

            return Ok(alumnos);
        }

        [HttpPost]
        public async Task<IActionResult> PostAlumno([FromBody] CrearAlumnoDto dto)
        {
            if (dto == null) return BadRequest("Datos nulos.");
            if (string.IsNullOrWhiteSpace(dto.Matricula)) return BadRequest("Matrícula vacía.");

            bool existeMatricula = await _context.Alumnos.AnyAsync(a => a.Matricula == dto.Matricula);
            if (existeMatricula) return BadRequest($"La matrícula '{dto.Matricula}' ya existe.");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var genero = await _context.Generos.FirstOrDefaultAsync();
                if (genero == null)
                {
                    genero = new Genero { Nombre = "No Especificado" };
                    _context.Generos.Add(genero);
                    await _context.SaveChangesAsync();
                }

                var localidad = await _context.Localidades.FirstOrDefaultAsync();
                if (localidad == null)
                {
                    var estado = await _context.Estados.FirstOrDefaultAsync() ?? new Estado { Nombre = "Hidalgo" };
                    if (estado.IdEstado == 0) _context.Estados.Add(estado);

                    var municipio = await _context.Municipios.FirstOrDefaultAsync() ?? new Municipio { Nombre = "Chapulhuacán", Estado = estado };
                    if (municipio.IdMunicipio == 0) _context.Municipios.Add(municipio);

                    localidad = new Localidad { Nombre = "Centro", Municipio = municipio };
                    _context.Localidades.Add(localidad);

                    await _context.SaveChangesAsync();
                }

                var datosPersonales = new DatosPersonales
                {
                    Nombre = dto.Nombre ?? "",
                    ApellidoPaterno = dto.ApellidoPaterno ?? "",
                    ApellidoMaterno = dto.ApellidoMaterno ?? "",
                    FechaNacimiento = DateTime.Now,
                    IdLocalidad = localidad.IdLocalidad,
                    IdGenero = genero.IdGenero
                };

                _context.DatosPersonales.Add(datosPersonales);
                await _context.SaveChangesAsync();

                var alumno = new Alumno
                {
                    Matricula = dto.Matricula,
                    IdCarrera = dto.IdCarrera,
                    IdDatosPersonales = datosPersonales.IdDatosPersonales,
                    Estatus = true
                };

                _context.Alumnos.Add(alumno);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new { mensaje = "Alumno registrado con éxito" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }
    }
}