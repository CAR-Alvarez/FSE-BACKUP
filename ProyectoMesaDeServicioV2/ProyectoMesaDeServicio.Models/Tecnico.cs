using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
   public class Tecnico
    {
        public int ID { get; set; }
        [Display(Name = "IDENTIFICADOR")]
        public int IdUsuario { get; set; }
        [Display(Name = "EMPLEADO")]
        public String NumeroDeEmpleado { get; set; }
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Por favor digite una cédula válida (101010202)")]
        [Display(Name = "CEDULA")]
        public String Cedula { get; set; }
        [Required]
        [Display(Name = "NOMBRE")]
        public String Nombre { get; set; }
        [Required]
        [Display(Name = "APELLIDOS")]
        public String Apellidos { get; set; }
        [Required]
        [Display(Name = "EMAIL")]
        [EmailAddress]
        public String CorreoElectronico { get; set; }
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Por favor digite un valor numérico")]
        [Display(Name = "TELEFONO")]
        public String Telefono { get; set; }
        [Display(Name = "CENTRO DE COSTOS")]
        public String NombreDelDepartamento { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
    }
}
