using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class AsignacionesApiController : ApiController
    {
        // GET: api/AsignacionesApi
        [HttpGet]
        public IEnumerable<Models.ModeloAsignacionDeAPI> Get(int IdTecnico)
        {
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquete = new LogicaDeNegocios.CoordinadorDeTiquetes();

            List<Models.ModeloAsignacionDeAPI> LaListaDeAsignacionesAMostrar = new List<Models.ModeloAsignacionDeAPI>();
            List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaDeAsignaciones = CoordinadorDeAsignaciones.ListaDeAsignaciones(IdTecnico);

            if (LaListaDeAsignaciones.Count == 0)
            {
                Models.ModeloAsignacionDeAPI LaAsignacion = new Models.ModeloAsignacionDeAPI();
                LaListaDeAsignacionesAMostrar.Add(LaAsignacion);
            }
            else
            {

                foreach (var item in LaListaDeAsignaciones)
                {
                    Models.ModeloAsignacionDeAPI LaAsignacion = new Models.ModeloAsignacionDeAPI();
                    ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();

                    ElTiquete = CoordinadorDeTiquete.ObtenerTiquete(item.IdTiquete);
                    LaAsignacion.NumeroDeTiquete = item.IdTiquete;
                    LaAsignacion.Prioridad = ElTiquete.LugarDeAtencion + (ElTiquete.Marca.Length == 0 ? "" : "-" + ElTiquete.Marca) + (ElTiquete.Modelo.Length == 0 ? "" : "-" + ElTiquete.Modelo);
                    LaAsignacion.nombreCliente = ElTiquete.NombreDeEmpresa;
                    LaAsignacion.TipoPeticion = ElTiquete.TipoDePeticion + "-" + CoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(item.PrioridadDelTiquete);
                    LaAsignacion.FechaRegistroTiquete = ElTiquete.FechaRegistro;
                    LaAsignacion.CantObservaciones = ElTiquete.CantObservaciones;
                    LaAsignacion.Cumple_SLA = ElTiquete.CumpleSLA;


                    LaListaDeAsignacionesAMostrar.Add(LaAsignacion);
                }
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
        // GET: api/FiltroApi
        [HttpGet]
        public IEnumerable<Models.ModeloAsignacionDeAPI> Get(int IdTecnico, int IdTiquete)
        {
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquete = new LogicaDeNegocios.CoordinadorDeTiquetes();

            List<Models.ModeloAsignacionDeAPI> LaListaDeAsignacionesAMostrar = new List<Models.ModeloAsignacionDeAPI>();
            List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaDeAsignaciones = CoordinadorDeAsignaciones.ListaDeAsignaciones(IdTecnico, IdTiquete);

            if (LaListaDeAsignaciones.Count == 0)
            {
                Models.ModeloAsignacionDeAPI LaAsignacion = new Models.ModeloAsignacionDeAPI();

                //******************************************************************************************************
                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                ElTiquete = CoordinadorDeTiquete.ObtenerTiqueteF(IdTiquete);
                if (ElTiquete.Id > 0)
                {
                    LaAsignacion.NumeroDeTiquete = IdTiquete;
                    LaAsignacion.Prioridad = ElTiquete.LugarDeAtencion + (ElTiquete.Marca.Length == 0 ? "" : "-" + ElTiquete.Marca) + (ElTiquete.Modelo.Length == 0 ? "" : "-" + ElTiquete.Modelo);
                    LaAsignacion.nombreCliente = ElTiquete.NombreDeEmpresa;
                    LaAsignacion.TipoPeticion = ElTiquete.TipoDePeticion + "-" + CoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(ElTiquete.Prioridad);
                    LaAsignacion.FechaRegistroTiquete = ElTiquete.FechaRegistro;
                    LaAsignacion.CantObservaciones = ElTiquete.CantObservaciones;
                    LaAsignacion.Estado = CoordinadorDeTiquete.EstadoTecnicoTiquete(IdTecnico, IdTiquete).ToString();
                    LaAsignacion.Cumple_SLA = 99;//SIGNIFICA QUE NO ES PARTE DEL TIQUETE
                }
                //******************************************************************************************************

                LaListaDeAsignacionesAMostrar.Add(LaAsignacion);
            }
            else
            {
                foreach (var item in LaListaDeAsignaciones)
                {
                    Models.ModeloAsignacionDeAPI LaAsignacion = new Models.ModeloAsignacionDeAPI();
                    ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();

                    ElTiquete = CoordinadorDeTiquete.ObtenerTiquete(item.IdTiquete);
                    LaAsignacion.NumeroDeTiquete = item.IdTiquete;
                    LaAsignacion.Prioridad = ElTiquete.LugarDeAtencion + (ElTiquete.Marca.Length == 0 ? "" : "-" + ElTiquete.Marca) + (ElTiquete.Modelo.Length == 0 ? "" : "-" + ElTiquete.Modelo);
                    LaAsignacion.nombreCliente = ElTiquete.NombreDeEmpresa;
                    LaAsignacion.TipoPeticion = ElTiquete.TipoDePeticion + "-" + CoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(ElTiquete.Prioridad);
                    LaAsignacion.FechaRegistroTiquete = ElTiquete.FechaRegistro;
                    LaAsignacion.CantObservaciones = ElTiquete.CantObservaciones;
                    LaAsignacion.Estado = CoordinadorDeTiquete.EstadoTecnicoTiquete(IdTecnico, IdTiquete).ToString();
                    LaAsignacion.Cumple_SLA = ElTiquete.CumpleSLA;
                    LaListaDeAsignacionesAMostrar.Add(LaAsignacion);
                }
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

        // GET: api/FiltroApi
        [HttpPost]
        public String Post(int IdTiquete, int IdTecnico)
        {
            String resultado = "";
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeTecnicoTiquete = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeTecnicos CoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

            try
            {
                CoordinadorDeTecnicoTiquete.AgregarUsuarioTiquete(IdTiquete, IdTecnico);

                /////////////////////// Historial del Tiquete
                ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = CoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(ElTecnico.CorreoElectronico);
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                ProyectoMesaDeServicioV2.UI.Controllers.CalendarioController elCalendario = new ProyectoMesaDeServicioV2.UI.Controllers.CalendarioController();

                ElHistorial.IdIObjeto = IdTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.ID;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Crear;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                ElHistorial.ValorActual = "Se crea asignación para el técnico:" + ElTecnico.Nombre + " " + ElTecnico.Apellidos + "" + " con id: " + IdTecnico;
                ElHistorial.ValorAnterior = "Se crea asignación para el técnico:" + ElTecnico.Nombre + " " + ElTecnico.Apellidos + "" + " con id: " + IdTecnico; ;
                ElCoordinadorDeHistorial.Registrar(ElHistorial);


                try
                {
                    elCalendario.Pdf(IdTiquete, ElTecnico.CorreoElectronico);
                    //MOSTRAR EN EL HISTORIAL QUE SE ENVIÓ EL CORREO AL TÉCNICO
                    ElHistorial.IdIObjeto = IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Crear;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    ElHistorial.ValorActual = "La boleta fue enviada automaticamente al correo del técnico: " + ElTecnico.Nombre + " " + ElTecnico.Apellidos;
                    ElHistorial.ValorAnterior = "Solicitud de envío de boleta al técnico: " + ElTecnico.Nombre + " " + ElTecnico.Apellidos;
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);


                }
                catch (Exception error)
                {

                }

            }
            catch (Exception e)
            {
                resultado = "Excepción:" + e.Message;
            }
            ///////////////////////////////////////
            return resultado;
        }



    }
}
