using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.Inventario
{
    public class InventarioEdus
    {
        public int Id { get; set; }
        [Display(Name = "NOMBRE")]
        public String Nombre { get; set; }
        [Display(Name = "PROYECTO")]
        public int FK_IDProyecto { get; set; }
        [Display(Name = "MODELO")]
        public int FK_IDModelos { get; set; }
        [Display(Name = "PISO")]
        public int FK_IDPiso { get; set; }
        [Display(Name = "IP INTERNA")]
        public String IPInterna { get; set; }
        [Display(Name = "MONITOREABLE")]
        public bool Monitoreable { get; set; }
        [Display(Name = "FECHA ENTREGA")]
        public DateTime FechaEntrega { get; set; }
        [Display(Name = "NUMERO DE ACTA")]
        public String NumeroActa { get; set; }
        [Display(Name = "UNIDAD PROGRAMATICA")]
        public String UnidadProgramatica { get; set; }
        [Display(Name = "ACTIVO")]
        public String Activo { get; set; }
        [Display(Name = "SERIE")]
        public String Serie { get; set; }
        [Display(Name = "RACK")]
        public String Rack { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaRegistro { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        [Display(Name = "CUARTO")]
        public String Cuarto { get; set; }
        [Display(Name = "EDUS")]
        public String EDUS { get; set; }

    }
}
