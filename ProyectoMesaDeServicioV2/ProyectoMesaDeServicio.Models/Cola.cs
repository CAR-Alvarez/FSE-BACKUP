using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Cola
    {
        public int Id { get; set; }
        [Display(Name = "NOMBRE")]
        public String Nombre { get; set; }
        [Display(Name = "DESCRIPCION")]
        public String Descripcion { get; set; }
        [Display(Name = "NOMBRE DEL RESPONSABLE")]
        public String NombreDelResponsable { get; set; }
        [Display(Name = "APELLIDO DEL RESPONSABLE")]
        public String ApellidoDelResponsable { get; set; }
        [Display(Name = "CENTRO DE COSTOS")]
        public String CentroDeCostos { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
    }
}
