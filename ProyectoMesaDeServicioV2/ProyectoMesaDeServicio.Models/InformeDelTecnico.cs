using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class InformeDelTecnico
    {
        public int Id { get; set; }
        [Display(Name = "DETALLE")]
        public String Detalle { get; set; }
        [Display(Name = "OBSERVACION")]
        public String ObservacionDelTecnico { get; set; }
        [Display(Name = "TIPO DE REGISTRO")]
        public String  TipoDeRegistro { get; set; }
        [Display(Name = "VALIDACION")]
        public Boolean ValidacionDeFirma { get; set; }
        [Display(Name = "FIRMA")]
        public String FirmaCliente { get; set; }
        [Display(Name = "DOCUMENTO FIRMADO")]
        public String DocumentoDeFinalizacion { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "TECNICO")]
        public int IdTecnico { get; set; }
        [Display(Name = "N° TIQUETE")]
        public int IdTiquete { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }

        [Display(Name = "SERIE ENTRANTE")]
        public String SerieEntrante { get; set; }

        [Display(Name = "SERIE SALIENTE")]
        public String SerieSaliente { get; set; }

    }
}
