
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Usuarios
    {
        [Display(Name = "ID")]
        public int ID { get; set; }
        [Display(Name = "ID_Tecnico")]
        public int ID_Tecnico { get; set; }
        [Display(Name = "EMPLEADO")]
        public String NumeroDeEmpleado { get; set; }
     
        [Display(Name = "CEDULA")]
        public String Cedula { get; set; }
        [Required]
        [Display(Name = "NOMBRE")]
        public String Nombre { get; set; }
        [Required]
        [Display(Name = "APELLIDOS")]
        public String Apellidos { get; set; }
        [Display(Name = "EMAIL")]
        [EmailAddress]
        public String CorreoElectronico { get; set; }
        [Required]
        [StringLength(100, ErrorMessage = "El número de caracteres de {0} debe ser al menos {2}.", MinimumLength = 6)]
        [RegularExpression(@"^((?=.*[a-z])(?=.*[A-Z])(?=.*\d)).+$")]
        [DataType(DataType.Password)]
        [Display(Name = "CLAVE")]

        public String Clave { get; set; }

        [Display(Name = "CENTRO DE COSTOS")]
        public String CentroDeCostos { get; set; }
        [Display(Name = "TELEFONO")]
        public String Telefono { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaRegistro { get; set; }
        [Display(Name = "ROL")]
        [Required]
        public int Rol { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        public String IdUsuario { get; set; }
        [Required]
        [Display(Name = "CONTRASEÑA")]
        public String MotrarPassword { get; set; }
    }
}
