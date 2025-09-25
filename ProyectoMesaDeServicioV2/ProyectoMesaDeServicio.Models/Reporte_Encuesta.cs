using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Reporte_Encuesta
    {
        [Display(Name = "Nombre Cliente")]
        public String Nombre_Cliente { get; set; }
        [Display(Name = "Nombre Contacto")]
        public String Nombre_Contacto { get; set; }
        [Display(Name = "Teléfono")]
        public String Telefono { get; set; }
        [Display(Name = "Correo")]
        public String Correo { get; set; }
        [Display(Name = "División")]
        public String Division { get; set; }
        [Display(Name = "Detalle")]
        public String Detalle { get; set; }
        [Display(Name = "Fecha Cierre")]
        public string Fecha_Cierre { get; set; }
        [Display(Name = "N° Tiquete")]
        public string Tiquete { get; set; }
     
       
    }
}
