using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.MatrizDeAsignaciones
{
    public class MatrizDeAsignaciones
    {
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public int IdZona { get; set; }
        public int IdArea { get; set; }
        public int Estado { get; set; }
        public int PrioridadDeAsignacion { get; set; }
        public DateTime FechaDeTegistro { get; set; }
    }
}
