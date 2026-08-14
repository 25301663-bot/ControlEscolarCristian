using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ControlEscolarBaseDeDatos.Api.Data;

namespace ControlEscolarBaseDeDatos.Api.Controllers
{
    [Route("api/estados")]
    [ApiController]
    public class EstadosController : ControllerBase
    {
        private readonly ControlEscolarDbContext _context;

        public EstadosController(ControlEscolarDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetEstados()
        {
            // Usamos directamente el DbSet configurado en tu DbContext
            var estados = await _context.Estados
                .Select(e => new { IdEstado = e.IdEstado, Nombre = e.Nombre })
                .ToListAsync();

            return Ok(estados);
        }
    }
}