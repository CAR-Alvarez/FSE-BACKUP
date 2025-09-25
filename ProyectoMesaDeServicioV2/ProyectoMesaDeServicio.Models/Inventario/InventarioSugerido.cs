using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.Inventario
{
    public class InventarioSugerido
    {
        public int ID { get; set; }
        [Display(Name = "NOMBRE EQUIPO")]
        [Required]
        public String NOMBRE { get; set; }
        [Display(Name = "PROYECTO")]
        [Required]
        public String ID_PROYECTO { get; set; }
        [Required]
        public String EDIFICIO { get; set; }
        [Required]
        public int PISO { get; set; }
        [Required]
        public String SALA { get; set; }
        [Required]
        public String RACK { get; set; }
        [Required]
        public String MODELO { get; set; }
        [Required]
        [Display(Name = "IP INTERNA")]
        public String IP_INTERNA { get; set; }
        public Boolean MONITOREABLE { get; set; }
        [Display(Name = "FECHA ENTREGA")]
        [Required]
        public String FECHA_ENTREGA { get; set; }
        [Display(Name = "NUMERO ACTA")]
        [Required]
        public String NUMERO_ACTA { get; set; }
        [Display(Name = "UNIDAD PROGRAMÁTICA")]
        [Required]
        public String UNIDAD_PROGRAMATICA { get; set; }
        [Display(Name = "ORDEN SERVICIO")]
        public String ORDEN_SERVICIO { get; set; }
        [Required]
        public String ACTIVO { get; set; }
        [Required]
        public String SERIE { get; set; }
        public String MACADDRESS { get; set; }
        [Display(Name = "SWITCH ASOCIADO")]
        public String SWITCH_ASOCIADO { get; set; }
        [Display(Name = "IP SWITCH ASOCIADO")]
        public String IP_SWITCH_ASOCIADO { get; set; }
        [Display(Name = "PUERTO ASOCIADO")]
        public String PUERTO_ASOCIADO { get; set; }

        //////////////////////////////////////////////////
        public int ID_EDIFICIO { get; set; }
        public int ID_PISO { get; set; }
        public int ID_MODELO { get; set; }
        public String PROYECTO { get; set; }
        public String ENTRADA { get; set; }
    }
}
