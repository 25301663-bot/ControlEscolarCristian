namespace ControlEscolarBaseDeDatos.Api.Models;

public class Personal
{
    public int IdPersonal { get; set; }

    public int IdDatosPersonales { get; set; }

    public int IdTipo { get; set; }

    public string ClaveEmpleado { get; set; } = string.Empty;

    public bool Estatus { get; set; } = true;

    public DatosPersonales DatosPersonales { get; set; } = null!;

    public TipoPersonal TipoPersonal { get; set; } = null!;
}