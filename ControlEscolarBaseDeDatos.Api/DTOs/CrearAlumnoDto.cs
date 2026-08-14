namespace ControlEscolarBaseDeDatos.Api.DTOs
{
    public class CrearAlumnoDto
    {
        public string Matricula { get; set; } = string.Empty;
        public int IdCarrera { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string ApellidoMaterno { get; set; } = string.Empty;
    }
}