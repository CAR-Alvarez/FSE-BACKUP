using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{

    public class RegistroDeInformeApiController : ApiController
    {

        [HttpPost]
        public String Post(ProyectoMesaDeServicioV2.Models.InformeDelTecnico ElInforme)
        {

            String Respuesta = "";
            try
            {
                LogicaDeNegocios.CoordinadorDeInformesDeTecnico ElCoordinadoInformes = new LogicaDeNegocios.CoordinadorDeInformesDeTecnico();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                ProyectoMesaDeServicioV2.Models.TiemposEjecucion ElTiempoARegistrar = new ProyectoMesaDeServicioV2.Models.TiemposEjecucion();


                //if (ElCoordinadorDeAsignacion.ValidarLiderzagoDeTecnico(ElInforme.IdTecnico,ElInforme.IdTiquete)) {

                if (ElInforme.TipoDeRegistro.Equals("1"))
                {
                    /////////////////////// Historial del Tiquete
                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

                    ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(ElInforme.IdTecnico);
                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                    ElHistorial.IdIObjeto = ElInforme.IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    ElHistorial.ValorActual = ElInforme.ObservacionDelTecnico;
                    ElHistorial.ValorAnterior = "Termina la asignación";
                    ElHistorial.Valor = Double.Parse(ElInforme.DocumentoDeFinalizacion);
                    ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);
                    //////////////////////////////////////////////////
                    ElInforme.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElInforme.TipoDeRegistro = "Terminada";
                    ElCoordinadoInformes.RegistroDeInforme(ElInforme);
                    ElCoordinadorDeAsignacion.CambiarAEstadoTerminada(ElInforme.IdTecnico, ElInforme.IdTiquete);
                    List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaDeTiquetes = ElCoordinadorDeAsignacion.AsignacionesSinEstadoTerminada(ElInforme.IdTiquete);
                    //if (LaListaDeTiquetes.Count == 0)
                    //{
                    //    ElCoordinadorDeTiquetes.CambiarAEstadoTerminada(ElInforme.IdTiquete);

                    //    ///////////////////// ENVIO DE NOTIFICACIONES A MESA DE SERVICIO
                    //    LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                    //    ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                    //    ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                    //    ElEmail.Contenido = "Se ha terminado la asignación de orden de trabajo, con el siguiente número de tiquete."
                    //        + "<br/> - Tiquete número: " + ElInforme.IdTiquete
                    //        + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                    //    ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                    //    ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                    //}
                    //ENVIO DE BOLETA DEL TECNICO AL ICE Y MESA, Y CIERRE DE TIQUETE DE UNA VEZ
                    List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaAsisgnacion = ElCoordinadorDeAsignacion.ObtenerListaDeAsignaciones_Terminadas(ElInforme.IdTiquete);

                    bool Pasa = false;

                    if (LaListaAsisgnacion.Count == 0)
                    {
                        Pasa = true;
                    }
                    else
                    {
                        if (ElInforme.ObservacionDelTecnico != "FIN DE PARTICIPACIÓN")
                        {
                            //Se desasigna el tiquete
                            ElCoordinadorDeAsignaciones.DesasignarTiquete(ElInforme.IdTiquete);
                            Pasa = true;
                        }
                        else
                        {
                            Pasa = false;
                        }
                    }


                    if (Pasa == true)
                    {
                        LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinador = new LogicaDeNegocios.CoordinadorDeTiquetes();
                        ProyectoMesaDeServicioV2.Models.Tiquete ElTiqueteBuscado = ElCoordinador.ObtenerTiquete(ElInforme.IdTiquete);

                        ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                        LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();
                        ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();

                        ElCoordinadorDeTiquetes.CambiarAEstadoTerminada(ElInforme.IdTiquete);

                        ///////////////////// ENVIO DE NOTIFICACIONES A MESA DE SERVICIO
                        LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                        ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                        ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                        ElEmail.Contenido = "Se ha terminado la asignación de orden de trabajo, con el siguiente número de tiquete."
                            + "<br/> - Tiquete número: " + ElInforme.IdTiquete
                            + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                        ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                        ElCordinadorDeCorreos.EnviarCorreo(ElEmail);



                        int LaCantidadAsisgnaciones = ElCoordinadorDeAsignacion.ObtenerCantidadDeTecnicosEnAsignacionEdus(ElInforme.IdTiquete);

                        if (ElTiqueteBuscado.TipoDePeticion == "EQUIPO SALIENTE EN TALLER" || ElTiqueteBuscado.TipoDePeticion == "REPARACIÓN EN TALLER" || ElTiqueteBuscado.TipoDePeticion == "MANT PREVENTIVO" || ElTiqueteBuscado.TipoDePeticion == "COBRO")
                        {
                            ElTiquete.DetalleCierre = "";
                            ElTiquete.FechaCierre = LaFuncion.ObtenerFechaDelServidor();
                            LaObservacion = ElCoordinadorObservacion.ObtenerUltimaObservacion(ElInforme.IdTiquete);
                            ElTiquete.DetalleCierre = LaObservacion.Observacion;
                            ElTiquete.Id = ElInforme.IdTiquete;
                            //cambia el estado del tiquete a cerrado
                            if (ElCoordinadorDeTiquetes.CerrarTiquete(ElTiquete))
                            {


                            ElHistorial.IdIObjeto = ElInforme.IdTiquete;
                            ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                            ElHistorial.IdUsuario = 242;//CAMBIO DE USUARIO NOMBRADO A USUARIO DEL SISTEMA
                            ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                            ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                            ElHistorial.ValorActual = "Cierra tiquete";
                            ElHistorial.ValorAnterior = "Cierra tiquete";
                            ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);
                            //ElCoordinadorDeAsignaciones.DesasignarTiquete(ElInforme.IdTiquete);
                            }
                        }


                        if ((ElTiqueteBuscado.NombreDeEmpresa == "MULTISERVICIOS FONT S.A" || ElTiqueteBuscado.NombreDeEmpresa == "GRUPO FYC S.A." || ElTiqueteBuscado.NombreDeEmpresa == "SERVICIOS TECNOLOGICOS MODERNOS INTEGRADOS / SETEMI S.A.") && ElTiqueteBuscado.TipoDePeticion == "INCIDENTE")

                        {
                            ProyectoMesaDeServicioV2.UI.Controllers.PDFController pdf = new ProyectoMesaDeServicioV2.UI.Controllers.PDFController();
                            String CorreoIce = System.Configuration.ConfigurationManager.AppSettings["CORREOICE"];

                            String Result = pdf.Pdf_Edus(ElInforme.IdTiquete, CorreoIce);

                            if (Result != "Exito")
                            {
                                ElHistorial.IdIObjeto = ElInforme.IdTiquete;
                                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                                ElHistorial.ValorAnterior = "ERROR en envío de notificación de cierre automático";
                                ElHistorial.ValorActual = Result;
                                ElCoordinadorDeHistorial.Registrar(ElHistorial);                                
                            }
                            else
                            {
                                //HISTORIAL ENVIO DE CORREO DE CIERRE 
                                ElHistorial.IdIObjeto = ElInforme.IdTiquete;
                                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                                ElHistorial.ValorActual = "Envío de notificación de cierre automático";
                                ElHistorial.ValorAnterior = "Envío de notificación de cierre automático";
                                ElCoordinadorDeHistorial.Registrar(ElHistorial);                            

                            //2)CIERRE DE TIQUETE

                            ElTiquete.DetalleCierre = "";
                            ElTiquete.FechaCierre = LaFuncion.ObtenerFechaDelServidor();
                            LaObservacion = ElCoordinadorObservacion.ObtenerUltimaObservacion(ElInforme.IdTiquete);
                            ElTiquete.DetalleCierre = LaObservacion.Observacion;
                            ElTiquete.Id = ElInforme.IdTiquete;
                                //cambia el estado del tiquete a cerrado
                                if (ElCoordinadorDeTiquetes.CerrarTiquete(ElTiquete))
                                {

                                    ////Se desasigna el tiquete
                                    //ElCoordinadorDeAsignaciones.DesasignarTiquete(ElInforme.IdTiquete);

                                    ElHistorial.IdIObjeto = ElInforme.IdTiquete;
                                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                                    ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                                    ElHistorial.ValorActual = "Cierra tiquete";
                                    ElHistorial.ValorAnterior = "Cierra tiquete";
                                    ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);

                                    ///////////////////// ENVIO DE NOTIFICACIONES A MESA DE SERVICIO
                                    //LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                                    //ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                                    ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                                    ElEmail.Contenido = "Se ha cerrado la asignación de orden de trabajo, con el siguiente número de tiquete."
                                        + "<br/> - Tiquete número: " + ElInforme.IdTiquete
                                        + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                                    ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                                    ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                                }

                            }
                        }

                    }

                    Respuesta = "Su informe se registro con éxito";

                }

                return Respuesta;
            }
            catch (Exception Error)
            {
                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }

        }


        [HttpPost]
        public String Post(ProyectoMesaDeServicioV2.Models.InformeDelTecnico ElInforme, decimal Latitud, decimal Longitud, int E, int C, int P, int D, int S)
        {
            String Respuesta = "";
            try
            {
                LogicaDeNegocios.CoordinadorDeInformesDeTecnico ElCoordinadoInformes = new LogicaDeNegocios.CoordinadorDeInformesDeTecnico();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                ProyectoMesaDeServicioV2.Models.TiemposEjecucion ElTiempoARegistrar = new ProyectoMesaDeServicioV2.Models.TiemposEjecucion();


                //if (ElCoordinadorDeAsignacion.ValidarLiderzagoDeTecnico(ElInforme.IdTecnico,ElInforme.IdTiquete)) {

                if (ElInforme.TipoDeRegistro.Equals("1"))
                {
                    /////////////////////// Historial del Tiquete
                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

                    ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(ElInforme.IdTecnico);
                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                    ElHistorial.IdIObjeto = ElInforme.IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    ElHistorial.ValorActual = ElInforme.ObservacionDelTecnico;
                    ElHistorial.ValorAnterior = "Termina la asignación";
                    ElHistorial.Valor = Double.Parse(ElInforme.DocumentoDeFinalizacion);
                    ElHistorial.Latitud = Latitud;
                    ElHistorial.Longitud = Longitud;
                    ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);
                    //////////////////////////////////////////////////
                    ElInforme.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElInforme.TipoDeRegistro = "Terminada";
                    ElCoordinadoInformes.RegistroDeInforme(ElInforme);
                    try
                    {
                        if (E > 0 || C > 0 || P > 0 || D > 0 || S > 0)
                        {
                            ProyectoMesaDeServicioV2.Models.ECPDSTiquete ECPDSTiquete = new ProyectoMesaDeServicioV2.Models.ECPDSTiquete();
                            ECPDSTiquete.IdTiquete = ElInforme.IdTiquete;
                            ECPDSTiquete.IdEquipo = E;
                            ECPDSTiquete.IdCategoria = C;
                            ECPDSTiquete.IdProblema = P;
                            ECPDSTiquete.IdDiagnostico = D;
                            ECPDSTiquete.IdSolucion = S;
                            ECPDSTiquete.TipoECPDSTiquete = 2;
                            ElCoordinadorDeTiquetes.AgregarECPDS(ECPDSTiquete);
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                    ElCoordinadorDeAsignacion.CambiarAEstadoTerminada(ElInforme.IdTecnico, ElInforme.IdTiquete);
                    List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaDeTiquetes = ElCoordinadorDeAsignacion.AsignacionesSinEstadoTerminada(ElInforme.IdTiquete);
                    //if (LaListaDeTiquetes.Count == 0)
                    //{
                    //    ElCoordinadorDeTiquetes.CambiarAEstadoTerminada(ElInforme.IdTiquete);

                    //    ///////////////////// ENVIO DE NOTIFICACIONES A MESA DE SERVICIO
                    //    LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                    //    ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                    //    ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                    //    ElEmail.Contenido = "Se ha terminado la asignación de orden de trabajo, con el siguiente número de tiquete."
                    //        + "<br/> - Tiquete número: " + ElInforme.IdTiquete
                    //        + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                    //    ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                    //    ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                    //}
                    //ENVIO DE BOLETA DEL TECNICO AL ICE Y MESA, Y CIERRE DE TIQUETE DE UNA VEZ
                    List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaAsisgnacion = ElCoordinadorDeAsignacion.ObtenerListaDeAsignaciones_Terminadas(ElInforme.IdTiquete);

                    bool Pasa = false;

                    if (LaListaAsisgnacion.Count == 0)
                    {
                        Pasa = true;
                    }
                    else
                    {
                        if (ElInforme.ObservacionDelTecnico != "FIN DE PARTICIPACIÓN")
                        {
                            //Se desasigna el tiquete
                            ElCoordinadorDeAsignaciones.DesasignarTiquete(ElInforme.IdTiquete);
                            Pasa = true;
                        }
                        else
                        {
                            Pasa = false;
                        }
                    }


                    if (Pasa == true)
                    {
                        LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinador = new LogicaDeNegocios.CoordinadorDeTiquetes();
                        ProyectoMesaDeServicioV2.Models.Tiquete ElTiqueteBuscado = ElCoordinador.ObtenerTiquete(ElInforme.IdTiquete);

                        ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                        LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();
                        ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();

                        ElCoordinadorDeTiquetes.CambiarAEstadoTerminada(ElInforme.IdTiquete);

                        ///////////////////// ENVIO DE NOTIFICACIONES A MESA DE SERVICIO
                        LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                        ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                        ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                        ElEmail.Contenido = "Se ha terminado la asignación de orden de trabajo, con el siguiente número de tiquete."
                            + "<br/> - Tiquete número: " + ElInforme.IdTiquete
                            + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                        ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                        ElCordinadorDeCorreos.EnviarCorreo(ElEmail);



                        int LaCantidadAsisgnaciones = ElCoordinadorDeAsignacion.ObtenerCantidadDeTecnicosEnAsignacionEdus(ElInforme.IdTiquete);

                        if (ElTiqueteBuscado.TipoDePeticion == "EQUIPO SALIENTE EN TALLER" || ElTiqueteBuscado.TipoDePeticion == "REPARACIÓN EN TALLER" || ElTiqueteBuscado.TipoDePeticion == "MANT PREVENTIVO" || ElTiqueteBuscado.TipoDePeticion == "COBRO")
                        {
                            ElTiquete.DetalleCierre = "";
                            ElTiquete.FechaCierre = LaFuncion.ObtenerFechaDelServidor();
                            LaObservacion = ElCoordinadorObservacion.ObtenerUltimaObservacion(ElInforme.IdTiquete);
                            ElTiquete.DetalleCierre = LaObservacion.Observacion;
                            ElTiquete.Id = ElInforme.IdTiquete;
                            //cambia el estado del tiquete a cerrado
                            if (ElCoordinadorDeTiquetes.CerrarTiquete(ElTiquete))
                            {

                            ElHistorial.IdIObjeto = ElInforme.IdTiquete;
                            ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                            ElHistorial.IdUsuario = 242;//CAMBIO DE USUARIO NOMBRADO A USUARIO DEL SISTEMA
                            ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                            ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                            ElHistorial.ValorActual = "Cierra tiquete";
                            ElHistorial.ValorAnterior = "Cierra tiquete";
                            ElHistorial.Latitud = Latitud;
                            ElHistorial.Longitud = Longitud;
                            ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);

                                //ElCoordinadorDeAsignaciones.DesasignarTiquete(ElInforme.IdTiquete);
                            }
                        }


                        if ((ElTiqueteBuscado.NombreDeEmpresa == "MULTISERVICIOS FONT S.A" || ElTiqueteBuscado.NombreDeEmpresa == "GRUPO FYC S.A." || ElTiqueteBuscado.NombreDeEmpresa == "SERVICIOS TECNOLOGICOS MODERNOS INTEGRADOS / SETEMI S.A.")  && ElTiqueteBuscado.TipoDePeticion == "INCIDENTE")

                        {
                            ProyectoMesaDeServicioV2.UI.Controllers.PDFController pdf = new ProyectoMesaDeServicioV2.UI.Controllers.PDFController();
                            String CorreoIce = System.Configuration.ConfigurationManager.AppSettings["CORREOICE"];

                            String Result = pdf.Pdf_Edus(ElInforme.IdTiquete, CorreoIce);


                            if (Result != "Exito")
                            {
                                ElHistorial.IdIObjeto = ElInforme.IdTiquete;
                                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                                ElHistorial.ValorAnterior = "ERROR en envío de notificación de cierre automático";
                                ElHistorial.ValorActual = Result;
                                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                            }
                            else
                            {
                                //HISTORIAL ENVIO DE CORREO DE CIERRE 
                                ElHistorial.IdIObjeto = ElInforme.IdTiquete;
                                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                                ElHistorial.ValorActual = "Envío de notificación de cierre automático";
                                ElHistorial.ValorAnterior = "Envío de notificación de cierre automático";
                                ElCoordinadorDeHistorial.Registrar(ElHistorial);

                                //2)CIERRE DE TIQUETE

                                ElTiquete.DetalleCierre = "";
                                ElTiquete.FechaCierre = LaFuncion.ObtenerFechaDelServidor();
                                LaObservacion = ElCoordinadorObservacion.ObtenerUltimaObservacion(ElInforme.IdTiquete);
                                ElTiquete.DetalleCierre = LaObservacion.Observacion;
                                ElTiquete.Id = ElInforme.IdTiquete;
                                //cambia el estado del tiquete a cerrado
                                if (ElCoordinadorDeTiquetes.CerrarTiquete(ElTiquete))
                                {

                                    ////Se desasigna el tiquete
                                    //ElCoordinadorDeAsignaciones.DesasignarTiquete(ElInforme.IdTiquete);

                                    ElHistorial.IdIObjeto = ElInforme.IdTiquete;
                                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                                    ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                                    ElHistorial.ValorActual = "Cierra tiquete";
                                    ElHistorial.ValorAnterior = "Cierra tiquete";
                                    ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);

                                    ///////////////////// ENVIO DE NOTIFICACIONES A MESA DE SERVICIO
                                    //LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                                    //ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                                    ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                                    ElEmail.Contenido = "Se ha cerrado la asignación de orden de trabajo, con el siguiente número de tiquete."
                                        + "<br/> - Tiquete número: " + ElInforme.IdTiquete
                                        + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                                    ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                                    ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                                }

                            }
                        }

                    }

                    Respuesta = "Su informe se registro con éxito";

                }

                return Respuesta;
            }
            catch (Exception Error)
            {
                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }

        }
        [HttpPost]
        public String Post(ProyectoMesaDeServicioV2.Models.InformeDelTecnico ElInforme, decimal Latitud, decimal Longitud)
        {

            String Respuesta = "";
            try
            {
                LogicaDeNegocios.CoordinadorDeInformesDeTecnico ElCoordinadoInformes = new LogicaDeNegocios.CoordinadorDeInformesDeTecnico();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                ProyectoMesaDeServicioV2.Models.TiemposEjecucion ElTiempoARegistrar = new ProyectoMesaDeServicioV2.Models.TiemposEjecucion();


                //if (ElCoordinadorDeAsignacion.ValidarLiderzagoDeTecnico(ElInforme.IdTecnico,ElInforme.IdTiquete)) {

                if (ElInforme.TipoDeRegistro.Equals("1"))
                {
                    /////////////////////// Historial del Tiquete
                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

                    ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(ElInforme.IdTecnico);
                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                    ElHistorial.IdIObjeto = ElInforme.IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    ElHistorial.ValorActual = ElInforme.ObservacionDelTecnico;
                    ElHistorial.ValorAnterior = "Termina la asignación";
                    ElHistorial.Valor = Double.Parse(ElInforme.DocumentoDeFinalizacion);
                    ElHistorial.Latitud = Latitud;
                    ElHistorial.Longitud = Longitud;
                    ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);
                    //////////////////////////////////////////////////
                    ElInforme.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElInforme.TipoDeRegistro = "Terminada";
                    ElCoordinadoInformes.RegistroDeInforme(ElInforme);

                    ElCoordinadorDeAsignacion.CambiarAEstadoTerminada(ElInforme.IdTecnico, ElInforme.IdTiquete);
                    List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaDeTiquetes = ElCoordinadorDeAsignacion.AsignacionesSinEstadoTerminada(ElInforme.IdTiquete);
                    //if (LaListaDeTiquetes.Count == 0)
                    //{
                    //    ElCoordinadorDeTiquetes.CambiarAEstadoTerminada(ElInforme.IdTiquete);

                    //    ///////////////////// ENVIO DE NOTIFICACIONES A MESA DE SERVICIO
                    //    LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                    //    ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                    //    ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                    //    ElEmail.Contenido = "Se ha terminado la asignación de orden de trabajo, con el siguiente número de tiquete."
                    //        + "<br/> - Tiquete número: " + ElInforme.IdTiquete
                    //        + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                    //    ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                    //    ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                    //}
                    //ENVIO DE BOLETA DEL TECNICO AL ICE Y MESA, Y CIERRE DE TIQUETE DE UNA VEZ
                    List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaAsisgnacion = ElCoordinadorDeAsignacion.ObtenerListaDeAsignaciones_Terminadas(ElInforme.IdTiquete);

                    bool Pasa = false;

                    if (LaListaAsisgnacion.Count == 0)
                    {
                        Pasa = true;
                    }
                    else
                    {
                        if (ElInforme.ObservacionDelTecnico != "FIN DE PARTICIPACIÓN")
                        {
                            //Se desasigna el tiquete
                            ElCoordinadorDeAsignaciones.DesasignarTiquete(ElInforme.IdTiquete);
                            Pasa = true;
                        }
                        else
                        {
                            Pasa = false;
                        }
                    }


                    if (Pasa == true)
                    {
                        LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinador = new LogicaDeNegocios.CoordinadorDeTiquetes();
                        ProyectoMesaDeServicioV2.Models.Tiquete ElTiqueteBuscado = ElCoordinador.ObtenerTiquete(ElInforme.IdTiquete);

                        ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                        LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();
                        ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();

                        ElCoordinadorDeTiquetes.CambiarAEstadoTerminada(ElInforme.IdTiquete);

                        ///////////////////// ENVIO DE NOTIFICACIONES A MESA DE SERVICIO
                        LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                        ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                        ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                        ElEmail.Contenido = "Se ha terminado la asignación de orden de trabajo, con el siguiente número de tiquete."
                            + "<br/> - Tiquete número: " + ElInforme.IdTiquete
                            + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                        ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                        ElCordinadorDeCorreos.EnviarCorreo(ElEmail);



                        int LaCantidadAsisgnaciones = ElCoordinadorDeAsignacion.ObtenerCantidadDeTecnicosEnAsignacionEdus(ElInforme.IdTiquete);

                        if (ElTiqueteBuscado.TipoDePeticion == "EQUIPO SALIENTE EN TALLER" || ElTiqueteBuscado.TipoDePeticion == "REPARACIÓN EN TALLER" || ElTiqueteBuscado.TipoDePeticion == "MANT PREVENTIVO" || ElTiqueteBuscado.TipoDePeticion == "COBRO")
                        {
                            ElTiquete.DetalleCierre = "";
                            ElTiquete.FechaCierre = LaFuncion.ObtenerFechaDelServidor();
                            LaObservacion = ElCoordinadorObservacion.ObtenerUltimaObservacion(ElInforme.IdTiquete);
                            ElTiquete.DetalleCierre = LaObservacion.Observacion;
                            ElTiquete.Id = ElInforme.IdTiquete;
                            //cambia el estado del tiquete a cerrado
                            if (ElCoordinadorDeTiquetes.CerrarTiquete(ElTiquete))
                            { 
                            ElHistorial.IdIObjeto = ElInforme.IdTiquete;
                            ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                            ElHistorial.IdUsuario = 242;//CAMBIO DE USUARIO NOMBRADO A USUARIO DEL SISTEMA
                            ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                            ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                            ElHistorial.ValorActual = "Cierra tiquete";
                            ElHistorial.ValorAnterior = "Cierra tiquete";
                            ElHistorial.Latitud = Latitud;
                            ElHistorial.Longitud = Longitud;
                            ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);
                            }
                            //ElCoordinadorDeAsignaciones.DesasignarTiquete(ElInforme.IdTiquete);
                        }


                        if ((ElTiqueteBuscado.NombreDeEmpresa == "MULTISERVICIOS FONT S.A" || ElTiqueteBuscado.NombreDeEmpresa == "GRUPO FYC S.A." || ElTiqueteBuscado.NombreDeEmpresa == "SERVICIOS TECNOLOGICOS MODERNOS INTEGRADOS / SETEMI S.A.") && ElTiqueteBuscado.TipoDePeticion == "INCIDENTE")

                        {
                            ProyectoMesaDeServicioV2.UI.Controllers.PDFController pdf = new ProyectoMesaDeServicioV2.UI.Controllers.PDFController();
                            String CorreoIce = System.Configuration.ConfigurationManager.AppSettings["CORREOICE"];

                           String Result = pdf.Pdf_Edus(ElInforme.IdTiquete, CorreoIce);


                            if (Result != "Exito")
                            {
                                ElHistorial.IdIObjeto = ElInforme.IdTiquete;
                                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                                ElHistorial.ValorAnterior = "ERROR en envío de notificación de cierre automático";
                                ElHistorial.ValorActual = Result;
                                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                            }
                            else
                            {
                                //HISTORIAL ENVIO DE CORREO DE CIERRE 
                                ElHistorial.IdIObjeto = ElInforme.IdTiquete;
                                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                                ElHistorial.ValorActual = "Envío de notificación de cierre automático";
                                ElHistorial.ValorAnterior = "Envío de notificación de cierre automático";
                                ElCoordinadorDeHistorial.Registrar(ElHistorial);

                                //2)CIERRE DE TIQUETE

                                ElTiquete.DetalleCierre = "";
                                ElTiquete.FechaCierre = LaFuncion.ObtenerFechaDelServidor();
                                LaObservacion = ElCoordinadorObservacion.ObtenerUltimaObservacion(ElInforme.IdTiquete);
                                ElTiquete.DetalleCierre = LaObservacion.Observacion;
                                ElTiquete.Id = ElInforme.IdTiquete;
                                //cambia el estado del tiquete a cerrado
                                if (ElCoordinadorDeTiquetes.CerrarTiquete(ElTiquete))
                                {

                                    ////Se desasigna el tiquete
                                    //ElCoordinadorDeAsignaciones.DesasignarTiquete(ElInforme.IdTiquete);

                                    ElHistorial.IdIObjeto = ElInforme.IdTiquete;
                                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                                    ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                                    ElHistorial.ValorActual = "Cierra tiquete";
                                    ElHistorial.ValorAnterior = "Cierra tiquete";
                                    ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);

                                    ///////////////////// ENVIO DE NOTIFICACIONES A MESA DE SERVICIO
                                    //LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                                    //ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                                    ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                                    ElEmail.Contenido = "Se ha cerrado la asignación de orden de trabajo, con el siguiente número de tiquete."
                                        + "<br/> - Tiquete número: " + ElInforme.IdTiquete
                                        + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                                    ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                                    ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                                }
                            }
                        }

                    }

                    Respuesta = "Su informe se registro con éxito";

                }

                return Respuesta;
            }
            catch (Exception Error)
            {
                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }

        }

    }
}
