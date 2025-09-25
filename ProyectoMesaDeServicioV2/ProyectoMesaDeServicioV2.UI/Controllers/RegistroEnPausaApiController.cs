using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class RegistroEnPausaApiController : ApiController
    {
        [HttpPost]
        public String Post(int IdTecnico, int NumeroDeTiquete, string Detalle)
        {
            String Respuesta = "";

            try
            {
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();

                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();

                ProyectoMesaDeServicioV2.Models.Estados LaListaDeEstados = ElCoordinadorDeAsignacion.ObtenerEstadoTiquete(IdTecnico, NumeroDeTiquete);

                if (LaListaDeEstados.Valor == 11)
                {

                    ElHistorial.IdIObjeto = NumeroDeTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    ElHistorial.ValorActual = "Traslado Interrumpido";
                    ElHistorial.ValorAnterior = "Traslado Interrumpido";
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    Thread.Sleep(500);

                }

                ElHistorial.IdIObjeto = NumeroDeTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                ElHistorial.ValorActual = Detalle;
                ElHistorial.ValorAnterior = "Se pone en pausa la asignación";
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                //////////////////////////////////////////////////

                ElCoordinadorDeAsignacion.CambiarAEstadoEnPausa(IdTecnico, NumeroDeTiquete);
                ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];

                if (Detalle == "DIFERIDO" || Detalle == "ESPERA DE CLIENTE")
                {
                    ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                    ElEmail.Contenido = "El tiquete ha sido colocado en pausa."
                        + "<br/> - Tiquete número: " + NumeroDeTiquete
                           + "<br/> - Motivo en Pausa: " + Detalle
                          + "<br/>"
                           + "<br/>"
                           + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";

                    ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                }

                Respuesta = "El tiquete se pausó con éxito";

                return Respuesta;
            }
            catch (Exception Error)
            {
                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }
        }

        [HttpPost]
        public String Post(int IdTecnico, int NumeroDeTiquete, string Detalle, decimal Latitud, decimal Longitud)
        {
            String Respuesta = "";

            try
            {
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();

                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();

                ProyectoMesaDeServicioV2.Models.Estados LaListaDeEstados = ElCoordinadorDeAsignacion.ObtenerEstadoTiquete(IdTecnico, NumeroDeTiquete);

                if (LaListaDeEstados.Valor == 11)
                {

                    ElHistorial.IdIObjeto = NumeroDeTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    ElHistorial.ValorActual = "Traslado Interrumpido";
                    ElHistorial.ValorAnterior = "Traslado Interrumpido";
                    ElHistorial.Latitud = Latitud;
                    ElHistorial.Longitud = Longitud;
                    ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);
                    Thread.Sleep(500);

                }

                ElHistorial.IdIObjeto = NumeroDeTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                ElHistorial.ValorActual = Detalle;
                ElHistorial.ValorAnterior = "Se pone en pausa la asignación";
                ElHistorial.Latitud = Latitud;
                ElHistorial.Longitud = Longitud;
                ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);
                //////////////////////////////////////////////////

                ElCoordinadorDeAsignacion.CambiarAEstadoEnPausa(IdTecnico, NumeroDeTiquete);
                ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];

                if (Detalle == "DIFERIDO" || Detalle == "ESPERA DE CLIENTE")
                {
                    ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                    ElEmail.Contenido = "El tiquete ha sido colocado en pausa."
                        + "<br/> - Tiquete número: " + NumeroDeTiquete
                           + "<br/> - Motivo en Pausa: " + Detalle
                          + "<br/>"
                           + "<br/>"
                           + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";

                    ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                }

                Respuesta = "El tiquete se pausó con éxito";

                return Respuesta;
            }
            catch (Exception Error)
            {
                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }
        }
    }
}
