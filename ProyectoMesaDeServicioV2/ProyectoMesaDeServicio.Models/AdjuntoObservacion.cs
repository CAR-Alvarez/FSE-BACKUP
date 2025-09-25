using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ProyectoMesaDeServicioV2.Models
{
    public class AdjuntoObservacion
    {
        public int Id { get; set; }
        [Display(Name = "OBSERVACION")]
        public int IdObservacion { get; set; }
        public int Tipo { get; set; }
        public String Nombre { get; set; }
        public String Adjunto { get; set; }
        [Display(Name = "NÚMERO TIQUETE")]
        //se agrega para verlo completo
        public int idTiquete { get; set; }
        [Display(Name = "NÚMERO TÉCNICO")]
        public int idTecnico { get; set; }
        [Display(Name = "NOMBRE TÉCNICO")]
        public string NombreTecnico { get; set; }
        [Display(Name = "FECHA ADJUNTO")]
        public DateTime FECHAHORA_ADJUNTO { get; set; }
        [Display(Name = "OBSERVACIÓN")]
        public String Observacion { get; set; }
        public String Extension { get; set; }
        [Display(Name = "DETALLE DE CIERRE")]
        public String DetalleCierre { get; set; }

        public int Tipo_Viatico { get; set; }
        public String Consecutivo { get; set; }
        public String ISU { get; set; }
        public String Voucher { get; set; }
        public double Monto { get; set; }

        public int Id_Inventario { get; set; }
    }
}
