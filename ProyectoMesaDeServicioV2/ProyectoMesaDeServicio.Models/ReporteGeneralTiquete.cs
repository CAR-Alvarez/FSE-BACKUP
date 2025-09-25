using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ProyectoMesaDeServicioV2.Models
{
    public class ReporteGeneralTiquete
    {
        [Display(Name = "Cliente")]
        public String Cliente { get; set; }
        [Display(Name = "Estado")]
        public String Estado { get; set; }
        [Display(Name = "Técnico Asignado")]
        public String Tecnico_Asignado { get; set; }
        [Display(Name = "Tiquete")]
        public string Tiquete { get; set; }
        [Display(Name = "Observación")]
        public string Observacion { get; set; }
        [Display(Name = "Fecha Registro")]
        public string Fecha_Registro { get; set; }
        [Display(Name = "Fecha Cierre")]
        public string Fecha_Cierre { get; set; }
        [Display(Name = "Unidad de negocio")]
        public string Unidad_Negocio { get; set; }
       
    }
}
