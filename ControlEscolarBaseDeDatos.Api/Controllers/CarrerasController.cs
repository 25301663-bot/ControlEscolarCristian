using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ControlEscolarBaseDeDatos.Api.Data;
using ControlEscolarBaseDeDatos.Api.Models;

namespace ControlEscolarBaseDeDatos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarrerasController : ControllerBase
    {
        private readonly ControlEscolarDbContext _context;

        public CarrerasController(ControlEscolarDbContext context)
        {
            _context = context;
        }

        // GET: api/Carreras
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Carrera>>> GetCarreras()
        {
            // Devuelve únicamente las carreras activas
            return await _context.Carreras
                .Where(c => c.Estatus)
                .ToListAsync();
        }

        // GET: api/Carreras/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Carrera>> GetCarrera(int id)
        {
            var carrera = await _context.Carreras.FindAsync(id);

            if (carrera == null)
            {
                return NotFound();
            }

            return carrera;
        }
    }
}