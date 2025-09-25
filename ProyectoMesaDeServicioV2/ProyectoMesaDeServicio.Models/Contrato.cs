using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Contrato
    {

        public int Id { get; set; }
        [Display(Name = "NUMERO")]
        public String Numero { get; set; }
        [Display(Name = "DETALLE")]
        public String Detalle { get; set; }
        [Display(Name = "SLA")]
        public String TiempoDeDuracion { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "FECHA DE FINALIZACION")]
        public DateTime FechaFinalizacion { get; set; }
        [Display(Name = "SECTOR")]
        public String Sector { get; set; }
        [Display(Name = "N° CLIENTE")]
        public int IdCliente { get; set; }
        [Display(Name = "PROYECTO")]
        public int IdProyecto { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        [Display(Name = "CLIENTE")]
        public String Cliente { get; set; }
    }
}
