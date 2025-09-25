using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Solicitud_Preventa
    {
        public String CorreoElectronicoUsuario { get; set; }
        public int Id { get; set; }
        [Display(Name = "SOLICITUD")]
        public int Consecutivo { get; set; }
        [Display(Name = "N° DE PROYECTO")]
        public String NumeroDeProyecto { get; set; }
        [Display(Name = "EMPRESA")]
        public String NombreDeEmpresa { get; set; }
        [Display(Name = "NOMBRE DEL CONTACTO")]
        public String NombreDelCliente { get; set; }
        [Display(Name = "APELLIDOS DEL CONTACTO")]
        public String ApellidoDelCliente { get; set; }
        [Display(Name = "CONTRATO")]
        public String NumeroDeContrato { get; set; }
        [Display(Name = "EMAIL")]
        [EmailAddress]
        public String CorreoElectronico { get; set; }
        [Display(Name = "TELEFONO")]
        public String TelefonoEmpresa { get; set; }
        [Display(Name = "NOMBRE TÉCNICO")]
        public String Tecnico { get; set; }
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
        [Display(Name = "FECHA CON CLIENTE")]
        public DateTime FechaPlaneadaCliente { get; set; }
        [Display(Name = "FECHA EN FONT")]
        public DateTime FechaPlaneadaEmpresa { get; set; }
        [Display(Name = "HORA DE INICIO")]
        public string HoraInicio { get; set; }
        [Display(Name = "HORA DE FIN")]
        public string HoraFin { get; set; }
        [Display(Name = "CANTIDAD DE HORAS SENCILLAS")]
        public string HorasSencillas { get; set; }
        [Display(Name = "CANTIDAD DE HORAS DOBLES")]
        public string HorasDobles { get; set; }
        [Display(Name = "TAREAS")]
        public string Tareas { get; set; }
        [Display(Name = "NÚMERO DE COMPRA")]
        public String NumeroDeCompra { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        [Display(Name = "USUARIO")]
        public int IdUsuario { get; set; }
        [Display(Name = "CONSULTOR")]
        public int IdConsultor { get; set; }
        [Display(Name = "TIPO DE SOLICITUD COMERCIAL")]
        public int IdPeticion { get; set; }
        [Display(Name = "TIPO DE PETICIÓN")]
        public int IdPreventa { get; set; }
        /// <summary>
        /// //////////////////////////////////////////////////////////////////////////hasta aqui las variables de clase lo que sigue hay que optimizar
        /// </summary>
        /// 
         [Display(Name = "TIPO DE PREVENTA")]
        public String TipoPreventa { get; set; }
        [Display(Name = "JEFE TÉCNICO")]
        public String JefeTecnico { get; set; }
        public String ValorPreventa { get; set; }
        public String NombreConsultor { get; set; }
        public int NumeroDeTiquete { get; set; }

        [Display(Name = "TIEMPO ESTIMADO POR SLA")]
        public String TiempoEstimado { get; set; }
        [Display(Name = "ÁREA")]
        public String Area { get; set; }
        [Display(Name = "TIPO DE OPERACIÓN")]
        public String Tipo_Operacion { get; set; }
        [Display(Name = "AUTORIZA")]
        public String Autoriza { get; set; }
        [Display(Name = "NÚMERO DE PARTE")]
        public String NumeroParte { get; set; }
        [Display(Name = "CANTIDAD")]
        public int Cantidad { get; set; }
        [Display(Name = "DESCRIPCIÓN DE EQUIPO")]
        public String DescripcionEquipo { get; set; }
        [Display(Name = "UBICACIÓN")]
        public String Ubicacion { get; set; }
        [Display(Name = "FECHA DE DEVOLUCIÓN")]
        public String FechaDevolucion { get; set; }

        [Display(Name = "NÚMERO DE SERIE")]
        public String Serie { get; set; }
        [Display(Name = "ACTIVO")]
        public String Activo { get; set; }
        [Display(Name = "ESTADO")]
        public String Estado_Tiquete { get; set; }

        public String TipoSolicitud { get; set; }

    }
}
