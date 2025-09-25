using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class TiemposDeTraslado
    {
        public int Id { get; set; }
        [Display(Name = "DESCRIPCION")]
        public String Descripcion { get; set; }
        [Display(Name = "REGISTRO")]
        public String TipoDeRegistro { get; set; }
        [Display(Name = "FECHA")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "TECNICO")]
        public int IdTecnico { get; set; }
        [Display(Name = "TIQUETE")]
        public int NumeroDeTiquete { get; set; }
        public int Estado { get; set; }
    }
}
