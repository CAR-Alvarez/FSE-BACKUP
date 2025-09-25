using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
   public class TecnicoTiquete
    {
        public int Id { get; set; }
        [Display(Name = "PAPEL EN EQUIPO")]
        public String PapelEnElEquipo { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "N° TECNICO")]
        public int IdTecnico { get; set; }
        [Display(Name = "N° TIQUETE")]
        public int IdTiquete { get; set; }
        [Display(Name = "PRIORIDAD")]
        public int PrioridadDelTiquete { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        [Display(Name = "SubTiquete")]
        public int IdSubTiquete { get; set; }
        public int IdUsuario { get; set; }
    }
}
