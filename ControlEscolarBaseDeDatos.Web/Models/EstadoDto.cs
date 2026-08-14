using System.Text.Json.Serialization;

namespace ControlEscolarBaseDeDatos.Web.Models
{
    public class EstadoDto
    {
        [JsonPropertyName("idEstado")]
        public int IdEstado { get; set; }

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;
    }
}