using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Sucursales
    {
        public int ID { get; set; }
        public int FK_ID_CLIENTE { get; set; }
        public int FK_ID_CONTRATO { get; set; }
        [Display(Name = "SUCURSAL")]
        public string SUCURSAL { get; set; }
    }
}
