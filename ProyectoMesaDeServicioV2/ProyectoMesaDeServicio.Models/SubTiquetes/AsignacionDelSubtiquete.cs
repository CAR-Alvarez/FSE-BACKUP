using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.SubTiquetes
{
    public class AsignacionDelSubtiquete
    {
        [Display(Name = "SUBTIQUETE")]
        public int Consecutivo { get; set; }
        [Display(Name = "SERVICIO")]
        public String NombreServicio { get; set; }
        [Display(Name = "ENCARGADO")]
        public String Asignacion { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
    }
}
