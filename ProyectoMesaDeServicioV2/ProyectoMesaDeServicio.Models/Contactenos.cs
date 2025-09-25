using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
   public class Contactenos
    {
        public int Id { get; set; }
        [Display(Name = "EMPRESA")]
        public String Empresa { get; set; }
        [Display(Name = "NOMBRE")]
        public String Nombre { get; set; }
        [Display(Name = "APELLIDOS")]
        public String Apellidos { get; set; }
        [Display(Name = "EMAIL")]
        public String CorreoElectronico { get; set; }
        [Display(Name = "TELÉFONO")]
        public String Telefono { get; set; }
        [Display(Name = "DIRECCIÓN")]
        public String Ciudad { get; set; }
        [Display(Name = "MENSAJE")]
        public String Mensaje { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaDeRegistro { get; set; }
        public int Estado { get; set; }
    }
}
