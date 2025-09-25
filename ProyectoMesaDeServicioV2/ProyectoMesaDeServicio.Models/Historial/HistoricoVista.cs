using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.Historial
{
    public class HistoricoVista
    {
        public int ID { get; set; }
        public int IdObjeto { get; set; }
        [Display(Name = "ACCION REALIZADA")]
        public String Accion { get; set; }
        [Display(Name = "USUARIO")]
        public String NombreDeUsuario { get; set; }
        [Display(Name = "VALOR ACTUAL")]
        public String ValorAnterior { get; set; }
        [Display(Name = "DETALLE")]
        public String ValorActual { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaRegistro { get; set; }
        [Display(Name = "FECHA DE Formateada")]
        public string FechaModificada { get; set; }
        [Display(Name = "KM O COSTO")]
        public double Valor { get; set; }
        public String Adjuntos { get; set; }
    }
    public class HistoricoVistaInventarios
    {
        public int ID { get; set; }
        [Display(Name = "INVENTARIO")]
        public int ID_Inventario { get; set; }
        [Display(Name = "ACCION REALIZADA")]
        public String Accion { get; set; }
        [Display(Name = "USUARIO")]
        public String NombreDeUsuario { get; set; }
        [Display(Name = "VALOR ANTERIOR")]
        public String ValorAnterior { get; set; }
        [Display(Name = "VALOR ACTUAL")]
        public String ValorActual { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaRegistro { get; set; }
        [Display(Name = "SERIE")]
        public String Serie { get; set; }
        [Display(Name = "ACTIVO")]
        public String Activo { get; set; }
    }
}
