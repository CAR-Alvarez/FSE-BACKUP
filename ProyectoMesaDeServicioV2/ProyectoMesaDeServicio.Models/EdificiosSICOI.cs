using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class EdificiosSICOI
    {
        public int ID { get; set; }
        public int ID_CLIENTE { get; set; }

        public String NOMBRE { get; set; }
        public String SIGLAS { get; set; }

        public String DESCRIPCION { get; set; }

        public String UBICACION { get; set; }

        public String USUARIO { get; set; }

        public DateTime FECHADEREGISTRO { get; set; }
        public DateTime FECHADEMODIFICACION { get; set; }

    }
}
