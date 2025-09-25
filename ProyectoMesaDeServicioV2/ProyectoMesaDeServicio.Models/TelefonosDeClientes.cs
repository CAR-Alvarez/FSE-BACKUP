using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class TelefonosDeClientes
    {
        public int Id { get; set; }
        public int IdCliente { get; set; }
        [Display(Name = "TELEFONO")]
        public String Telefono { get; set; }
        [Display(Name = "EXTENSION")]
        public int Extension { get; set; }
        [Display(Name = "EXTENSION ALTERNATIVA")]
        public int ExtensionAlternativa { get; set; }
        public int Estado { get; set; }
    }
}
