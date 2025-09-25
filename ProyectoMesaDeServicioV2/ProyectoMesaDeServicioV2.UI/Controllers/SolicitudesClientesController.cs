using ProyectoMesaDeServicioV2.Models;
using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class SolicitudesClientesController : Controller
    {
        // GET: SolicitudesClientes
        // public String ClienteEmpresa=""; 
        public ActionResult Index(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            LogicaDeNegocios.CoordinadorDeInventarioSICOI ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioSICOI();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);
            ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelInventario InventarioHistorial = ElCoordinador.ObtenerUltimaEntradaUsuario(ElUsuario.ID);

            if (InventarioHistorial.ValorActual == null)
            {

                ViewBag.TipoEntrada = "SALIENTE";
                Session["Siga"] = InventarioHistorial.Siga;
            }
            else
            {
                if (InventarioHistorial.ValorActual == "EN CUSTODIA DEL ICE")
                {
                    ViewBag.TipoEntrada = "ENTRANTE";
                    Session["Siga"] = InventarioHistorial.Siga;
                }
                else if (InventarioHistorial.ValorActual.Contains("INSTALADO EN EL CLIENTE SIGA"))
                {
                    ViewBag.TipoEntrada = "SALIENTE";
                    Session["Siga"] = "";
                }
                else
                {
                    ViewBag.TipoEntrada = "SALIENTE";
                    Session["Siga"] = "";
                }
            }



            return View();
        }

        public ActionResult CrearSolicitud(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            ProyectoMesaDeServicioV2.Models.Solicitud_Preventa LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
            LogicaDeNegocios.CoordinadorDeServicios ElCoordinadorDeServicios = new LogicaDeNegocios.CoordinadorDeServicios();
            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            LogicaDeNegocios.CoordinadorDeInventarioSICOI ElCoordinadorDeInventarios = new LogicaDeNegocios.CoordinadorDeInventarioSICOI();
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeZonas CoordinadorDeZonas = new LogicaDeNegocios.CoordinadorDeZonas();

            var miListaDeTipoDePeticion = CoordinadorDeEstados.ObtenerEstadosTipoDePeticion();
            SelectList miListaDeTipoDePeticionView = new SelectList(miListaDeTipoDePeticion, "Nombre", "Nombre");
            ViewBag.miListaDeTipoDePeticionView = miListaDeTipoDePeticionView;


            var miListaDeLugaresDeAtencion = CoordinadorDeZonas.ObtenerLugarDeAtencion(1);
            SelectList miListaDeLugaresView = new SelectList(miListaDeLugaresDeAtencion, "Id", "SitioDeAtencion");
            ViewBag.miListaDeLugaresDeAtencion = miListaDeLugaresView;


            List<ProyectoMesaDeServicioV2.Models.Cola> miListaDeIncidentes = new List<ProyectoMesaDeServicioV2.Models.Cola>();
            miListaDeIncidentes.Add(new ProyectoMesaDeServicioV2.Models.Cola { Nombre = "COMPUTADORA", Id = 1 });
            miListaDeIncidentes.Add(new ProyectoMesaDeServicioV2.Models.Cola { Nombre = "UPS", Id = 2 });
            miListaDeIncidentes.Add(new ProyectoMesaDeServicioV2.Models.Cola { Nombre = "IMPRESORA LASER", Id = 3 });
            SelectList miListaDeIncidentesView = new SelectList(miListaDeIncidentes, "Id", "Nombre");
            ViewBag.miListaDeIncidentesView = miListaDeIncidentesView;

            ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);
            Session["ROL"] = ElUsuario.Rol;
            Session["USUARIO"] = ElUsuario.ID;
            //List<ProyectoMesaDeServicioV2.Models.Contrato> ContratosDeUsuario = new List<ProyectoMesaDeServicioV2.Models.Contrato>();
            //ContratosDeUsuario =  ElCoordinadorDeClientes.ObtenerContratosPorCliente(ElUsuario.ID);
            if (ElUsuario.Rol == 13)
            {

                var miListaDeContratos = ElCoordinadorDeClientes.ObtenerContratosPor_Cliente(ElUsuario.Rol);
                SelectList miListaDeContratosView = new SelectList(miListaDeContratos, "Numero", "Detalle");
                ViewBag.miListaDeContratos = miListaDeContratosView;

                //var miListaDeSeries1 = ElCoordinadorDeInventarios.ObtenerSeriesPorProyecto(ElUsuario.Rol);
                //SelectList miListaDeSeriesView1 = new SelectList(miListaDeSeries1, "Serie", "Serie");
                ////ViewBag.miListaDeSeries = 0;

            }
            else
            {
                var miListaDeContratos = ElCoordinadorDeClientes.ObtenerContratosPorCliente(ElUsuario.ID);
                SelectList miListaDeContratosView = new SelectList(miListaDeContratos, "Numero", "Detalle");
                ViewBag.miListaDeContratos = miListaDeContratosView;

                var miListaDeSeries = ElCoordinadorDeInventarios.ObtenerSeriesPorUsuario(ElUsuario.ID);
                SelectList miListaDeSeriesView = new SelectList(miListaDeSeries, "Serie", "Serie");
                ViewBag.miListaDeSeries = miListaDeSeriesView;
            }




            return View();
        }
        [HttpPost]
        public ActionResult CrearSolicitud(ProyectoMesaDeServicioV2.Models.Solicitud_Cliente LaNuevaSolicitud, String Sucursal)
        {
            try
            {
                // TODO: Add insert logic here
                LogicaDeNegocios.CoordinadorSolicitudCliente ElCoordinador = new LogicaDeNegocios.CoordinadorSolicitudCliente();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeZonas CoordinadorDeZonas = new LogicaDeNegocios.CoordinadorDeZonas();

                //if (Sucursal != "" && Sucursal != null)
                //{
                //    LaNuevaSolicitud.LugarDeAtencion = Sucursal;
                //}

                LaNuevaSolicitud.LugarDeAtencion = CoordinadorDeZonas.ObtenerLugarDeAtencionPorLineaConectividad(LaNuevaSolicitud.LineaConectividad);
                LaNuevaSolicitud.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();

                ElCoordinador.AgregarSolicitudCliente(LaNuevaSolicitud);

                int Solicitud = ElCoordinador.ObtenerUltimaSolicitudInsertada(LaNuevaSolicitud.CorreoElectronico);

                /////////////////////// Historial del Tiquete

                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                ElHistorial.IdIObjeto = Solicitud;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = 1;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Crear;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Solicitudes_Clientes;
                ElHistorial.ValorActual = "Se crea solicitud del cliente: " + LaNuevaSolicitud.NombreDeEmpresa + "";
                ElHistorial.ValorAnterior = "Se crea solicitud del cliente: " + LaNuevaSolicitud.NombreDeEmpresa + "";
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                ///////////////////////////////////////

                ///////////////////SE AGREGA LA SOLICITUD A LAS SOLICITUDES GENERALES
                ProyectoMesaDeServicioV2.Models.SolicitudGeneral LaSolicitudGeneral = new ProyectoMesaDeServicioV2.Models.SolicitudGeneral();
                LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();

                LaSolicitudGeneral.NumeroDeSolicitud = Solicitud;
                LaSolicitudGeneral.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                LaSolicitudGeneral.Estado = 1;
                ElCoordinadorDeSolicitudes.AgregarSolicitudGeneralExterna(LaSolicitudGeneral);
                ////////////////////////////////////////////
                ///
                ///////////////////// ENVIO DE NOTIFICACIONES POR CORREO A MESA DE SERVICIO
                LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                ProyectoMesaDeServicioV2.Models.Email ElEmail = new Email();
                ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                ElEmail.Contenido = "Se ha creado una nueva solicitud de servicio, favor revisarla y proceder a la asignación respectiva."
                    + "<br/> Solicitud número: " + Solicitud
                    + "<br/> Número de contrato: " + LaNuevaSolicitud.NumeroDeContrato
                    + "<br/> Cliente: " + LaNuevaSolicitud.NombreDeEmpresa
                    + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                /////////////////////
                ///////////////////// ENVIO DE NOTIFICACIONES POR CORREO A CLIENTE
                ProyectoMesaDeServicioV2.Models.Email ElEmailCliente = new Email();
                ElEmailCliente.Asunto = "SOLICITUD DE SERVICIO-SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                ElEmailCliente.Contenido = "Estimado cliente"
                    + "<br/> Para la atención de su incidente, se ha generado la Orden de Trabajo #" + Solicitud + ", con la cual usted podrá hacer referencia a los procesos"
                    + "<br/> en los que se encuentra la atención de este con la Mesa de Servicios de Font Técnología."
                    + "<br/><br/> La Orden de trabajo se le asignará un técnico, el mismo le contactará lo más antes posible para la la resolución del incidente."
                    + "<br/><br/> Gracias por contactarnos."
                    + "<br/><br/> Saludos."
                    + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                ElEmailCliente.EmailAEnviar = LaNuevaSolicitud.CorreoElectronico;
                ElCordinadorDeCorreos.EnviarCorreo(ElEmailCliente);
                /////////////////////


                string NombreEmpresa = LaNuevaSolicitud.NombreDeEmpresa;
                return RedirectToAction("VerLasSolicitudesDelCliente", new { Empresa = NombreEmpresa, Contrato = Session["NUMEROCONTRARO"].ToString() });
            }
            catch
            {
                return View();
            }
        }

        public ActionResult VerLasSolicitudesDelCliente(String Empresa, String Contrato)
        {
            Session["ClienteEmpresa"] = Empresa;
            LogicaDeNegocios.CoordinadorSolicitudCliente ElCoordinador = new LogicaDeNegocios.CoordinadorSolicitudCliente();
            List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente> LaListaDeSolicitudes = ElCoordinador.ObtenerSolicitudesDeClientes(Empresa);
            return View(LaListaDeSolicitudes);



        }
        public ActionResult VerTodosLosTiquetes(String Empresa, String Contrato)
        {
            Session["ClienteEmpresa"] = Empresa;
            LogicaDeNegocios.CoordinadorSolicitudCliente ElCoordinador = new LogicaDeNegocios.CoordinadorSolicitudCliente();
            List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente> LaListaDeTiquetes = ElCoordinador.ObtenerTiquetesEdus(Contrato);

            return View(LaListaDeTiquetes);


        }

        [WebMethod]
        public JsonResult ConsultarClientePorContrato(String NumeroDeContrato, String NumeroDeSerie)
        {
            try
            {
                Session["NUMEROCONTRARO"] = NumeroDeContrato;

                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeContratos CoordinadorDeContratos = new LogicaDeNegocios.CoordinadorDeContratos();
                ProyectoMesaDeServicioV2.Models.Contrato ElContrato = new ProyectoMesaDeServicioV2.Models.Contrato();
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeClientes CoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeInventarioEquipos CoordinadorDeInventario = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
                ProyectoMesaDeServicioV2.Models.Cliente ElCliente = new ProyectoMesaDeServicioV2.Models.Cliente();
                Models.ModeloJSonCliente ElClienteAMostrar = new ModeloJSonCliente();
                ProyectoMesaDeServicioV2.Models.Contactos ElContacto = new ProyectoMesaDeServicioV2.Models.Contactos();
                ProyectoMesaDeServicioV2.Models.TelefonosDeClientes ElTelefono = new ProyectoMesaDeServicioV2.Models.TelefonosDeClientes();
                List<ProyectoMesaDeServicioV2.Models.Contactos> LaListaDeContactos = new List<ProyectoMesaDeServicioV2.Models.Contactos>();
                List<ProyectoMesaDeServicioV2.Models.TelefonosDeClientes> LaListaDeTelefonos = new List<ProyectoMesaDeServicioV2.Models.TelefonosDeClientes>();
                //if (NumeroDeSerie != "")
                //{
                //    String Clienteinventarios = CoordinadorDeInventario.ObtenerClientexSerie(NumeroDeSerie);
                //    ElCliente = CoordinadorDeClientes.ObtenerClientesPorNombre(Clienteinventarios);
                //    LaListaDeContactos = CoordinadorDeClientes.ObtenerContactosDeCliente(ElCliente.Id);
                //    LaListaDeTelefonos = CoordinadorDeClientes.ObtenerTelefonos(ElCliente.Id);

                //}
                //else
                //{
                ElContrato = CoordinadorDeContratos.Obtener_Contrato(NumeroDeContrato);
                ElCliente = CoordinadorDeClientes.ObtenerCliente(ElContrato.IdCliente);
                LaListaDeContactos = CoordinadorDeClientes.ObtenerContactosDeCliente(ElContrato.IdCliente);
                LaListaDeTelefonos = CoordinadorDeClientes.ObtenerTelefonos(ElContrato.IdCliente);

                //}


                //List<ProyectoMesaDeServicioV2.Models.Contactos> LaListaDeContactos = CoordinadorDeClientes.ObtenerContactosDeCliente(ElContrato.IdCliente);
                //List<ProyectoMesaDeServicioV2.Models.TelefonosDeClientes> LaListaDeTelefonos = CoordinadorDeClientes.ObtenerTelefonos(ElContrato.IdCliente);
                if (LaListaDeContactos.Count > 0)
                {
                    ElContacto = LaListaDeContactos.First();
                }
                if (LaListaDeTelefonos.Count > 0)
                {

                    ElTelefono = LaListaDeTelefonos.First();
                }


                ElClienteAMostrar.SLA = ElContrato.TiempoDeDuracion;
                ElClienteAMostrar.NombreDeEmpresa = ElCliente.Nombre;
                ElClienteAMostrar.Direccion = ElCliente.DireccionExacta;
                ElClienteAMostrar.Nombre = ElContacto.Nombre;
                ElClienteAMostrar.Apellidos = ElContacto.Apellidos;
                ElClienteAMostrar.TelefonoEmpresa = ElTelefono.Telefono;
                ElClienteAMostrar.Extension = ElTelefono.Extension;
                ElClienteAMostrar.Correo = ElContacto.Correo;
                ElClienteAMostrar.CodigoJDE = ElCliente.CodigoJDE;


                return Json(ElClienteAMostrar);
            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }

        [HttpPost]
        public JsonResult ConsultarSucursalCliente(String NumeroDeContrato)
        {
            //CARGAR LAS SUCURSALES
            LogicaDeNegocios.CoordinadorSolicitudCliente ElCoordinador = new LogicaDeNegocios.CoordinadorSolicitudCliente();
            List<ProyectoMesaDeServicioV2.Models.Sucursales> ListaSucursales = ElCoordinador.ObtenerSucursales(NumeroDeContrato);
            List<Models.ModeloSucursales> miListaMostrar = new List<Models.ModeloSucursales>();

            foreach (var item in ListaSucursales)
            {
                Models.ModeloSucursales LaSucursal = new Models.ModeloSucursales();
                LaSucursal.ID = item.ID;
                LaSucursal.FK_ID_CLIENTE = item.FK_ID_CLIENTE;
                LaSucursal.FK_ID_CONTRATO = item.FK_ID_CONTRATO;
                LaSucursal.SUCURSAL = item.SUCURSAL;
                miListaMostrar.Add(LaSucursal);
            }



            return Json(miListaMostrar, JsonRequestBehavior.AllowGet);
        }
        public ActionResult BuscarSolicitud(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            ProyectoMesaDeServicioV2.Models.Solicitud_Preventa LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
            LogicaDeNegocios.CoordinadorDeServicios ElCoordinadorDeServicios = new LogicaDeNegocios.CoordinadorDeServicios();
            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            LogicaDeNegocios.CoordinadorDeInventarioSICOI ElCoordinadorDeInventarios = new LogicaDeNegocios.CoordinadorDeInventarioSICOI();

            ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);
            if (ElUsuario.Rol == 13)
            {
                var miListaDeContratos = ElCoordinadorDeClientes.ObtenerContratosPor_Cliente(ElUsuario.Rol);
                SelectList miListaDeContratosView = new SelectList(miListaDeContratos, "Numero", "Detalle");
                ViewBag.miListaDeContratos = miListaDeContratosView;
            }
            else
            {
                var miListaDeContratos = ElCoordinadorDeClientes.ObtenerContratosPorCliente(ElUsuario.ID);
                SelectList miListaDeContratosView = new SelectList(miListaDeContratos, "Numero", "Detalle");
                ViewBag.miListaDeContratos = miListaDeContratosView;
            }



            return View();
        }
        [HttpPost]
        public ActionResult BuscarSolicitud(String NombreDeEmpresa, int NumeroDeContrato = 0)
        {
            Session["ClienteEmpresa"] = NombreDeEmpresa;
            if (NombreDeEmpresa != null || NombreDeEmpresa != "")
            {
                //VerLasSolicitudesDelCliente(NombreDeEmpresa);
                return RedirectToAction("VerLasSolicitudesDelCliente", new { Empresa = NombreDeEmpresa, Contrato = Session["NUMEROCONTRARO"].ToString() });
            }
            return View();
        }
        public ActionResult BuscarTiquetes(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            ProyectoMesaDeServicioV2.Models.Solicitud_Preventa LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
            LogicaDeNegocios.CoordinadorDeServicios ElCoordinadorDeServicios = new LogicaDeNegocios.CoordinadorDeServicios();
            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            LogicaDeNegocios.CoordinadorDeInventarioSICOI ElCoordinadorDeInventarios = new LogicaDeNegocios.CoordinadorDeInventarioSICOI();

            ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);
            if (ElUsuario.Rol == 13)
            {
                var miListaDeContratos = ElCoordinadorDeClientes.ObtenerContratosPor_Cliente(ElUsuario.Rol);
                SelectList miListaDeContratosView = new SelectList(miListaDeContratos, "Numero", "Detalle");
                ViewBag.miListaDeContratos = miListaDeContratosView;
            }
            else
            {
                var miListaDeContratos = ElCoordinadorDeClientes.ObtenerContratosPorCliente(ElUsuario.ID);
                SelectList miListaDeContratosView = new SelectList(miListaDeContratos, "Numero", "Detalle");
                ViewBag.miListaDeContratos = miListaDeContratosView;
            }



            return View();
        }
        [HttpPost]
        public ActionResult BuscarTiquetes(String NombreDeEmpresa, int NumeroDeContrato = 0)
        {
            Session["ClienteEmpresa"] = NombreDeEmpresa;
            if (NombreDeEmpresa != null || NombreDeEmpresa != "")
            {
                //VerLasSolicitudesDelCliente(NombreDeEmpresa);
                return RedirectToAction("VerTodosLosTiquetes", new { Empresa = NombreDeEmpresa, Contrato = Session["NUMEROCONTRARO"].ToString() });
            }
            return View();
        }
        public ActionResult ObtenerHistorialDeTiquetes(int id)
        {

            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinador = new LogicaDeNegocios.CoordinadorDeHistorias();
            List<ProyectoMesaDeServicioV2.Models.Historial.HistoricoVista> ElHistorialDeTiquetes = ElCoordinador.ObtenerHistorialDeTiquete(id);
            ViewBag.NumeroTiquete = id;
            return View(ElHistorialDeTiquetes);
        }

        public ActionResult Historial_Inventario(String Usuario)
        {

            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinador = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();

            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);
            List<ProyectoMesaDeServicioV2.Models.Historial.HistoricoVistaInventarios> ElHistorialDelInventario = ElCoordinador.ObtenerHistorialDeInventarios(ElUsuario.ID);

            return View(ElHistorialDelInventario);
        }
        [HttpGet]
        public PartialViewResult VerSolicitudesTiquetePorEstado(String Estado, String Contrato)
        {

            LogicaDeNegocios.CoordinadorSolicitudCliente ElCoordinador = new LogicaDeNegocios.CoordinadorSolicitudCliente();
            List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente> LaListaDeSolicitudes = ElCoordinador.VerSolicitudesTiquetePorEstado(Estado, Session["ClienteEmpresa"] as string);
          
           // return PartialView("_VerSolicitudesTiquetePorEstado", new {LaListaDeSolicitudes});
            return PartialView(LaListaDeSolicitudes);

        

        }
        [HttpGet]
        public PartialViewResult _VerTiquetesPorEstado(String Estado)

        {

            LogicaDeNegocios.CoordinadorSolicitudCliente ElCoordinador = new LogicaDeNegocios.CoordinadorSolicitudCliente();
              List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente> LaListaDeTiquetes = ElCoordinador.ObtenerTiquetesEstadoEdus(Session["NUMEROCONTRARO"].ToString(), Estado);
         
            return PartialView(LaListaDeTiquetes);


        }


        public JsonResult BuscarExisteSiga(String Siga)
        {
            LogicaDeNegocios.CoordinadorDeAdjuntosClientes ElCoordinador = new LogicaDeNegocios.CoordinadorDeAdjuntosClientes();

            List<ProyectoMesaDeServicioV2.Models.AdjuntosCliente> LaListaDeAdjuntos = ElCoordinador.BuscarExisteSiga(Siga);

            List<ProyectoMesaDeServicioV2.Models.AdjuntosCliente> LaListaConElModeloAMostrar = new List<ProyectoMesaDeServicioV2.Models.AdjuntosCliente>();

            foreach (var item in LaListaDeAdjuntos)
            {
                ProyectoMesaDeServicioV2.Models.AdjuntosCliente ElModelo = new ProyectoMesaDeServicioV2.Models.AdjuntosCliente();

                ElModelo.Siga = item.Siga;
                LaListaConElModeloAMostrar.Add(ElModelo);
            }


            return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);

        }

        public JsonResult BuscarAdjuntoTiquete(int IdTiquete)
        {
            LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntoObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();

            List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeAdjuntos = ElCoordinadorDeAdjuntoObservacion.ObtenerTiqueteAdjuntos(IdTiquete);

            List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaConElModeloAMostrar = new List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion>();




            foreach (var item in LaListaDeAdjuntos)
            {
                ProyectoMesaDeServicioV2.Models.AdjuntoObservacion ElModelo = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();

                ElModelo.idTiquete = item.idTiquete;
                LaListaConElModeloAMostrar.Add(ElModelo);

            }


            return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public PartialViewResult DescargarExcelHistorialInventario(DateTime FechaBuscada, String Usuario)
        {


            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinador = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();

            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);

            List<ProyectoMesaDeServicioV2.Models.Historial.HistoricoVistaInventarios> ElHistorial = ElCoordinador.DescargarExcelHistorialInventario(FechaBuscada, ElUsuario.ID);

            return PartialView("_HistoricoVistaInventarios", ElHistorial);


        }

        public JsonResult ObtenerDatosDeinventario(String Dato)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> Inventario = ElCoordinador.ObtenerDatosDeInventarioxSerie(Dato);
            List<Models.ModeloTiquete> LaListaDeInventarioAMostrar = new List<Models.ModeloTiquete>();


            foreach (var item in Inventario)
            {
                Models.ModeloTiquete ElInventario = new Models.ModeloTiquete();

                ElInventario.DescripcionDeEquipo = item.DescripcionEquipo;
                ElInventario.MarcaDeEquipo = item.Marca;
                ElInventario.ModeloDeEquipo = item.Modelo;
                ElInventario.ActivoDelEquipo = item.NumeroDeActivo;
                ElInventario.SerieDelEquipo = item.SerieDeEquipo;
                ElInventario.NombreDeEmpresa = item.NombreDeEmpresa; // --> Se elije este campo para nombre de equipo para no crear otro campo
                LaListaDeInventarioAMostrar.Add(ElInventario);
            }
            return Json(LaListaDeInventarioAMostrar, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult ConsultarSeries(String Contrato)
        {
            //CARGAR LOS SERIES
            LogicaDeNegocios.CoordinadorDeInventarioSICOI ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioSICOI();
            List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente> LaListaDeSeries = new List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente>();

            if (Session["ROL"].ToString() == "13")
            {
                LaListaDeSeries = ElCoordinador.ObtenerSeriesPorContrato(Contrato);

            }
            else
            {
                LaListaDeSeries = ElCoordinador.ObtenerSeriesPorUsuario(Convert.ToInt32(Session["USUARIO"]));
            }

            List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente> miListaMostrar = new List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente>();

            foreach (var item in LaListaDeSeries)
            {
                ProyectoMesaDeServicioV2.Models.Solicitud_Cliente LaSerie = new ProyectoMesaDeServicioV2.Models.Solicitud_Cliente();
                LaSerie.Serie = item.Serie;


                miListaMostrar.Add(LaSerie);
            }



            return Json(miListaMostrar, JsonRequestBehavior.AllowGet);

        }

        public ActionResult CrearSolicitud_EDUS(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            ProyectoMesaDeServicioV2.Models.Solicitud_Preventa LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
            LogicaDeNegocios.CoordinadorDeServicios ElCoordinadorDeServicios = new LogicaDeNegocios.CoordinadorDeServicios();
            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            LogicaDeNegocios.CoordinadorDeInventarioSICOI ElCoordinadorDeInventarios = new LogicaDeNegocios.CoordinadorDeInventarioSICOI();
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeZonas CoordinadorDeZonas = new LogicaDeNegocios.CoordinadorDeZonas();
            var miListaDeTipoDePeticion = CoordinadorDeEstados.ObtenerEstadosTipoDePeticion();
            SelectList miListaDeTipoDePeticionView = new SelectList(miListaDeTipoDePeticion, "Nombre", "Nombre");
            ViewBag.miListaDeTipoDePeticionView = miListaDeTipoDePeticionView;


            var miListaDeLugaresDeAtencion = CoordinadorDeZonas.ObtenerLugarDeAtencion(1);
            SelectList miListaDeLugaresView = new SelectList(miListaDeLugaresDeAtencion, "Id", "SitioDeAtencion");
            ViewBag.miListaDeLugaresDeAtencion = miListaDeLugaresView;

            ////////////////////////////////////////////////// Lista Para rellenar zonas de ebais
            //var miListaDeLugaresDeAtencionE = CoordinadorDeZonas.ObtenerLugarDeAtencion(2);
            //SelectList miListaDeLugaresEView = new SelectList(miListaDeLugaresDeAtencionE, "Id", "SitioDeAtencion");
            //ViewBag.miListaDeLugaresDeAtencionE = miListaDeLugaresEView;

            ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);
            Session["ROL"] = ElUsuario.Rol;
            Session["USUARIO"] = ElUsuario.ID;
            //List<ProyectoMesaDeServicioV2.Models.Contrato> ContratosDeUsuario = new List<ProyectoMesaDeServicioV2.Models.Contrato>();
            //ContratosDeUsuario =  ElCoordinadorDeClientes.ObtenerContratosPorCliente(ElUsuario.ID);
            if (ElUsuario.Rol == 13)
            {

                var miListaDeContratos = ElCoordinadorDeClientes.ObtenerContratosPor_Cliente(ElUsuario.Rol);
                SelectList miListaDeContratosView = new SelectList(miListaDeContratos, "Numero", "Detalle");
                ViewBag.miListaDeContratos = miListaDeContratosView;

                //var miListaDeSeries1 = ElCoordinadorDeInventarios.ObtenerSeriesPorProyecto(ElUsuario.Rol);
                //SelectList miListaDeSeriesView1 = new SelectList(miListaDeSeries1, "Serie", "Serie");
                ////ViewBag.miListaDeSeries = 0;

            }
            else
            {
                var miListaDeContratos = ElCoordinadorDeClientes.ObtenerContratosPorCliente(ElUsuario.ID);
                SelectList miListaDeContratosView = new SelectList(miListaDeContratos, "Numero", "Detalle");
                ViewBag.miListaDeContratos = miListaDeContratosView;

                var miListaDeSeries = ElCoordinadorDeInventarios.ObtenerSeriesPorUsuario(ElUsuario.ID);
                SelectList miListaDeSeriesView = new SelectList(miListaDeSeries, "Serie", "Serie");
                ViewBag.miListaDeSeries = miListaDeSeriesView;
            }




            return View();
        }
        [HttpPost]
        public ActionResult CrearSolicitud_EDUS(ProyectoMesaDeServicioV2.Models.Solicitud_Cliente LaNuevaSolicitud)
        {
            try
            {
                // TODO: Add insert logic here
                LogicaDeNegocios.CoordinadorSolicitudCliente ElCoordinador = new LogicaDeNegocios.CoordinadorSolicitudCliente();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();

                //ElCoordinadorDeUsuarios.ObtenerUsuarioPor(LaNuevaSolicitud.);

                LaNuevaSolicitud.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();

                ElCoordinador.AgregarSolicitudCliente_EDUS(LaNuevaSolicitud);

                int Solicitud = ElCoordinador.ObtenerUltimaSolicitudInsertada(LaNuevaSolicitud.CorreoElectronico);

                /////////////////////// Historial del Tiquete

                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                ElHistorial.IdIObjeto = Solicitud;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = 1;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Crear;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Solicitudes_Clientes;
                ElHistorial.ValorActual = "Se crea solicitud del cliente: " + LaNuevaSolicitud.NombreDeEmpresa + "";
                ElHistorial.ValorAnterior = "Se crea solicitud del cliente: " + LaNuevaSolicitud.NombreDeEmpresa + "";
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                ///////////////////////////////////////

                ///////////////////SE AGREGA LA SOLICITUD A LAS SOLICITUDES GENERALES
                ProyectoMesaDeServicioV2.Models.SolicitudGeneral LaSolicitudGeneral = new ProyectoMesaDeServicioV2.Models.SolicitudGeneral();
                LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();

                LaSolicitudGeneral.NumeroDeSolicitud = Solicitud;
                LaSolicitudGeneral.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                LaSolicitudGeneral.Estado = 1;
                ElCoordinadorDeSolicitudes.AgregarSolicitudGeneralExterna(LaSolicitudGeneral);
                ////////////////////////////////////////////
                ///
                ///////////////////// ENVIO DE NOTIFICACIONES POR CORREO A MESA DE SERVICIO
                LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                ProyectoMesaDeServicioV2.Models.Email ElEmail = new Email();
                ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                ElEmail.Contenido = "Se ha creado una nueva solicitud de servicio, favor revisarla y proceder a la asignación respectiva."
                    + "<br/> Solicitud número: " + Solicitud
                    + "<br/> Número de contrato: " + LaNuevaSolicitud.NumeroDeContrato
                    + "<br/> Cliente: " + LaNuevaSolicitud.NombreDeEmpresa
                    + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                /////////////////////
                ///////////////////// ENVIO DE NOTIFICACIONES POR CORREO A CLIENTE
                ProyectoMesaDeServicioV2.Models.Email ElEmailCliente = new Email();
                ElEmailCliente.Asunto = "SOLICITUD DE SERVICIO-SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                ElEmailCliente.Contenido = "Estimado cliente"
                    + "<br/> Para la atención de su incidente, se ha generado la Orden de Trabajo #" + Solicitud + ", con la cual usted podrá hacer referencia a los procesos"
                    + "<br/> en los que se encuentra la atención de este con la Mesa de Servicios de Font Técnología."
                    + "<br/><br/> La Orden de trabajo se le asignará un técnico, el mismo le contactará lo más antes posible para la la resolución del incidente."
                    + "<br/><br/> Gracias por contactarnos."
                    + "<br/><br/> Saludos."
                    + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                ElEmailCliente.EmailAEnviar = LaNuevaSolicitud.CorreoElectronico;
                ElCordinadorDeCorreos.EnviarCorreo(ElEmailCliente);
                /////////////////////


                string NombreEmpresa = LaNuevaSolicitud.NombreDeEmpresa;
                return RedirectToAction("VerLasSolicitudesDelCliente", new { Empresa = NombreEmpresa, Contrato = Session["NUMEROCONTRARO"].ToString() });
            }
            catch
            {
                return View();
            }
        }

        [WebMethod]
        public JsonResult ConsultarLineaConectividad(int LugarDeAtencion = 0)
        {
            try
            {
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeZonas ElCoordinadorDeZonas = new LogicaDeNegocios.CoordinadorDeZonas();

                int LineaConectividad = 0;

                LineaConectividad = ElCoordinadorDeZonas.ObtenerLinea_ConectividadPorId(LugarDeAtencion);


                Models.ModeloTiquete Modelo = new Models.ModeloTiquete();
                Modelo.Linea_Conectividad = LineaConectividad;
                return Json(Modelo);
            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        public ActionResult PortalClientes()
        {
            return View();
        }
    }
}