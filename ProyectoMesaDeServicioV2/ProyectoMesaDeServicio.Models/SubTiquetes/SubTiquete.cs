using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.SubTiquetes
{
    public class SubTiquete
    {
        public int Id { get; set; }
        public int IdTiquete { get; set; }
        public int Consecutivo { get; set; }
        public String Detalle { get; set; }
        public int IdServicio { get; set; }
        public int TipoDeSubTiquete { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime FechaLimite { get; set; }
        public int SLA { get; set; }
        public DateTime FechaTerminado { get; set; }
        public String DetalleDeTerminado { get; set; }
        public int Estado { get; set; }
    }
}
