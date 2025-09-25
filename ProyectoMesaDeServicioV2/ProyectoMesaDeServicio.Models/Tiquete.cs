using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.Models
{
    public class ECPDS
    {
        public int EquipoCategoria { get; set; }
        public int Problema { get; set; }
        public int Diagnostico { get; set; }
        public int Solucion { get; set; }

    }
    public class ECPDS_Equipos
    {
        public int IdEquipo { get; set; }
        public String NombreEquipo { get; set; }
        public String DescripcionEquipo { get; set; }
    }
    public class ECPDS_Categorias
    {
        public int IdCategoria { get; set; }
        public String NombreCategoria { get; set; }
        public String DescripcionCategoria { get; set; }
    }
    public class ECPDS_Problemas
    {
        public int IdProblema { get; set; }
        public String NombreProblema { get; set; }
        public String DescripcionProblema { get; set; }
    }
    public class ECPDS_Diagnosticos
    {
        public int IdDiagnostico { get; set; }
        public String NombreDiagnostico { get; set; }
        public String DescripcionDiagnostico { get; set; }
    }
    public class ECPDS_Soluciones
    {
        public int IdSolucion { get; set; }
        public String NombreSolucion { get; set; }
        public String DescripcionSolucion { get; set; }
    }
    public class ECPDSTiquete
    {       
        public int IdTiquete { get; set; }
        public int IdEquipo { get; set; }
        public int IdCategoria { get; set; }
        public int IdProblema { get; set; }
        public int IdDiagnostico { get; set; }
        public int IdSolucion { get; set; }
        public int TipoECPDSTiquete { get; set; }
    }
    public class ECPDSTiqueteDesc
    {
        public String Tiquete { get; set; }
        [Display(Name = "Equipo")]
        public String Equipo { get; set; }
        [Display(Name = "Categoria")]
        public String Categoria { get; set; }
        [Display(Name = "Problema")]
        public String Problema { get; set; }
        [Display(Name = "Diagnostico")]
        public String Diagnostico { get; set; }
        [Display(Name = "Solucion")]
        public String Solucion { get; set; }
    }
    public class TipoMoneda
    {
        public int IdMoneda { get; set; }
        public string Nombre { get; set; }
        public string CodigoMoneda { get; set; }
    }

    public class CondicionComercial
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class Tiquete
    {
        [Display(Name = "Equipo")]
        public IEnumerable<System.Web.Mvc.SelectListItem> Equipos { get; set; }
        [Display(Name = "Categoria")]
        public IEnumerable<System.Web.Mvc.SelectListItem> Categorias { get; set; }
        [Display(Name = "Problema")]
        public IEnumerable<System.Web.Mvc.SelectListItem> Problemas { get; set; }
        [Display(Name = "Diagnostico")]
        public IEnumerable<System.Web.Mvc.SelectListItem> Diagnosticos { get; set; }
        [Display(Name = "Solucion")]
        public IEnumerable<System.Web.Mvc.SelectListItem> Soluciones { get; set; }
        public int CantObservaciones { get; set; }
        public int Id { get; set; }
        public int IdEquipo { get; set; }
        public int IdCategoria { get; set; }
        public int IdProblema { get; set; }
        public int IdDiagnostico { get; set; }
        public int IdSolucion { get; set; }
        public int CumpleSLA { get; set; }
        public int Consecutivo { get; set; }
        [Display(Name = "N° CASO EXTERNO")]
        public String NumeroDeCaso { get; set; }
        [Display(Name = "CLIENTE")]
        public String NombreDeEmpresa { get; set; }
        [Display(Name = "NOMBRE DE CONTACTO")]
        public String NombreDelCliente { get; set; }
        public String Duracion { get; set; }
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
        [Display(Name = "FECHA DE LLEGADA A MESA")]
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
        public string Tipo_Equipo { get; set; }
        [Display(Name = "TIPO EQUIPO")]
        public String Tipo_EquipoH { get; set; }
        [Display(Name = "TIPO EQUIPO")]
        public String Tipo_EquipoE { get; set; }
        public Models.ECPDSTiqueteDesc ECPDS { get; set; }
        [Display(Name = "MOTIVO EDICIÓN")]
        public String MotivoEditar { get; set; }
        [Display(Name = "CONDICIÓN COMERCIAL")]
        public int IdCondicionComercial { get; set; }
        [Display(Name = "TIPO DE MONEDA")]
        public int TipoMoneda { get; set; }

        public string TipoMonedaDesc { get; set; }
        public string CondicionComercialDesc { get; set; }

    }

    public class ModeloTiqueteDTO
    {
        public int Id { get; set; }
        public string Duracion { get; set; }
        public string NumeroDeCaso { get; set; }
        public DateTime FechaDeRegistro { get; set; }
        public string Ubicacion { get; set; }
        public string NombreDeEmpresa { get; set; }
        public string Titulo { get; set; }
        public string Tipo_Servicio { get; set; }
        public string Cola { get; set; }
        public string Estado { get; set; }
        public string NombreEstado { get; set; }
        public string Prioridad { get; set; }
        public string TiempoEstimado { get; set; }
        public string DescripcionDeEquipo { get; set; }
        public string ModeloDeEquipo { get; set; }
        public string TecnicoLider { get; set; }
        public DateTime FechaEstimada { get; set; }
        public DateTime FechaActual { get; set; }
        public DateTime FechaLimite { get; set; }
        public DateTime FechaCierre { get; set; }
        public int Linea_Conectividad { get; set; }
        public string MarcaDeEquipo { get; set; }
        public string ActivoDelEquipo { get; set; }
        public string SerieDelEquipo { get; set; }
        public string Observacion { get; set; }
        public string EstadoAsignacion { get; set; }
        public string NumContrato { get; set; }
        public string Tipo_Peticion { get; set; }
        public string Motivo_Pausa { get; set; }
        public string Codigo_Cliente { get; set; }
        public string Detalle { get; set; }
        public string DetalleCierre { get; set; }
        public string TiempoTranscurrido { get; set; }
        public string Cumplimiento_SLA { get; set; }
        public string Nombre_Contacto { get; set; }
        public string Apellido_Contacto { get; set; }
        public string UsuarioFinal_Historico { get; set; }
    
    }


}
