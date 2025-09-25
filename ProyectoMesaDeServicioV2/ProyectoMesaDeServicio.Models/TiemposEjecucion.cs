using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class TiemposEjecucion
    {
        public int Id { get; set; }
        [Display(Name = "FECHA")]
        public DateTime Fecha { get; set; }
        [Display(Name = "ID_TIQUETE")]
        public int FK_Tiquete { get; set; }
        [Display(Name = "DESCRIPCION")]
        public int Descripcion { get; set; }
        [Display(Name = "JUSTIFICACION")]
        public String Justificacion { get; set; }

    }
}
