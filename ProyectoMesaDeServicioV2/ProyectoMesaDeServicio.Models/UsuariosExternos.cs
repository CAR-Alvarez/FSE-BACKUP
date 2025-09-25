using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
      public class UsuariosExternos
    {
        public int Id { get; set; }
        [Display(Name = "CEDULA")]
        public String Cedula { get; set; }
        [Display(Name = "NOMBRE")]
        public String Nombre { get; set; }
        [Display(Name = "APELLIDOS")]
        public String Apellidos { get; set; }
        [Display(Name = "CLIENTE")]
        public String Empresa { get; set; }
        [Display(Name = "EMAIL")]
        [EmailAddress]
        public String CorreoElectronico { get; set; }
        [StringLength(100, ErrorMessage = "El número de caracteres debe ser al menos 6.", MinimumLength = 6)]
        [RegularExpression(@"^((?=.*[a-z])(?=.*[A-Z])(?=.*\d)).+$")]
        [DataType(DataType.Password)]
        [Display(Name = "CLAVE")]
        public String Clave { get; set; }
        [Display(Name = "CODIGO")]
        public String CodigoDeRegistro { get; set; }
        [Display(Name = "TELEFONO")]
        public String Telefono { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaRegistro { get; set; }
        [Display(Name = "ROL")]
        public int Rol { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }

    }
}
