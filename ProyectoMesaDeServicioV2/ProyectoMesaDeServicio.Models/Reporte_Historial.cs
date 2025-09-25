using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Reporte_Historial
    {

        [Display(Name = "GPS")]
        public int GPS { get; set; }
        [Display(Name = "Num")]
        public int NUMERO { get; set; }
        [Display(Name = "ADJUNTOS")]
        public string ADJUNTOS { get; set; }
        [Display(Name = "LATITUD")]
        public decimal LATITUD { get; set; }
        [Display(Name = "LONGITUD")]
        public decimal LONGITUD { get; set; }
        [Display(Name = "Adj.")]
        public int CANT_ADJUNTOS { get; set; }
        [Display(Name = "COD_EMPLEADO")]
        public string COD_EMPLEADO { get; set; }
        [Display(Name = "CENTRO_COSTO")]
        public string CENTRO_COSTO { get; set; }
        [Display(Name = "CLIENTE")]
        public string CLIENTE { get; set; }
        [Display(Name = "OBJETIVO")]
        public string OBJETIVO { get; set; }
        [Display(Name = "ESTADO")]
        public string ESTADO { get; set; }
        [Display(Name = "NOMBRE")]
        public string NOMBRE { get; set; }
        [Display(Name = "TIQUETE")]
        public string TIQUETE { get; set; }
        [Display(Name = "FECHA_REGISTRO")]
        public string FECHA_REGISTRO { get; set; }
        [Display(Name = "VALOR_ACTUAL")]
        public string VALOR_ACTUAL { get; set; }
        [Display(Name = "VALOR_ANTERIOR")]
        public string VALOR_ANTERIOR { get; set; }
        [Display(Name = "DETALLE")]
        public string DETALLE { get; set; }
        [Display(Name = "VALOR_REGISTRADO")]
        public string VALOR_REGISTRADO { get; set; }
        [Display(Name = "KM_RECORRIDO")]
        public string KM_RECORRIDO { get; set; }
        [Display(Name = "COSTO_TRASLADO")]
        public string COSTO_TRASLADO { get; set; }
        [Display(Name = "TIPO_REGISTRO")]
        public string TIPO_REGISTRO { get; set; }
        [Display(Name = "MINUTOS")]
        public string MINUTOS { get; set; }
        [Display(Name = "OBSERVACION")]
        public string OBSERVACION { get; set; }

        [Display(Name = "TELÉFONO")]
        public string TELEFONO { get; set; }
        [Display(Name = "SERIE")]
        public string SERIE { get; set; }
        [Display(Name = "MODELO")]
        public string MODELO { get; set; }
        [Display(Name = "CORREO")]
        public string CORREO { get; set; }
        public string Id_Observacion { get; set; }

    }
}
