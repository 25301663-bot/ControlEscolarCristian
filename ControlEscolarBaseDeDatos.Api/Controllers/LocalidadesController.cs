using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ControlEscolarBaseDeDatos.Api.Data;

namespace ControlEscolarBaseDeDatos.Api.Controllers
{
    [Route("api/localidades")]
    [ApiController]
    public class LocalidadesController : ControllerBase
    {
        private readonly ControlEscolarDbContext _context;

        public LocalidadesController(ControlEscolarDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetLocalidades()
        {
            var localidades = await _context.Localidades
                .Select(l => new { IdLocalidad = l.IdLocalidad, Nombre = l.Nombre })
                .ToListAsync();

            return Ok(localidades);
        }
    }
}