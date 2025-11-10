 using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.Services;
using ProyectoMesaDeServicioV2.Models;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class PortalWebController : Controller
    {
        ////////////////////////////// SOLICITUDES CLIENTE EXTERNO
        public ActionResult ConsultarSolicitud(int id)
        {
            LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
            ProyectoMesaDeServicioV2.Models.Solicitud LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud();
            LaSolicitud = ElCoordinadorDeSolicitudes.ObtenerSolicitud(id);
            return View(LaSolicitud);
        }

        //public ActionResult VerTodosLosTiquetesDelPortal()
        //{

 
        //        LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
        //        var miLista = ElCoordinadorDeColas.ObtenerColas();
        //        SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
        //        ViewBag.miLista = miListaDeNombres;

        //        LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
        //        LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();

        //        List<ProyectoMesaDeServicioV2.Models.Solicitud> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerTodasLasSolicitudesPortal();
        //        List<Models.ModeloTiquetePortal> LaListaConElModeloAMostrar = new List<ModeloTiquetePortal>();

        //        foreach (var itemSolicitud in LaListaDeSolicitudes)
        //        {
        //            Models.ModeloTiquetePortal ElModeloDeTiquete = new ModeloTiquetePortal();
        //            ElModeloDeTiquete.Id = itemSolicitud.Id;               
        //            ElModeloDeTiquete.Titulo = itemSolicitud.Titulo;
        //            ElModeloDeTiquete.FechaRegistro = itemSolicitud.FechaRegistro;
        //            ElModeloDeTiquete.FechaLimite = itemSolicitud.FechaLimite;
        //            ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemSolicitud.Estado);

        //            LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
        //        }
        //        return View(LaListaConElModeloAMostrar);
        //}

        public ActionResult VerTodosLasSolicitudesDelPortalCliente(String CorreoElectronico)
        {


            LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ProyectoMesaDeServicioV2.Models.UsuariosExternos ElUsuario = new ProyectoMesaDeServicioV2.Models.UsuariosExternos();
            ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuarioExterno(CorreoElectronico);

            List<ProyectoMesaDeServicioV2.Models.Solicitud> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerTodasLasSolicitudesDelCliente(ElUsuario.Id);
            List<Models.ModeloTiquetePortal> LaListaConElModeloAMostrar = new List<ModeloTiquetePortal>();
            foreach (var itemSolicitud in LaListaDeSolicitudes)
            {
                Models.ModeloTiquetePortal ElModeloDeTiquete = new ModeloTiquetePortal();
                ElModeloDeTiquete.Id = itemSolicitud.Id;
            //    ElModeloDeTiquete.NumeroDeTiquete = itemSolicitud.NumeroDeTiquete;
                ElModeloDeTiquete.NumeroDeCaso = itemSolicitud.NumeroDeCaso;
                ElModeloDeTiquete.Titulo = itemSolicitud.Titulo;
                ElModeloDeTiquete.FechaRegistro = itemSolicitud.FechaRegistro;
                ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosDeSolicitud(itemSolicitud.Estado);

                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
            }
            return View(LaListaConElModeloAMostrar);
        }

        public ActionResult VerTodosLasSolicitudesEnProceso(String CorreoElectronico)
        {


            LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ProyectoMesaDeServicioV2.Models.UsuariosExternos ElUsuario = new ProyectoMesaDeServicioV2.Models.UsuariosExternos();
            ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuarioExterno(CorreoElectronico);

            List<ProyectoMesaDeServicioV2.Models.Solicitud> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerSolicitudesEnProceso(ElUsuario.Id);
            List<Models.ModeloTiquetePortal> LaListaConElModeloAMostrar = new List<ModeloTiquetePortal>();
            foreach (var itemSolicitud in LaListaDeSolicitudes)
            {
                Models.ModeloTiquetePortal ElModeloDeTiquete = new ModeloTiquetePortal();
                ElModeloDeTiquete.Id = itemSolicitud.Id;
                ElModeloDeTiquete.NumeroDeTiquete = itemSolicitud.NumeroDeTiquete;
                ElModeloDeTiquete.NumeroDeCaso = itemSolicitud.NumeroDeCaso;
                ElModeloDeTiquete.Titulo = itemSolicitud.Titulo;
                ElModeloDeTiquete.FechaRegistro = itemSolicitud.FechaRegistro;
                ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosDeSolicitud(itemSolicitud.Estado);

                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
            }
            return View(LaListaConElModeloAMostrar);
        }

        public ActionResult VerTodosLasSolicitudesTerminadas(String CorreoElectronico)
        {


            LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ProyectoMesaDeServicioV2.Models.UsuariosExternos ElUsuario = new ProyectoMesaDeServicioV2.Models.UsuariosExternos();
            ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuarioExterno(CorreoElectronico);

            List<ProyectoMesaDeServicioV2.Models.Solicitud> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerSolicitudesTerminadas(ElUsuario.Id);
            List<Models.ModeloTiquetePortal> LaListaConElModeloAMostrar = new List<ModeloTiquetePortal>();
            foreach (var itemSolicitud in LaListaDeSolicitudes)
            {
                Models.ModeloTiquetePortal ElModeloDeTiquete = new ModeloTiquetePortal();
                ElModeloDeTiquete.Id = itemSolicitud.Id;
                ElModeloDeTiquete.NumeroDeTiquete = itemSolicitud.NumeroDeTiquete;
                ElModeloDeTiquete.NumeroDeCaso = itemSolicitud.NumeroDeCaso;
                ElModeloDeTiquete.Titulo = itemSolicitud.Titulo;
                ElModeloDeTiquete.FechaRegistro = itemSolicitud.FechaRegistro;
                ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosDeSolicitud(itemSolicitud.Estado);

                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
            }
            return View(LaListaConElModeloAMostrar);
        }

        public ActionResult VerDetallesDeSolicitud(int id, String CorreoElectronico)
        {


            LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ProyectoMesaDeServicioV2.Models.UsuariosExternos ElUsuario = new ProyectoMesaDeServicioV2.Models.UsuariosExternos();
            ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuarioExterno(CorreoElectronico);

            List<ProyectoMesaDeServicioV2.Models.Solicitud> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerTodasLasSolicitudesDelCliente(ElUsuario.Id);
            List<Models.ModeloTiquetePortal> LaListaConElModeloAMostrar = new List<ModeloTiquetePortal>();
            foreach (var itemSolicitud in LaListaDeSolicitudes)
            {
                Models.ModeloTiquetePortal ElModeloDeTiquete = new ModeloTiquetePortal();
                ElModeloDeTiquete.Id = itemSolicitud.Id;
                ElModeloDeTiquete.NumeroDeCaso = itemSolicitud.NumeroDeCaso;
                ElModeloDeTiquete.Titulo = itemSolicitud.Titulo;
                ElModeloDeTiquete.FechaRegistro = itemSolicitud.FechaRegistro;
                ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosDeSolicitud(itemSolicitud.Estado);

                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
            }
            return View(LaListaConElModeloAMostrar);
        }

        public ActionResult Crear(String CorreoElectronico)
        {
            ProyectoMesaDeServicioV2.Models.Solicitud LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud();
            LaSolicitud.CorreoElectronicoUsuario = CorreoElectronico;
            return View(LaSolicitud);
        }

        [HttpPost]
        public ActionResult Crear(ProyectoMesaDeServicioV2.Models.Solicitud ElNuevoTiquetePortal)
        {
            try
            {

                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();

                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                ProyectoMesaDeServicioV2.Models.HistorialDeTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.HistorialDeTiquete();

                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.UsuariosExternos ElUsuario = new ProyectoMesaDeServicioV2.Models.UsuariosExternos();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuarioExterno(ElNuevoTiquetePortal.CorreoElectronicoUsuario);
                String Correo = ElNuevoTiquetePortal.CorreoElectronicoUsuario;
                ElNuevoTiquetePortal.IdUsuario = ElUsuario.Id;
                ElNuevoTiquetePortal.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElNuevoTiquetePortal.FechaLimite = LaFuncion.ObtenerFechaDelServidor().AddDays(4);
               
                //////////////////////////
                ElCoordinadorDeSolicitudes.AgregarSolicitud(ElNuevoTiquetePortal);

                return RedirectToAction("VerTodosLasSolicitudesDelPortalCliente", new { CorreoElectronico = Correo });
            }
            catch (Exception Error)
            {
                return View();
            }
        }

        //////////////////////////////// SOLICITUDES CLIENTE INTERNO
        //public ActionResult CrearSolicitudClienteInterno(String CorreoElectronico)
        //{
        //    ProyectoMesaDeServicioV2.Models.Solicitud_Preventa LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();

        //   // LaSolicitud.CorreoElectronicoUsuario = CorreoElectronico;

        //    ///////preventas
        //    List <ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> preventas = new List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa>();
        //    preventas.Add(new Solicitud_Preventa { ValorPreventa = "1", TipoPreventa = "GOBIERNO"});
        //    preventas.Add(new Solicitud_Preventa { ValorPreventa = "2", TipoPreventa = "CORPORATIVO"});
        //    var miListaDeDepartamentos = preventas;

        //    SelectList miListaDeDepartamentosView = new SelectList(miListaDeDepartamentos, "ValorPreventa", "TipoPreventa");
        //    ViewBag.miListaDeDepartamentosView = miListaDeDepartamentosView;

        //    ///////servicios Licitacion
        //    List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> serviciosLicitacion = new List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa>();
        //    serviciosLicitacion.Add(new Solicitud_Preventa { Valor = "1", TipoServicio = "ESTUDIO DE MERCADO", IsChecked = false });
        //    serviciosLicitacion.Add(new Solicitud_Preventa { Valor = "2", TipoServicio = "VISITA A SITIO", IsChecked = false });
        //    serviciosLicitacion.Add(new Solicitud_Preventa { Valor = "3", TipoServicio = "MUESTRA", IsChecked = false });
        //    serviciosLicitacion.Add(new Solicitud_Preventa { Valor = "4", TipoServicio = "CONFIGURACIÓN", IsChecked = false });
        //    serviciosLicitacion.Add(new Solicitud_Preventa { Valor = "5", TipoServicio = "REUNIÓN CON CLIENTE", IsChecked = false });

        //    ProyectoMesaDeServicioV2.Models.Solicitud_Preventa listaDeLicitaciones = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();
        //    listaDeLicitaciones.Servicios = serviciosLicitacion;

        //    IEnumerable<Solicitud_Preventa> serviciosIE_1 = listaDeLicitaciones.Servicios.ToList();
        //    ViewBag.listaDeLicitaciones = serviciosIE_1;

        //    ///////servicios Corporativo
        //    List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> serviciosCorporativo = new List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa>();
        //    serviciosCorporativo.Add(new Solicitud_Preventa { Valor = "1", TipoServicio = "CONTACTO CON CLIENTE", IsChecked = false });
        //    serviciosCorporativo.Add(new Solicitud_Preventa { Valor = "2", TipoServicio = "APOYO LICITACIONES", IsChecked = false });
        //    serviciosCorporativo.Add(new Solicitud_Preventa { Valor = "3", TipoServicio = "CONFIGURACIÓN (DISEÑO/PRESUPUESTO)", IsChecked = false });
        //    serviciosCorporativo.Add(new Solicitud_Preventa { Valor = "4", TipoServicio = "INSTALACIÓN DEMO", IsChecked = false });
        //    serviciosCorporativo.Add(new Solicitud_Preventa { Valor = "5", TipoServicio = "PRUEBA DE CONCEPTO", IsChecked = false });

        //    ProyectoMesaDeServicioV2.Models.Solicitud_Preventa listaDeCorporativos = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();
        //    listaDeCorporativos.Servicios = serviciosCorporativo;

        //    IEnumerable<Solicitud_Preventa> serviciosIE_2 = listaDeCorporativos.Servicios.ToList();
        //    ViewBag.listaDeCorporativos = serviciosIE_2;

        //    ///////tecnologias de la preventa
        //    List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> tecnologias = new List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa>();
        //    tecnologias.Add(new Solicitud_Preventa { ValorTecnologia = "1", TipoTecnologia = "AUTOMATIZACIÓN", IsCheckTecnologia = false });
        //    tecnologias.Add(new Solicitud_Preventa { ValorTecnologia = "2", TipoTecnologia = "WWAN", IsCheckTecnologia = false });
        //    tecnologias.Add(new Solicitud_Preventa { ValorTecnologia = "3", TipoTecnologia = "WLAN", IsCheckTecnologia = false });
        //    tecnologias.Add(new Solicitud_Preventa { ValorTecnologia = "4", TipoTecnologia = "RFID", IsCheckTecnologia = false });
        //    tecnologias.Add(new Solicitud_Preventa { ValorTecnologia = "5", TipoTecnologia = "VOCOLLET", IsCheckTecnologia = false });
        //    tecnologias.Add(new Solicitud_Preventa { ValorTecnologia = "6", TipoTecnologia = "REDES", IsCheckTecnologia = false });
        //    tecnologias.Add(new Solicitud_Preventa { ValorTecnologia = "7", TipoTecnologia = "TELEFONÍA", IsCheckTecnologia = false });
        //    tecnologias.Add(new Solicitud_Preventa { ValorTecnologia = "8", TipoTecnologia = "VIDEO CONFERENCIA", IsCheckTecnologia = false });
        //    tecnologias.Add(new Solicitud_Preventa { ValorTecnologia = "9", TipoTecnologia = "SERVIDORES", IsCheckTecnologia = false });
        //    tecnologias.Add(new Solicitud_Preventa { ValorTecnologia = "10", TipoTecnologia = "CÓMPUTO E IMPRESIÓN", IsCheckTecnologia = false });

        //    ProyectoMesaDeServicioV2.Models.Solicitud_Preventa listaDeTecnologias = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();
        //    listaDeTecnologias.Tecnologias = tecnologias;

        //    IEnumerable<Solicitud_Preventa> serviciosIE_3 = listaDeTecnologias.Tecnologias.ToList();
        //    ViewBag.listaDeTecnologias = serviciosIE_3;

        //    ///////Consultores
        //    List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> listaconsultores = new List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa>();
        //    listaconsultores.Add(new Solicitud_Preventa { ValorConsultor = "1", NombreConsultor = "Alexis Cartín"});
        //    listaconsultores.Add(new Solicitud_Preventa { ValorConsultor = "2", NombreConsultor = "Jacqueline Villalobos" });
        //    listaconsultores.Add(new Solicitud_Preventa { ValorConsultor = "3", NombreConsultor = "Roger Vigot" });
        //    listaconsultores.Add(new Solicitud_Preventa { ValorConsultor = "4", NombreConsultor = "Almanzor González " });
        //    listaconsultores.Add(new Solicitud_Preventa { ValorConsultor = "5", NombreConsultor = "Rubén Guevara" });
        //    listaconsultores.Add(new Solicitud_Preventa { ValorConsultor = "5", NombreConsultor = "Cindy Fernández" });
        //    listaconsultores.Add(new Solicitud_Preventa { ValorConsultor = "5", NombreConsultor = "Fernán Font" });
        //    listaconsultores.Add(new Solicitud_Preventa { ValorConsultor = "5", NombreConsultor = "Fernando Arana" });

        //    var miListaDeConsultores = listaconsultores;

        //    SelectList miListaDeConsultoresView = new SelectList(miListaDeConsultores, "ValorConsultor", "NombreConsultor");
        //    ViewBag.miListaDeConsultoresView = miListaDeConsultoresView;


        //    return View();
        //}

        //public JsonResult CrearSolicitudClienteInternoPost(Models.ModeloSolicitudPreventaAgregar LaSolicitudPreventa)
        //{
        //    try
        //    {

        //        LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
        //        LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
        //        ProyectoMesaDeServicioV2.Models.Solicitud_Preventa LaNuevoSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();

        //        LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
        //        ProyectoMesaDeServicioV2.Models.UsuariosExternos ElUsuario = new ProyectoMesaDeServicioV2.Models.UsuariosExternos();

        //        ////////////////////////////////////////////////////
        //        LaNuevoSolicitud.NombreDeEmpresa = LaSolicitudPreventa.NombreDeEmpresa;//
        //        LaNuevoSolicitud.NombreDelCliente = LaSolicitudPreventa.NombreDelCliente;//
        //        LaNuevoSolicitud.ApellidoDelCliente = LaSolicitudPreventa.ApellidoDelCliente;//
        //        LaNuevoSolicitud.NumeroDeContrato = LaSolicitudPreventa.NumeroDeContrato;//
        //        LaNuevoSolicitud.NombreConsultor = LaSolicitudPreventa.NombreConsultor;
        //        LaNuevoSolicitud.CorreoElectronico = LaSolicitudPreventa.CorreoElectronico;//
        //        LaNuevoSolicitud.TelefonoEmpresa = LaSolicitudPreventa.TelefonoEmpresa;//
        //        LaNuevoSolicitud.ExtensionEmpresa = LaSolicitudPreventa.ExtensionEmpresa;//
        //        LaNuevoSolicitud.LugarDeAtencion = LaSolicitudPreventa.LugarDeAtencion;//
        //        LaNuevoSolicitud.Titulo = LaSolicitudPreventa.Titulo;//
        //        LaNuevoSolicitud.TipoPreventa = LaSolicitudPreventa.TipoPreventa;
        //        LaNuevoSolicitud.TipoServicio = LaSolicitudPreventa.TipoServicio;
        //        LaNuevoSolicitud.Detalle = LaSolicitudPreventa.Detalle;
        //        LaNuevoSolicitud.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();//
        //        LaNuevoSolicitud.FechaPlaneadaCliente = LaFuncion.ObtenerFechaDelServidor().AddDays(4);//
        //        LaNuevoSolicitud.NumeroDeProyecto = LaSolicitudPreventa.NumeroDeProyecto;//
        //        LaNuevoSolicitud.TipoTecnologia = LaSolicitudPreventa.TipoTecnologia;//
        //        LaNuevoSolicitud.NumeroDeCompra = LaSolicitudPreventa.NumCompra;//
        //        LaNuevoSolicitud.TipoPreventa = LaSolicitudPreventa.SolicitudComercial;//

        //        ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuarioExterno(LaSolicitudPreventa.CorreoElectronicoUsuario);
        //        LaNuevoSolicitud.IdUsuario = ElUsuario.Id;//


        //        /////////////////// dar formato a la fecha
        //        String FechaPlaneadaConElClienteSinFormato = LaSolicitudPreventa.FechaPlaneadaCliente;
        //        String Mes = FechaPlaneadaConElClienteSinFormato.Substring(0, 2) + "/";
        //        String Dia = FechaPlaneadaConElClienteSinFormato.Substring(3, 3);
        //        String DiaFormato = Dia.Replace("/", "");

        //        FechaPlaneadaConElClienteSinFormato = FechaPlaneadaConElClienteSinFormato.Remove(0, 2).Insert(0, DiaFormato);
        //        FechaPlaneadaConElClienteSinFormato = FechaPlaneadaConElClienteSinFormato.Remove(3, 3).Insert(3, Mes);
        //        String FechaPlaneadaConElCliente = FechaPlaneadaConElClienteSinFormato + ".00";

        //        LaNuevoSolicitud.FechaPlaneadaCliente = DateTime.Parse(FechaPlaneadaConElCliente);

        //        String FechaPlaneadaEnEmpresaSinFormato = LaSolicitudPreventa.FechaPlaneadaEmpresa;
        //        String Mes2 = FechaPlaneadaEnEmpresaSinFormato.Substring(0, 2) + "/";
        //        String Dia2 = FechaPlaneadaEnEmpresaSinFormato.Substring(3, 3);
        //        String DiaFormato2 = Dia.Replace("/", "");

        //        FechaPlaneadaEnEmpresaSinFormato = FechaPlaneadaEnEmpresaSinFormato.Remove(0, 2).Insert(0, DiaFormato);
        //        FechaPlaneadaEnEmpresaSinFormato = FechaPlaneadaEnEmpresaSinFormato.Remove(3, 3).Insert(3, Mes);
        //        String FechaPlaneadaEnEmpresa = FechaPlaneadaEnEmpresaSinFormato;

        //        LaNuevoSolicitud.FechaPlaneadaEmpresa = DateTime.Parse(FechaPlaneadaEnEmpresa);
        //        ////////////////////////////////////////////////////


        //        ElCoordinadorDeSolicitudes.AgregarSolicitudPreventa(LaNuevoSolicitud);


        //        /////////////////////// Historial del Tiquete
        //        LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
        //        ProyectoMesaDeServicioV2.Models.HistorialDeTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.HistorialDeTiquete();

    
        //        ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuarioExterno(LaSolicitudPreventa.CorreoElectronicoUsuario);
        //        String Correo = LaSolicitudPreventa.CorreoElectronicoUsuario;
        //        LaSolicitudPreventa.IdUsuario = ElUsuario.Id;
        //        LaSolicitudPreventa.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
        //        LaSolicitudPreventa.FechaLimite = LaFuncion.ObtenerFechaDelServidor().AddDays(4);
        //        //////////////////////////

        //        ///////////////////// CONSULTA DEL REGISTRO E INSERT SOLICITUD GENERAL

        //        String titulo= LaNuevoSolicitud.Titulo;
        //        int idUsuario=LaNuevoSolicitud.IdUsuario;
        //        String Detalles = LaNuevoSolicitud.Detalle;
        //        int Estado = LaNuevoSolicitud.Estado;

        //        ProyectoMesaDeServicioV2.Models.Solicitud_Preventa LaSolicitudBuscada = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();
        //        LaSolicitudBuscada = ElCoordinadorDeSolicitudes.ObtenerPreventaPorValores(titulo, idUsuario, Detalles);

        //        ProyectoMesaDeServicioV2.Models.SolicitudGeneral LaSolicitudGeneral = new ProyectoMesaDeServicioV2.Models.SolicitudGeneral();

        //        LaSolicitudGeneral.NumeroDeSolicitud = LaSolicitudBuscada.Id;
        //        LaSolicitudGeneral.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
        //        LaSolicitudGeneral.Estado = Estado;
        //        ElCoordinadorDeSolicitudes.AgregarSolicitudGeneral(LaSolicitudGeneral);


        //        /////////////////////

        //        return Json("Exito", JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception Error)
        //    {
        //        return Json(Error, JsonRequestBehavior.AllowGet);
        //    }

        //}

        //public ActionResult VerTodasLasSolicitudesDelClienteInterno(String CorreoElectronico)
        //{


        //    LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
        //    LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
        //    LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
        //    ProyectoMesaDeServicioV2.Models.UsuariosExternos ElUsuario = new ProyectoMesaDeServicioV2.Models.UsuariosExternos();
        //    ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuarioExterno(CorreoElectronico);

        //    List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerTodasLasSolicitudesDelClienteInterno(ElUsuario.Id);
        //    List<Models.ModeloSolicitudPreventaAgregar> LaListaConElModeloAMostrar = new List<ModeloSolicitudPreventaAgregar>();

        //    foreach (var itemSolicitud in LaListaDeSolicitudes)
        //    {
        //        Models.ModeloSolicitudPreventaAgregar ElModeloDePreventa = new ModeloSolicitudPreventaAgregar();
        //        ElModeloDePreventa.Id = itemSolicitud.Id;
        //        //    ElModeloDeTiquete.NumeroDeTiquete = itemSolicitud.NumeroDeTiquete;
        //        ElModeloDePreventa.Id = itemSolicitud.Id;
        //        ElModeloDePreventa.Titulo = itemSolicitud.Titulo;
        //        ElModeloDePreventa.NombreConsultor = itemSolicitud.NombreConsultor;
        //        ElModeloDePreventa.TipoPreventa = itemSolicitud.TipoPreventa;
        //        ElModeloDePreventa.TipoServicio = itemSolicitud.TipoServicio;
        //        ElModeloDePreventa.TipoTecnologia = itemSolicitud.TipoTecnologia;
        //        ElModeloDePreventa.FechaRegistro = itemSolicitud.FechaRegistro;
        //        ElModeloDePreventa.Estado = ElCoordinadorDeEstados.ObtenerEstadosDeSolicitud(itemSolicitud.Estado);

        //        LaListaConElModeloAMostrar.Add(ElModeloDePreventa);
        //    }
        //    return View(LaListaConElModeloAMostrar);
        //}

        //public ActionResult VerLasSolicitudesEnProcesoClienteInterno(String CorreoElectronico)
        //{


        //    LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
        //    LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
        //    LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
        //    ProyectoMesaDeServicioV2.Models.UsuariosExternos ElUsuario = new ProyectoMesaDeServicioV2.Models.UsuariosExternos();
        //    ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuarioExterno(CorreoElectronico);

        //    List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerSolicitudesEnProcesoClienteInterno(ElUsuario.Id);
        //    List<Models.ModeloSolicitudPreventaAgregar> LaListaConElModeloAMostrar = new List<ModeloSolicitudPreventaAgregar>();
        //    foreach (var itemSolicitud in LaListaDeSolicitudes)
        //    {
        //        Models.ModeloSolicitudPreventaAgregar ElModeloDePreventa = new ModeloSolicitudPreventaAgregar();
        //        ElModeloDePreventa.Id = itemSolicitud.Id;
        //        //ElModeloDePreventa.NumeroDeTiquete = itemSolicitud.NumeroDeTiquete;
        //        ElModeloDePreventa.NumeroDeProyecto = itemSolicitud.NumeroDeProyecto;
        //        ElModeloDePreventa.Titulo = itemSolicitud.Titulo;
        //        ElModeloDePreventa.NombreConsultor = itemSolicitud.NombreConsultor;
        //        ElModeloDePreventa.TipoPreventa = itemSolicitud.TipoPreventa;
        //        ElModeloDePreventa.TipoServicio = itemSolicitud.TipoServicio;
        //        ElModeloDePreventa.TipoTecnologia = itemSolicitud.TipoTecnologia;
        //        ElModeloDePreventa.FechaRegistro = itemSolicitud.FechaRegistro;
        //        ElModeloDePreventa.Estado = ElCoordinadorDeEstados.ObtenerEstadosDeSolicitud(itemSolicitud.Estado);

        //        LaListaConElModeloAMostrar.Add(ElModeloDePreventa);
        //    }
        //    return View(LaListaConElModeloAMostrar);
        //}

        //public ActionResult ConsultarDetallesSolicitudInterna(int id)
        //{
        //    LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
        //    ProyectoMesaDeServicioV2.Models.Solicitud_Preventa LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();
        //    LaSolicitud = ElCoordinadorDeSolicitudes.ObtenerDetallesSolicitudInterna(id);

        //    if (LaSolicitud.ApellidoDelCliente == "")
        //    {
        //        LaSolicitud.ApellidoDelCliente = "-";

        //    }
        //    if (LaSolicitud.NumeroDeProyecto == "")
        //    {
        //        LaSolicitud.NumeroDeProyecto = "-";

        //    }
        //    if (LaSolicitud.NumeroDeContrato == "")
        //    {

        //        LaSolicitud.NumeroDeContrato = "-";

        //    }
        //    if (LaSolicitud.CorreoElectronico == "")
        //    {

        //        LaSolicitud.CorreoElectronico = "-";

        //    }
        //    if (LaSolicitud.ExtensionEmpresa == "")
        //    {

        //        LaSolicitud.ExtensionEmpresa = "-";

        //    }
         
        //    if (LaSolicitud.TipoTecnologia == "")
        //    {

        //        LaSolicitud.TipoTecnologia = "-";

        //    }
        //    if (LaSolicitud.TipoServicio == "")
        //    {

        //        LaSolicitud.TipoServicio = "-";

        //    }
        //    if (LaSolicitud.NumeroDeCompra == "")
        //    {

        //        LaSolicitud.NumeroDeCompra = "-";

        //    }

        //    return View(LaSolicitud);
        //}


        public ActionResult Index(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacionAdministrativa = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 1);
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 0);

            if (CondicionDeAutorizacionAdministrativa == true || CondicionDeAutorizacionJefeTecnico == true)
            {
                return RedirectToAction("Dashboard", "Home", new { Usuario });
            }
            else if (Usuario.IDUSER == null)
            {
                return RedirectToAction("Login", "PortalWeb");

            }
            else {
                ViewBag.CorreoElectronicoCliente = Usuario.IDUSER;
                return View();
            }
               
        }

        //////////////////////////////////Opciones de Sesion
        [AllowAnonymous]
        public ActionResult RegistrarClienteExterno()
        {


            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public ActionResult RegistrarClienteExterno(ProyectoMesaDeServicioV2.Models.UsuariosExternos ElNuevoUsuario)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinador = new LogicaDeNegocios.CoordinadorDeUsuarios();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

                ElNuevoUsuario.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElNuevoUsuario.Rol = 9;
                ElNuevoUsuario.CodigoDeRegistro = "XX-YY-ZZ-123";
                String NombreDeUsuario = ElNuevoUsuario.Nombre;
                ElCoordinador.RegistrarUsuarioExterno(ElNuevoUsuario);
                FormsAuthentication.SetAuthCookie(ElNuevoUsuario.CorreoElectronico, false);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
        [AllowAnonymous]
        public ActionResult LogIn()
        {
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public ActionResult LogIn(Models.LogInUsuario ElUsuario)
        {
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            try
            {
                if (ModelState.IsValid)
                {
                    ProyectoMesaDeServicioV2.Models.UsuariosExternos ElusuarioExterno = ElCoordinadorDeUsuarios.ValidarUsuarioExterno(ElUsuario.CorreoElectronico, ElUsuario.Clave);
                    if (ElusuarioExterno.Rol == 9)
                    {
                        FormsAuthentication.SetAuthCookie(ElUsuario.CorreoElectronico, ElUsuario.Recuerdame);
                        String CorreoElectronico = ElUsuario.CorreoElectronico;
                        return RedirectToAction("Index", new { ElUsuario.CorreoElectronico});
                    }
                    else
                    {
                        ModelState.AddModelError("", "El correo o la clave son incorrectos!\nO no existe el usuario!");
                    }
                }
                return View(ElUsuario);
            }
            catch
            {
                return View();
            }
        }
        [AllowAnonymous]
        public ActionResult LogOut()
        {
            try
            {

                FormsAuthentication.SignOut();
                return RedirectToAction("Index");

            }
            catch
            {
                return View();
            }
        }

        ////////////////////////////////Contactenos

        [AllowAnonymous]
        public String Contactenos(ProyectoMesaDeServicioV2.Models.Contactenos Contactenos)
        {
   
            LogicaDeNegocios.CoordinadorDeContactenos ElCoordinador = new LogicaDeNegocios.CoordinadorDeContactenos();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            Contactenos.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
            ElCoordinador.Agregar(Contactenos);

            String Empresa = Contactenos.Empresa;
            String Nombre = Contactenos.Nombre;
            String Apellidos = Contactenos.Apellidos;
            String correo = Contactenos.CorreoElectronico;
            String telefono = Contactenos.Telefono;
            String ciudad = Contactenos.Ciudad;
            String mensaje = Contactenos.Mensaje;

            ///////////////////// ENVIO DE NOTIFICACIONES POR CORREO A MESA DE SERVICIO
            LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
            ProyectoMesaDeServicioV2.Models.Email ElEmail = new Email();
            ElEmail.Asunto = "FORMULARIO DE SOLICITUD CONTACTENOS";
            ElEmail.Contenido = "Se ha registrado un nuevo formulario de contáctenos con la siguiente información:"
                 + "<br/> "
                + "<br/> Empresa: " + Empresa
                + "<br/>Nombre Completo: " + Nombre + " " + Apellidos
                + "<br/> Correo: " + correo
                + "<br/> Número de teléfono: " + telefono
                + "<br/> Dirección: " + ciudad
                 + "<br/> "
                + "<br/> Detalle del mensaje: " + mensaje
                + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
            ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOCONTACTENOS"];
            ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
            //////////////////////////////////////////////////////////

            ModelState.AddModelError("", "Se ha registrado con éxito!\nPronto estaremos en contacto contigo!");
            return "Correcto";
          

        }


        ///////////////////////////// NOTAS EXTERNAS DE TIQUETES
        public ActionResult VerNotasClienteDelTiquete(int id)
        {
            LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes();
            List<ProyectoMesaDeServicioV2.Models.NotificacionTiquete> LaListaDeNotificaciones = ElCoordinadorDeNotificaciones.ObtenerNotasClienteTiquete(id);
            ViewBag.IdTiquete = id;
            return View(LaListaDeNotificaciones);
        }
        public ActionResult AgregarNotasDelTiquete(int Id)
        {
            ProyectoMesaDeServicioV2.Models.NotificacionTiquete LaNotificacion = new ProyectoMesaDeServicioV2.Models.NotificacionTiquete();
            LaNotificacion.IdTiquete = Id;

            return View(LaNotificacion);
        }

        [WebMethod]
        public JsonResult AgregarNotasCliente(String Detalle, int IdTiquete, String CorreoUsuario)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.NotificacionTiquete LaNotificacion = new ProyectoMesaDeServicioV2.Models.NotificacionTiquete();

                LaNotificacion.Detalle = Detalle;
                LaNotificacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                LaNotificacion.IdTiquete = IdTiquete;

                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.HistorialDeTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.HistorialDeTiquete();
                ProyectoMesaDeServicioV2.Models.UsuariosExternos ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuarioExterno(CorreoUsuario);

                String NombreUsuario = ElUsuario.Nombre;
                String ApellidoUsuario = ElUsuario.Apellidos;
                ElHistorial.NumeroDeTiquete = IdTiquete;
                ElHistorial.TipoDeAccion = "Cliente Interno Agrega Notificación";
                ElHistorial.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.NombreDelUsuario = ElUsuario.Nombre;
                ElHistorial.ApellidoDeuUsuario = ElUsuario.Apellidos;
                ElHistorial.Estado = 1;
                ElCoordinadorDeHistorial.Agregar(ElHistorial);
                ///////////////////////////////////////
                ///
                LaNotificacion.NombreUsuario = NombreUsuario;
                LaNotificacion.ApellidoUsuario = ApellidoUsuario;
                ElCoordinadorDeNotificaciones.AgregarNotasCliente(LaNotificacion);

                Models.NotaInternaJson LaNotificacionAMostrar = new NotaInternaJson();
                LaNotificacionAMostrar.NombreUsuario = LaNotificacion.NombreUsuario;
                LaNotificacionAMostrar.ApellidoUsuario = LaNotificacion.ApellidoUsuario;
                LaNotificacionAMostrar.FechaDeRegistro = LaNotificacion.FechaDeRegistro.ToString();
                LaNotificacionAMostrar.IdTiquete = LaNotificacion.IdTiquete;
                LaNotificacionAMostrar.Detalle = LaNotificacion.Detalle;
                return Json(LaNotificacionAMostrar);
            }
            catch (Exception Error)
            {
                ProyectoMesaDeServicioV2.Models.NotificacionTiquete LaNotificacion = new ProyectoMesaDeServicioV2.Models.NotificacionTiquete();
                LaNotificacion.Detalle = "error:" + Error;
                return Json(LaNotificacion);
            }
        }

    }
}
