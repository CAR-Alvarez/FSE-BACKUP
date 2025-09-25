using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class AdjuntosDelTiquete
    {
        public int Id { get; set; }
        public int NumeroDeTiquete { get; set; }
        public String Ruta { get; set; }
        public DateTime FechaDeResgistro { get; set; }
        public String Usuario { get; set; }
        public int Estado { get; set; }
    }
}
