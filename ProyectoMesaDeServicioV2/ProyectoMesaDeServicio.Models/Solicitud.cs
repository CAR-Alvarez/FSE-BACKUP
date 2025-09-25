using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Solicitud
    {

        [Display(Name = "SOLICITUD")]
        public int Id { get; set; }
        [Display(Name = "N° CASO")]
        public String NumeroDeCaso { get; set; }
        [Display(Name = "EMPRESA")]
        public String NombreDeEmpresa { get; set; }
        [Display(Name = "NOMBRE DEL CONTACTO")]
        public String NombreDelCliente { get; set; }
        [Display(Name = "APELLIDOS DEL CONTACTO")]
        public String ApellidoDelCliente { get; set; }
        [Display(Name = "CONTRATO")]
        public String NumeroDeContrato { get; set; }
        [Display(Name = "EMAIL")]
        public String CorreoElectronico { get; set; }
        [Display(Name = "TELEFONO")]
        public String TelefonoEmpresa { get; set; }
        [Display(Name = "EXTENSION")]
        public String ExtensionEmpresa { get; set; }
        [Display(Name = "LUGAR DE ATENCION")]
        public String LugarDeAtencion { get; set; }
        [Display(Name = "TITULO")]
        public String Titulo { get; set; }
        [Display(Name = "DETALLE")]
        public String Detalle { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaRegistro { get; set; }
        [Display(Name = "FECHA LIMITE")]
        public DateTime FechaLimite { get; set; }
        [Display(Name = "SERIE")]
        public String SerieDeEquipo { get; set; }
        [Display(Name = "MARCA")]
        public String Marca { get; set; }
        [Display(Name = "MODELO")]
        public String Modelo { get; set; }
        [Display(Name = "DESCRIPCION")]
        public String DescripcionEquipo { get; set; }
        [Display(Name = "ACTIVO")]
        public String NumeroDeActivo { get; set; }
        [Display(Name = "USUARIO")]
        public int IdUsuario { get; set; }
        [Display(Name = "TIQUETE")]
        public int NumeroDeTiquete { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        public String CorreoElectronicoUsuario { get; set; }

    }
}
