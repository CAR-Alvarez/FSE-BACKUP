using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.Zonas
{
    public class LugarDeAtencion
    {
        public int Id { get; set; }
        public String SitioDeAtencion { get; set; }
        public int Estado { get; set; }
        public DateTime FechaDeRegistro { get; set; }
        public int Linea_Conectividad { get; set; }

    }
}
