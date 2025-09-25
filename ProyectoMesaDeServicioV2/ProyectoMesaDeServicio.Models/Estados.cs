using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Estados
    {
        public int Id { get; set; }
        public int Valor { get; set; }
        public String Nombre { get; set; }
        public String Objeto { get; set; }
        public int Cantidad { get; set; }
        public int Cumple_SLA { get; set; }
        public int No_Cumple_SLA { get; set; }
    }
}
