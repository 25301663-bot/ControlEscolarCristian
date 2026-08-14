using Microsoft.AspNetCore.Mvc;
using ControlEscolarBaseDeDatos.Web.Models;
using System.Net.Http.Json;

namespace ControlEscolarBaseDeDatos.Web.Controllers
{
    public class AlumnosController : Controller
    {
        private readonly IConfiguration _configuration;

        public AlumnosController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            string? apiUrl = _configuration["ApiSettings:BaseUrl"];
            if (!string.IsNullOrEmpty(apiUrl) && !apiUrl.EndsWith("/")) apiUrl += "/";

            using HttpClient client = new HttpClient();

            ViewBag.ApiUrl = apiUrl;
            try
            {
                var alumnos = await client.GetFromJsonAsync<List<AlumnoDto>>($"{apiUrl}api/alumnos");
                return View(alumnos ?? new List<AlumnoDto>());
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al conectar con la API: {ex.Message}";
                return View(new List<AlumnoDto>());
            }
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            string? apiUrl = _configuration["ApiSettings:BaseUrl"];
            if (!string.IsNullOrEmpty(apiUrl) && !apiUrl.EndsWith("/")) apiUrl += "/";

            using HttpClient client = new HttpClient();

            try
            {
                // Intenta obtener los catálogos y si falla guarda el error
                ViewBag.Carreras = await client.GetFromJsonAsync<List<CarreraDto>>($"{apiUrl}api/carreras") ?? new List<CarreraDto>();
                ViewBag.Generos = await client.GetFromJsonAsync<List<GeneroDto>>($"{apiUrl}api/generos") ?? new List<GeneroDto>();
                ViewBag.Estados = await client.GetFromJsonAsync<List<EstadoDto>>($"{apiUrl}api/estados") ?? new List<EstadoDto>();
                ViewBag.Municipios = await client.GetFromJsonAsync<List<MunicipioDto>>($"{apiUrl}api/municipios") ?? new List<MunicipioDto>();
                ViewBag.Localidades = await client.GetFromJsonAsync<List<LocalidadDto>>($"{apiUrl}api/localidades") ?? new List<LocalidadDto>();
            }
            catch (Exception ex)
            {
                // Esto nos mostrará el mensaje exacto del error en pantalla arriba en rojo
                ViewBag.ErrorMessage = $"Error consultando la API ({apiUrl}): {ex.Message}";
            }

            return View(new CrearAlumnoDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CrearAlumnoDto dto)
        {
            string? apiUrl = _configuration["ApiSettings:BaseUrl"];
            if (!string.IsNullOrEmpty(apiUrl) && !apiUrl.EndsWith("/")) apiUrl += "/";

            using HttpClient client = new HttpClient();

            try
            {
                var response = await client.PostAsJsonAsync($"{apiUrl}api/alumnos", dto);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }

                string errorDetalle = await response.Content.ReadAsStringAsync();
                ViewBag.ErrorMessage = $"Error ({response.StatusCode}): {errorDetalle}";
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error de conexión: {ex.Message}";
            }

            // Recarga de carreras
            try
            {
                ViewBag.Carreras = await client.GetFromJsonAsync<List<CarreraDto>>($"{apiUrl}api/carreras");
            }
            catch
            {
                ViewBag.Carreras = new List<CarreraDto>();
            }

            return View(dto);
        }
    }
}