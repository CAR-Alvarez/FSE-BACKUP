using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models.Models_TiquetesTerminados
{
    public class TiquetesTerminados
    {
        public int Id { get; set; }
        [Display(Name = "N° CASO EXTERNO")]
        public String NumeroDeCaso { get; set; }
        [Display(Name = "CLIENTE")]
        public String NombreDeEmpresa { get; set; }
        [Display(Name = "NOMBRE DE CONTACTO")]
        public String NombreDelCliente { get; set; }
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

        public int IdInforme { get; set; }
        [Display(Name = "DETALLE")]
        public String DetalleInforme { get; set; }
        [Display(Name = "OBSERVACION")]
        public String ObservacionDelTecnico { get; set; }
        [Display(Name = "TIPO DE REGISTRO")]
        public String TipoDeRegistro { get; set; }
        [Display(Name = "VALIDACION")]
        public Boolean ValidacionDeFirma { get; set; }
        [Display(Name = "FIRMA")]
        public String FirmaCliente { get; set; }
        [Display(Name = "DOCUMENTO FIRMADO")]
        public String DocumentoDeFinalizacion { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaHora_Informe { get; set; }
        [Display(Name = "TECNICO")]
        public int Fk_IdTecnico { get; set; }
        [Display(Name = "N° TIQUETE")]
        public int Fk_IdTiquete { get; set; }
        [Display(Name = "ESTADO")]
        public int EstadoInforme { get; set; }
        [Display(Name = "SERIE ENTRANTE")]
        public String SerieEntrante{ get; set; }
        [Display(Name = "SEIRE SALIENTE")]
        public String SerieSaliente { get; set; }


    }
    
}
