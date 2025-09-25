using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
   public class HistorialDeTiquete
    {
        public int Id { get; set; }
        [Display(Name = "NOMBRE")]
        public String NombreDelUsuario { get; set; }
        [Display(Name = "APELLIDO ")]
        public String ApellidoDeuUsuario { get; set; }
        [Display(Name = "ACCION")]
        public String TipoDeAccion { get; set; }
        [Display(Name = "FECHA")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "TIQUETE")]
        public int NumeroDeTiquete { get; set; }
        public int Estado { get; set; }
    }
}
