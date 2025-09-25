using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class ResolucionDeCasosController : Controller
    {
        public ActionResult ListaDeAsignaciones(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 5);

            if (CondicionDeAutorizacion == true)
            {
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeAsignaciones = ElCoordinadorDeAsignacion.ListaDeAsignacionesWeb(ElUsuario.ID);
                return View(LaListaDeAsignaciones);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Main");
            }
            }
        public ActionResult ListaDeAsignacionesTerminados(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);
            DateTime FechaInicio = LaFuncion.ObtenerFechaDelServidor();
            String FechaABuscarInicial = FechaInicio.Year + "-" + FechaInicio.Month + "-01";
            FechaInicio = DateTime.Parse(FechaABuscarInicial);
            DateTime FechaFinal = FechaInicio.AddMonths(1).AddDays(-1);
            String FechaABuscarFinal = FechaFinal.Year + "-" + FechaFinal.Month + "-" + FechaFinal.Day;
            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeAsignaciones = ElCoordinadorDeAsignacion.ListaDeAsignacionesWebTerminadas(ElUsuario.ID, FechaABuscarInicial, FechaABuscarFinal);
            return View(LaListaDeAsignaciones);
        }
        public JsonResult ObtenerDetalle(int Consecutivo, int Tiquete)
        {
            try
            {
             String Detalle = "";
             LogicaDeNegocios.CoordinadorDeSubTiquetes CoordinadorDeSubTiquetes = new LogicaDeNegocios.CoordinadorDeSubTiquetes();
             Detalle = CoordinadorDeSubTiquetes.ObtenerDetalleConcluidoSubTiquete(Consecutivo,Tiquete);
            return Json(Detalle);

            } catch (Exception e)
            {
                return Json("Ah ocurrido un error: " + e);
            }


        }
        [WebMethod]
        public JsonResult ResolverTiquete(Models.ResolucionDeCaso ElCaso)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeSubTiquetes ElCoordinadorDeSubTiquetes = new LogicaDeNegocios.CoordinadorDeSubTiquetes();
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();

                ////////BUSQUEDA DE USUARIO
                int IdUsuarioQueRegistroLaSolicitud = ElCoordinadorDeSolicitudes.ObtenerIdUsuarioSolicitudPorTiquete(ElCaso.IdTiquete);
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(ElCaso.IDUSER);
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuarioDeLaSolicitud = ElCoordinadorDeUsuarios.ObtenerUsuarioPorID(IdUsuarioQueRegistroLaSolicitud);
                ////////////////////////

                int CantidadDeTiquetes = ElCoordinadorDeSubTiquetes.ObtenerCantidadDeSubTiquetesEnEstadoEnProceso(ElCaso.IdTiquete);
                if (CantidadDeTiquetes >1)
                {
                    ElCoordinadorDeSubTiquetes.Concluir_Asignacion(ElCaso.IdAsignacion, ElCaso.IdTiquete, ElCaso.ConsecutivoSubTiquete, FechaActual, ElCaso.Detalle);
                    ///////////////////// ENVIO DE NOTIFICACIONES A USUARIO QUE REALIZA LA SOLICITUD
                    LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                    ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                    ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                    ElEmail.Contenido = "Se ha terminado la atención, ya puede ver la el detalle de lo realizado."
                        + "<br/> Tiquete número: " + ElCaso.IdTiquete
                        + "<br/> Sub Tiquete número: " + ElCaso.ConsecutivoSubTiquete
                        + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                    ElEmail.EmailAEnviar = ElUsuarioDeLaSolicitud.CorreoElectronico;
                    ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                    /////////////////////

                    /////////////////////// Historial del SUbtiquete   

               
                    ElHistorial.IdIObjeto = ElCaso.IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    ElHistorial.ValorActual = "Se concluye subtiquete: " + ElCaso.ConsecutivoSubTiquete;
                    ElHistorial.ValorAnterior = "Se concluye subtiquete: " + ElCaso.ConsecutivoSubTiquete;
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    ///////////////////////////////////////
                }
                else if (CantidadDeTiquetes == 1)  
                {
                    ElCoordinadorDeSubTiquetes.Concluir_Asignacion(ElCaso.IdAsignacion, ElCaso.IdTiquete, ElCaso.ConsecutivoSubTiquete, FechaActual, ElCaso.Detalle);
                    ElCoordinadorDeTiquetes.CambiarAEstadoTerminada(ElCaso.IdTiquete);
                    ElCoordinadorDeSolicitudes.ActualizarEstadoATerminada(ElCaso.IdTiquete);

                    ///////////////////// ENVIO DE NOTIFICACIONES A USUARIO QUE REALIZA LA SOLICITUD
                    LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                    ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                    ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                    ElEmail.Contenido = "Se ha terminado la atención, ya puede ver la el detalle de lo realizado."
                        + "<br/> Tiquete número: " + ElCaso.IdTiquete
                        + "<br/> Sub Tiquete número: " + ElCaso.ConsecutivoSubTiquete
                        + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                    ElEmail.EmailAEnviar = ElUsuarioDeLaSolicitud.CorreoElectronico;
                    ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                    /////////////////////
                    ///////////////////// ENVIO DE NOTIFICACIONES POR CORREO A MESA DE SERVICIO
          
                    ProyectoMesaDeServicioV2.Models.Email ElEmailAMesa = new ProyectoMesaDeServicioV2.Models.Email();
                    ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                    ElEmail.Contenido = "Se ha concluido la atención del siguiente tiquete, ya puede proceder a cerrar el caso."
                        + "<br/> Tiquete número: " + ElCaso.IdTiquete
                        + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                    ElEmail.EmailAEnviar = "servicio@font-tecnologia.com";
                    ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                    /////////////////////
                    /////////////////////// Historial del SUbtiquete   
                    ElHistorial.IdIObjeto = ElCaso.IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    ElHistorial.ValorActual = "Se concluye subtiquete: " + ElCaso.ConsecutivoSubTiquete;
                    ElHistorial.ValorAnterior = "Se concluye subtiquete: " + ElCaso.ConsecutivoSubTiquete;
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    ///////////////////////////////////////
                    /// Historial de Tiquete
                    ElHistorial.IdIObjeto = ElCaso.IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                    ElHistorial.ValorActual = "Se termina tiquete: " + ElCaso.IdTiquete;
                    ElHistorial.ValorAnterior = "Se concluye subtiquete: " + ElCaso.IdTiquete;
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                }


                return Json("Éxito", JsonRequestBehavior.AllowGet);
            }
            catch (Exception Error)
            {
                String ElError = "El Error es: " + Error;
                return Json(ElError, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult HistorialDeResoluciones(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);
            DateTime FechaInicio = LaFuncion.ObtenerFechaDelServidor();
            String FechaABuscarInicial = FechaInicio.Year + "-" + FechaInicio.Month + "-01";
            FechaInicio = DateTime.Parse(FechaABuscarInicial);
            DateTime FechaFinal = FechaInicio.AddMonths(1).AddDays(-1);
            String FechaABuscarFinal = FechaFinal.Year + "-" + FechaFinal.Month + "-" + FechaFinal.Day;
            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeAsignaciones = ElCoordinadorDeAsignacion.ListaDeAsignacionesWebTerminadas(ElUsuario.ID, FechaABuscarInicial, FechaABuscarFinal);
            return View(LaListaDeAsignaciones);
        }
        public PartialViewResult BuscarHistorial(String Usuario, String FechaInicio, String FechaFinal)
        {
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);
            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeAsignaciones = ElCoordinadorDeAsignacion.ListaDeAsignacionesWebTerminadas(ElUsuario.ID, FechaInicio, FechaFinal);
            return PartialView("_BuscarHistorial", LaListaDeAsignaciones);
        }
    }
}
