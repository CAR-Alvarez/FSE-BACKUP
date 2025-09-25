using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class CentroDeCostos
    {
        public int ID { get; set; }
        [Required]
        [Display(Name = "NOMBRE")]
        public string Nombre { get; set; }
        [Required]
        [Display(Name = "DESCRIPCION")]
        public string Descripcion { get; set; }
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Por favor digite un valor numérico")]
        [Display(Name = "CENTRO DE COSTOS")]
        public string CentroCostos { get; set; }
        [Display(Name = "ESTADO")]
        public String Responsable { get; set; }
        public int Estado { get; set; }


    }
}
