using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class RegistroDeObservacionApiController : ApiController
    {
        [HttpPost]
        public String Post(ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                String Respuesta = "";

                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

                ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(LaObservacion.IdTecnico);

                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                ElHistorial.IdIObjeto = LaObservacion.NumeroTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                ElHistorial.ValorActual = "Registra una observación";
                ElHistorial.ValorAnterior = "Registra una observación";
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                //////////////////////////////////////////////////
                LaObservacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                Respuesta = ElCoordinadorDeObservaciones.AgregarObservacion(LaObservacion);

                return Respuesta;
            }
            catch (Exception Error)
            {
                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }

        }
        [HttpPost]
        public int Post(int NumeroTiquete, int IdTecnico, String Observacion)
        {
            int Respuesta = 0;
            try
            {
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

                ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                ElHistorial.IdIObjeto = NumeroTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                ElHistorial.ValorActual = "Registra una observación";
                ElHistorial.ValorAnterior = "Registra una observación";
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();
                LaObservacion.IdTecnico = IdTecnico;
                LaObservacion.NumeroTiquete = NumeroTiquete;
                LaObservacion.Observacion = Observacion;
                //////////////////////////////////////////////////
                LaObservacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                String valor = ElCoordinadorDeObservaciones.AgregarObservacion(LaObservacion);
                if (valor.Equals("Se ha agregado con éxito."))
                {
                    Respuesta = ElCoordinadorDeObservaciones.ObtenerUltimaObservacion(NumeroTiquete, IdTecnico);
                }
            }
            catch (Exception Error)
            {
            }
            finally
            {

            }
            return Respuesta;
        }
        [HttpPost]
        public int Post(int NumeroTiquete, int IdTecnico, String Observacion, decimal Latitud, decimal Longitud)
        {
            int Respuesta = 0;
            try
            {
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

                ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();


                ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();
                LaObservacion.IdTecnico = IdTecnico;
                LaObservacion.NumeroTiquete = NumeroTiquete;
                LaObservacion.Observacion = Observacion;
                //////////////////////////////////////////////////
                LaObservacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                String valor = ElCoordinadorDeObservaciones.AgregarObservacion(LaObservacion);
                if (valor.Equals("Se ha agregado con éxito."))
                {
                    Respuesta = ElCoordinadorDeObservaciones.ObtenerUltimaObservacion(NumeroTiquete, IdTecnico);
                }
                ElHistorial.IdIObjeto = NumeroTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                ElHistorial.ValorActual = "Registra una observación";
                ElHistorial.ValorAnterior = "Registra una observación";
                ElHistorial.Latitud = Latitud;
                ElHistorial.Valor = Respuesta;
                ElHistorial.Longitud = Longitud;
                ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);
            }
            catch (Exception Error)
            {
            }
            finally
            {

            }
            return Respuesta;
        }
        [HttpPost]
        public int Post(int NumeroTiquete, int IdTecnico, int IdObservacion, String Observacion, decimal Latitud, decimal Longitud)
        {
            //MARCA OBSERVACION COMO NO VALIDA= BORRADO LÓGICO
            int Respuesta = 0;
            try
            {
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

                ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                ElHistorial.IdIObjeto = NumeroTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                ElHistorial.ValorActual = "Borra una observación";
                ElHistorial.ValorAnterior = "Borra una observación";
                ElHistorial.Latitud = Latitud;
                ElHistorial.Longitud = Longitud;
                ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();
                LaObservacion.IdTecnico = IdTecnico;
                LaObservacion.NumeroTiquete = NumeroTiquete;
                LaObservacion.Observacion = Observacion;
                //////////////////////////////////////////////////
                LaObservacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                String valor = ElCoordinadorDeObservaciones.EliminarObservacion(IdObservacion);
                if (valor.Equals("Se ha eliminado con éxito."))
                {
                    ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);
                    Respuesta = 1;
                }
                else
                {
                    Respuesta = 0;
                }
            }
            catch (Exception Error)
            {
            }
            finally
            {

            }
            return Respuesta;
        }

        [HttpGet]
        public IEnumerable<Models.ModeloObservacion> Get(int NumeroTiquete)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinador = new LogicaDeNegocios.CoordinadorDeObservaciones();
                List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> LaListaDeObservaciones = new List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico>();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                LaListaDeObservaciones = ElCoordinador.ObtenerObservacionesPorTiquete(NumeroTiquete);
                List<Models.ModeloObservacion> LaListaAMostrar = new List<Models.ModeloObservacion>();

                foreach (var item in LaListaDeObservaciones)
                {
                    ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = new ProyectoMesaDeServicioV2.Models.Tecnico();
                    Models.ModeloObservacion LaObservacion = new Models.ModeloObservacion();
                    ElTecnico = ElCoordinadorDeTecnicos.ObtenerTecnico(item.IdTecnico);
                    LaObservacion.ID = item.Id;
                    LaObservacion.Observacion = item.Observacion;
                    LaObservacion.IdTecnico = item.IdTecnico;
                    LaObservacion.NombreTecnico = ElTecnico.Nombre + " " + ElTecnico.Apellidos;
                    LaObservacion.FechaRegistro = item.FechaDeRegistro;
                    LaObservacion.Adjuntos = item.Adjuntos;
                    LaListaAMostrar.Add(LaObservacion);

                }


                return LaListaAMostrar;
            }
            catch (Exception Error)
            {

                return null;
            }
        }
        [HttpGet]
        public IEnumerable<Models.ModeloObservacion> Get(int NumeroTiquete,String Serie)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinador = new LogicaDeNegocios.CoordinadorDeObservaciones();
                List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> LaListaDeObservaciones = new List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico>();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                LaListaDeObservaciones = ElCoordinador.ObtenerObservacionesPorTiqueteDetalle(NumeroTiquete, Serie);
                List<Models.ModeloObservacion> LaListaAMostrar = new List<Models.ModeloObservacion>();
                foreach (var item in LaListaDeObservaciones)
                {
                    ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = new ProyectoMesaDeServicioV2.Models.Tecnico();
                    Models.ModeloObservacion LaObservacion = new Models.ModeloObservacion();
                    ElTecnico = ElCoordinadorDeTecnicos.ObtenerTecnico(item.IdTecnico);
                    LaObservacion.ID = item.Id;
                    LaObservacion.Observacion = item.Observacion;
                    LaObservacion.IdTecnico = item.IdTecnico;
                    LaObservacion.NombreTecnico = ElTecnico.Nombre + " " + ElTecnico.Apellidos;
                    LaObservacion.FechaRegistro = item.FechaDeRegistro;
                    LaObservacion.Adjuntos = item.Adjuntos;
                    LaListaAMostrar.Add(LaObservacion);

                }
                return LaListaAMostrar;
            }
            catch (Exception Error)
            {

                return null;
            }
        }
    }
}
