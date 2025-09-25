using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class NotificacionApp
    {
        public int Id { get; set; }
        [Display(Name = "FK_ID_TECNICO")]
        public int IdTecnico { get; set; }
        [Display(Name = "TOKEN_DISPOSITIVO")]
        public String Token { get; set; }
        [Display(Name = "FECHA_REGISTRO")]
        public DateTime FechaRegistro { get; set; }
    }
}
