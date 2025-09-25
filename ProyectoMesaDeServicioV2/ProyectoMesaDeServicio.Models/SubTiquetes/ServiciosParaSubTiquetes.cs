using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.SubTiquetes
{
   public class ServiciosParaSubTiquetes
    {
        public int IdCola { get; set; }
        public String NombreCola { get; set; }
        public int IdServicio { get; set; }
        public String NombreDelServicio { get; set; }
        public String Responsable { get; set; }
    }
}
