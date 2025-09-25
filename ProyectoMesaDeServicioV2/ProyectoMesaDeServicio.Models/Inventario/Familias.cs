using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.Inventario
{
    public class Familias
    {
        public int Id { get; set; }
        [Display(Name = "NOMBRE")]
        public String Nombre { get; set; }
    }
}
