using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ProyectoMesaDeServicioV2.Models.Inventario
{
    public class Equipos_Solicitados
    {
        public int Id { get; set; }
        [Display(Name = "SOLICITUD")]
        public int Id_Solicitud { get; set; }
        [Display(Name = "INVENTARIO")]
        public int Id_Inventario { get; set; }
        [Display(Name = "FECHA REGISTRO")]
        public DateTime Fecha_Registro { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        [Display(Name = "TIQUETE")]
        public int Id_Tiquete { get; set; }
        [Display(Name = "EQUIPO")]
        public String Nombre_Equipo { get; set; }
        [Display(Name = "ACTIVO")]
        public String Activo { get; set; }
        [Display(Name = "SERIE")]
        public String Serie { get; set; }
        [Display(Name = "MODELO")]
        public String Modelo { get; set; }
        [Display(Name = "NUMERO PARTE")]
        public String NumeroParte { get; set; }
    }
}
