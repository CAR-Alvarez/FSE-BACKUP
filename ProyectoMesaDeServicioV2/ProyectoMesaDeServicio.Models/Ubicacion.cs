using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Ubicacion
    {
        public int Id { get; set; }
        public int IdAndroid { get; set; }
        [Display(Name = "LATITUD")]
        public String Latitud { get; set; }
        [Display(Name = "LONGITUD")]
        public String Longitud { get; set; }
        [Display(Name = "DISPOSITIVO")]
        public String IdDispositivo { get; set; }
        [Display(Name = "TIQUETE ")]
        public int IdTiquete { get; set; }
        [Display(Name = "TECNICO")]
        public int IdTecnico { get; set; }
        [Display(Name = "FECHA_REGISTRO")]
        public String FechaRegistro;
    }


}
