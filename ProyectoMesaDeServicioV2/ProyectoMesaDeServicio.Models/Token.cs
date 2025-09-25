using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Token
    {
        public string access_token { get; set; }
        public string scope { get; set; }
        public Int32 expires_in { get; set; }
        public string refresh_token { get; set; }
        public string id_token { get; set; }
        public int vencido { get; set; }
    }


}
