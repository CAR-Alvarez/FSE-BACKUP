using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public partial class ServiciosPreventa
    {
        public int Id { get; set; }
        public String TipoServicio { get; set; }
        public String Valor { get; set; }

        public bool IsChecked { get; set; }
    }

    //public class ServiciosModel
    //{
    //    public List<ServiciosPreventa> Servicios { get; set; }
    //}

}
