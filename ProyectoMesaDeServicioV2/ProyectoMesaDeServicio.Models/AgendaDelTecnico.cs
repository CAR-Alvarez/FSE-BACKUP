using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
   public class AgendaDelTecnico
    {
        public int Id { get; set; }
        public int IdTecnico { get; set; }
        public int NumeroDeTiquete { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFinal { get; set; }
        public int Estado { get; set; }
    }
}
