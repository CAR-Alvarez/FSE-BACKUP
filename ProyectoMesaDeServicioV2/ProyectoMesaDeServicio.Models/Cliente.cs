using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        [Required]
        //[Range(0, int.MaxValue, ErrorMessage = "Por favor digite una cédula válida (101010202)")]
        [Display(Name = "CEDULA")]
        public String Cedula { get; set; }
        [Required]
        [Display(Name = "NOMBRE")]
        public string Nombre { get; set; }
        [Required]
        [Display(Name = "DIRECCION")]
        public string DireccionExacta { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaRegistro { get; set; }
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Por favor digite un código válido")]
        [Display(Name = "CODIGO JDE")]
        public string CodigoJDE { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        public String NombreEstado { get; set; }
        [Display(Name = "SLA")]
        public double Sla { get; set; }
    }
}
