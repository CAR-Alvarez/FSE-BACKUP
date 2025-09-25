using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class ColasAsociadasASolicitud
    {
        public int NumeroDeSolicitud { get; set; }
        public int IdTecnologia { get; set; }
        public DateTime FechaDeRegistro { get; set; }
        public int Estado { get; set; }
        public String Nombre { get; set; }
    }
}
