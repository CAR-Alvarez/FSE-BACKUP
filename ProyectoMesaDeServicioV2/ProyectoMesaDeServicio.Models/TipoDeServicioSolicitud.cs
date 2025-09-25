using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class TipoDeServicioSolicitud
    {
        public int NumeroDeSolicitud { get; set; }
        public String Nombre { get; set; }
        public int Valor { get; set; }
        public DateTime FechaDeRegistro { get; set; }
        public int Estado { get; set; }
    }
}
