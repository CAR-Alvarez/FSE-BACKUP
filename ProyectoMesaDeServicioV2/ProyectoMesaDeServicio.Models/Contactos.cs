using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Contactos
    {
        public int Id { get; set; }
        [Display(Name = "NOMBRE DE CONTACTO")]
        public String Nombre { get; set; }
        [Display(Name = "APELLIDOS DE CONTACTO")]
        public String Apellidos { get; set; }
        [Display(Name = "CORREO")]
        public String Correo { get; set; }
        public int IdCliente { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
    }
}
