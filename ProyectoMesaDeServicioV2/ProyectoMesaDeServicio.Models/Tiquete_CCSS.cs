using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class Tiquete_CCSS
    {
        public int CantObservaciones { get; set; }
        public int Id { get; set; }
        public int CumpleSLA { get; set; }
        public int Consecutivo { get; set; }
        [Display(Name = "N° CASO EXTERNO")]
        public String NumeroDeCaso { get; set; }
        [Display(Name = "MOTIVOS")]
        public String Motivos { get; set; }
        [Display(Name = "CLIENTE")]
        public String NombreDeEmpresa { get; set; }
        [Display(Name = "NOMBRE DE CONTACTO")]
        public String NombreDelCliente { get; set; }
        [Display(Name = "NOMBRE DEL FUNCIONARIO CCSS")]
        public String NombreCCSS { get; set; }
        [Display(Name = "TELÉFONO")]
        public String Telefono { get; set; }
        [Display(Name = "APELLIDOS DE CONTACTO")]
        public String ApellidoDelCliente { get; set; }
        [Display(Name = "CONTRATO")]
        public String NumeroDeContrato { get; set; }
        [Display(Name = "CANAL DE RECEPCION")]
        public String CanalDeRecepcion { get; set; }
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
        [Display(Name = "TIPO DE PETICION")]
        public String TipoDePeticion { get; set; }
        [Display(Name = "PRIORIDAD")]
        public int Prioridad { get; set; }
        [Display(Name = "DETALLE")]
        public String Detalle { get; set; }
        [Display(Name = "TIPO DE SERVICIO")]
        public String TipoDeServicio { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaRegistro { get; set; }
        [Display(Name = "FECHA ESTIMADA")]
        public DateTime FechaEstimada { get; set; }
        [Display(Name = "FECHA DE CIERRE")]
        public DateTime FechaCierre { get; set; }
        [Display(Name = "SLA (HORAS)")]
        public String TiempoEstimado { get; set; }
        [Display(Name = "DETALLE DE CIERRE")]
        public String DetalleCierre { get; set; }
        [Display(Name = "SERIE")]
        public String SerieDeEquipo { get; set; }
        [Display(Name = "MARCA")]
        public String Marca { get; set; }
        [Display(Name = "MODELO")]
        public String Modelo { get; set; }
        [Display(Name = "FAMILIA")]
        public String DescripcionEquipo { get; set; }
        [Display(Name = "ACTIVO")]
        public String NumeroDeActivo { get; set; }
        [Display(Name = "COLA")]
        public int IdCola { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        [Display(Name = "FECHA Y HORA DE ATENCIÓN DIFERIDA")]
        public DateTime FechaDeLlegadaAMesa { get; set; }
        public String CorreoElectronicoUsuario { get; set; }

        public int NumeroDeSolicitud { get; set; }
        public String TipoSolicitud { get; set; }
        public DateTime FechaCreacion { get; set; }

        [Display(Name = "LÍNEA DE CONECTIVIDAD")]
        public int Linea_Conectividad { get; set; }

        public int Antiguo { get; set; }
        public String Observacion { get; set; }
        public String Estado_Asignacion { get; set; }
        [Display(Name = "NOMBRE EQUIPO")]
        public String Nombre_Equipo { get; set; }
        public String Fecha_Terminado { get; set; }
        [Display(Name = "FECHA EN FONT")]
        public String Fecha_Font { get; set; }
        [Display(Name = "FECHA CON CLIENTE")]
        public String Fecha_Cliente { get; set; }

        public String Familia{ get; set; }
        [Display(Name = "SUCURSAL")]
        public String Sucursal{ get; set; }
        [Display(Name = "FECHA LÍMITE")]
        public DateTime FechaLimite{ get; set; }
        [Display(Name = "MOTIVO")]
        public String Motivo_Pausa { get; set; }
        [Display(Name = "TIPO EQUIPO")]
        public String Tipo_Equipo { get; set; }
        [Display(Name = "PISO")]
        public String Piso { get; set; }
        [Display(Name = "SALA")]
        public String Sala { get; set; }
        [Display(Name = "SEÑAS DE DIRECCCIÓN")]
        public String Rack { get; set; }
    }


}
