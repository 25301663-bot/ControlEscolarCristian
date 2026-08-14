using System.ComponentModel.DataAnnotations;

namespace ControlEscolarBaseDeDatos.Web.Models
{
    public class CrearAlumnoDto
    {
        [Required(ErrorMessage = "La matrícula es requerida.")]
        public string Matricula { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes seleccionar una carrera.")]
        public int IdCarrera { get; set; }

        [Required(ErrorMessage = "El nombre es requerido.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido paterno es requerido.")]
        public string ApellidoPaterno { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido materno es requerido.")]
        public string ApellidoMaterno { get; set; } = string.Empty;

        // Propiedades de catálogos requeridas por la vista
        public int IdGenero { get; set; }
        public int IdEstado { get; set; }
        public int IdMunicipio { get; set; }
        public int IdLocalidad { get; set; }
    }
}