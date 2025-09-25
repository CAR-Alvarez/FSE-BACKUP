using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class AdjuntosComercial
    {
        [Display(Name = "ID")]
        public int Id { get; set; }
        [Display(Name = "OBSERVACIÓN")]
        public String Observacion { get; set; }
        public int Tipo { get; set; }
        [Display(Name = "NOMBRE")]
        public String Nombre { get; set; }
        public String Extension { get; set; }
        public String Adjunto { get; set; }
        [Display(Name = "FECHA ADJUNTO")]
        public DateTime FECHAHORA_ADJUNTO { get; set; }
        [Display(Name = "NUMERO SOLICITUD")]
        public String NumSolicitud { get; set; }
        public int Id_Usuario { get; set; }

        public String NombreUsuario { get; set; }
    }
}
