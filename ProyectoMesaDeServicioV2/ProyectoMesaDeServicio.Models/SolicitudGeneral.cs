using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class SolicitudGeneral
    {
        [Display(Name = "ID")]
        public int Id { get; set; }
        [Display(Name = "SOLICITUD")]
        public int NumeroDeSolicitud { get; set; }
        [Display(Name = "TIPO SOLICITUD")]
        public int TipoSolicitud { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaRegistro { get; set; }
        [Display(Name = "SOLICITANTE")]
        public String Solicitante { get; set; }
        [Display(Name = "TITULO")]
        public String Titulo { get; set; }
        public int Estado { get; set; }
        [Display(Name = "SOLICITANTE")]
        public int TipoDeSolicitante { get; set; }
    }
}
