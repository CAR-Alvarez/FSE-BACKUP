using iTextSharp.text;
using iTextSharp.text.pdf;
using ProyectoMesaDeServicioV2.UI.Models;
using ProyectoMesaDeServicioV2.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class CalendarioController : Controller
    {
        // GET: Calendario
        public ActionResult VerCalendarioDeTecnicos(int IdTecnico)
        {
            String FechaActual = DateTime.Now.Date.ToString("yyyy-MM-dd");

            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
            var miLista = ElCoordinadorDeColas.ObtenerColas();
            SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
            ViewBag.miLista = miListaDeNombres;
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesEnCola();
            List<Models.ModeloTiqueteAsignacion> LaListaConElModeloAMostrar = new List<ModeloTiqueteAsignacion>();

            foreach (var itemTiquete in LaListaDeTiquetes)
            {
                Models.ModeloTiqueteAsignacion ElModeloDeTiquete = new ModeloTiqueteAsignacion();
                ElModeloDeTiquete.Id = itemTiquete.Id;
                ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa;
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
            }
            ViewBag.FechaActual = FechaActual;
            ViewBag.IdTecnico = IdTecnico;
            ViewBag.NombreTecnico = ElTecnico.Nombre + " " + ElTecnico.Apellidos;
            return View(LaListaConElModeloAMostrar);


        }
        public ActionResult VerCalendarioDeTecnicosParaReAsignar(int IdTecnico, int IdTiquete)
        {
            String FechaActual = DateTime.Now.Date.ToString("yyyy-MM-dd");

            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
            var miLista = ElCoordinadorDeColas.ObtenerColas();
            SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
            ViewBag.miLista = miListaDeNombres;
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();

            List<Models.ModeloTiqueteAsignacion> LaListaConElModeloAMostrar = new List<ModeloTiqueteAsignacion>();
            Models.ModeloTiqueteAsignacion ElModelo = new ModeloTiqueteAsignacion();
            ElModelo.Id = IdTiquete;

            LaListaConElModeloAMostrar.Add(ElModelo);

            ViewBag.FechaActual = FechaActual;
            ViewBag.IdTecnico = IdTecnico;
            ViewBag.NombreTecnico = ElTecnico.Nombre + " " + ElTecnico.Apellidos;
            ViewBag.IdTiquete = IdTiquete;
            ////////////////////////////////////
            List<String> miListaDePapeles = new List<string>();
            miListaDePapeles.Add("TECNICO");
            miListaDePapeles.Add("LIDER");
            SelectList miListaDePapelesView = new SelectList(miListaDePapeles);
            ViewBag.miListaDePapelesView = miListaDePapelesView;
            /////////////////////////////
            return View(LaListaConElModeloAMostrar);


        }
        public ActionResult VerCalendarioDeTecnicosParaAsignar(int IdTecnico, int IdTiquete)
        {
            String FechaActual = DateTime.Now.Date.ToString("yyyy-MM-dd");


            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
            var miLista = ElCoordinadorDeColas.ObtenerColas();
            SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
            ViewBag.miLista = miListaDeNombres;
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();

            List<Models.ModeloTiqueteAsignacion> LaListaConElModeloAMostrar = new List<ModeloTiqueteAsignacion>();
            Models.ModeloTiqueteAsignacion ElModelo = new ModeloTiqueteAsignacion();
            ElModelo.Id = IdTiquete;

            LaListaConElModeloAMostrar.Add(ElModelo);

            ViewBag.FechaActual = FechaActual;
            ViewBag.IdTecnico = IdTecnico;
            ViewBag.NombreTecnico = ElTecnico.Nombre + " " + ElTecnico.Apellidos;
            ViewBag.IdTiquete = IdTiquete;
            ////////////////////////////////////
            List<String> miListaDePapeles = new List<string>();
            miListaDePapeles.Add("LIDER");
            miListaDePapeles.Add("TECNICO");
            SelectList miListaDePapelesView = new SelectList(miListaDePapeles);
            ViewBag.miListaDePapelesView = miListaDePapelesView;
            /////////////////////////////
            return View(LaListaConElModeloAMostrar);


        }
        // GET: Tecnicos
        public ActionResult VerTodosLosTecnicosParaReAsignar(String CorreoElectronico, int IdTiquete)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacionAdministrativa = LaAutorizacion.EstaAutorizado(CorreoElectronico, 1);
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(CorreoElectronico, 2);
            Boolean AutorizacionTecnicoEnGuardia = LaAutorizacion.EstaAutorizado(CorreoElectronico, 12);

            if (CondicionDeAutorizacionAdministrativa == true || CondicionDeAutorizacionJefeTecnico == true || AutorizacionTecnicoEnGuardia == true)
            {
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeNegocios = new LogicaDeNegocios.CoordinadorDeTecnicos();
                List<ProyectoMesaDeServicioV2.Models.Tecnico> LaListaDeTecnicos = ElCoordinadorDeNegocios.ObtenerTecnicosNoAsignados(IdTiquete);
                ViewBag.IdTiquete = IdTiquete;
                ////////////////////////////////////////////////
                List<String> miListaDePapeles = new List<string>();
                miListaDePapeles.Add("LIDER");
                miListaDePapeles.Add("TECNICO");
                SelectList miListaDePapelesView = new SelectList(miListaDePapeles);
                ViewBag.miListaDePapelesView = miListaDePapelesView;
                return View(LaListaDeTecnicos);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");
            }
        }
        public ActionResult VerTodosLosTecnicosParaAsignar(String CorreoElectronico, int IdTiquete)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacionAdministrativa = LaAutorizacion.EstaAutorizado(CorreoElectronico, 1);
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(CorreoElectronico, 2);
            Boolean AutorizacionTecnicoEnGuardia = LaAutorizacion.EstaAutorizado(CorreoElectronico, 12);
            Boolean AutorizacionMesaServicio = LaAutorizacion.EstaAutorizado(CorreoElectronico, 4);

            if (AutorizacionMesaServicio == true || CondicionDeAutorizacionAdministrativa == true || CondicionDeAutorizacionJefeTecnico == true || AutorizacionTecnicoEnGuardia == true)
            {
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeNegocios = new LogicaDeNegocios.CoordinadorDeTecnicos();
                List<ProyectoMesaDeServicioV2.Models.Tecnico> LaListaDeTecnicos = ElCoordinadorDeNegocios.ObtenerTodosLosTecnicos();
                ViewBag.IdTiquete = IdTiquete;
                return View(LaListaDeTecnicos);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");
            }
        }
        [WebMethod]
        public JsonResult VerFechasDeAsignacion(int IdTecnico)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeAgendaDelTecnico ElCoordinadorDeAgenda = new LogicaDeNegocios.CoordinadorDeAgendaDelTecnico();
                List<ProyectoMesaDeServicioV2.Models.AgendaDelTecnico> LaAgendaDelTecnico = new List<ProyectoMesaDeServicioV2.Models.AgendaDelTecnico>();
                LaAgendaDelTecnico = ElCoordinadorDeAgenda.ObtenerLaAgendaDelTecnico(IdTecnico);
                List<Models.ModeloParaAgendaDeTecnicos> LaListaConElModeloAMostrar = new List<ModeloParaAgendaDeTecnicos>();


                foreach (var item in LaAgendaDelTecnico)
                {
                    Models.ModeloParaAgendaDeTecnicos ElModeloAMostrar = new ModeloParaAgendaDeTecnicos();
                    ElModeloAMostrar.id = item.NumeroDeTiquete;
                    String FechaInicio = item.FechaInicio.ToString("yyyy-MM-dd");
                    String HoraInicio = item.FechaInicio.ToString("HH:mm:ss");
                    String FechaFinal = item.FechaFinal.ToString("yyyy-MM-dd");
                    String HoraFinal = item.FechaFinal.ToString("HH:mm:ss");
                    ElModeloAMostrar.title = item.NumeroDeTiquete.ToString();
                    ElModeloAMostrar.start = FechaInicio + "T" + HoraInicio;
                    ElModeloAMostrar.end = FechaFinal + "T" + HoraFinal;
                    LaListaConElModeloAMostrar.Add(ElModeloAMostrar);
                }

                return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);
            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        [WebMethod]
        public JsonResult ActualizarFecha(String FechaInicio, String FechaFinal, int IdTecnico, int IDTiquete, String CorreoUsuario)
        {
            try
            {
                ////////////////////////////// Agregar a la agenda
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeAgendaDelTecnico ElCoordinadorDeSoliciudes = new LogicaDeNegocios.CoordinadorDeAgendaDelTecnico();
                ProyectoMesaDeServicioV2.Models.AgendaDelTecnico LaAgendaDelTecnico = new ProyectoMesaDeServicioV2.Models.AgendaDelTecnico();
                /////////////////// Dar formato a la fecha
                String FechaInicioSinFormato = FechaInicio;
                String Mes = FechaInicioSinFormato.Substring(0, 2) + "/";
                String Dia = FechaInicioSinFormato.Substring(3, 3);
                String DiaFormato = Dia.Replace("/", "");

                FechaInicioSinFormato = FechaInicioSinFormato.Remove(0, 2).Insert(0, DiaFormato);
                FechaInicioSinFormato = FechaInicioSinFormato.Remove(3, 3).Insert(3, Mes);
                String FechaDeInicio = FechaInicioSinFormato;
                DateTime FechaInicioAGuardar = DateTime.Parse(FechaDeInicio);
                //////////////////////////////////////////////////////////////
                String FechaFinSinFormato = FechaFinal;
                String MesFin = FechaFinSinFormato.Substring(0, 2) + "/";
                String DiaFin = FechaFinSinFormato.Substring(3, 3);
                String DiaFormatoFin = DiaFin.Replace("/", "");

                FechaFinSinFormato = FechaFinSinFormato.Remove(0, 2).Insert(0, DiaFormatoFin);
                FechaFinSinFormato = FechaFinSinFormato.Remove(3, 3).Insert(3, MesFin);
                String FechaDeFinal = FechaFinSinFormato;

                DateTime FechaFinalAGuardar = DateTime.Parse(FechaDeFinal);

                ///////////////////////////////////////////////////
                int NumeroTiquete = IDTiquete;
                String FechaInicioConFormato = FechaInicio.Replace(" GMT-6", "");
                String FechaFinalConFormato = FechaFinal.Replace(" GMT-6", "");
                String RespuestaAlCliente = "Se ha actualizado con éxito";
                ElCoordinadorDeSoliciudes.ActualizarAgenda(FechaInicioAGuardar, FechaFinalAGuardar, NumeroTiquete, IdTecnico);

                /////////////////////// Historial del Tiquete
                ///
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);

                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                ElHistorial.IdIObjeto = IDTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.ID;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Editar;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Agenda;
                ElHistorial.ValorActual = "Actualiza agenda del tecnico con id: " + IdTecnico;
                ElHistorial.ValorAnterior = "Actualiza agenda del tecnico con id: " + IdTecnico;
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                ///////////////////////////////////////

                return Json(RespuestaAlCliente, JsonRequestBehavior.AllowGet);
            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        [WebMethod]
        public JsonResult AgregarNuevaAsignacionDeAgenda(int Id, String Fecha, int IdTecnico, int IDTiquete, String PapelEnEquipo, String CorreoUsuario)
        {
            //async Task<JsonResult>
            try
            {


                /// CREAR SPACE AVAYA.
               //// ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorApisAvaya ElCoordinadorApisAvaya = new LogicaDeNegocios.CoordinadorApisAvaya();
               //// ProyectoMesaDeServicioV2.Models.RespuestaSpace RespuestaSpace = new ProyectoMesaDeServicioV2.Models.RespuestaSpace();
               //// Token ElToken = ElCoordinadorApisAvaya.ObtenerToken();
                
               //// if (ElToken.vencido > 0)
               //// {
               ////     //ElToken = await ElCoordinadorApisAvaya.GetUpdateTokens(ElToken.refresh_token);
               ////     ElToken = await ElCoordinadorApisAvaya.GetAccessTokens();
               ////     ElCoordinadorApisAvaya.ActualizarToken(ElToken);
               ////     ElCoordinadorApisAvaya.AgregarToken(ElToken);
               //// }

               //// String Token = ElToken.access_token;

               ////RespuestaSpace = await ElCoordinadorApisAvaya.PostInviteSpaces(Token);

                //------------------------------------------------
                //ElCoordinadorApisAvaya.AgregarToken(El_Token);
                //// FIN DE CREAR SPACE AVAYA.

                ////////////////////////////// Agregar a la agenda
                ///
                String RespuestaAlCliente = "Se ha Agregado con éxito";
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeTecnicoTiquete = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacionABuscar = CoordinadorDeTecnicoTiquete.ObtenerAsignacion(IdTecnico, IDTiquete);
                Console.Write("");
                if (LaAsignacionABuscar.Id == 0)
                {
                    ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeAgendaDelTecnico ElCoordinadorDeSoliciudes = new LogicaDeNegocios.CoordinadorDeAgendaDelTecnico();
                    ProyectoMesaDeServicioV2.Models.AgendaDelTecnico LaAgendaDelTecnico = new ProyectoMesaDeServicioV2.Models.AgendaDelTecnico();
                    int NumeroTiquete = Id;
                    string Cliente = "";
                    String FechaAGuardar = Fecha;
                    String FechaConFormato = FechaAGuardar.Replace("-06:00", "");
                    FechaAGuardar = FechaConFormato.Replace("T", " ");
                    FechaConFormato = FechaAGuardar.Replace("-", "/");
                    LaAgendaDelTecnico.IdTecnico = IdTecnico;
                    LaAgendaDelTecnico.NumeroDeTiquete = NumeroTiquete;
                    LaAgendaDelTecnico.FechaInicio = DateTime.Parse(FechaConFormato);
                    LaAgendaDelTecnico.FechaFinal = DateTime.Parse(FechaConFormato).AddHours(2);
                    ElCoordinadorDeSoliciudes.Agregar(LaAgendaDelTecnico);

                    ////////////////////////////////////// Agregar Asignacion
                    LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                    LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                    ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacion = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
                    LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                    ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();

                    ElTiquete = CoordinadorDeTiquetes.ObtenerTiquete(IDTiquete);
                    Cliente = ElTiquete.NombreDeEmpresa;
                    LaAsignacion.PapelEnElEquipo = "LIDER";
                    LaAsignacion.IdTiquete = IDTiquete;
                    LaAsignacion.IdTecnico = IdTecnico;

                    LaAsignacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                    LaAsignacion.PrioridadDelTiquete = ElTiquete.Prioridad;
                    CoordinadorDeAsignaciones.ObtenerIdUsuario(LaAsignacion);
                    CoordinadorDeAsignaciones.AsignarTecnico(LaAsignacion);

                    //busca los datos del tecnico
                    LogicaDeNegocios.CoordinadorDeTecnicos CoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                    ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = CoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

                    CoordinadorDeTiquetes.CambiarAEstadoAsignado(IDTiquete);
                    //estado de la asignacion
                    //CoordinadorDeTecnicoTiquete.CambiarAEstadoAAsignado(IdTecnico, IDTiquete);

                    /////////////////////// Historial del Tiquete
                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                    LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
                    ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);

                    ProyectoMesaDeServicioV2.Models.Cliente ElCliente = ElCoordinadorDeClientes.ObtenerClientesPorNombre(Cliente);

                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                    ElHistorial.IdIObjeto = IDTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Crear;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    ElHistorial.ValorActual = "Se crea asignación para el técnico:" + ElTecnico.Nombre + " " + ElTecnico.Apellidos + "" + " con id: " + IdTecnico;
                    ElHistorial.ValorAnterior = "Se crea asignación para el técnico:" + ElTecnico.Nombre + " " + ElTecnico.Apellidos + "" + " con id: " + IdTecnico; ;
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    ///////////////////////////////////////




                    ///////////////////////// ENVIO DE NOTIFICACIÓN CAMBIO DE ASIGNACIÓN
                    String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];

                    if (Compania == "FSE")
                    {
                        // ENVIAR NOTIOFICIÓN A MESA
                        LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                        ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                        ElEmail.Asunto = "SISTEMA MESA SERVICIO FSE TIQUETE #" + IDTiquete + " CLIENTE " + ElCliente.CodigoJDE + " - " + ElTiquete.NombreDeEmpresa + ". ";
                        ElEmail.Contenido = "Se ha creado una nueva asignación para la atención del tiquete."
                                + "<br/> - Solicitante: " + ElUsuario.Nombre + ' ' + ElUsuario.Apellidos + ". "
                                + "<br/> - Referencia: " + ElTiquete.NumeroDeCaso + ". "
                                + "<br/> - Tiquete número: " + IDTiquete + ". "
                                + "<br/> - Cliente: " + ElCliente.CodigoJDE + " - " + ElTiquete.NombreDeEmpresa + ". "
                                + "<br/> - Nuevo técnico asignado: " + ElTecnico.Nombre + " " + ElTecnico.Apellidos + ". "
                                + "<br/> - Tipo de servicio: " + ElTiquete.TipoDeServicio + ". "
                                + "<br/> - Detalle: " + ElTiquete.Detalle + ". "
                            + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                        ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                        ElCordinadorDeCorreos.EnviarCorreo(ElEmail);

                        //ENVIAR NOTIFICACIÓN A TÉCNICO
                        ElEmail.EmailAEnviar = ElTecnico.CorreoElectronico;
                        ElCordinadorDeCorreos.EnviarCorreo(ElEmail);


                    }
                    ///////////////////////// ENVIO DE NOTIFICACIÓN A LA APLICACIÓN
                    ///
                    LogicaDeNegocios.CoordinadorDeNotificacionesDeApp ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionesDeApp();
                    String TokenDelTecnico = "";

                    TokenDelTecnico = ElCoordinadorDeNotificaciones.ObtenerTokenPorTecnico(LaAsignacion.IdTecnico);


                    //ElCoordinadorDeNotificaciones.SendNotificationFromFirebaseCloud(TokenDelTecnico);

                    //ENVÍO DE CORREO CON BOLETA AL TECNICO ASIGNADO
                    //if (Cliente == "MULTISERVICIOS FONT S.A"|| Cliente == "GRUPO FYC S.A.")
                    //{
                    //    return Json(RespuestaAlCliente, JsonRequestBehavior.AllowGet);
                    //}
                    //else
                    //{
                    
                    return Json(RespuestaAlCliente, JsonRequestBehavior.AllowGet);
                    // }

                }
                else
                {
                    String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
                    ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeAgendaDelTecnico ElCoordinadorDeSoliciudes = new LogicaDeNegocios.CoordinadorDeAgendaDelTecnico();
                    ProyectoMesaDeServicioV2.Models.AgendaDelTecnico LaAgendaDelTecnico = new ProyectoMesaDeServicioV2.Models.AgendaDelTecnico();
                    int NumeroTiquete = Id;
                    string Cliente = "";
                    String FechaAGuardar = Fecha;
                    String FechaConFormato = FechaAGuardar.Replace("-06:00", "");
                    FechaAGuardar = FechaConFormato.Replace("T", " ");
                    FechaConFormato = FechaAGuardar.Replace("-", "/");
                    LaAgendaDelTecnico.IdTecnico = IdTecnico;
                    LaAgendaDelTecnico.NumeroDeTiquete = NumeroTiquete;
                    LaAgendaDelTecnico.FechaInicio = DateTime.Parse(FechaConFormato);
                    LaAgendaDelTecnico.FechaFinal = DateTime.Parse(FechaConFormato).AddHours(2);
                    ElCoordinadorDeSoliciudes.Agregar(LaAgendaDelTecnico);



                    LogicaDeNegocios.CoordinadorDeTecnicos CoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                    ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = CoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);


                    ////////////////////////////////////// Agregar Asignacion
                    LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                    LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                    ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacion = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
                    LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                    ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();

                    ElTiquete = CoordinadorDeTiquetes.ObtenerTiquete(IDTiquete);
                    Cliente = ElTiquete.NombreDeEmpresa;

                    LaAsignacion.PapelEnElEquipo = "Asigna Técnico";
                    LaAsignacion.Id = LaAsignacionABuscar.Id;
                    LaAsignacion.IdTiquete = LaAsignacionABuscar.IdTiquete;
                    LaAsignacion.IdTecnico = LaAsignacionABuscar.IdTecnico;
                    LaAsignacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                    LaAsignacion.PrioridadDelTiquete = ElTiquete.Prioridad;
                    CoordinadorDeAsignaciones.ActualizarAsignacion(LaAsignacion);


                    CoordinadorDeTiquetes.CambiarAEstadoAsignado(IDTiquete);

                    /////////////////////// Historial del Tiquete
                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                    ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);

                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                    ElHistorial.IdIObjeto = IDTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Crear;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    ElHistorial.ValorActual = "Se crea asignación para el técnico:" + ElTecnico.Nombre + " " + ElTecnico.Apellidos + " " + " con id: " + IdTecnico;
                    ElHistorial.ValorAnterior = "Se crea asignación para el técnico:" + ElTecnico.Nombre + " " + ElTecnico.Apellidos + " " + " con id: " + IdTecnico; ;
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    ///////////////////////////////////////

                    ///////////////////////// ENVIO DE NOTIFICACIÓN A LA APLICACIÓN
                    ///
                    LogicaDeNegocios.CoordinadorDeNotificacionesDeApp ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionesDeApp();
                    String TokenDelTecnico = "";

                    TokenDelTecnico = ElCoordinadorDeNotificaciones.ObtenerTokenPorTecnico(IdTecnico);


                    ElCoordinadorDeNotificaciones.SendNotificationFromFirebaseCloud(TokenDelTecnico);

                    //ENVÍO DE CORREO CON BOLETA AL TECNICO ASIGNADO

                    //if (Cliente == "MULTISERVICIOS FONT S.A" || Cliente == "GRUPO FYC S.A.")
                    //{
                    //    return Json(RespuestaAlCliente, JsonRequestBehavior.AllowGet);
                    //}
                    //else
                    //{
                   
                    
                    return Json(RespuestaAlCliente, JsonRequestBehavior.AllowGet);
                    //}
                }

            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        [WebMethod]
        public JsonResult AgregarNuevaAsignacionDeAgendaReAsignada(int Id, String Fecha, int IdTecnico, int IDTiquete, String PapelEnEquipo, String CorreoUsuario)
        {
            try
            {
                ////////////////////////////// Agregar a la agenda
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeAgendaDelTecnico ElCoordinadorDeSoliciudes = new LogicaDeNegocios.CoordinadorDeAgendaDelTecnico();
                ProyectoMesaDeServicioV2.Models.AgendaDelTecnico LaAgendaDelTecnico = new ProyectoMesaDeServicioV2.Models.AgendaDelTecnico();
                int NumeroTiquete = Id;
                string Cliente = "";

                String FechaAGuardar = Fecha;
                String FechaConFormato = FechaAGuardar.Replace("-06:00", "");
                FechaAGuardar = FechaConFormato.Replace("T", " ");
                FechaConFormato = FechaAGuardar.Replace("-", "/");
                String RespuestaAlCliente = "Se ha Agregado con éxito";
                LaAgendaDelTecnico.IdTecnico = IdTecnico;
                LaAgendaDelTecnico.NumeroDeTiquete = NumeroTiquete;
                LaAgendaDelTecnico.FechaInicio = DateTime.Parse(FechaConFormato);
                LaAgendaDelTecnico.FechaFinal = DateTime.Parse(FechaConFormato).AddHours(2);
                ElCoordinadorDeSoliciudes.Agregar(LaAgendaDelTecnico);

                //busca los datos del tecnico
                LogicaDeNegocios.CoordinadorDeTecnicos CoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = CoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);


                ////////////////////////////////////// Agregar Asignacion
                LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacion = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();

                ElTiquete = CoordinadorDeTiquetes.ObtenerTiquete(IDTiquete);
                Cliente = ElTiquete.NombreDeEmpresa;

                String PapelEnElEquipo = PapelEnEquipo;
                LaAsignacion.PapelEnElEquipo = PapelEnElEquipo;
                LaAsignacion.IdTiquete = IDTiquete;
                LaAsignacion.IdTecnico = IdTecnico;
                LaAsignacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                LaAsignacion.PrioridadDelTiquete = ElTiquete.Prioridad;
                CoordinadorDeAsignaciones.AsignarTecnico(LaAsignacion);


                //CoordinadorDeTiquetes.CambiarAEstadoAsignado(IDTiquete);

                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);

                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                ElHistorial.IdIObjeto = IDTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.ID;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Crear;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                ElHistorial.ValorActual = "Se crea asignación para el técnico:" + ElTecnico.Nombre + " " + ElTecnico.Apellidos + " " + " con id: " + IdTecnico;
                ElHistorial.ValorAnterior = "Se crea asignación para el técnico:" + ElTecnico.Nombre + " " + ElTecnico.Apellidos + " " + " con id: " + IdTecnico; ;
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                ///////////////////////////////////////
                ///////////////////////// ENVIO DE NOTIFICACIÓN A LA APLICACIÓN
                ///
                LogicaDeNegocios.CoordinadorDeNotificacionesDeApp ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionesDeApp();
                String TokenDelTecnico = "";

                TokenDelTecnico = ElCoordinadorDeNotificaciones.ObtenerTokenPorTecnico(LaAsignacion.IdTecnico);


                ElCoordinadorDeNotificaciones.SendNotificationFromFirebaseCloud(TokenDelTecnico);

                //ENVÍO DE CORREO CON BOLETA AL TECNICO ASIGNADO
                //if (Cliente == "MULTISERVICIOS FONT S.A" || Cliente == "GRUPO FYC S.A.")
                //{
                //    return Json(RespuestaAlCliente, JsonRequestBehavior.AllowGet);
                //}
                //else
                //{
                try
                {
                    Pdf(IDTiquete, ElTecnico.CorreoElectronico);
                }
                catch (Exception error)
                {

                }



                //MOSTRAR EN EL HISTORIAL QUE SE ENVIÓ EL CORREO AL TÉCNICO
                ElHistorial.IdIObjeto = IDTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.ID;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Crear;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                ElHistorial.ValorActual = "La boleta fue enviada automaticamente al correo del técnico: " + ElTecnico.Nombre + " " + ElTecnico.Apellidos;
                ElHistorial.ValorAnterior = "Solicitud de envío de boleta al técnico: " + ElTecnico.Nombre + " " + ElTecnico.Apellidos;
                ElCoordinadorDeHistorial.Registrar(ElHistorial);

                return Json(RespuestaAlCliente, JsonRequestBehavior.AllowGet);
                //}
            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        [WebMethod]
        public JsonResult EliminarAsignacion(int NumeroDeTiquete, int IdTecnico, String CorreoUsuario)
        {
            try
            {
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeLaAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                String RespuestaAlCliente = "";
                //Boolean Condicion = ElCoordinadorDeTiquetes.ObtenerEstadoDeTiquete(NumeroDeTiquete);
                Boolean Condicion = ElCoordinadorDeLaAsignacion.ObtenerCondicionTecnico(NumeroDeTiquete, IdTecnico);
                int CantidadDeTecnicos = ElCoordinadorDeLaAsignacion.ObtenerCantidadDeTecnicosEnAsignacion(NumeroDeTiquete);
                ////////////////////////////// SOLO UN TECNICO
                ///
                ///
                if (Condicion == true)
                {
                    if (CantidadDeTecnicos == 1)
                    {
                        LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                        ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacionDelTecnico = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
                        ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeAgendaDelTecnico ElCoordinadorDeAgenda = new LogicaDeNegocios.CoordinadorDeAgendaDelTecnico();
                        ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacion = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
                        LaAsignacion = CoordinadorDeAsignaciones.ObtenerAsignacion(IdTecnico, NumeroDeTiquete);
                        ElCoordinadorDeLaAsignacion.Desasignar(LaAsignacion);
                        List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaSinTerminar = ElCoordinadorDeLaAsignacion.AsignacionesSinEstadoTerminada(NumeroDeTiquete);
                        if (LaListaSinTerminar.Count == 0)
                        {
                            List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaDeTiquetes = ElCoordinadorDeLaAsignacion.AsignacionesTieneEstadoTerminada(NumeroDeTiquete);
                            if (LaListaDeTiquetes.Count >= 1)
                            {
                                ElCoordinadorDeTiquetes.CambiarAEstadoTerminada(NumeroDeTiquete);
                            }
                            else
                            {
                                ElCoordinadorDeTiquetes.CambiarAEstadoEnCola(NumeroDeTiquete);

                            }

                            ElCoordinadorDeAgenda.CambiarAEstadoEliminada(NumeroDeTiquete, IdTecnico);
                        }



                        RespuestaAlCliente = "2";
                        /////////////////////// Historial del Tiquete
                        LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                        LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();

                        ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);
                        ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                        ElHistorial.IdIObjeto = NumeroDeTiquete;
                        ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                        ElHistorial.IdUsuario = ElUsuario.ID;
                        ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                        ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                        ElHistorial.ValorActual = "Desasigna el técnico con el ID: " + IdTecnico;
                        ElHistorial.ValorAnterior = "Técnico asignado con el ID: " + IdTecnico;
                        ElCoordinadorDeHistorial.Registrar(ElHistorial);
                        ///////////////////////////////////////

                    }
                    ////////////////////////////////////// MAS DE UN TECNICO
                    else if (CantidadDeTecnicos > 1)
                    {

                        LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                        ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacionDelTecnico = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
                        ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeAgendaDelTecnico ElCoordinadorDeAgenda = new LogicaDeNegocios.CoordinadorDeAgendaDelTecnico();
                        ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacion = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
                        LaAsignacion = CoordinadorDeAsignaciones.ObtenerAsignacion(IdTecnico, NumeroDeTiquete);
                        ElCoordinadorDeLaAsignacion.Desasignar(LaAsignacion);
                        ElCoordinadorDeAgenda.CambiarAEstadoEliminada(NumeroDeTiquete, IdTecnico);
                        ///// El valor 1 indica quep se puede eliminar la asignacion.
                        RespuestaAlCliente = "2";
                        /////////////////////// Historial del Tiquete
                        LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                        LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();

                        ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);
                        ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                        ElHistorial.IdIObjeto = NumeroDeTiquete;
                        ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                        ElHistorial.IdUsuario = ElUsuario.ID;
                        ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                        ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                        ElHistorial.ValorActual = "Desasigna el técnico con el ID: " + IdTecnico;
                        ElHistorial.ValorAnterior = "Técnico asignado con el ID: " + IdTecnico;
                        ElCoordinadorDeHistorial.Registrar(ElHistorial);
                        ///////////////////////////////////////
                    }
                }
                else if (Condicion == false)
                {
                    ///// El valor 1 indica que no se puede eliminar la asignacion.
                    RespuestaAlCliente = "1";
                }

                return Json(RespuestaAlCliente, JsonRequestBehavior.AllowGet);
            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }

        //*[HttpGet]
        //   public FileResult Pdf(int IdTiquete, String Email)
        //   {

        //       LogicaDeNegocios.CoordinadorDeCorreos ElCoordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
        //       LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
        //       LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
        //       LogicaDeNegocios.CoordinadorDeTecnicos CoordinadorDelTecnico = new LogicaDeNegocios.CoordinadorDeTecnicos();

        //       ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
        //       ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
        //       ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacion = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
        //       ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = new ProyectoMesaDeServicioV2.Models.Tecnico();

        //       ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiquete(IdTiquete);
        //       int IdTecnico = 0;
        //       IdTecnico = CoordinadorDeAsignacion.ObtenerTecnicoLider(IdTiquete);
        //       ElTecnico = CoordinadorDelTecnico.ObtenerTecnico(IdTecnico);
        //       LaAsignacion = CoordinadorDeAsignacion.ObtenerAsignacion(IdTecnico, IdTiquete);

        //       String NombreDocumento = "BoletaTiquete-" + DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Year + "-" + ElTiquete.Id + ".pdf";
        //       Document doc = new Document(PageSize.LETTER);
        //       // Indicamos donde vamos a guardar el documento
        //       // PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(@"D:\PruebaPDF\"+NombreDocumento, FileMode.Create));
        //       PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(@"C:\Users\Administrador\Documents\DocumentoPDFTiquete\" + NombreDocumento, FileMode.Create));
        //       // Le colocamos el título y el autor
        //       // **Nota: Esto no será visible en el documento
        //       doc.AddTitle("BOLETA DE TRABAJO");
        //       doc.AddCreator("CORPORACIÓN FONT");
        //       doc.Open();
        //       iTextSharp.text.Font _standardFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
        //       iTextSharp.text.Font _standardFontBold = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
        //       iTextSharp.text.Font _standardFontBoldDos = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
        //       iTextSharp.text.Font _standardFontTitulo = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
        //       // Escribimos el encabezamiento en el documento

        //       String VacioMas = " ";
        //       Paragraph txtVacioMas = new Paragraph(VacioMas, _standardFont);
        //       txtVacioMas.Alignment = Element.ALIGN_LEFT;

        //       Paragraph Titulo = new Paragraph("INFORME DE TRABAJO DEL TÉCNICO", _standardFontTitulo);
        //       Titulo.Alignment = Element.ALIGN_LEFT;
        //       doc.Add(Titulo);

        //       String NumeroTiquete = "N° TIQUETE: " + ElTiquete.Id + "   CONTRATO: " + ElTiquete.NumeroDeContrato;
        //       Paragraph NumeroTiqueteTitulo = new Paragraph(NumeroTiquete, _standardFontTitulo);
        //       NumeroTiqueteTitulo.Alignment = Element.ALIGN_LEFT;
        //       doc.Add(NumeroTiqueteTitulo);

        //       String CasoExterno = "Ref. Externa: " + ElTiquete.NumeroDeCaso;
        //       Paragraph NumeroCasoExterno = new Paragraph(CasoExterno);
        //       NumeroCasoExterno.Alignment = Element.ALIGN_LEFT;
        //       doc.Add(NumeroCasoExterno);
        //       doc.Add(Chunk.NEWLINE);

        //       // Creamos la imagen y le ajustamos el tamaño
        //    iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(@"C:\inetpub\wwwroot\Prueba\Imagenes\Carousel\1280.png");

        ////iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(@"C:\Users\yoselyn.araica\source\repos\Proyecto Corporación Font\ProyectoMesaDeServicioV2\ProyectoMesaDeServicioV2.UI\Imagenes\Carousel\1280.png");


        //       imagen.BorderWidth = 0;
        //       imagen.Alignment = Element.ALIGN_RIGHT;
        //       float percentage = 0.0f;
        //       percentage = 80 / imagen.Width;
        //       imagen.ScalePercent(percentage * 100);

        //       // Cambia el tamaño de la imagen
        //       imagen.ScaleToFit(100, 100);
        //       // Se indica que la imagen debe almacenarse como fondo
        //       imagen.Alignment = iTextSharp.text.Image.UNDERLYING;
        //       // Coloca la imagen en una posición absoluta
        //       imagen.SetAbsolutePosition(470, 720);
        //       // Imprime la imagen como fondo de página
        //       doc.Add(imagen);

        //       ///////////////////// col       
        //       String Servicio = "SERVICIO: " + ElTiquete.TipoDePeticion;
        //       Paragraph clServicio = new Paragraph(Servicio, _standardFontBold);
        //       clServicio.Alignment = Element.ALIGN_LEFT;
        //       doc.Add(clServicio);

        //       //////////////////col Fecha Asignacion
        //       String Fecha = ElTiquete.FechaRegistro.Day + "/" + ElTiquete.FechaRegistro.Month + "/" + ElTiquete.FechaRegistro.Year;
        //       String FechaSS = "FECHA CREACIÓN:  " + Fecha + " TIEMPO ESTIMADO: " + ElTiquete.TiempoEstimado + " HORAS";
        //       Paragraph clFechaAsignacion = new Paragraph(FechaSS, _standardFont);
        //       clFechaAsignacion.Alignment = Element.ALIGN_LEFT;
        //       doc.Add(clFechaAsignacion);

        //       //////////////////col Tecnico Asignacion
        //       String Tecnico = "TÉCNICO LÍDER: " + ElTecnico.Nombre + " " + ElTecnico.Apellidos;
        //       Paragraph clTecnico = new Paragraph(Tecnico, _standardFont);
        //       clTecnico.Alignment = Element.ALIGN_LEFT;
        //       doc.Add(clTecnico);

        //       ///////////////////// col       
        //       String Cliente = "CLIENTE: " + ElTiquete.NombreDeEmpresa;
        //       Paragraph clCliente = new Paragraph(Cliente, _standardFont);
        //       clCliente.Alignment = Element.ALIGN_LEFT;
        //       doc.Add(clCliente);


        //       ///////////////////// col       
        //       String Solicitante = "SOLICITANTE: " + ElTiquete.NombreDelCliente + " " + ElTiquete.ApellidoDelCliente + " TEL: " + ElTiquete.TelefonoEmpresa + " EMAIL: " + ElTiquete.CorreoElectronico;
        //       Paragraph clSolicitante = new Paragraph(Solicitante, _standardFont);
        //       clSolicitante.Alignment = Element.ALIGN_LEFT;
        //       doc.Add(clSolicitante);



        //       ///////////////////// col       
        //       String Direccion = "DIRECCIÓN: " + ElTiquete.LugarDeAtencion;
        //       Paragraph textDireccion = new Paragraph(Direccion, _standardFont);
        //       textDireccion.Alignment = Element.ALIGN_LEFT;
        //       doc.Add(textDireccion);
        //       doc.Add(txtVacioMas);

        //       String Detalle = "DETALLE: " + ElTiquete.Detalle;
        //       Paragraph txtDetalle = new Paragraph(Detalle, _standardFont);
        //       txtDetalle.Alignment = Element.ALIGN_LEFT;
        //       doc.Add(txtDetalle);
        //       doc.Add(Chunk.NEWLINE);

        //       ////Titulo Actividades a Realizar
        //       ///


        //       doc.Add(txtVacioMas);
        //       String TituloDetalle = "DETALLE DEL EQUIPO";
        //       Paragraph textTitulo = new Paragraph(TituloDetalle, _standardFontBold);
        //       textTitulo.Alignment = Element.ALIGN_CENTER;
        //       doc.Add(textTitulo);
        //       doc.Add(txtVacioMas);

        //       ////tabla detalle
        //       PdfPTable tblDetalleDelEquipo = new PdfPTable(5);
        //       tblDetalleDelEquipo.WidthPercentage = 100;

        //       // Configuramos el título de las columnas de la tabla

        //       //col Descripcion
        //       String descripcion = "DESCRIPCIÓN";
        //       PdfPCell cldescripcion = new PdfPCell(new Phrase(descripcion, _standardFont));
        //       cldescripcion.BorderWidth = 0;
        //       cldescripcion.BorderWidthBottom = 0.75f;

        //       //col articulo Serie
        //       String Serie = "SERIE";
        //       PdfPCell clSerie = new PdfPCell(new Phrase(Serie, _standardFont));
        //       clSerie.BorderWidth = 0;
        //       clSerie.BorderWidthBottom = 0.75f;

        //       //col articulo Serie
        //       String ActivoTitulo = "ACTIVO";
        //       PdfPCell clActivoTitulo = new PdfPCell(new Phrase(ActivoTitulo, _standardFont));
        //       clActivoTitulo.BorderWidth = 0;
        //       clActivoTitulo.BorderWidthBottom = 0.75f;

        //       //col articulo inventario
        //       String modelo = "MODELO";
        //       PdfPCell clModelo = new PdfPCell(new Phrase(modelo, _standardFont));
        //       clModelo.BorderWidth = 0;
        //       clModelo.BorderWidthBottom = 0.75f;

        //       //col articulo inventario
        //       String marca = "MARCA";
        //       PdfPCell clMarca = new PdfPCell(new Phrase(marca, _standardFont));
        //       clMarca.BorderWidth = 0;
        //       clMarca.BorderWidthBottom = 0.75f;

        //       //col Descripcion
        //       String descripcionValue = ElTiquete.DescripcionEquipo;
        //       PdfPCell cldescripcionValue = new PdfPCell(new Phrase(descripcionValue, _standardFont));
        //       cldescripcionValue.BorderWidth = 0;


        //       //col articulo Serie
        //       String SerieValue = ElTiquete.SerieDeEquipo;
        //       PdfPCell clSerieValue = new PdfPCell(new Phrase(SerieValue, _standardFont));
        //       clSerieValue.BorderWidth = 0;

        //       //col articulo Serie
        //       String ActivoValue = ElTiquete.NumeroDeActivo;
        //       PdfPCell clActivoValue = new PdfPCell(new Phrase(ActivoValue, _standardFont));
        //       clActivoValue.BorderWidth = 0;


        //       //col articulo inventario
        //       String modeloValue = ElTiquete.Modelo;
        //       PdfPCell clModeloValue = new PdfPCell(new Phrase(modeloValue, _standardFont));
        //       clModeloValue.BorderWidth = 0;


        //       //col articulo inventario
        //       String marcaValue = ElTiquete.Marca;
        //       PdfPCell clMarcaValue = new PdfPCell(new Phrase(marcaValue, _standardFont));
        //       clMarcaValue.BorderWidth = 0;


        //       tblDetalleDelEquipo.AddCell(cldescripcion);
        //       tblDetalleDelEquipo.AddCell(clSerie);
        //       tblDetalleDelEquipo.AddCell(clActivoTitulo);
        //       tblDetalleDelEquipo.AddCell(clModelo);
        //       tblDetalleDelEquipo.AddCell(clMarca);
        //       tblDetalleDelEquipo.AddCell(cldescripcionValue);
        //       tblDetalleDelEquipo.AddCell(clSerieValue);
        //       tblDetalleDelEquipo.AddCell(clActivoValue);
        //       tblDetalleDelEquipo.AddCell(clModeloValue);
        //       tblDetalleDelEquipo.AddCell(clMarcaValue);

        //       doc.Add(tblDetalleDelEquipo);

        //       ////Titulo Contacto
        //       ///
        //       doc.Add(Chunk.NEWLINE);


        //       String TituloActividades = "ACTIVIDADES REALIZADAS";
        //       Paragraph txtActividadess = new Paragraph(TituloActividades, _standardFontBold);
        //       txtActividadess.Alignment = Element.ALIGN_CENTER;
        //       doc.Add(txtActividadess);
        //       doc.Add(Chunk.NEWLINE);

        //       //////////////////col Tecnico Asignacion
        //       String Fechas = "                      FECHA: ------------------------------        HORA INICIO: ------------------------------           HORA FINAL: ------------------------------   ";
        //       Paragraph clFechas = new Paragraph(Fechas, _standardFont);
        //       clFechas.Alignment = Element.ALIGN_LEFT;
        //       doc.Add(clFechas);
        //       doc.Add(Chunk.NEWLINE);
        //       String Lineas = "-----------------------------------------------------------------------------" +
        //           "-----------------------------------------------------------------------------------------------------------------------------";
        //       Paragraph txtLineas = new Paragraph(Lineas, _standardFont);
        //       txtLineas.Alignment = Element.ALIGN_LEFT;
        //       doc.Add(txtLineas);
        //       doc.Add(Chunk.NEWLINE);

        //       doc.Add(txtLineas);
        //       doc.Add(Chunk.NEWLINE);

        //       doc.Add(txtLineas);
        //       doc.Add(Chunk.NEWLINE);

        //       doc.Add(txtLineas);
        //       doc.Add(Chunk.NEWLINE);

        //       doc.Add(txtLineas);
        //       doc.Add(Chunk.NEWLINE);


        //       String TituloKilometraje = "DATOS DE EQUIPOS REEMPLAZADOS";
        //       Paragraph txtKilometraje = new Paragraph(TituloKilometraje, _standardFontBold);
        //       txtKilometraje.Alignment = Element.ALIGN_CENTER;
        //       doc.Add(txtKilometraje);

        //       ///////////////////// col       
        //       String EspacioVacioTab = " ";
        //       Paragraph clEspacioVacioTab = new Paragraph(EspacioVacioTab, _standardFont);
        //       clEspacioVacioTab.Alignment = Element.ALIGN_LEFT;
        //       doc.Add(clEspacioVacioTab);
        //       ////tabla detalle
        //       PdfPTable tblEntradas = new PdfPTable(3);
        //       tblEntradas.WidthPercentage = 100;

        //       // Configuramos el título de las columnas de la tabla
        //       //col articulo inventario
        //       String DescripcionSaliente = "DESCRIPCIÓN SALIENTE";
        //       PdfPCell clDescripcion = new PdfPCell(new Phrase(DescripcionSaliente, _standardFont));


        //       //col Descripcion
        //       String NumeroDeSerie = "NÚMERO DE SERIE";
        //       PdfPCell clNumeroDeSerie = new PdfPCell(new Phrase(NumeroDeSerie, _standardFont));

        //       //col Descripcion
        //       String Activo = "ACTIVO";
        //       PdfPCell clActivo = new PdfPCell(new Phrase(Activo, _standardFont));

        //       //col articulo Serie
        //       String EspacioVacio = " ";
        //       PdfPCell clEspacioVacio = new PdfPCell(new Phrase(EspacioVacio, _standardFont));

        //       tblEntradas.AddCell(clDescripcion);
        //       tblEntradas.AddCell(clNumeroDeSerie);
        //       tblEntradas.AddCell(clActivo);
        //       tblEntradas.AddCell(clEspacioVacio);
        //       tblEntradas.AddCell(clEspacioVacio);
        //       tblEntradas.AddCell(clEspacioVacio);
        //       tblEntradas.AddCell(clEspacioVacio);
        //       tblEntradas.AddCell(clEspacioVacio);
        //       tblEntradas.AddCell(clEspacioVacio);
        //       tblEntradas.AddCell(clEspacioVacio);
        //       tblEntradas.AddCell(clEspacioVacio);
        //       tblEntradas.AddCell(clEspacioVacio);



        //       doc.Add(tblEntradas);
        //       doc.Add(clEspacioVacioTab);
        //       ////tabla detalle
        //       PdfPTable tblSalientes = new PdfPTable(3);
        //       tblSalientes.WidthPercentage = 100;

        //       // Configuramos el título de las columnas de la tabla
        //       //col articulo inventario
        //       String DescripcionEntrante = "DESCRIPCIÓN ENTRANTE";
        //       PdfPCell clDescripcionEntrante = new PdfPCell(new Phrase(DescripcionEntrante, _standardFont));


        //       //col Descripcion
        //       String NumeroDeSerieEntrante = "NÚMERO DE SERIE";
        //       PdfPCell clNumeroDeSerieEntrante = new PdfPCell(new Phrase(NumeroDeSerieEntrante, _standardFont));

        //       //col Descripcion
        //       String NumeroActivoEntrante = "ACTIVO";
        //       PdfPCell clNumeroActivo = new PdfPCell(new Phrase(NumeroActivoEntrante, _standardFont));

        //       tblSalientes.AddCell(clDescripcionEntrante);
        //       tblSalientes.AddCell(clNumeroDeSerieEntrante);
        //       tblSalientes.AddCell(clNumeroActivo);
        //       tblSalientes.AddCell(clEspacioVacio);
        //       tblSalientes.AddCell(clEspacioVacio);
        //       tblSalientes.AddCell(clEspacioVacio);
        //       tblSalientes.AddCell(clEspacioVacio);
        //       tblSalientes.AddCell(clEspacioVacio);
        //       tblSalientes.AddCell(clEspacioVacio);
        //       tblSalientes.AddCell(clEspacioVacio);
        //       tblSalientes.AddCell(clEspacioVacio);
        //       tblSalientes.AddCell(clEspacioVacio);


        //       doc.Add(tblSalientes);

        //       doc.Add(Chunk.NEWLINE);

        //       String Parrafo = "RECIBO CONFORME Y EN BUEN ESTADO DE FUNCIONAMIENTO EL TRABAJO REALIZADO Y ME COMPROMETO A PAGAR SU COSTO TOTAL";
        //       Paragraph txtParrafo = new Paragraph(Parrafo, _standardFontBoldDos);
        //       txtParrafo.Alignment = Element.ALIGN_LEFT;
        //       doc.Add(txtParrafo);
        //       doc.Add(Chunk.NEWLINE);

        //       // Tabla
        //       PdfPTable tblFinalDos = new PdfPTable(2);
        //       tblFinalDos.WidthPercentage = 100;

        //       //////////////////col Fecha Asignacion
        //       String Entregado = "ACEPTACIÓN DEL CLIENTE";
        //       PdfPCell clEntregado = new PdfPCell(new Phrase(Entregado, _standardFontBold));
        //       clEntregado.BorderWidth = 0;

        //       //////////////////col NumeroTiquete
        //       String CuadroDosVacio = "FIRMA DEL TÉCNICO";
        //       PdfPCell clDosVacio = new PdfPCell(new Phrase(CuadroDosVacio, _standardFontBold));
        //       clDosVacio.BorderWidth = 0;

        //       tblFinalDos.AddCell(clEntregado);
        //       tblFinalDos.AddCell(clDosVacio);

        //       doc.Add(tblFinalDos);
        //       doc.Add(Chunk.NEWLINE);

        //       PdfPTable tblFinalTres = new PdfPTable(2);
        //       tblFinalTres.WidthPercentage = 100;

        //       //////////////////col Fecha Asignacion
        //       String CuadroLineas = "NOMBRE:   ------------------------------------------------------";
        //       PdfPCell clLineasNombre = new PdfPCell(new Phrase(CuadroLineas, _standardFont));
        //       clLineasNombre.BorderWidth = 0;

        //       //////////////////col Fecha Asignacion
        //       String CuadroLineasFirma = "FIRMA:  ";
        //       PdfPCell clLineasFirma = new PdfPCell(new Phrase(CuadroLineasFirma, _standardFont));
        //       clLineasFirma.BorderWidth = 0;

        //       //////////////////col Fecha Asignacion
        //       String CuadroLineasCedula = "CÉDULA:    ------------------------------------------------------";
        //       PdfPCell clLineasCedula = new PdfPCell(new Phrase(CuadroLineasCedula, _standardFont));
        //       clLineasCedula.BorderWidth = 0;

        //       //////////////////col Fecha Asignacion
        //       String CuadroLineasFecha = "FECHA:      ------------------------------------------------------";
        //       PdfPCell clLineasFecha = new PdfPCell(new Phrase(CuadroLineasFecha, _standardFont));
        //       clLineasFecha.BorderWidth = 0;

        //       //////////////////col Fecha Asignacion
        //       String CuadroVacio = " ";
        //       PdfPCell clLineasVacio = new PdfPCell(new Phrase(CuadroVacio, _standardFont));
        //       clLineasVacio.BorderWidth = 0;

        //       tblFinalTres.AddCell(clLineasNombre);
        //       tblFinalTres.AddCell(clLineasNombre);
        //       tblFinalTres.AddCell(clLineasCedula);
        //       tblFinalTres.AddCell(clLineasCedula);
        //       tblFinalTres.AddCell(clLineasFecha);
        //       tblFinalTres.AddCell(clLineasFirma);
        //       tblFinalTres.AddCell(clLineasFirma);
        //       tblFinalTres.AddCell(clLineasVacio);


        //       doc.Add(tblFinalTres);
        //       doc.Add(Chunk.NEWLINE);

        //       doc.Close();
        //       writer.Close();

        //       ///////////EMAIL
        //       ///
        //       //String RutaDeAdjunto = @"D:\PruebaPDF\" + NombreDocumento;
        //       String RutaDeAdjunto = @"C:\Users\Administrador\Documents\DocumentoPDFTiquete\" + NombreDocumento;
        //       ElEmail.Asunto = "Boleta de informe de trabajo para el tiquete <" + IdTiquete + ">";
        //       ElEmail.Contenido = "Se adjunta boleta de informe de trabajo para la atención del tiquete número " + IdTiquete + ". Favor realizar la atención del mismo " +
        //           "durante el tiempo estimado, cualquier consulta comunicarse con los compañeros de la MESA DE SERVICIO o con la JEFATURA TÉCNICA." +
        //           " Este correo se autogenera por el sistema, favor no responder al mismo.";
        //       ElEmail.EmailAEnviar = Email;

        //       String Respuesta = ElCoordinadorDeCorreos.EnviarCorreoConAdjunto(ElEmail, RutaDeAdjunto);

        //       /////////////EMAIL

        //       //var ruta = Server.MapPath(@"D:\PruebaPDF\Prueba.pdf");
        //       //byte[] fileBytes = System.IO.File.ReadAllBytes(@"D:\PruebaPDF\"+NombreDocumento);
        //       byte[] fileBytes = System.IO.File.ReadAllBytes(@"C:\Users\Administrador\Documents\DocumentoPDFTiquete\" + NombreDocumento);
        //       string fileName = NombreDocumento;




        //       return File(fileBytes, "application/pdf", fileName);


        //   }*//

        public FileResult Pdf(int IdTiquete, String Email)
        {

            LogicaDeNegocios.CoordinadorDeCorreos ElCoordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeTecnicos CoordinadorDelTecnico = new LogicaDeNegocios.CoordinadorDeTecnicos();
            LogicaDeNegocios.CoordinadorDeObservaciones CoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
            LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntos = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();

            ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
            ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
            ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacion = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
            ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = new ProyectoMesaDeServicioV2.Models.Tecnico();
            List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> LasObservaciones = new List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico>();
            List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ListaDeAdjuntos = new List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion>();
            ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiquete(IdTiquete);
            int IdTecnico = 0;
            IdTecnico = CoordinadorDeAsignacion.ObtenerTecnicoLider(IdTiquete);
            ElTecnico = CoordinadorDelTecnico.ObtenerTecnico(IdTecnico);
            LaAsignacion = CoordinadorDeAsignacion.ObtenerAsignacion(IdTecnico, IdTiquete);
            LasObservaciones = CoordinadorDeObservaciones.ObtenerObservacionesPorTiquete(IdTiquete);
            String NombreDocumento = "BoletaTiquete-" + DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Year + "-" + ElTiquete.Id + ".pdf";
            Document doc = new Document(PageSize.LETTER);
            // Indicamos donde vamos a guardar el documento
            //PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(@"D:\PruebaPDF\" + NombreDocumento, FileMode.Create));
            //PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(@"C:\Users\Administrador\Documents\DocumentoPDFTiquete\" + NombreDocumento, FileMode.Create));
            PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(System.Configuration.ConfigurationManager.AppSettings["PDF_RUTA"] + NombreDocumento, FileMode.Create));
            // Le colocamos el título y el autor
            // **Nota: Esto no será visible en el documento
            doc.AddTitle("BOLETA DE TRABAJO");
            doc.AddCreator("CORPORACIÓN FONT");
            doc.Open();
            iTextSharp.text.Font _standardFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
            iTextSharp.text.Font _standardFontBold = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
            iTextSharp.text.Font _standardFontBoldDos = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
            iTextSharp.text.Font _standardFontTitulo = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
            // Escribimos el encabezamiento en el documento

            String VacioMas = " ";
            Paragraph txtVacioMas = new Paragraph(VacioMas, _standardFont);
            txtVacioMas.Alignment = Element.ALIGN_LEFT;

            Paragraph Titulo = new Paragraph("INFORME DE TRABAJO DEL TÉCNICO", _standardFontTitulo);
            Titulo.Alignment = Element.ALIGN_LEFT;
            doc.Add(Titulo);

            String NumeroTiquete = "N° TIQUETE: " + ElTiquete.Id + "   CONTRATO: " + ElTiquete.NumeroDeContrato;
            Paragraph NumeroTiqueteTitulo = new Paragraph(NumeroTiquete, _standardFontTitulo);
            NumeroTiqueteTitulo.Alignment = Element.ALIGN_LEFT;
            doc.Add(NumeroTiqueteTitulo);

            String CasoExterno = "Ref. Externa: " + ElTiquete.NumeroDeCaso;
            Paragraph NumeroCasoExterno = new Paragraph(CasoExterno);
            NumeroCasoExterno.Alignment = Element.ALIGN_LEFT;
            doc.Add(NumeroCasoExterno);
            doc.Add(Chunk.NEWLINE);

            // Creamos la imagen y le ajustamos el tamaño
            //iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(@"C:\inetpub\wwwroot\Prueba\Imagenes\Carousel\1280.png");
            //iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(@"C:\Users\daniel.valle\Source\Repos\Proyecto Corporación Font\ProyectoMesaDeServicioV2\ProyectoMesaDeServicioV2.UI\Imagenes\Carousel\1280.png");
            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(System.Configuration.ConfigurationManager.AppSettings["PDF_IMAGEN"]);

            imagen.BorderWidth = 0;
            imagen.Alignment = Element.ALIGN_RIGHT;
            float percentage = 0.0f;
            percentage = 80 / imagen.Width;
            imagen.ScalePercent(percentage * 100);

            // Cambia el tamaño de la imagen
            imagen.ScaleToFit(100, 100);
            // Se indica que la imagen debe almacenarse como fondo
            imagen.Alignment = iTextSharp.text.Image.UNDERLYING;
            // Coloca la imagen en una posición absoluta
            imagen.SetAbsolutePosition(470, 720);
            // Imprime la imagen como fondo de página
            doc.Add(imagen);

            ///////////////////// col       
            String Servicio = "SERVICIO: " + ElTiquete.TipoDePeticion;
            Paragraph clServicio = new Paragraph(Servicio, _standardFontBold);
            clServicio.Alignment = Element.ALIGN_LEFT;
            doc.Add(clServicio);

            //////////////////col Fecha Asignacion
            String Fecha = ElTiquete.FechaRegistro.Day + "/" + ElTiquete.FechaRegistro.Month + "/" + ElTiquete.FechaRegistro.Year;
            String FechaSS = "FECHA CREACIÓN:  " + Fecha + " TIEMPO ESTIMADO: " + ElTiquete.TiempoEstimado + " HORAS";
            Paragraph clFechaAsignacion = new Paragraph(FechaSS, _standardFont);
            clFechaAsignacion.Alignment = Element.ALIGN_LEFT;
            doc.Add(clFechaAsignacion);

            //////////////////col Tecnico Asignacion
            String Tecnico = "TÉCNICO LÍDER: " + ElTecnico.Nombre + " " + ElTecnico.Apellidos;
            Paragraph clTecnico = new Paragraph(Tecnico, _standardFont);
            clTecnico.Alignment = Element.ALIGN_LEFT;
            doc.Add(clTecnico);

            ///////////////////// col       
            String Cliente = "CLIENTE: " + ElTiquete.NombreDeEmpresa;
            Paragraph clCliente = new Paragraph(Cliente, _standardFont);
            clCliente.Alignment = Element.ALIGN_LEFT;
            doc.Add(clCliente);


            ///////////////////// col       
            String Solicitante = "SOLICITANTE: " + ElTiquete.NombreDelCliente + " " + ElTiquete.ApellidoDelCliente + " TEL: " + ElTiquete.TelefonoEmpresa + " EMAIL: " + ElTiquete.CorreoElectronico;
            Paragraph clSolicitante = new Paragraph(Solicitante, _standardFont);
            clSolicitante.Alignment = Element.ALIGN_LEFT;
            doc.Add(clSolicitante);



            ///////////////////// col       
            String Direccion = "DIRECCIÓN: " + ElTiquete.LugarDeAtencion;
            Paragraph textDireccion = new Paragraph(Direccion, _standardFont);
            textDireccion.Alignment = Element.ALIGN_LEFT;
            doc.Add(textDireccion);
            doc.Add(txtVacioMas);

            String Detalle = "DETALLE: " + ElTiquete.Detalle;
            Paragraph txtDetalle = new Paragraph(Detalle, _standardFont);
            txtDetalle.Alignment = Element.ALIGN_LEFT;
            doc.Add(txtDetalle);
            doc.Add(Chunk.NEWLINE);

            ////Titulo Actividades a Realizar
            ///


            doc.Add(txtVacioMas);
            String TituloDetalle = "DETALLE DEL EQUIPO";
            Paragraph textTitulo = new Paragraph(TituloDetalle, _standardFontBold);
            textTitulo.Alignment = Element.ALIGN_CENTER;
            doc.Add(textTitulo);
            doc.Add(txtVacioMas);

            ////tabla detalle
            PdfPTable tblDetalleDelEquipo = new PdfPTable(5);
            tblDetalleDelEquipo.WidthPercentage = 100;

            // Configuramos el título de las columnas de la tabla

            //col Descripcion
            String descripcion = "DESCRIPCIÓN";
            PdfPCell cldescripcion = new PdfPCell(new Phrase(descripcion, _standardFont));
            cldescripcion.BorderWidth = 0;
            cldescripcion.BorderWidthBottom = 0.75f;

            //col articulo Serie
            String Serie = "SERIE";
            PdfPCell clSerie = new PdfPCell(new Phrase(Serie, _standardFont));
            clSerie.BorderWidth = 0;
            clSerie.BorderWidthBottom = 0.75f;

            //col articulo Serie
            String ActivoTitulo = "ACTIVO";
            PdfPCell clActivoTitulo = new PdfPCell(new Phrase(ActivoTitulo, _standardFont));
            clActivoTitulo.BorderWidth = 0;
            clActivoTitulo.BorderWidthBottom = 0.75f;

            //col articulo inventario
            String modelo = "MODELO";
            PdfPCell clModelo = new PdfPCell(new Phrase(modelo, _standardFont));
            clModelo.BorderWidth = 0;
            clModelo.BorderWidthBottom = 0.75f;

            //col articulo inventario
            String marca = "MARCA";
            PdfPCell clMarca = new PdfPCell(new Phrase(marca, _standardFont));
            clMarca.BorderWidth = 0;
            clMarca.BorderWidthBottom = 0.75f;

            //col Descripcion
            String descripcionValue = ElTiquete.DescripcionEquipo;
            PdfPCell cldescripcionValue = new PdfPCell(new Phrase(descripcionValue, _standardFont));
            cldescripcionValue.BorderWidth = 0;


            //col articulo Serie
            String SerieValue = ElTiquete.SerieDeEquipo;
            PdfPCell clSerieValue = new PdfPCell(new Phrase(SerieValue, _standardFont));
            clSerieValue.BorderWidth = 0;

            //col articulo Serie
            String ActivoValue = ElTiquete.NumeroDeActivo;
            PdfPCell clActivoValue = new PdfPCell(new Phrase(ActivoValue, _standardFont));
            clActivoValue.BorderWidth = 0;


            //col articulo inventario
            String modeloValue = ElTiquete.Modelo;
            PdfPCell clModeloValue = new PdfPCell(new Phrase(modeloValue, _standardFont));
            clModeloValue.BorderWidth = 0;


            //col articulo inventario
            String marcaValue = ElTiquete.Marca;
            PdfPCell clMarcaValue = new PdfPCell(new Phrase(marcaValue, _standardFont));
            clMarcaValue.BorderWidth = 0;


            tblDetalleDelEquipo.AddCell(cldescripcion);
            tblDetalleDelEquipo.AddCell(clSerie);
            tblDetalleDelEquipo.AddCell(clActivoTitulo);
            tblDetalleDelEquipo.AddCell(clModelo);
            tblDetalleDelEquipo.AddCell(clMarca);
            tblDetalleDelEquipo.AddCell(cldescripcionValue);
            tblDetalleDelEquipo.AddCell(clSerieValue);
            tblDetalleDelEquipo.AddCell(clActivoValue);
            tblDetalleDelEquipo.AddCell(clModeloValue);
            tblDetalleDelEquipo.AddCell(clMarcaValue);

            doc.Add(tblDetalleDelEquipo);

            ////Titulo Contacto
            ///
            doc.Add(Chunk.NEWLINE);


            String TituloActividades = "ACTIVIDADES REALIZADAS";
            Paragraph txtActividadess = new Paragraph(TituloActividades, _standardFontBold);
            txtActividadess.Alignment = Element.ALIGN_CENTER;
            doc.Add(txtActividadess);
            doc.Add(Chunk.NEWLINE);

            if (LasObservaciones.Count > 0)
            {
                String NombreTecnico = "";



                foreach (var item in LasObservaciones)
                {

                    ProyectoMesaDeServicioV2.Models.Tecnico ElTecnicoObservacion = CoordinadorDelTecnico.ObtenerTecnico(item.IdTecnico);

                    if (NombreTecnico == ElTecnicoObservacion.Nombre + " " + ElTecnicoObservacion.Apellidos)
                    {
                        //String Fechas = "FECHA: " + item.FechaDeRegistro; // +   "       HORA INICIO:            HORA FINAL: ------------------------------   ";
                        //Paragraph clFechas = new Paragraph(Fechas, _standardFont);
                        //clFechas.Alignment = Element.ALIGN_LEFT;
                        //doc.Add(clFechas);
                        //doc.Add(Chunk.NEWLINE);

                        String Lineas = item.FechaDeRegistro + " - " + item.Observacion;
                        Paragraph txtLineas = new Paragraph(Lineas, _standardFont);
                        txtLineas.Alignment = Element.ALIGN_LEFT;
                        doc.Add(txtLineas);
                        doc.Add(Chunk.NEWLINE);
                    }
                    else
                    {
                        String NombreDelTecnico = "TÉCNICO: " + ElTecnicoObservacion.Nombre + " " + ElTecnicoObservacion.Apellidos;
                        Paragraph clNombreDelTecnico = new Paragraph(NombreDelTecnico, _standardFont);
                        clNombreDelTecnico.Alignment = Element.ALIGN_LEFT;
                        doc.Add(clNombreDelTecnico);
                        doc.Add(Chunk.NEWLINE);

                        //String Fechas = "FECHA: " + item.FechaDeRegistro; // +   "       HORA INICIO:            HORA FINAL: ------------------------------   ";
                        //Paragraph clFechas = new Paragraph(Fechas, _standardFont);
                        //clFechas.Alignment = Element.ALIGN_LEFT;
                        //doc.Add(clFechas);
                        //doc.Add(Chunk.NEWLINE);


                        String Lineas = item.FechaDeRegistro + " - " + item.Observacion;
                        Paragraph txtLineas = new Paragraph(Lineas, _standardFont);
                        txtLineas.Alignment = Element.ALIGN_LEFT;
                        doc.Add(txtLineas);
                        doc.Add(Chunk.NEWLINE);
                        NombreTecnico = ElTecnicoObservacion.Nombre + " " + ElTecnicoObservacion.Apellidos;
                    }

                }
            }
            else
            {

                //////////////////col Tecnico Asignacion
                String Fechas = "FECHA: ------------------------------        HORA INICIO: ------------------------------           HORA FINAL: ------------------------------   ";
                Paragraph clFechas = new Paragraph(Fechas, _standardFont);
                clFechas.Alignment = Element.ALIGN_LEFT;
                doc.Add(clFechas);
                doc.Add(Chunk.NEWLINE);
                String Lineas = "-----------------------------------------------------------------------------" +
                    "-----------------------------------------------------------------------------------------------------------------------------";
                Paragraph txtLineas = new Paragraph(Lineas, _standardFont);
                txtLineas.Alignment = Element.ALIGN_LEFT;
                doc.Add(txtLineas);
                doc.Add(Chunk.NEWLINE);

                doc.Add(txtLineas);
                doc.Add(Chunk.NEWLINE);

                doc.Add(txtLineas);
                doc.Add(Chunk.NEWLINE);

                doc.Add(txtLineas);
                doc.Add(Chunk.NEWLINE);

                doc.Add(txtLineas);
                doc.Add(Chunk.NEWLINE);
            }



            String TituloKilometraje = "DATOS DE EQUIPOS REEMPLAZADOS";
            Paragraph txtKilometraje = new Paragraph(TituloKilometraje, _standardFontBold);
            txtKilometraje.Alignment = Element.ALIGN_CENTER;
            doc.Add(txtKilometraje);

            ///////////////////// col       
            String EspacioVacioTab = " ";
            Paragraph clEspacioVacioTab = new Paragraph(EspacioVacioTab, _standardFont);
            clEspacioVacioTab.Alignment = Element.ALIGN_LEFT;
            doc.Add(clEspacioVacioTab);
            ////tabla detalle
            PdfPTable tblSalientes = new PdfPTable(4);
            tblSalientes.WidthPercentage = 100;

            String DescripcionTecnico = "TÉCNICO";
            PdfPCell clDescripcionTecnico = new PdfPCell(new Phrase(DescripcionTecnico, _standardFont));

            // Configuramos el título de las columnas de la tabla
            //col articulo inventario
            String DescripcionSaliente = "DESCRIPCIÓN SALIENTE";
            PdfPCell clDescripcion = new PdfPCell(new Phrase(DescripcionSaliente, _standardFont));


            //col Descripcion
            String NumeroDeSerie = "NÚMERO DE SERIE";
            PdfPCell clNumeroDeSerie = new PdfPCell(new Phrase(NumeroDeSerie, _standardFont));

            //col Descripcion
            String Activo = "ACTIVO";
            PdfPCell clActivo = new PdfPCell(new Phrase(Activo, _standardFont));

            //col articulo Serie
            String EspacioVacio = " ";
            PdfPCell clEspacioVacio = new PdfPCell(new Phrase(EspacioVacio, _standardFont));

            tblSalientes.AddCell(clDescripcionTecnico);
            tblSalientes.AddCell(clDescripcion);
            tblSalientes.AddCell(clNumeroDeSerie);
            tblSalientes.AddCell(clActivo);

            ListaDeAdjuntos = ElCoordinadorDeAdjuntos.DetalleEquiposSalientes(IdTiquete);
            String Adjunto = "";
            byte[] myByte = null;

            if (ListaDeAdjuntos.Count > 0)
            {

                foreach (var item in ListaDeAdjuntos)
                {
                    Adjunto = item.Adjunto;

                    myByte = Convert.FromBase64String(Adjunto);

                    String base64Decoded = System.Text.ASCIIEncoding.ASCII.GetString(myByte);
                    String[] Stringarray = base64Decoded.Split(' ');
                    List<String> LaLista = Stringarray.ToList();
                    String SerieDesc = "";
                    String ActivoDesc = "";
                    String EquipoDesc = "";
                    int Line = 0;

                    string cadenaLimpia1;
                    foreach (String linea in LaLista)
                    {
                        Line = linea.Count();
                        if (linea.Contains("\nSerie:"))
                        {
                            //if (Line==14)
                            //{
                            cadenaLimpia1 = linea;
                            ActivoDesc = cadenaLimpia1.Replace("\nSerie:", string.Empty);
                            //}
                        }
                        else if (linea.Contains("\nNombre:"))
                        {
                            cadenaLimpia1 = linea;
                            SerieDesc = cadenaLimpia1.Replace("\nNombre:", string.Empty);
                        }
                        else if (linea.Contains("\nIP:"))
                        {
                            cadenaLimpia1 = linea;
                            EquipoDesc = cadenaLimpia1.Replace("\nIP:", string.Empty);
                        }
                    }

                    Paragraph txtNombreTecnico = new Paragraph(item.NombreTecnico, _standardFont);
                    Paragraph txtEquipoDesc = new Paragraph(EquipoDesc, _standardFont);
                    Paragraph txtSerieDesc = new Paragraph(SerieDesc, _standardFont);
                    Paragraph txtActivoDesc = new Paragraph(ActivoDesc, _standardFont);
                    tblSalientes.AddCell(txtNombreTecnico);
                    tblSalientes.AddCell(txtEquipoDesc);
                    tblSalientes.AddCell(txtSerieDesc);
                    tblSalientes.AddCell(txtActivoDesc);


                }
            }

            else
            {

                tblSalientes.AddCell(clEspacioVacio);
                tblSalientes.AddCell(clEspacioVacio);
                tblSalientes.AddCell(clEspacioVacio);
                tblSalientes.AddCell(clEspacioVacio);
                tblSalientes.AddCell(clEspacioVacio);
                tblSalientes.AddCell(clEspacioVacio);
                tblSalientes.AddCell(clEspacioVacio);
                tblSalientes.AddCell(clEspacioVacio);
                tblSalientes.AddCell(clEspacioVacio);
                tblSalientes.AddCell(clEspacioVacio);
                tblSalientes.AddCell(clEspacioVacio);
                tblSalientes.AddCell(clEspacioVacio);

            }

            doc.Add(tblSalientes);
            doc.Add(clEspacioVacioTab);
            ////tabla detalle
            ///

            ///////////////////// TABLA ENTRANTES

            PdfPTable tblEntradas = new PdfPTable(4);
            tblEntradas.WidthPercentage = 100;


            // Configuramos el título de las columnas de la tabla
            //col articulo inventario
            String DescripcionEntrante = "DESCRIPCIÓN ENTRANTE";
            PdfPCell clDescripcionEntrante = new PdfPCell(new Phrase(DescripcionEntrante, _standardFont));


            //col Descripcion
            String NumeroDeSerieEntrante = "NÚMERO DE SERIE";
            PdfPCell clNumeroDeSerieEntrante = new PdfPCell(new Phrase(NumeroDeSerieEntrante, _standardFont));

            //col Descripcion
            String NumeroActivoEntrante = "ACTIVO";
            PdfPCell clNumeroActivo = new PdfPCell(new Phrase(NumeroActivoEntrante, _standardFont));

            ListaDeAdjuntos = ElCoordinadorDeAdjuntos.DetalleEquiposEntrante(IdTiquete);

            tblEntradas.AddCell(clDescripcionTecnico);
            tblEntradas.AddCell(clDescripcionEntrante);
            tblEntradas.AddCell(clNumeroDeSerieEntrante);
            tblEntradas.AddCell(clNumeroActivo);


            if (ListaDeAdjuntos.Count > 0)
            {

                foreach (var item in ListaDeAdjuntos)
                {
                    Adjunto = item.Adjunto;

                    myByte = Convert.FromBase64String(Adjunto);

                    String base64Decoded = System.Text.ASCIIEncoding.ASCII.GetString(myByte);
                    String[] Stringarray = base64Decoded.Split(' ');
                    List<String> LaLista = Stringarray.ToList();
                    String SerieDesc = "";
                    String ActivoDesc = "";
                    String EquipoDesc = "";
                    int Line = 0;

                    string cadenaLimpia1;
                    foreach (String linea in LaLista)
                    {
                        Line = linea.Count();
                        if (linea.Contains("\nSerie:"))
                        {
                            //if (Line==14)
                            //{
                            cadenaLimpia1 = linea;
                            ActivoDesc = cadenaLimpia1.Replace("\nSerie:", string.Empty);
                            //}
                        }
                        else if (linea.Contains("\nNombre:"))
                        {
                            cadenaLimpia1 = linea;
                            SerieDesc = cadenaLimpia1.Replace("\nNombre:", string.Empty);
                        }
                        else if (linea.Contains("\nIP:"))
                        {
                            cadenaLimpia1 = linea;
                            EquipoDesc = cadenaLimpia1.Replace("\nIP:", string.Empty);
                        }
                    }

                    Paragraph txtNombreTecnico = new Paragraph(item.NombreTecnico, _standardFont);
                    Paragraph txtEquipoDesc = new Paragraph(EquipoDesc, _standardFont);
                    Paragraph txtSerieDesc = new Paragraph(SerieDesc, _standardFont);
                    Paragraph txtActivoDesc = new Paragraph(ActivoDesc, _standardFont);
                    tblEntradas.AddCell(txtNombreTecnico);
                    tblEntradas.AddCell(txtEquipoDesc);
                    tblEntradas.AddCell(txtSerieDesc);
                    tblEntradas.AddCell(txtActivoDesc);


                }
            }

            else
            {

                tblEntradas.AddCell(clEspacioVacio);
                tblEntradas.AddCell(clEspacioVacio);
                tblEntradas.AddCell(clEspacioVacio);
                tblEntradas.AddCell(clEspacioVacio);
                tblEntradas.AddCell(clEspacioVacio);
                tblEntradas.AddCell(clEspacioVacio);
                tblEntradas.AddCell(clEspacioVacio);
                tblEntradas.AddCell(clEspacioVacio);
                tblEntradas.AddCell(clEspacioVacio);
                tblEntradas.AddCell(clEspacioVacio);
                tblEntradas.AddCell(clEspacioVacio);
                tblEntradas.AddCell(clEspacioVacio);

            }
            doc.Add(tblEntradas);

            doc.Add(Chunk.NEWLINE);

            String Parrafo = "RECIBO CONFORME Y EN BUEN ESTADO DE FUNCIONAMIENTO EL TRABAJO REALIZADO Y ME COMPROMETO A PAGAR SU COSTO TOTAL";
            Paragraph txtParrafo = new Paragraph(Parrafo, _standardFontBoldDos);
            txtParrafo.Alignment = Element.ALIGN_LEFT;
            doc.Add(txtParrafo);
            doc.Add(Chunk.NEWLINE);

            // Tabla
            PdfPTable tblFinalDos = new PdfPTable(2);
            tblFinalDos.WidthPercentage = 100;

            //////////////////col Fecha Asignacion
            String Entregado = "ACEPTACIÓN DEL CLIENTE";
            PdfPCell clEntregado = new PdfPCell(new Phrase(Entregado, _standardFontBold));
            clEntregado.BorderWidth = 0;

            //////////////////col NumeroTiquete
            String CuadroDosVacio = "FIRMA DEL TÉCNICO";
            PdfPCell clDosVacio = new PdfPCell(new Phrase(CuadroDosVacio, _standardFontBold));
            clDosVacio.BorderWidth = 0;

            tblFinalDos.AddCell(clEntregado);
            tblFinalDos.AddCell(clDosVacio);

            doc.Add(tblFinalDos);
            doc.Add(Chunk.NEWLINE);

            PdfPTable tblFinalTres = new PdfPTable(2);
            tblFinalTres.WidthPercentage = 100;

            //////////////////col Fecha Asignacion
            String CuadroLineas = "NOMBRE:   ------------------------------------------------------";
            PdfPCell clLineasNombre = new PdfPCell(new Phrase(CuadroLineas, _standardFont));
            clLineasNombre.BorderWidth = 0;

            //////////////////col Fecha Asignacion
            String CuadroLineasFirma = "FIRMA:  ";
            PdfPCell clLineasFirma = new PdfPCell(new Phrase(CuadroLineasFirma, _standardFont));
            clLineasFirma.BorderWidth = 0;

            //////////////////col Fecha Asignacion
            String CuadroLineasCedula = "CÉDULA:    ------------------------------------------------------";
            PdfPCell clLineasCedula = new PdfPCell(new Phrase(CuadroLineasCedula, _standardFont));
            clLineasCedula.BorderWidth = 0;

            //////////////////col Fecha Asignacion
            String CuadroLineasFecha = "FECHA:      ------------------------------------------------------";
            PdfPCell clLineasFecha = new PdfPCell(new Phrase(CuadroLineasFecha, _standardFont));
            clLineasFecha.BorderWidth = 0;

            //////////////////col Fecha Asignacion
            String CuadroVacio = " ";
            PdfPCell clLineasVacio = new PdfPCell(new Phrase(CuadroVacio, _standardFont));
            clLineasVacio.BorderWidth = 0;

            tblFinalTres.AddCell(clLineasNombre);
            tblFinalTres.AddCell(clLineasNombre);
            tblFinalTres.AddCell(clLineasCedula);
            tblFinalTres.AddCell(clLineasCedula);
            tblFinalTres.AddCell(clLineasFecha);
            tblFinalTres.AddCell(clLineasFirma);
            tblFinalTres.AddCell(clLineasFirma);
            tblFinalTres.AddCell(clLineasVacio);


            doc.Add(tblFinalTres);
            doc.Add(Chunk.NEWLINE);

            doc.Close();
            writer.Close();

            ///////////EMAIL
            ///
            String RutaDeAdjunto = System.Configuration.ConfigurationManager.AppSettings["PDF_RUTA"] + NombreDocumento;
            //String RutaDeAdjunto = @"D:\PruebaPDF\" + NombreDocumento;
            //String RutaDeAdjunto = @"C:\Users\Administrador\Documents\DocumentoPDFTiquete\" + NombreDocumento;
            ElEmail.Asunto = "Boleta de informe de trabajo para el tiquete <" + IdTiquete + ">";
            ElEmail.Contenido = "Se adjunta boleta de informe de trabajo para la atención del tiquete número " + IdTiquete + ". Favor realizar la atención del mismo " +
                "durante el tiempo estimado, cualquier consulta comunicarse con los compañeros de la MESA DE SERVICIO o con la JEFATURA TÉCNICA." +
                " Este correo se autogenera por el sistema, favor no responder al mismo.";
            ElEmail.EmailAEnviar = Email;

            String Respuesta = ElCoordinadorDeCorreos.EnviarCorreoConAdjunto(ElEmail, RutaDeAdjunto);

            /////////////EMAIL

            //var ruta = Server.MapPath(@"D:\PruebaPDF\Prueba.pdf");
            byte[] fileBytes = System.IO.File.ReadAllBytes(System.Configuration.ConfigurationManager.AppSettings["PDF_RUTA"] + NombreDocumento);
            //byte[] fileBytes = System.IO.File.ReadAllBytes(@"D:\PruebaPDF\"+NombreDocumento);
            //byte[] fileBytes = System.IO.File.ReadAllBytes(@"C:\Users\Administrador\Documents\DocumentoPDFTiquete\" + NombreDocumento);
            string fileName = NombreDocumento;




            return File(fileBytes, "application/pdf", fileName);


        }

        public ActionResult VerTodosLosTecnicosParaReAsignarFlujo(String CorreoElectronico, int IdTiquete)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacionAdministrativa = LaAutorizacion.EstaAutorizado(CorreoElectronico, 1);
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(CorreoElectronico, 2);
            Boolean AutorizacionTecnicoEnGuardia = LaAutorizacion.EstaAutorizado(CorreoElectronico, 12);

            if (CondicionDeAutorizacionAdministrativa == true || CondicionDeAutorizacionJefeTecnico == true || AutorizacionTecnicoEnGuardia == true)
            {
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeNegocios = new LogicaDeNegocios.CoordinadorDeTecnicos();
                List<ProyectoMesaDeServicioV2.Models.Tecnico> LaListaDeTecnicos = ElCoordinadorDeNegocios.ObtenerTecnicosNoAsignados(IdTiquete);
                ViewBag.IdTiquete = IdTiquete;
                ////////////////////////////////////////////////
                List<String> miListaDePapeles = new List<string>();
                miListaDePapeles.Add("LIDER");
                miListaDePapeles.Add("TECNICO");
                SelectList miListaDePapelesView = new SelectList(miListaDePapeles);
                ViewBag.miListaDePapelesView = miListaDePapelesView;
                return View(LaListaDeTecnicos);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");
            }
        }

        public ActionResult VerCalendarioDeTecnicosParaReAsignarFlujo(int IdTecnico, int IdTiquete)
        {
            String FechaActual = DateTime.Now.Date.ToString("yyyy-MM-dd");

            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
            var miLista = ElCoordinadorDeColas.ObtenerColas();
            SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
            ViewBag.miLista = miListaDeNombres;
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();

            List<Models.ModeloTiqueteAsignacion> LaListaConElModeloAMostrar = new List<ModeloTiqueteAsignacion>();
            Models.ModeloTiqueteAsignacion ElModelo = new ModeloTiqueteAsignacion();
            ElModelo.Id = IdTiquete;

            LaListaConElModeloAMostrar.Add(ElModelo);

            ViewBag.FechaActual = FechaActual;
            ViewBag.IdTecnico = IdTecnico;
            ViewBag.NombreTecnico = ElTecnico.Nombre + " " + ElTecnico.Apellidos;
            ViewBag.IdTiquete = IdTiquete;
            ////////////////////////////////////
            List<String> miListaDePapeles = new List<string>();
            miListaDePapeles.Add("TECNICO");
            miListaDePapeles.Add("LIDER");
            SelectList miListaDePapelesView = new SelectList(miListaDePapeles);
            ViewBag.miListaDePapelesView = miListaDePapelesView;
            /////////////////////////////
            return View(LaListaConElModeloAMostrar);


        }

        public ActionResult VerCalendarioDeTecnicosFlujo(int IdTecnico)
        {
            String FechaActual = DateTime.Now.Date.ToString("yyyy-MM-dd");

            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
            var miLista = ElCoordinadorDeColas.ObtenerColas();
            SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
            ViewBag.miLista = miListaDeNombres;
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesEnCola();
            List<Models.ModeloTiqueteAsignacion> LaListaConElModeloAMostrar = new List<ModeloTiqueteAsignacion>();

            foreach (var itemTiquete in LaListaDeTiquetes)
            {
                Models.ModeloTiqueteAsignacion ElModeloDeTiquete = new ModeloTiqueteAsignacion();
                ElModeloDeTiquete.Id = itemTiquete.Id;
                ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa;
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
            }
            ViewBag.FechaActual = FechaActual;
            ViewBag.IdTecnico = IdTecnico;
            ViewBag.NombreTecnico = ElTecnico.Nombre + " " + ElTecnico.Apellidos;
            return View(LaListaConElModeloAMostrar);


        }

    }
}
