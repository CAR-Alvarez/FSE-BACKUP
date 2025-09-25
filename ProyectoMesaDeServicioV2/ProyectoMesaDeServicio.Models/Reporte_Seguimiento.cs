using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
   public class Reporte_Seguimiento
    {
        public String Tiquete { get; set; }
        public String Cliente { get; set; }
        public String Fecha_Solicitud { get; set; }
        public String Fecha_Entrega { get; set; }
        public String Division { get; set; }
        public String Responsable { get; set; }
        public String Dias_Faltantes { get; set; }
        public String Estado_Cumplimiento{ get; set; }

    }
}
