using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class FotosInforme
    {
        public int Id { get; set; }
        public String Foto { get; set; }
        public DateTime FechaDeRegistro { get; set; }
        public int Fk_Tiquete { get; set; }
    }
}
