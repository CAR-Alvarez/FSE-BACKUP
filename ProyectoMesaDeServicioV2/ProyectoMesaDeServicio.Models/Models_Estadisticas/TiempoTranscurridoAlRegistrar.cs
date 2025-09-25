using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.Models_Estadisticas
{
    public class TiempoTranscurridoAlRegistrar
    {
        public int NumeroTiquete { get; set; }
        public String NombreDelCliente { get; set; }
        public DateTime FechaDeRegistro { get; set; }
        public DateTime FechaDeLlegada { get; set; }
        public TimeSpan Diferencia { get; set; }
        public String Horario { get; set; }
    }
}
