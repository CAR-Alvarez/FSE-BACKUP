using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
   public class Servicio
    {

        public int Id { get; set; }
        [Display(Name = "COLA")]
        public int IdCola { get; set; }
        [Display(Name = "NOMBRE")]
        public String Nombre { get; set; }
        [Display(Name = "DESCRIPCION")]
        public String Descripcion { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
    }

    public class ServicioParaSolicitudes 
    {
        public int Id { get; set; }
        public String Nombre { get; set; }
    }
}
