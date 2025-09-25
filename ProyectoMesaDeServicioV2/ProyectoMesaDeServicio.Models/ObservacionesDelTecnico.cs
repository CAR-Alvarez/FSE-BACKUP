using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class ObservacionesDelTecnico
    {
        public int Id { get; set; }
        [Display(Name = "OBSERVACION")]
        public String Observacion { get; set; }
        [Display(Name = "FECHA")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "TIQUETE")]
        public int NumeroTiquete { get; set; }
        [Display(Name = "TECNICO")]
        public int IdTecnico { get; set; }
        public int Estado { get; set; }
        public int Adjuntos { get; set; }
        public int NumeroSolicitud { get; set; }
        public int TipoSolicitud { get; set; }
        public String TECNICO { get; set; }
    }
}
