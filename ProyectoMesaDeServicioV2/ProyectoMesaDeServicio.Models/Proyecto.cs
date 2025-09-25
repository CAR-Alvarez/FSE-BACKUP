using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Proyecto
    {
        public int Id { get; set; }
        [Display(Name = "NOMBRE")]
        public String Nombre { get; set; }
        [Display(Name = "DESCRIPCION")]
        public String Descripcion { get; set; }
        [Display(Name = "RESPONSABLE")]
        public String Responsable { get; set; }
        [Display(Name = "NUMERO")]
        public String Numero { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "FECHA DE MODIFICACION")]
        public DateTime FechaDeModificacion { get; set; }
        [Display(Name = "FECHA DE FINALIZACION")]
        public DateTime FechaDeFinalizacion { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
    }
}
