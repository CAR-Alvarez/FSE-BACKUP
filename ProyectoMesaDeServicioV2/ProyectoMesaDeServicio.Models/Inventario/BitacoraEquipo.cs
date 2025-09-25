using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.Inventario
{
    public class BitacoraEquipo
    {
        public int Id { get; set; }
        [Display(Name = "FK EQUIPO")]
        public int FKIdEquipo { get; set; }
        [Display(Name = "FK USUARIO")]
        public int FKIdUsuario { get; set; }
        [Display(Name = "TIPO ACCION")]
        public int TipoAccion { get; set; }
        [Display(Name = "VALOR ANTERIOR")]
        public String ValorAnterior { get; set; }
        [Display(Name = "NUEVO VALOR")]
        public String NuevoValor { get; set; }
        [Display(Name = "FECHA ENTREGA")]
        public DateTime FechaRegistro { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
    }
}

