using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.Zonas
{
    public class Zonas
    {
        public int Id { get; set; }
        public int IdLugarGeografico { get; set; }
        public int IdLugarDeAtencion { get; set; }
        public DateTime  FechaDeRegistro { get; set; }
        public int Estado { get; set; }
    }
}
