using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoMesaDeServicioV2.UI.Models
{
    public class ModeloAsignacionDeAPI
    {
        public int Cumple_SLA { get; set; }
        public int CantObservaciones { get; set; }
        public int NumeroDeTiquete { get; set; }
        public String Prioridad { get; set; }

        public String nombreCliente { get; set; }
        public DateTime FechaRegistroTiquete { get; set; }
        public DateTime FechaEstimadaTiquete { get; set; }
        public String Estado { get; set; }
        public String TipoPeticion { get; set; }
    }

    public class ModeloEstadosDeAPI
    {
        public int Id { get; set; }
        public int Valor { get; set; }
        public String Nombre { get; set; }
        public String Objeto { get; set; }
        public int IdTecnico { get; set; }
        public int NumeroDeTiquete { get; set; }
        public int Cantidad { get; set; }

        public int Cumple_SLA { get; set; }

        public int No_Cumple_SLA { get; set; }
    }

    public class ModeloHistorialAPI
    {
        public int ID { get; set; }
        public DateTime Fecha_Registro { get; set; }
        public String Usuario { get; set; }
        public int Caso { get; set; }
        public String Estado { get; set; }
        public String Detalle { get; set; }
        public double Valor { get; set; }
    }

    public class ModeloTiqueteAPI
    {
        public int Id { get; set; }
        public String TipoPeticion { get; set; }
        public int Linea_Conectividad { get; set; }
        public int CantObservaciones { get; set; }
        public String NombreDeEmpresa { get; set; }
        public String NumeroDeCasoExterno { get; set; }
        public String NombreDelCliente { get; set; }
        public String ApellidoDelCliente { get; set; }
        public String NumeroDeContrato { get; set; }
        public String CorreoElectronico { get; set; }
        public String TelefonoEmpresa { get; set; }
        public String ExtensionEmpresa { get; set; }
        public String LugarDeAtencion { get; set; }
        public String Titulo { get; set; }
        public String Prioridad { get; set; }
        public String Detalle { get; set; }
        public DateTime FechaRegistro { get; set; }
        public String TiempoEstimado { get; set; }
        public DateTime FechaEstimada { get; set; }
        public String SerieDeEquipo { get; set; }
        public String Marca { get; set; }
        public String Modelo { get; set; }
        public String DescripcionEquipo { get; set; }
        public int EstadoTiquete { get; set; }
        public String Tiquete { get; set; }

        public String Equipo { get; set; }

        public String Categoria { get; set; }

        public String Problema { get; set; }

        public String Diagnostico { get; set; }

        public String Solucion { get; set; }

    }

    public class ModeloEquipoDeTrabajo
    {
        public String Nombre { get; set; }
        public String Apellido { get; set; }
        public String Funcion { get; set; }
        public String Estado { get; set; }
    }

    public class ECPDS
    {
        public int Id { get; set; }
        public String Nombre { get; set; }
    }

    public class ModeloObservacion
    {
        public int ID { get; set; }
        public String Observacion { get; set; }
        public int IdTecnico { get; set; }
        public String NombreTecnico { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int Adjuntos { get; set; }
    }

    public class ModeloDashboard
    {
        public int CantidadDeTiquetesRegistrados { get; set; }
        public int CantidadDeTiquetesEnAtencion { get; set; }
        public int CantidadDeTiquetesTerminados { get; set; }
        public Double PorcentajeDeTiquetesRegistrados { get; set; }
        public Double PorcentajeDeTiquetesEnAtencion { get; set; }
        public Double PorcentajeDeTiquetesTerminados { get; set; }

    }

    public class ModeloTecnicosAsignados
    {
        public String NombreDelTecnico { get; set; }
        public int TiqueteAsignado { get; set; }
    }

    public class ModeloListaDeTecnicos
    {
        public String NombreDelTecnico { get; set; }
    }

    public class ModeloDeListaDeTerminados
    {
        // DE INFORME DE TECNICO
        public int Id { get; set; }
        public String Detalle { get; set; }
        public String ObservacionDelTecnico { get; set; }
        public String TipoDeRegistro { get; set; }
        public Boolean ValidacionDeFirma { get; set; }
        public String FirmaCliente { get; set; }
        public String DocumentoDeFinalizacion { get; set; }
        public DateTime FechaDeRegistro { get; set; }
        public int IdTecnico { get; set; }
        public int IdTiquete { get; set; }
        public String Estado { get; set; }
        public String SerieEntrante { get; set; }
        public String SerieSaliente { get; set; }
        public DateTime fechaInforme { get; set; }

        // DE TIQUETES
        public String NumeroDeCaso { get; set; }
        public String NombreDeEmpresa { get; set; }
        public String NombreDelCliente { get; set; }
        public String ApellidoDelCliente { get; set; }
        public String NumeroDeContrato { get; set; }
        public String CanalDeRecepcion { get; set; }
        public String CorreoElectronico { get; set; }
        public String TelefonoEmpresa { get; set; }
        public String ExtensionEmpresa { get; set; }
        public String LugarDeAtencion { get; set; }
        public String Titulo { get; set; }
        public String TipoDePeticion { get; set; }
        public int Prioridad { get; set; }
        public String DetalleTiquete { get; set; }
        public String TipoDeServicio { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime FechaEstimada { get; set; }
        public DateTime FechaCierre { get; set; }
        public String TiempoEstimado { get; set; }
        public String DetalleCierre { get; set; }
        public String SerieDeEquipo { get; set; }
        public String Marca { get; set; }
        public String Modelo { get; set; }
        public String DescripcionEquipo { get; set; }
        public String NumeroDeActivo { get; set; }
        public int IdCola { get; set; }
    }

    public class ModeloAdjuntoObservacion
    {
        public int Id { get; set; }
        public int IdObservacion { get; set; }
        public String Adjunto { get; set; }
        public int Tipo { get; set; }
        public String Nombre { get; set; }
        public int Tipo_Viatico { get; set; }
        public String Consecutivo { get; set; }
        public Double Monto { get; set; }
    }
}