using ControlEscolarBaseDeDatos.Api.Models;

namespace ControlEscolarBaseDeDatos.Api.Models;

public class Alumno
{
    public int IdAlumno { get; set; }
    public string Matricula { get; set; } = string.Empty;

    public int IdCarrera { get; set; }

    public int IdDatosPersonales { get; set; }

    public bool Estatus { get; set; } = true;

    public Carrera Carrera { get; set; } = null!;

    public DatosPersonales DatosPersonales { get; set; } = null!;
}