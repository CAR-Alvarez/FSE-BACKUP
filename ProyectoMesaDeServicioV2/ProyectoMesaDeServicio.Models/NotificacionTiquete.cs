using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class NotificacionTiquete
    {
        public int Id { get; set; }
        [Display(Name = "NOMBRE")]
        public String NombreUsuario { get; set; }
        [Display(Name = "APELLIDO")]
        public String ApellidoUsuario { get; set; }
        [Display(Name = "DETALLE")]
        public String Detalle { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "N° TIQUETE")]
        public int IdTiquete { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public String FechaDe_Registro { get; set; }
        public int IdObservacion { get; set; }
    }
}
