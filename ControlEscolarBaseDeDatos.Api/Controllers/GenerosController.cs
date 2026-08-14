using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ControlEscolarBaseDeDatos.Api.Data;

namespace ControlEscolarBaseDeDatos.Api.Controllers
{
    [Route("api/generos")]
    [ApiController]
    public class GenerosController : ControllerBase
    {
        private readonly ControlEscolarDbContext _context;

        public GenerosController(ControlEscolarDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetGeneros()
        {
            var generos = await _context.Generos
                .Select(g => new { IdGenero = g.IdGenero, Nombre = g.Nombre })
                .ToListAsync();

            return Ok(generos);
        }
    }
}