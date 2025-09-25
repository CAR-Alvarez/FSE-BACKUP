using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.Inventario
{
    public class ReemplazoEquipo
    {
        public int Id { get; set; }
        [Display(Name = "SERIE_ENTRANTE")]
        public String SerieEntrante { get; set; }
        [Display(Name = "SERIE_SALIENTE")]
        public String SerieSaliente { get; set; }
        [Display(Name = "TIQUETE")]
        public int Tiquete { get; set; }
        [Display(Name = "FECHA REGISTRO")]
        public DateTime FechaRegistro { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        [Display(Name = "FK EQUIPO")]
        public int FKIdEquipo { get; set; }

        [Display(Name = "FK USUARIO")]
        public int FKIdUsuario { get; set; }
        public String activoNuevo { get; set; }
    }
}
