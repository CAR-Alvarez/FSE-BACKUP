using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class FiltroApi : ApiController
    {
        // GET: api/FiltroApi
        [HttpGet]
        public IEnumerable<Models.ModeloAsignacionDeAPI> Get(int IdTecnico, int IdTiquete)
        {
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquete = new LogicaDeNegocios.CoordinadorDeTiquetes();

            List<Models.ModeloAsignacionDeAPI> LaListaDeAsignacionesAMostrar = new List<Models.ModeloAsignacionDeAPI>();
            List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaDeAsignaciones = CoordinadorDeAsignaciones.ListaDeAsignaciones(IdTecnico,IdTiquete);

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
                    LaAsignacion.Prioridad = CoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(item.PrioridadDelTiquete);
                    LaAsignacion.nombreCliente = ElTiquete.NombreDeEmpresa;
                    LaAsignacion.TipoPeticion = ElTiquete.TipoDePeticion;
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


    }
}
