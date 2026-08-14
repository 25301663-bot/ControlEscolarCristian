namespace ControlEscolarBaseDeDatos.Web.Models
{
    public class AlumnoDto
    {
        public int IdAlumno { get; set; }
        public string Matricula { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string NombreCarrera { get; set; } = string.Empty;
        public string Estatus { get; set; } = string.Empty;
    }
}