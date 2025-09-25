using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class AgendaTecnicos
    {
        public int id { get; set; }
        public String title { get; set; }
        public String start { get; set; }
        public String end { get; set; }
        public Boolean Horario { get; set; }
    }
}
