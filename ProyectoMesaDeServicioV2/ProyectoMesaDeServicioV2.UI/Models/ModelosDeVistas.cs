using Castle.DynamicProxy.Generators.Emitters.SimpleAST;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Cryptography.Xml;
using System.Web;
using System.Windows.Markup;

namespace ProyectoMesaDeServicioV2.UI.Models
{
    public class ModelosDeVistas
    {
    }
     public class DetalleRegistro
    {
        [Display(Name = "CASO")]
        public int CASO { get; set; }
        [Display(Name = "TIPO_PETICION")]
        public string TIPO_PETICION { get; set; }
        [Display(Name = "ESTADO")]
        public string ESTADO { get; set; }
        [Display(Name = "DIAS_ABIERTO")]
        public int DIAS_ABIERTO { get; set; }
        [Display(Name = "FECHA_REGISTRO_MESA")]
        public string FECHA_REGISTRO_MESA { get; set; }
        [Display(Name = "FECHA_FINALIZADO_MESA")]
        public string FECHA_FINALIZADO_MESA { get; set; }
        [Display(Name = "NOMBRE_EMPRESA")]
        public string NOMBRE_EMPRESA { get; set; }
        [Display(Name = "LUGAR_DE_ATENCION")]
        public string LUGAR_DE_ATENCION { get; set; }
        [Display(Name = "DEPARTAMENTO")]
        public string DEPARTAMENTO { get; set; }
        [Display(Name = "TECNICO_ASIGNADO")]
        public string TECNICO_ASIGNADO { get; set; }
        [Display(Name = "TIPO_SERVICIO")]
        public string TIPO_SERVICIO { get; set; }
        [Display(Name = "TITULO")]
        public string TITULO { get; set; }
        [Display(Name = "DETALLE")]
        public string DETALLE { get; set; }
        [Display(Name = "NUMERO_CASO_EXTERNO")]
        public string NUMERO_CASO_EXTERNO { get; set; }
        [Display(Name = "CANTIDAD_TECNICOS")]
        public int CANTIDAD_TECNICOS { get; set; }
        [Display(Name = "TECNICO_SECUNDARIO")]
        public string TECNICO_SECUNDARIO { get; set; }
        [Display(Name = "NUMERO_CONTRATO")]
        public string NUMERO_CONTRATO { get; set; }
        [Display(Name = "CORREO_ELECTRONICO")]
        public string CORREO_ELECTRONICO { get; set; }
        [Display(Name = "PRIORIDAD")]
        public string PRIORIDAD { get; set; }
        [Display(Name = "SERIE_EQUIPO")]
        public string SERIE_EQUIPO { get; set; }
        [Display(Name = "DESCRIPCION_EQUIPO")]
        public string DESCRIPCION_EQUIPO { get; set; }
        [Display(Name = "FECHA_ESTIMADA")]
        public string FECHA_ESTIMADA { get; set; }
        [Display(Name = "CUMPLE_SLA")]
        public int CUMPLE_SLA { get; set; }
        [Display(Name = "SLA")]
        public int SLA { get; set; }
        [Display(Name = "SEMANAS")]
        public Decimal SEMANA { get; set; }
        [Display(Name = "BOLETA")]
        public int NUM_BOLETA { get; set; }
        [Display(Name = "TIPO_EQUIPO")]
        public string TIPO_EQUIPO { get; set; }
        [Display(Name = "MODELO")]
        public string MODELO { get; set; }
        [Display(Name = "MARCA")]
        public string MARCA { get; set; }
        [Display(Name = "ACTIVO")]
        public string ACTIVO { get; set; }

    }
    public class DetalleRegistroH
    {
        [Display(Name = "GPS")]
        public int GPS { get; set; }
        [Display(Name = "Num")]
        public int NUMERO { get; set; }
        [Display(Name = "ADJUNTOS")]
        public string ADJUNTOS { get; set; }
        [Display(Name = "LATITUD")]
        public decimal LATITUD { get; set; }
        [Display(Name = "LONGITUD")]
        public decimal LONGITUD { get; set; }
        [Display(Name = "Adj.")]
        public int CANT_ADJUNTOS { get; set; }
        [Display(Name = "COD_EMPLEADO")]
        public string COD_EMPLEADO { get; set; }
        [Display(Name = "CENTRO_COSTO")]
        public string CENTRO_COSTO { get; set; }
        [Display(Name = "CLIENTE")]
        public string CLIENTE { get; set; }
        [Display(Name = "OBJETIVO")]
        public string OBJETIVO { get; set; }
        [Display(Name = "ESTADO")]
        public string ESTADO { get; set; }
        [Display(Name = "NOMBRE")]
        public string NOMBRE { get; set; }
        [Display(Name = "TIQUETE")]
        public string TIQUETE { get; set; }
        [Display(Name = "FECHA_REGISTRO")]
        public string FECHA_REGISTRO { get; set; }
        [Display(Name = "VALOR_ACTUAL")]
        public string VALOR_ACTUAL { get; set; }
        [Display(Name = "VALOR_ANTERIOR")]
        public string VALOR_ANTERIOR { get; set; }
        [Display(Name = "DETALLE")]
        public string DETALLE { get; set; }
        [Display(Name = "VALOR_REGISTRADO")]
        public string VALOR_REGISTRADO { get; set; }
        [Display(Name = "KM_RECORRIDO")]
        public string KM_RECORRIDO { get; set; }
        [Display(Name = "COSTO_TRASLADO")]
        public string COSTO_TRASLADO { get; set; }
        [Display(Name = "TIPO_REGISTRO")]
        public string TIPO_REGISTRO { get; set; }
        [Display(Name = "MINUTOS")]
        public string MINUTOS { get; set; }
        [Display(Name = "OBSERVACION")]
        public string OBSERVACION { get; set; }
    }
    public class ResolucionDeCaso
    {
        public int IdAsignacion { get; set; }
        public int IdTiquete { get; set; }
        public int ConsecutivoSubTiquete { get; set; }
        public String Detalle { get; set; }
        public string IDUSER { get; set; }
    }
    public class ModeloSubTiquete
    {

        public int IdServicio { get; set; }
        public int IdAsignacion { get; set; }
        public String Detalle { get; set; }
        public String FechaLimite { get; set; }
    }
    public class ModelJsonCliente
    {

        public ProyectoMesaDeServicioV2.Models.Cliente ElCliente { get; set; }
        public List<ProyectoMesaDeServicioV2.Models.Contrato> ListaDeContratos { get; set; }
        public String NombreCliente { get; set; }
        public double SLACliente { get; set; }
    }
    public class ModeloAdjunto
    {
        public int Id { get; set; }
        public String NombreDelDocumento { get; set; }
        public String UsuarioQueRegistro { get; set; }
        public DateTime FechaDeRegistro { get; set; }

    }
    public class LogInUsuario
    {
        [Display(Name = "EMAIL")]
        [Required(ErrorMessage = "Debe ingresar un email válido")]
        public String CorreoElectronico { get; set; }
        [Display(Name = "CLAVE")]
        public String Clave { get; set; }
        [Display(Name = "RECUERDAME")]
        public Boolean Recuerdame { get; set; }
    }
    public class XJAUSIAOSIAJSNDJASAJQ7898ASHAJS
    {
        public String IDUSER { get; set; }
    }
    public class CambioDeClave
    {
        [Display(Name = "EMAIL")]
        public String CorreoElectronico { get; set; }
        [Display(Name = "CLAVE ACTUAL")]
        public String ClaveAnterior { get; set; }
        [Display(Name = "CLAVE NUEVA")]
        public String ClaveNueva { get; set; }
        [Display(Name = "CONFIRME CLAVE")]
        public String ConfirmacionDeClave { get; set; }
    }
    public class ModeloTiquete
    {
        [Display(Name = "DURACIÓN")]
        public string Duracion { get; set; }
        [Display(Name = "TIQUETE")]
        public int Id { get; set; }
        [Display(Name = "CASO")]
        public String NumeroDeCaso { get; set; }
        [Display(Name = "CREACION")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "UBICACION")]
        public String Ubicacion { get; set; }
        [Display(Name = "CLIENTE")]
        public String NombreDeEmpresa { get; set; }
        [Display(Name = "TITULO")]
        public String Titulo { get; set; }
        [Display(Name = "TIPO SERVICIO")]
        public String Tipo_Servicio { get; set; }
        [Display(Name = "COLA")]
        public String Cola { get; set; }
        [Display(Name = "ESTADO DE TIQUETE")]
        public String Estado { get; set; }
        [Display(Name = "PRIORIDAD")]
        public String Prioridad { get; set; }
        [Display(Name = "SLA")]
        public String TiempoEstimado { get; set; }
        [Display(Name = "DESCRIPCION EQUIPO")]
        public String DescripcionDeEquipo { get; set; }
        [Display(Name = "MODELO")]
        public String ModeloDeEquipo { get; set; }
        [Display(Name = "TECNICO")]
        public String TecnicoLider { get; set; }
        [Display(Name = "FECHA ESTIMADA")]
        public DateTime FechaEstimada { get; set; }
        [Display(Name = "FECHA ACTUAL")]
        public DateTime FechaActual { get; set; }
        [Display(Name = "FECHA LÍMITE")]
        public DateTime FechaLimite { get; set; }
        [Display(Name = "LÍNEA DE CONECTIVIDAD")]
        public int Linea_Conectividad { get; set; }
        [Display(Name = "MARCA")]
        public String MarcaDeEquipo { get; set; }
        [Display(Name = "ACTIVO")]
        public String ActivoDelEquipo { get; set; }
        [Display(Name = "SERIE")]
        public String SerieDelEquipo { get; set; }
        [Display(Name = "OBSERVACIÓN")]
        public String Observacion { get; set; }
        [Display(Name = "ESTADO DE ASIGNACIÓN")]
        public String EstadoAsignacion { get; set; }
        [Display(Name = "NÚMERO CONTRATO")]
        public String NumContrato { get; set; }
        [Display(Name = "TIPO PETICIÓN")]
        public String Tipo_Peticion { get; set; }
        [Display(Name = "MOTIVO")]
        public String Motivo_Pausa { get; set; }
        [Display(Name = "CÓDIGO CLIENTE")]
        public String Codigo_Cliente { get; set; }
        [Display(Name = "DETALLE")]
        public String Detalle { get; set; }
        [Display(Name = "TIEMPO TRANSCURRIDO")]
        public String TiempoTranscurrido { get; set; }
        [Display(Name = "CUMPLIMIENTO SLA")]
        public String Cumplimiento_SLA { get; set; }
        [Display(Name = "NOMBRE CONTACTO")]
        public String Nombre_Contacto { get; set; }
        [Display(Name = "APELLIDO CONTACTO")]
        public String Apellido_Contacto { get; set; }
        public String UsuarioFinal_Historico { get; set; }



    }
  
    public class ModeloTiqueteAsignacion
    {
        [Display(Name = "TIQUETE")]
        public int Id { get; set; }
        [Display(Name = "DÍAS FALTANTES")]
        public String Duracion { get; set; }
        [Display(Name = "CASO")]
        public String NumeroDeCaso { get; set; }

        [Display(Name = "CONTRATO")]
        public String NumeroDeContrato { get; set; }

        [Display(Name = "LINEA DE CONECTIVIDAD")]
        public int Linea_Conectividad { get; set; }

        [Display(Name = "CREACION")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "CLIENTE")]
        public String NombreDeEmpresa { get; set; }
        [Display(Name = "SERVICIO")]
        public String TipoDeServicio { get; set; }
        [Display(Name = "TITULO")]
        public String Titulo { get; set; }
        [Display(Name = "COLA")]
        public String Cola { get; set; }
        [Display(Name = "ESTADO")]
        public String Estado { get; set; }
        [Display(Name = "PRIORIDAD")]
        public String Prioridad { get; set; }
        [Display(Name = "SLA")]
        public String TiempoEstimado { get; set; }
        [Display(Name = "DESCRIPCION EQUIPO")]
        public String DescripcionDeEquipo { get; set; }
        [Display(Name = "MODELO")]
        public String ModeloDeEquipo { get; set; }
        [Display(Name = "FECHA ESTIMADA")]
        public DateTime FechaEstimada { get; set; }
        [Display(Name = "FECHA LÍMITE")]
        public DateTime FechaLimite { get; set; }
        [Display(Name = "FECHA ACTUAL")]
        public DateTime FechaActual { get; set; }
        public int Antiguo { get; set; }

        [Display(Name = "CÓDIGO CLIENTE")]
        public String Codigo_Cliente { get; set; }
        [Display(Name = "DETALLE")]
        public String Detalle { get; set; }
        [Display(Name = "TIEMPO TRANSCURRIDO")]
        public String TiempoTranscurrido { get; set; }
        [Display(Name = "CUMPLIMIENTO SLA")]
        public String Cumplimiento_SLA { get; set; }
        [Display(Name = "NOMBRE CONTACTO")]
        public String Nombre_Contacto { get; set; }
        [Display(Name = "APELLIDO CONTACTO")]
        public String Apellido_Contacto { get; set; }
        [Display(Name = "TIPO PETICIÓN")]
        public String Tipo_Peticion { get; set; }
        [Display(Name = "ACTIVO")]
        public String ActivoDelEquipo { get; set; }
        [Display(Name = "SERIE")]
        public String SerieDelEquipo { get; set; }
        [Display(Name = "MARCA")]
        public String MarcaDeEquipo { get; set; }
        [Display(Name = "OBSERVACIÓN")]
        public String Observacion { get; set; }

    }
    public class ModeloTiqueteMesaDeServicio
    {
        [Display(Name = "TIQUETE")]
        public int Id { get; set; }
        [Display(Name = "CASO")]
        public String NumeroDeCaso { get; set; }
        [Display(Name = "CREACION")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "UBICACION")]
        public String Ubicacion { get; set; }
        [Display(Name = "CLIENTE")]
        public String NombreDeEmpresa { get; set; }
        [Display(Name = "TITULO")]
        public String Titulo { get; set; }
        [Display(Name = "COLA")]
        public String Cola { get; set; }
        [Display(Name = "ESTADO")]
        public String Estado { get; set; }
        [Display(Name = "PRIORIDAD")]
        public String Prioridad { get; set; }
        [Display(Name = "SLA")]
        public String TiempoEstimado { get; set; }
        [Display(Name = "DESCRIPCION EQUIPO")]
        public String DescripcionDeEquipo { get; set; }
        [Display(Name = "MODELO")]
        public String ModeloDeEquipo { get; set; }
        [Display(Name = "TECNICO")]
        public String TecnicoLider { get; set; }
        [Display(Name = "FECHA ESTIMADA")]
        public DateTime FechaEstimada { get; set; }
        [Display(Name = "FECHA ACTUAL")]
        public DateTime FechaActual { get; set; }
        public int IdEquipo { get; set; }
        public int IdCategoria { get; set; }
        public int IdProblema { get; set; }
        public int IdDiagnostico { get; set; }
        public int IdSolucion { get; set; }
    }

    public class ModeloTiqueteAgregar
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
        [Display(Name = "DESCRIPCION")]
        public String DescripcionEquipo { get; set; }
        [Display(Name = "ACTIVO")]
        public String NumeroDeActivo { get; set; }
        [Display(Name = "COLA")]
        public int IdCola { get; set; }
        [Display(Name = "SOLICITUD")]
        public int NumeroDeSolicitud { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        [Display(Name = "FECHA HORA DE LLEGADA DE CASO")]
        public String FechaDeLlegadaAMesa { get; set; }
        public String CorreoElectronicoUsuario { get; set; }
        [Display(Name = "LÍNEA DE CONECTIVIDAD")]
        public int Linea_Conectividad { get; set; }
        public String Compania { get; set; }
        [Display(Name = "SUCURSAL")]
        public String Sucursal { get; set; }
        [Display(Name = "FECHA LÍMITE")]
        public String FechaLimite { get; set; }
        [Display(Name = "TIPO EQUIPO")]
        public String Tipo_Equipo { get; set; }
        [Display(Name = "TIPO EQUIPO")]
        public String Tipo_EquipoH { get; set; }
        [Display(Name = "TIPO EQUIPO")]
        public String Tipo_EquipoE { get; set; }
        public int IdEquipo { get; set; }
        public int IdCategoria { get; set; }
        public int IdProblema { get; set; }
        public int IdDiagnostico { get; set; }
        public int IdSolucion { get; set; }
        [Display(Name = "MOTIVO EDICIÓN")]
        public String MotivoEditar { get; set; }
        public int TipoMoneda { get; set; }
        public int CondicionComercial { get; set; }
    }
    public class ModeloAsignacion
    {

        public int Id { get; set; }
        [Display(Name = "IDENTIFICADOR")]
        public int IdTecnico { get; set; }
        [Display(Name = "NOMBRE")]
        public String NombreDelTecnico { get; set; }
        [Display(Name = "APELLIDO")]
        public String ApellidoDelTecnico { get; set; }
        [Display(Name = "PAPEL EN EQUIPO")]
        public String PapelEnElEquipo { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "N° TIQUETE")]
        public int IdTiquete { get; set; }
        [Display(Name = "ESTADO")]
        public String Estado { get; set; }
    }
    public class ModeloJSonCliente
    {
        public String NombreDeEmpresa { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Correo { get; set; }
        public string TelefonoEmpresa { get; set; }
        public int Extension { get; set; }
        public String SLA { get; set; }
        public String Direccion { get; set; }
        public String CodigoJDE { get; set; }
        public String Sucursal { get; set; }
    }
    public class ModeloContrato
    {
        public int Id { get; set; }
        [Display(Name = "NUMERO")]
        public String Numero { get; set; }
        [Display(Name = "DETALLE")]
        public String Detalle { get; set; }
        [Display(Name = "SLA")]
        public String TiempoDeDuracion { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "FECHA DE FINALIZACION")]
        public DateTime FechaFinalizacion { get; set; }
        [Display(Name = "SECTOR")]
        public String Sector { get; set; }
        [Display(Name = "N° CLIENTE")]
        public int IdCliente { get; set; }
        [Display(Name = "PROYECTO")]
        public String IdProyecto { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
    }
    public class ModeloEquipo
    {
        public int Id { get; set; }
        [Display(Name = "CODIGO")]
        public String Codigo { get; set; }
        [Display(Name = "MARCA")]
        public string Marca { get; set; }
        [Display(Name = "MODELO")]
        public string Modelo { get; set; }
        [Display(Name = "SERIE")]
        public string Serie { get; set; }
        public String NumeroDeIngreso { get; set; }
        [Display(Name = "TIPO")]
        public string Tipo { get; set; }
        [Display(Name = "CONTRATO")]
        public int IdContrato { get; set; }
        [Display(Name = "PROYECTO")]
        public int IdProyecto { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        //+++++++++++++++++++++++++++++++++
        public string PROYECTO { get; set; }
        public string EDIFICIO { get; set; }
        public string PISO { get; set; }
        public string SALA { get; set; }
        public string RACK { get; set; }

        public string FAMILIA { get; set; }
        public string NOMBRE { get; set; }
        public string ACTIVO { get; set; }
        public string MONITOREABLE { get; set; }
        public String FECHAENTREGA { get; set; }
        public string UNIDADPROGRAMATICA { get; set; }
        public string ORDENSERVICIO { get; set; }
        public string IP_INTERNA { get; set; }
        public string NUMEROACTA { get; set; }
    }
    public class ModeloInforme
    {
        public int Id { get; set; }
        [Display(Name = "DETALLE")]
        public String Detalle { get; set; }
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
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "TECNICO")]
        public String IdTecnico { get; set; }
        [Display(Name = "N° TIQUETE")]
        public int IdTiquete { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
    }
    public class ModeloJSonDashboard
    {

        public int TotalDeTiquetesAlMes { get; set; }
        public int TotalTiquetesEnAtencion { get; set; }
        public int TotalDeTiquetesTerminados { get; set; }
        public int TotalDeTiquetesEnCola { get; set; }
        public Decimal PorcentajeEnCola { get; set; }
        public Decimal PorcentajeEnAtencion { get; set; }
        public Decimal PorcentajeTerminado { get; set; }
        ////////////////////////////////////////// OCTUBRE
        public int ColaOctubre { get; set; }
        public int AtencionOctubre { get; set; }
        public int TerminadosOctubre { get; set; }
        ////////////////////////////////////////// NOVIEMBRE    
        public int ColaNoviembre { get; set; }
        public int AtencionNoviembre { get; set; }
        public int TerminadosNoviembre { get; set; }
        ////////////////////////////////////////// DICIEMBRE
        public int ColaDiciembre { get; set; }
        public int AtencionDiciembre { get; set; }
        public int TerminadosDiciembre { get; set; }

        /// ////////////////////////////////////////// ENERO
        public int ColaEnero { get; set; }
        public int AtencionEnero { get; set; }
        public int TerminadosEnero { get; set; }

        /// ////////////////////////////////////////// FEBRERO
        public int ColaFebrero { get; set; }
        public int AtencionFebrero { get; set; }
        public int TerminadosFebrero { get; set; }

        /// ////////////////////////////////////////// MARZO
        public int ColaMarzo { get; set; }
        public int AtencionMarzo { get; set; }
        public int TerminadosMarzo { get; set; }

        /// ////////////////////////////////////////// ABRIL
        public int ColaAbril { get; set; }
        public int AtencionAbril { get; set; }
        public int TerminadosAbril { get; set; }

        /// ////////////////////////////////////////// MAYO
        public int ColaMayo { get; set; }
        public int AtencionMayo { get; set; }
        public int TerminadosMayo { get; set; }
        ////////////////////////////////////////// JUNIO

        public int ColaJunio { get; set; }
        public int AtencionJunio { get; set; }
        public int TerminadosJunio { get; set; }
        ////////////////////////////////////////// JULIO

        public int ColaJulio { get; set; }
        public int AtencionJulio { get; set; }
        public int TerminadosJulio { get; set; }
        ////////////////////////////////////////// AGOSTO
        public int ColaAgosto { get; set; }
        public int AtencionAgosto { get; set; }
        public int TerminadosAgosto { get; set; }
        ////////////////////////////////////////// SEPTIEMBRE
        public int ColaSeptiembre { get; set; }
        public int AtencionSeptiembre { get; set; }
        public int TerminadosSeptiembre { get; set; }
        ////////////////////////////////////////// SEPTIEMBRE
    }
    public class ModeloJsonTiemposRegistrados
    {
        public String label { get; set; }
        public Double y { get; set; }
        public String FechaDeRegistro { get; set; }
        public String Horario { get; set; }
        public String Diferencia { get; set; }
        public String Promedio { get; set; }
        public int NumeroTiquete { get; set; }
        public String NombreDelCliente { get; set; }
        public String FechaDeLlegada { get; set; }

    }
    public class ModeloTiquetePortal
    {


        [Display(Name = "SOLICITUD")]
        public int Id { get; set; }
        [Display(Name = "TIQUETE")]
        public int NumeroDeTiquete { get; set; }
        [Display(Name = "CONTRATO")]
        public String NumeroContratoDelCliente { get; set; }

        [Display(Name = "CASO")]
        public String NumeroDeCaso { get; set; }

        [Display(Name = "EMPRESA")]
        public String NombreDeEmpresa { get; set; }

        [Display(Name = "NOMBRE")]
        public String NombreDelCliente { get; set; }

        [Display(Name = "APELLIDO")]
        public String ApellidoDelCliente { get; set; }

        [Display(Name = "TITULO")]
        public String Titulo { get; set; }

        [Display(Name = "SLA")]
        public String TiempoEst { get; set; }

        [Display(Name = "ACTIVO")]
        public String NumeroDeActivo { get; set; }

        [Display(Name = "ESTADO")]
        public String Estado { get; set; }

        [Display(Name = "CORREO")]
        public String CorreoCliente { get; set; }

        [Display(Name = "TELEFONO")]
        public String Telefono { get; set; }

        [Display(Name = "EXTENSION")]
        public String Extension { get; set; }

        [Display(Name = "LUGAR ATENCION")]
        public String LugarAtencion { get; set; }

        [Display(Name = "DETALLES")]
        public String Detalle { get; set; }

        [Display(Name = "SERIE")]
        public String Serie { get; set; }

        [Display(Name = "MARCA")]
        public String Marca { get; set; }

        [Display(Name = "MODELO")]
        public String Modelo { get; set; }

        [Display(Name = "DESCRIPCION")]
        public String DescripcionEquipo { get; set; }

        [Display(Name = "NUMERO ACTIVO")]
        public String NumeroActivo { get; set; }

        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaRegistro { get; set; }

        [Display(Name = "FECHA LIMITE")]
        public DateTime FechaLimite { get; set; }

        [Display(Name = "NÚMERO DE CONECTIVIDAD")]
        public int Numero_Conectividad { get; set; }

    }
    public class ModeloParaAgendaDeTecnicos
    {
        public int id { get; set; }
        public String title { get; set; }
        public String start { get; set; }
        public String end { get; set; }
    }
    public class ModeloRuta
    {
        public String LocationStart { get; set; }
        public String LocationEnd { get; set; }
        public List<WayPoints> WayPoints { get; set; }
    }
    public class WayPoints
    {
        public String lat { get; set; }
        public String lng { get; set; }
        public String name { get; set; }
    }
    public class NotaInternaJson
    {
        public int Id { get; set; }

        public String NombreUsuario { get; set; }

        public String ApellidoUsuario { get; set; }

        public String Detalle { get; set; }

        public String FechaDeRegistro { get; set; }

        public int IdTiquete { get; set; }
        public int IdObservacion{ get; set; }
    }
    public class ModeloUsuario
    {
        public int ID { get; set; }
        [Display(Name = "EMPLEADO")]
        public String NumeroDeEmpleado { get; set; }
        [Display(Name = "CEDULA")]
        public String Cedula { get; set; }
        [Display(Name = "NOMBRE")]
        public String Nombre { get; set; }
        [Display(Name = "APELLIDOS")]
        public String Apellidos { get; set; }
        [Display(Name = "EMAIL")]
        [EmailAddress]
        public String CorreoElectronico { get; set; }
        [StringLength(100, ErrorMessage = "El número de caracteres de {0} debe ser al menos {2}.", MinimumLength = 6)]
        [RegularExpression(@"^((?=.*[a-z])(?=.*[A-Z])(?=.*\d)).+$")]
        [DataType(DataType.Password)]
        [Display(Name = "CLAVE")]
        public String Clave { get; set; }
        [Display(Name = "CENTRO DE COSTOS")]
        public String CentroDeCostos { get; set; }
        [Display(Name = "TELEFONO")]
        public String Telefono { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaRegistro { get; set; }
        [Display(Name = "ROL")]
        public String Rol { get; set; }
        [Display(Name = "ESTADO")]
        public String Estado { get; set; }
    }
    public class ModeloSolicitudPreventaAgregar
    {
        public String Tecnico { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string HoraInicio { get; set; }
        public string HoraFin { get; set; }
        public string HorasSencillas { get; set; }
        public string HorasDobles { get; set; }
        public string Tareas { get; set; }
        public String JefeTecnico { get; set; }

        public String CorreoElectronicoUsuario { get; set; }
        public String NumeroDeProyecto { get; set; }
        public String NombreDeEmpresa { get; set; }
        public String NombreDelCliente { get; set; }
        public String ApellidoDelCliente { get; set; }
        public String NumeroDeContrato { get; set; }
        public String CorreoElectronico { get; set; }
        public String TelefonoEmpresa { get; set; }
        public String ExtensionEmpresa { get; set; }
        public String LugarDeAtencion { get; set; }
        public String Titulo { get; set; }
        public String Detalle { get; set; }
        public String FechaPlaneadaCliente { get; set; }
        public String FechaPlaneadaEmpresa { get; set; }
        public String NumeroDeCompra { get; set; }
        public String NombreConsultor { get; set; }
        public String NombrePeticion { get; set; }
        public String NombrePreventa { get; set; }
        public List<String> ListaDeColas { get; set; }
        public List<String> ListaDeServicios { get; set; }

        public int Numero_Conectividad { get; set; }
        public String Area { get; set; }
        public String Tipo_Operacion { get; set; }
        public String Autoriza { get; set; }
        public String NumeroParte { get; set; }
        public int Cantidad { get; set; }
        public String DescripcionEquipo { get; set; }
        public String Ubicacion { get; set; }
        public String FechaDevolucion { get; set; }
        public String Serie { get; set; }
        public String Activo { get; set; }
        public String NumeroDeTiquete { get; set; }
    }
    public class ModeloSolicitudGeneral
    {
        [Display(Name = "ID")]
        public int Id { get; set; }
        [Display(Name = "SOLICITUD")]
        public int NumeroDeSolicitud { get; set; }
        [Display(Name = "TIPO PETICION")]
        public String TipoSolicitud { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaRegistro { get; set; }
        [Display(Name = "SOLICITANTE")]
        public String Solicitante { get; set; }
        [Display(Name = "TITULO")]
        public String Titulo { get; set; }
        [Display(Name = "TIPO DE SOLICITANTE")]
        public String TipoSolicitante { get; set; }

    }
    public class ModeloVerSolicitud
    {
        public int Id { get; set; }
        [Display(Name = "N° DE SOLICITUD")]
        public int Consecutivo { get; set; }
        [Display(Name = "N° DE TIQUETE")]
        public int NumeroDeTiquete { get; set; }
        [Display(Name = "TITULO")]
        public String Titulo { get; set; }
        [Display(Name = "CONSULTOR")]
        public String Consultor { get; set; }
        [Display(Name = "TIPO DE SOLICITUD")]
        public String TipoSolicitud { get; set; }
        [Display(Name = "TIPO DE PREVENTA")]
        public String TipoPreventa { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public String FechaRegistro { get; set; }
        [Display(Name = "FECHA CORPORATIVA")]
        public String FechaCorportativa { get; set; }
        [Display(Name = "FECHA CLIENTE")]
        public String FechaConCliente { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        [Display(Name = "ESTADO")]
        public String EstadoDesc { get; set; }
    }
    public class ModeloVerDetalleDeSolicitud
    {
        [Display(Name = "N° DE SOLICITUD")]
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
        [Display(Name = "FECHA CON CLIENTE")]
        public DateTime FechaPlaneadaCliente { get; set; }
        [Display(Name = "FECHA EN FONT")]
        public DateTime FechaPlaneadaEmpresa { get; set; }
        [Display(Name = "NÚMERO DE COMPRA")]
        public String NumeroDeCompra { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        [Display(Name = "USUARIO")]
        public String IdUsuario { get; set; }
        [Display(Name = "CONSULTOR")]
        public String IdConsultor { get; set; }
        [Display(Name = "TIPO DE SOLICITUD COMERCIAL")]
        public String IdPeticion { get; set; }
        [Display(Name = "TIPO DE PETICIÓN")]
        public String IdPreventa { get; set; }
        [Display(Name = "TECNOLOGIAS")]
        public List<ModeloColaPreventa> LaListaDeColas { get; set; }
        [Display(Name = "SERVICIOS")]
        public List<ModeloServicios> LaListaDeServicios { get; set; }
        [Display(Name = "TECNOLOGIAS")]
        public List<ProyectoMesaDeServicioV2.Models.SubTiquetes.AsignacionDelSubtiquete> LaListaDeSubTiquetes { get; set; }
    }
    public class ModeloColaPreventa
    {
        public int IdSubTiquete { get; set; }
        public String Nombre { get; set; }
        public String Responsable { get; set; }
        public String Asignado { get; set; }
        public int Estado { get; set; }
    }
    public class ModeloServicios
    {
        public String Nombre { get; set; }
    }
    public class ModeloAdjuntoObservaciones
    {
        public int Id { get; set; }
        [Display(Name = "OBSERVACION")]
        public int Id_Observacion { get; set; }
        public int Tipo_Archivo { get; set; }
        public String Nombre_Archivo { get; set; }
        public String Adjuntos { get; set; }
        [Display(Name = "NÚMERO TIQUETE")]
        //se agrega para verlo completo
        public int idTiquete { get; set; }
        [Display(Name = "NÚMERO TÉCNICO")]
        public int idTecnico { get; set; }
        [Display(Name = "NOMBRE TÉCNICO")]
        public string NombreTecnico { get; set; }
        [Display(Name = "FECHA ADJUNTO")]
        public DateTime FECHAHORA_ADJUNTO { get; set; }
        [Display(Name = "OBSERVACIÓN")]
        public String Observacion { get; set; }
        public String Extension { get; set; }
        [Display(Name = "DETALLE DE CIERRE")]
        public String DetalleCierre { get; set; }
        [Display(Name = "NÚMERO SOLICITUD")]
        public int idSolicitud { get; set; }
    }


    public class ModeloSolicitudCliente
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
        public String CorreoElectronico { get; set; }
        [Display(Name = "TELEFONO")]
        public String TelefonoEmpresa { get; set; }
        [Display(Name = "EXTENSION")]
        public String ExtensionEmpresa { get; set; }
        [Display(Name = "LUGAR DE ATENCION")]
        public String LugarDeAtencion { get; set; }
        [Display(Name = "DETALLE")]

        public String Detalle { get; set; }
        [Display(Name = "FECHA DE REGISTRO")]
        public DateTime FechaRegistro { get; set; }

        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        [Display(Name = "MARCA")]
        public String Marca { get; set; }
        [Display(Name = "MODELO")]
        public String Modelo { get; set; }
        [Display(Name = "SERIE")]
        public String Serie { get; set; }
    }

    public class ModeloSucursales
    {
        public int ID { get; set; }
        public int FK_ID_CLIENTE { get; set; }
        public int FK_ID_CONTRATO { get; set; }
        [Display(Name = "SUCURSAL")]
        public string SUCURSAL { get; set; }
    }

    public class Modelo_Equipo
    {
        //+++++++++++++++++++++++++++++++++
        public string PROYECTO { get; set; }
        public string EDIFICIO { get; set; }
        public string PISO { get; set; }
        public string SALA { get; set; }
        public string RACK { get; set; }
        public string TIPO { get; set; }
        public string FAMILIA { get; set; }

        public string MARCA { get; set; }
        public string MODELO { get; set; }
        public string SERIE { get; set; }
        public string ACTIVO { get; set; }
        public string NOMBRE { get; set; }
        public string MONITOREABLE { get; set; }
        public String FECHAENTREGA { get; set; }
        public string UNIDADPROGRAMATICA { get; set; }
        public string ORDENSERVICIO { get; set; }
        public string IP_INTERNA { get; set; }
        public string NUMEROACTA { get; set; }
        public string NUMERO_PARTE { get; set; }
        public int CANTIDAD_DISPONIBLE { get; set; }
        public int CANTIDAD { get; set; }
        public string ESTADO_DESC { get; set; }
        public string FECHA_DEV_DESC { get; set; }
    }

    public class ModeloInventarioSugerido
    {
        public int ID { get; set; }
        public String NOMBRE { get; set; }

        public String ID_PROYECTO { get; set; }

        public String EDIFICIO { get; set; }

        public int PISO { get; set; }

        public String SALA { get; set; }

        public String RACK { get; set; }

        public String MODELO { get; set; }


        public String IP_INTERNA { get; set; }
        public Boolean MONITOREBLE { get; set; }

        public String FECHA_ENTREGA { get; set; }

        public String NUMERO_ACTA { get; set; }

        public String UNIDAD_PROGRAMATICA { get; set; }

        public String ORDEN_SERVICIO { get; set; }

        public String ACTIVO { get; set; }
        public String SERIE { get; set; }
        public String MACADDRESS { get; set; }

        public String SWITCH_ASOCIADO { get; set; }

        public String IP_SWITCH_ASOCIADO { get; set; }

        public String PUERTO_ASOCIADO { get; set; }

        //////////////////////////////////////////////////
        public int ID_EDIFICIO { get; set; }
        public int ID_PISO { get; set; }
        public int ID_MODELO { get; set; }
        public String PROYECTO { get; set; }
    }

    public class ModeloPisos
    {
        public int ID { get; set; }

        public String NOMBRE { get; set; }

        public String DESCRIPCION { get; set; }

        public int EDIFICIO { get; set; }

        public int ID_USUARIO { get; set; }

        public DateTime FECHADEREGISTRO { get; set; }
        public DateTime FECHADEMODIFICACION { get; set; }

    }
    public class ModeloAdjuntosCliente
    {
        public int Id { get; set; }
       
        public String Observacion { get; set; }
        public int Tipo { get; set; }
        public String Nombre { get; set; }
        public String Extension { get; set; }
        public String Adjunto { get; set; }
      
        public DateTime FECHAHORA_ADJUNTO { get; set; }
  
        public String Siga { get; set; }
        public int Id_Usuario { get; set; }

    }
    public class ModeloAdjuntosComercial
    {
        public int Id { get; set; }

        public String Observacion { get; set; }
        public int Tipo { get; set; }
        public String Nombre { get; set; }
        public String Extension { get; set; }
        public String Adjunto { get; set; }

        public DateTime FECHAHORA_ADJUNTO { get; set; }

        public String NumSolicitud { get; set; }
        public int Id_Usuario { get; set; }

    }

    public class Reporte_Kilometraje
    {
        [Display(Name = "Estructura")]
        public String Estructura { get; set; }
        [Display(Name = "Nombre Técnico")]
        public String Tecnico { get; set; }
        [Display(Name = "OT")]
        public String OT { get; set; }
        [Display(Name = "Cliente")]
        public String Cliente { get; set; }
        [Display(Name = "Objetivo")]
        public String Objetivo { get; set; }
        [Display(Name = "Lugar Destino")]
        public String Lugar_Destino { get; set; }
        [Display(Name = "Fecha/Hora Partida")]
        public String Fecha_Hora_Partida { get; set; }
        [Display(Name = "Tiempo Duración (hh:mm)")]
        public String Tiempo_Duracion_HHMM { get; set; }
        [Display(Name = "Tipo Transporte")]
        public String Tipo_Transporte { get; set; }
        [Display(Name = "Transporte")]
        public String Transporte { get; set; }
        [Display(Name = "Km Inicial")]
        public double Km_Inicial { get; set; }
        [Display(Name = "Km Final")]
        public double Km_Final { get; set; }
        [Display(Name = "Km Real")]
        public double Km_Real { get; set; }
        [Display(Name = "Monto")]
        public double Monto { get; set; }

    }

    public class ModeloEquipos_Solicitados
    {
        public int Id { get; set; }
        [Display(Name = "SOLICITUD")]
        public int Id_Solicitud { get; set; }
        [Display(Name = "INVENTARIO")]
        public int Id_Inventario { get; set; }
        [Display(Name = "FECHA REGISTRO")]
        public DateTime Fecha_Registro { get; set; }
        [Display(Name = "ESTADO")]
        public int Estado { get; set; }
        [Display(Name = "TIQUETE")]
        public int Id_Tiquete { get; set; }
        [Display(Name = "EQUIPO")]
        public String Nombre_Equipo { get; set; }
        [Display(Name = "ACTIVO")]
        public String Activo { get; set; }
        [Display(Name = "SERIE")]
        public String Serie { get; set; }
        [Display(Name = "MODELO")]
        public String Modelo { get; set; }
        [Display(Name = "NUMERO PARTE")]
        public String NumeroParte { get; set; }
    }
    public class Historial_Tiquete
    {
        [Display(Name = "SERIE")]
        public string SERIE { get; set; }
        [Display(Name = "MODELO")]
        public string MODELO { get; set; }
        [Display(Name = "TELÉFONO")]
        public string TELEFONO { get; set; }
        [Display(Name = "CORREO")]
        public string CORREO { get; set; }

        [Display(Name = "GPS")]
        public int GPS { get; set; }
        [Display(Name = "Num")]
        public int NUMERO { get; set; }
        [Display(Name = "ADJUNTOS")]
        public string ADJUNTOS { get; set; }
        [Display(Name = "LATITUD")]
        public decimal LATITUD { get; set; }
        [Display(Name = "LONGITUD")]
        public decimal LONGITUD { get; set; }
        [Display(Name = "Adj.")]
        public int CANT_ADJUNTOS { get; set; }
        [Display(Name = "COD_EMPLEADO")]
        public string COD_EMPLEADO { get; set; }
        [Display(Name = "CENTRO_COSTO")]
        public string CENTRO_COSTO { get; set; }
        [Display(Name = "CLIENTE")]
        public string CLIENTE { get; set; }
        [Display(Name = "OBJETIVO")]
        public string OBJETIVO { get; set; }
        [Display(Name = "ESTADO")]
        public string ESTADO { get; set; }
        [Display(Name = "NOMBRE")]
        public string NOMBRE { get; set; }
        [Display(Name = "TIQUETE")]
        public string TIQUETE { get; set; }
        [Display(Name = "FECHA_REGISTRO")]
        public string FECHA_REGISTRO { get; set; }
        [Display(Name = "VALOR_ACTUAL")]
        public string VALOR_ACTUAL { get; set; }
        [Display(Name = "VALOR_ANTERIOR")]
        public string VALOR_ANTERIOR { get; set; }
        [Display(Name = "DETALLE")]
        public string DETALLE { get; set; }
        [Display(Name = "VALOR_REGISTRADO")]
        public string VALOR_REGISTRADO { get; set; }
        [Display(Name = "KM_RECORRIDO")]
        public string KM_RECORRIDO { get; set; }
        [Display(Name = "COSTO_TRASLADO")]
        public string COSTO_TRASLADO { get; set; }
        [Display(Name = "TIPO_REGISTRO")]
        public string TIPO_REGISTRO { get; set; }
        [Display(Name = "MINUTOS")]
        public string MINUTOS { get; set; }
        [Display(Name = "OBSERVACION")]
        public string OBSERVACION { get; set; }
        public string Id_Observacion { get; set; }

    }
    public class Reporte_Mensual
    {
        [Display(Name = "Tiquete")]
        public String TIQUETE { get; set; }
        [Display(Name = "Fecha Registro")]
        public String Fecha_Registro { get; set; }
        [Display(Name = "Duración")]
        public String DURACION { get; set; }
        [Display(Name = "División")]
        public String DIVISION { get; set; }
        [Display(Name = "Estado")]
        public String ESTADO { get; set; }
        public String FECHA_CIERRE { get; set; }
        public String CLIENTE { get; set; }
    }
    public class HistorialTiquetesFSE
    {
     
        [Display(Name = "Tiquete")]
        public string Tiquete { get; set; }
        [Display(Name = "Caso Externo")]
        public string Caso_Externo { get; set; }
        [Display(Name = "Fecha Registro")]
        public string Fecha_Registro { get; set; }
        [Display(Name = "Duracion Tiquete")]
        public string Duracion_Tiquete { get; set; }
        
        [Display(Name = "Tipo Petición")]
        public string Tipo_Peticion { get; set; }
   
        [Display(Name = "Título")]
        public string Titulo { get; set; }
        [Display(Name = "Detalle")]
        public string Detalle { get; set; }
       

    }
    public class Reporte_Productividad
    {
        [Display(Name = "Usuario")]
        public String Usuario { get; set; }
        [Display(Name = "Tiquetes Procesados")]
        public String Tiquetes_Procesados { get; set; }
        [Display(Name = "Duración Promedio")]
        public String Duracion_Promedio { get; set; }
        [Display(Name = "Tiquete")]
        public string Tiquete { get; set; }
        [Display(Name = "Caso Externo")]
        public string Caso_Externo { get; set; }
        [Display(Name = "Fecha Registro")]
        public string Fecha_Registro { get; set; }
        [Display(Name = "Duracion Tiquete")]
        public string Duracion_Tiquete { get; set; }

        [Display(Name = "Tipo Petición")]
        public string Tipo_Peticion { get; set; }

        [Display(Name = "Título")]
        public string Titulo { get; set; }
        [Display(Name = "Detalle")]
        public string Detalle { get; set; }


    }

    public class ReporteGeneralTiquete
    {
        [Display(Name = "Cliente")]
        public String Cliente { get; set; }
        [Display(Name = "Estado")]
        public String Estado { get; set; }
        [Display(Name = "Técnico Asignado")]
        public String Tecnico_Asignado { get; set; }
        [Display(Name = "Tiquete")]
        public string Tiquete { get; set; }
        [Display(Name = "Observación")]
        public string Observacion { get; set; }
        [Display(Name = "Fecha Registro")]
        public string Fecha_Registro { get; set; }
        [Display(Name = "Fecha Cierre")]
        public string Fecha_Cierre { get; set; }
        [Display(Name = "Unidad de negocio")]
        public string Unidad_Negocio { get; set; }

    }
    public class Reporte_Tiquete
    {
        [Display(Name = "Nombre")]
        public String NOMBRE { get; set; }
        [Display(Name = "Área")]
        public String AREA { get; set; }
        [Display(Name = "Duración")]
        public String DURACION { get; set; }
        [Display(Name = "División")]
        public String DIVISION { get; set; }
        [Display(Name = "Estado")]
        public String ESTADO { get; set; }
    }
    public class Reporte_Encuesta
    {
        [Display(Name = "Nombre Cliente")]
        public String Nombre_Cliente { get; set; }
        [Display(Name = "Nombre Contacto")]
        public String Nombre_Contacto { get; set; }
        [Display(Name = "Teléfono")]
        public String Telefono { get; set; }
        [Display(Name = "Correo")]
        public String Correo { get; set; }
        [Display(Name = "División")]
        public String Division { get; set; }
        [Display(Name = "Detalle")]
        public String Detalle { get; set; }
        [Display(Name = "Fecha Cierre")]
        public string Fecha_Cierre { get; set; }
        [Display(Name = "N° Tiquete")]
        public string Tiquete { get; set; }


    }
    public class Reporte_Seguimiento
    {
        [Display(Name = "Cliente")]
        public String Cliente { get; set; }
        [Display(Name = "Tiquete")]
        public String Tiquete { get; set; }
        [Display(Name = "Fecha Solicitud")]
        public String Fecha_Solicitud { get; set; }
        [Display(Name = "Fecha Entrega ")]
        public String Fecha_Entrega { get; set; }
        [Display(Name = "Division")]
        public String Division { get; set; }
        [Display(Name = "Responsable")]
        public String Responsable { get; set; }
        [Display(Name = "Días Faltantes")]
        public String Dias_Faltantes { get; set; }
        [Display(Name = "Estado Cumplimiento")]
        public String Estado_Cumplimiento { get; set; }

    }
   

}