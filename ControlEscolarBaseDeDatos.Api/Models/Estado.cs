namespace ControlEscolarBaseDeDatos.Api.Models;

public class Estado
{
    public int IdEstado { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public ICollection<Municipio> Municipios { get; set; } = new List<Municipio>();
}
