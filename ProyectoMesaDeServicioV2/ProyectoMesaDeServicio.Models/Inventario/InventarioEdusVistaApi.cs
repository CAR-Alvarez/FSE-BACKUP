using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.Inventario
{
    public class InventarioEdusVistaApi
    {
        public int Id { get; set; }
        [Display(Name = "NOMBRE")]
        public String Nombre { get; set; }
        [Display(Name = "TIPO")]
        public String Tipo { get; set; }
        [Display(Name = "MODELO")]
        public String Modelo { get; set; }
        [Display(Name = "FAMILIA")]
        public String Familia { get; set; }
        [Display(Name = "MARCA")]
        public String Marca { get; set; }
        [Display(Name = "IP INTERNA")]
        public String IPInterna { get; set; }
        [Display(Name = "ACTIVO")]
        public String Activo { get; set; }
        [Display(Name = "SERIE")]
        public String Serie { get; set; }
        [Display(Name = "RACK")]
        public String Rack { get; set; }
        [Display(Name = "CUARTO")]
        public String Cuarto { get; set; }
        [Display(Name = "ESTADO")]
        public String Estado { get; set; }
        [Display(Name = "PISO")]
        public String Piso { get; set; }
        [Display(Name = "EDIFICIO")]
        public String Edificio { get; set; }
        [Display(Name = "SALA")]
        public String Sala { get; set; }
    }
}
