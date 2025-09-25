using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.Historial
{
    public class HistorialDeSesiones
    {
        public int IdUsuario { get; set; }
        public int IdAccion { get; set; }
        public int IdTabla { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
