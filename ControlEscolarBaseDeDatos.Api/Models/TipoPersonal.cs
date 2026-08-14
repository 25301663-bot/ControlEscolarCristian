namespace ControlEscolarBaseDeDatos.Api.Models;

public class TipoPersonal
{
    public int IdTipo { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public ICollection<Personal> Personal { get; set; }
        = new List<Personal>();
}