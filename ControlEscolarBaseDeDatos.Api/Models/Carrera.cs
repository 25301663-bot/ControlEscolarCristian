namespace ControlEscolarBaseDeDatos.Api.Models;

public class Carrera
{
    public int IdCarrera { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public bool Estatus { get; set; } = true;

    public ICollection<Alumno> Alumnos { get; set; }
        = new List<Alumno>();
}