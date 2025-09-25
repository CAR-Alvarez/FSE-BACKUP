using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.Zonas
{
    public class LugarGeografico
    {
        public int Id { get; set; }
        public String Lugar { get; set; }
        public int Estado { get; set; }
        public DateTime FechaDeRegistro { get; set; }
    }
}
