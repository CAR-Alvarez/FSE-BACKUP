using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class TiquetesEnProcesoApiController : ApiController
    {

        [HttpGet]
        public IEnumerable<Models.ModeloAsignacionDeAPI> Get(int IdTecnico)
        {
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquete = new LogicaDeNegocios.CoordinadorDeTiquetes();

            List<Models.ModeloAsignacionDeAPI> LaListaDeAsignacionesAMostrar = new List<Models.ModeloAsignacionDeAPI>();
            List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaDeAsignaciones = CoordinadorDeAsignaciones.ListaDeEnProcesoApi(IdTecnico);
            


            foreach (var item in LaListaDeAsignaciones)
            {
                Models.ModeloAsignacionDeAPI LaAsignacion = new Models.ModeloAsignacionDeAPI();
                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                ProyectoMesaDeServicioV2.Models.Estados LaListaDeEstados = CoordinadorDeAsignaciones.ObtenerEstadoTiquete(IdTecnico, item.IdTiquete);

                ElTiquete = CoordinadorDeTiquete.ObtenerTiquete(item.IdTiquete);
                LaAsignacion.NumeroDeTiquete = item.IdTiquete;
                LaAsignacion.Prioridad = ElTiquete.LugarDeAtencion + (ElTiquete.Marca.Length == 0 ? "" : "-" + ElTiquete.Marca) + (ElTiquete.Modelo.Length == 0 ? "" : "-" + ElTiquete.Modelo);
                LaAsignacion.nombreCliente = ElTiquete.NombreDeEmpresa;
                LaAsignacion.TipoPeticion = ElTiquete.TipoDePeticion + "-" + CoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(item.PrioridadDelTiquete);
                LaAsignacion.FechaRegistroTiquete = ElTiquete.FechaRegistro;
                LaAsignacion.CantObservaciones = ElTiquete.CantObservaciones;
                LaAsignacion.Estado = LaListaDeEstados.Nombre;
                LaAsignacion.Cumple_SLA = ElTiquete.CumpleSLA;

                LaListaDeAsignacionesAMostrar.Add(LaAsignacion);
            }
            /////////////////////// Historial del Tiquete
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
            ProyectoMesaDeServicioV2.Models.Historial.HistorialDeSesiones ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistorialDeSesiones();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

            ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
            ElHistorial.IdUsuario = ElUsuario.IdUsuario;
            ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.UtilizaApp;
            ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Usuarios;
            ElCoordinadorDeHistorial.RegistrarInicioDeSesion(ElHistorial);
            ///////////////////////////////////////
            return LaListaDeAsignacionesAMostrar;
        }

        [HttpPost]
        [ActionName("postEnProceso")]
        // POST: api/LoginAPI/
        public String Post(int IdTecnico, int IdTiquete)  //String correo, String clave
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();

                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
            
                ElHistorial.IdIObjeto = IdTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                ElHistorial.ValorActual = "Coloco tiquete en proceso";
                ElHistorial.ValorAnterior = "Coloco tiquete en proceso";
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                //////////////////////////////////////////////////

                CoordinadorDeAsignaciones.CambiarAEstadoAEnProceso(IdTecnico, IdTiquete);
                CoordinadorDeTiquetes.CambiarAEstadoAEnProceso(IdTiquete);
                return "Se ha puesto en proceso la asignación.";
            }
            catch (Exception Error){
                return "Ah ocurrido un error contacte al administrador. El Error es: " + Error; 
            }
        }


        //JUAN ARIAS 06-05-21 CAMBIO PARA CONTROLADOR CON CAPACIDAD DE ACEPTAR COORDENADAS
        [HttpPost]
        [ActionName("postEnProcesoGPS")]
        // POST: api/LoginAPI/
        public String Post(int IdTecnico, int IdTiquete,decimal Latitud, decimal Longitud) 
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();

                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                ElHistorial.IdIObjeto = IdTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                ElHistorial.ValorActual = "Coloco tiquete en proceso";
                ElHistorial.ValorAnterior = "Coloco tiquete en proceso";
                ElHistorial.Latitud = Latitud;
                ElHistorial.Longitud = Longitud;
                ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);
                //////////////////////////////////////////////////

                CoordinadorDeAsignaciones.CambiarAEstadoAEnProceso(IdTecnico, IdTiquete);
                CoordinadorDeTiquetes.CambiarAEstadoAEnProceso(IdTiquete);
                return "Se ha puesto en proceso la asignación.";
            }
            catch (Exception Error)
            {
                return "Ah ocurrido un error contacte al administrador. El Error es: " + Error;
            }
        }
    }
}
