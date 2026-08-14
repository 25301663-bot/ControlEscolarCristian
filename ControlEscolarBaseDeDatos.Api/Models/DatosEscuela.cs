namespace ControlEscolarBaseDeDatos.Api.Models;

public class DatosEscuela
{
    public int IdDatosEscuela { get; set; }

    public string Cct { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public string? Calle { get; set; }

    public string? NumeroExterior { get; set; }

    public string? NumeroInterior { get; set; }

    public string? CodigoPostal { get; set; }

    public int IdLocalidad { get; set; }

    public Localidad Localidad { get; set; } = null!;
}