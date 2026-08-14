namespace ControlEscolarBaseDeDatos.Api.Models;

public class DatosPersonales
{
    public int IdDatosPersonales { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string ApellidoPaterno { get; set; } = string.Empty;

    public string? ApellidoMaterno { get; set; }

    public DateTime FechaNacimiento { get; set; }

    public string? Curp { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public string? Calle { get; set; }

    public string? NumeroExterior { get; set; }

    public string? NumeroInterior { get; set; }

    public string? CodigoPostal { get; set; }

    public int IdLocalidad { get; set; }

    public int IdGenero { get; set; }

    public Localidad Localidad { get; set; } = null!;

    public Genero Genero { get; set; } = null!;

    public Alumno? Alumno { get; set; }

    public Personal? Personal { get; set; }
}