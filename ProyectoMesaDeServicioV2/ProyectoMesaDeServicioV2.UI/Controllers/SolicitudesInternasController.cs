using ProyectoMesaDeServicioV2.Models;
using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services;
using System.Net.Mime;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class SolicitudesInternasController : Controller
    {
        public static bool showSuccessAlert = true;

        ////////////////////////////// SOLICITUDES CLIENTE INTERNO
        public ActionResult CrearSolicitudClienteInterno(String Email)
        {
            ProyectoMesaDeServicioV2.Models.Solicitud_Preventa LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            LogicaDeNegocios.CoordinadorDeServicios ElCoordinadorDeServicios = new LogicaDeNegocios.CoordinadorDeServicios();
            LogicaDeNegocios.CoordinadorDeZonas CoordinadorDeZonas = new LogicaDeNegocios.CoordinadorDeZonas();
            // LaSolicitud.CorreoElectronicoUsuario = Email;

            ////////////////////////////////////////////////
            ///

            //LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinador = new LogicaDeNegocios.CoordinadorDeUsuarios();
            //List<ProyectoSICOF.Models.Usuarios> LaListaDeUsuarios = ElCoordinador.ObtenerUsuarios();

            // List<ProyectoSICOF.Models.Roles> Roles = ElCoordinador.ObtenerRoles();
            //IEnumerable<ProyectoSICOF.Models.Roles> ListaDeRoles = Roles.ToList();


            // ViewBag.listaDeRoles = ListaDeRoles;

            ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            List<ProyectoMesaDeServicioV2.Models.Cola> miListaDeTipoDePeticion = new List<ProyectoMesaDeServicioV2.Models.Cola>();
            ProyectoMesaDeServicioV2.Models.Cola LaCola1 = new Cola();
            LaCola1.Id = 1;
            LaCola1.Nombre = "PREVENTA";
            ProyectoMesaDeServicioV2.Models.Cola LaCola2 = new Cola();
            LaCola2.Id = 2;
            LaCola2.Nombre = "IMPLEMENTACION";
 


            miListaDeTipoDePeticion.Add( new ProyectoMesaDeServicioV2.Models.Cola { Nombre = "PREVENTA", Id = 1});
            miListaDeTipoDePeticion.Add( new ProyectoMesaDeServicioV2.Models.Cola { Nombre = "IMPLEMENTACIÓN", Id = 2});
            miListaDeTipoDePeticion.Add( new ProyectoMesaDeServicioV2.Models.Cola { Nombre = "INCIDENTE", Id = 3});
            miListaDeTipoDePeticion.Add( new ProyectoMesaDeServicioV2.Models.Cola { Nombre = "CONSULTA", Id = 4});
            miListaDeTipoDePeticion.Add( new ProyectoMesaDeServicioV2.Models.Cola { Nombre = "INSTALACIÓN", Id = 5});
            miListaDeTipoDePeticion.Add( new ProyectoMesaDeServicioV2.Models.Cola { Nombre = "REPARACIÓN EN TALLER", Id = 6});
            miListaDeTipoDePeticion.Add( new ProyectoMesaDeServicioV2.Models.Cola { Nombre = "SOPORTE INTERNO", Id = 7});
            miListaDeTipoDePeticion.Add( new ProyectoMesaDeServicioV2.Models.Cola { Nombre = "PROYECTO", Id = 8});
            miListaDeTipoDePeticion.Add( new ProyectoMesaDeServicioV2.Models.Cola { Nombre = "SOLICITUD DE EQUIPOS", Id = 9});
            //miListaDeTipoDePeticion.Add(LaCola1);
            //miListaDeTipoDePeticion.Add(LaCola2);
   
            SelectList miListaDeTipoDePeticionView = new SelectList(miListaDeTipoDePeticion, "Id" , "Nombre");
            ViewBag.miListaDeTipoDePeticionView = miListaDeTipoDePeticionView;
            ////////////////////////////////////////////////
            ///////preventas
            List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> preventas = new List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa>();
            preventas.Add(new Solicitud_Preventa { ValorPreventa = "1", TipoPreventa = "GOBIERNO" });
            preventas.Add(new Solicitud_Preventa { ValorPreventa = "2", TipoPreventa = "CORPORATIVO" });
            var miListaDeDepartamentos = preventas;
            SelectList miListaDeDepartamentosView = new SelectList(miListaDeDepartamentos, "ValorPreventa", "TipoPreventa");
            ViewBag.miListaDeDepartamentosView = miListaDeDepartamentosView;

            ///////servicios Licitacion
            List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> serviciosLicitacion = new List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud>();
            serviciosLicitacion.Add(new TipoDeServicioSolicitud { Valor = 1, Nombre = "ESTUDIO DE MERCADO" });
            serviciosLicitacion.Add(new TipoDeServicioSolicitud { Valor = 2, Nombre = "VISITA A SITIO" });
            serviciosLicitacion.Add(new TipoDeServicioSolicitud { Valor = 3, Nombre = "MUESTRA" });
            serviciosLicitacion.Add(new TipoDeServicioSolicitud { Valor = 4, Nombre = "CONFIGURACIÓN" });
            serviciosLicitacion.Add(new TipoDeServicioSolicitud { Valor = 5, Nombre = "REUNIÓN CON CLIENTE" });

            IEnumerable<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> ServiciosDeLicitacion = serviciosLicitacion.ToList();
            ViewBag.listaDeLicitaciones = ServiciosDeLicitacion;

            ///////servicios Corporativo
            List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> serviciosCorporativo = new List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud>();
            serviciosCorporativo.Add(new TipoDeServicioSolicitud { Valor = 6,   Nombre = "CONTACTO CON CLIENTE" });
            serviciosCorporativo.Add(new TipoDeServicioSolicitud { Valor = 7,   Nombre = "APOYO LICITACIONES"});
            serviciosCorporativo.Add(new TipoDeServicioSolicitud { Valor = 8,   Nombre = "CONFIGURACIÓN (DISEÑO/PRESUPUESTO)" });
            serviciosCorporativo.Add(new TipoDeServicioSolicitud { Valor = 9,   Nombre = "INSTALACIÓN DEMO" });
            serviciosCorporativo.Add(new TipoDeServicioSolicitud { Valor = 10,  Nombre = "PRUEBA DE CONCEPTO" });

            IEnumerable<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> ServiciosDeCorporativo = serviciosCorporativo.ToList();
            ViewBag.listaDeCorporativos = ServiciosDeCorporativo;

            //ListaDeTecnologias.Add(new ColasAsociadasASolicitud { IdTecnologia = 1,  Nombre = "AUTOMATIZACIÓN" });
            //ListaDeTecnologias.Add(new ColasAsociadasASolicitud { IdTecnologia = 2,  Nombre = "WWAN" });
            //ListaDeTecnologias.Add(new ColasAsociadasASolicitud { IdTecnologia = 3,  Nombre = "WLAN" });
            //ListaDeTecnologias.Add(new ColasAsociadasASolicitud { IdTecnologia = 4,  Nombre = "VOCOLLET" });
            //ListaDeTecnologias.Add(new ColasAsociadasASolicitud { IdTecnologia = 5,  Nombre = "REDES"});
            //ListaDeTecnologias.Add(new ColasAsociadasASolicitud { IdTecnologia = 6,  Nombre = "TELEFONÍA" });
            //ListaDeTecnologias.Add(new ColasAsociadasASolicitud { IdTecnologia = 7,  Nombre = "VIDEO CONFERENCIA" });
            //ListaDeTecnologias.Add(new ColasAsociadasASolicitud { IdTecnologia = 8,  Nombre = "SERVIDORES" });
            //ListaDeTecnologias.Add(new ColasAsociadasASolicitud { IdTecnologia = 9, Nombre =  "CÓMPUTO E IMPRESIÓN" });
            ///////tecnologias de la preventa
            List<ProyectoMesaDeServicioV2.Models.ServicioParaSolicitudes> ListaDeTecnologias = ElCoordinadorDeServicios.ObtenerTodosLosServiciosParaSolicitudes();
            IEnumerable<ProyectoMesaDeServicioV2.Models.ServicioParaSolicitudes> LaListaDeTecnologias = ListaDeTecnologias.ToList();
            ViewBag.listaDeTecnologias = LaListaDeTecnologias;

            ///////Consultores
            List<ProyectoMesaDeServicioV2.Models.Usuarios> ListaDeConsultores = ElCoordinadorDeUsuarios.ObtenerUsuariosConsultoresActivos();
            SelectList miListaDeConsultoresView = new SelectList(ListaDeConsultores, "Id", "Nombre");
            ViewBag.miListaDeConsultoresView = miListaDeConsultoresView;

            ///////Tipo de Operacion
            List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> TipoOperacion = new List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud>();
            TipoOperacion.Add(new TipoDeServicioSolicitud { Valor = 1, Nombre = "PRÉSTAMO" });
            TipoOperacion.Add(new TipoDeServicioSolicitud { Valor = 2, Nombre = "DEMO" });
            IEnumerable<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> TipoDeOperacion = TipoOperacion.ToList();
            ViewBag.listaDeTipoDeOperacion = TipoDeOperacion;

            ///////Area
            List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> Areas = new List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud>();
            Areas.Add(new TipoDeServicioSolicitud { Valor = 1, Nombre = "TELEFONÍA Y REDES" });
            Areas.Add(new TipoDeServicioSolicitud { Valor = 2, Nombre = "AUTOMATIZACIÓN WWAN Y PPS" });
            Areas.Add(new TipoDeServicioSolicitud { Valor = 3, Nombre = "COMERCIAL" });
            Areas.Add(new TipoDeServicioSolicitud { Valor = 4, Nombre = "DESARROLLO Y SOFTWARE" });
            Areas.Add(new TipoDeServicioSolicitud { Valor = 6, Nombre = "EDUS" });
            Areas.Add(new TipoDeServicioSolicitud { Valor = 7, Nombre = "REDES WLAN" });
            Areas.Add(new TipoDeServicioSolicitud { Valor = 8, Nombre = "OTRAS" });
            var miListaDeAreas = Areas;
            SelectList miListaDeAreasView = new SelectList(miListaDeAreas, "Nombre", "Nombre");
            ViewBag.miListaDeAreasView = miListaDeAreasView;

            ///////Autoriza
            List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> Autoriza = new List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud>();
            Autoriza.Add(new TipoDeServicioSolicitud { Valor = 1, Nombre = "ALEX ROMÁN" });
            Autoriza.Add(new TipoDeServicioSolicitud { Valor = 2, Nombre = "VICTOR ROJAS" });
            Autoriza.Add(new TipoDeServicioSolicitud { Valor = 3, Nombre = "CINDY FERNÁNDEZ" });
            Autoriza.Add(new TipoDeServicioSolicitud { Valor = 4, Nombre = "FERNAN FONT" });
            IEnumerable<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> Autorizador = Autoriza.ToList();
            ViewBag.miListaDeAutorizaView = Autorizador;

            ///////Ubicacion
            List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> Ubicacion = new List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud>();
            Ubicacion.Add(new TipoDeServicioSolicitud { Valor = 1, Nombre = "BODEGA PRINCIPAL" });
            Ubicacion.Add(new TipoDeServicioSolicitud { Valor = 2, Nombre = "BODEGA TECNOLOGÍA" });
            IEnumerable<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> Ubicaciones = Ubicacion.ToList();
            ViewBag.miListaDeUbicacionesView = Ubicaciones;

            //////////////////////////////////////////////// Lista Para rellenar zonas de hospitales
            var miListaDeLugaresDeAtencion = CoordinadorDeZonas.ObtenerLugarDeAtencion(1);
            SelectList miListaDeLugaresView = new SelectList(miListaDeLugaresDeAtencion, "Id", "SitioDeAtencion");
            ViewBag.miListaDeLugaresDeAtencion = miListaDeLugaresView;

            //////////////////////////////////////////////// Lista Para rellenar zonas de ebais
            var miListaDeLugaresDeAtencionE = CoordinadorDeZonas.ObtenerLugarDeAtencion(2);
            SelectList miListaDeLugaresEView = new SelectList(miListaDeLugaresDeAtencionE, "Id", "SitioDeAtencion");
            ViewBag.miListaDeLugaresDeAtencionE = miListaDeLugaresEView;


            ViewBag.NumSolicitud = "";

            return View();
        }
        
        [WebMethod]
        public JsonResult CrearSolicitudClienteInternoPost(Models.ModeloSolicitudPreventaAgregar LaSolicitudPreventa)
        {
            try
            {
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
                ProyectoMesaDeServicioV2.Models.Solicitud_Preventa LaNuevaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();
                LogicaDeNegocios.CoordinadorDeConsecutivo ElCoordinadorDeConsecutivo = new LogicaDeNegocios.CoordinadorDeConsecutivo();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();

                DateTime FechaDeCreacion = LaFuncion.ObtenerFechaDelServidor();//;
                ////////////////////////////////////////////////////
                ///

                int ConsecutivoDeLaSolicitud = ElCoordinadorDeConsecutivo.ObtenerConsecutivo();
                while (ElCoordinadorDeSolicitudes.ObtenerusuarioDeLaSolicitud(ConsecutivoDeLaSolicitud) > 0)
                {
                    ConsecutivoDeLaSolicitud = ElCoordinadorDeConsecutivo.ObtenerConsecutivo();
                }
                LaNuevaSolicitud.Consecutivo = ConsecutivoDeLaSolicitud;
                LaNuevaSolicitud.NombreDeEmpresa = LaSolicitudPreventa.NombreDeEmpresa;//
                LaNuevaSolicitud.NombreDelCliente = LaSolicitudPreventa.NombreDelCliente;//
                LaNuevaSolicitud.ApellidoDelCliente = LaSolicitudPreventa.ApellidoDelCliente;//

                bool Resultado = false;

                if (LaSolicitudPreventa.NumeroDeContrato == null)
                {
                    LaNuevaSolicitud.NumeroDeContrato = "";
                }
                else
                {
                    LaNuevaSolicitud.NumeroDeContrato = LaSolicitudPreventa.NumeroDeContrato;//
                }


                LaNuevaSolicitud.IdConsultor = int.Parse(LaSolicitudPreventa.NombreConsultor);
                LaNuevaSolicitud.CorreoElectronico = LaSolicitudPreventa.CorreoElectronico;//
                LaNuevaSolicitud.TelefonoEmpresa = LaSolicitudPreventa.TelefonoEmpresa;//
                if (LaSolicitudPreventa.ExtensionEmpresa == null)
                {
                    LaNuevaSolicitud.ExtensionEmpresa = "";
                }
                else
                {
                    LaNuevaSolicitud.ExtensionEmpresa = LaSolicitudPreventa.ExtensionEmpresa;//
                }

                LaNuevaSolicitud.LugarDeAtencion = LaSolicitudPreventa.LugarDeAtencion;//
                LaNuevaSolicitud.Titulo = LaSolicitudPreventa.Titulo;//
                LaNuevaSolicitud.IdPeticion = int.Parse(LaSolicitudPreventa.NombrePeticion);
                if (LaSolicitudPreventa.NombrePreventa == null)
                {
                    LaSolicitudPreventa.NombrePreventa = "0";
                }
                LaNuevaSolicitud.IdPreventa = int.Parse(LaSolicitudPreventa.NombrePreventa);
                LaNuevaSolicitud.Detalle = LaSolicitudPreventa.Detalle;
                LaNuevaSolicitud.FechaRegistro = FechaDeCreacion;
                if (LaSolicitudPreventa.NumeroDeProyecto == null)
                {
                    LaNuevaSolicitud.NumeroDeProyecto = "";
                }
                else
                {
                    LaNuevaSolicitud.NumeroDeProyecto = LaSolicitudPreventa.NumeroDeProyecto;//
                }
                if (LaSolicitudPreventa.NumeroDeCompra == null)
                {
                    LaNuevaSolicitud.NumeroDeCompra = "";
                }
                else
                {
                    LaNuevaSolicitud.NumeroDeCompra = LaSolicitudPreventa.NumeroDeCompra;//
                }
                LaNuevaSolicitud.IdPreventa = int.Parse(LaSolicitudPreventa.NombrePreventa);//
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(LaSolicitudPreventa.CorreoElectronicoUsuario);
                LaNuevaSolicitud.IdUsuario = ElUsuario.ID;//
                if (LaNuevaSolicitud.IdUsuario == 0)
                {
                    LaNuevaSolicitud.IdUsuario = LaNuevaSolicitud.IdConsultor;
                }
                LaNuevaSolicitud.TipoPreventa = LaSolicitudPreventa.NombrePreventa;
                LaNuevaSolicitud.IdPeticion = int.Parse(LaSolicitudPreventa.NombrePeticion);
                /////////////////// dar formato a la fecha
                String FechaPlaneadaConElClienteSinFormato = LaSolicitudPreventa.FechaPlaneadaCliente;
                String Mes = FechaPlaneadaConElClienteSinFormato.Substring(0, 2) + "/";
                String Dia = FechaPlaneadaConElClienteSinFormato.Substring(3, 3);
                String DiaFormato = Dia.Replace("/", "");
                if (FechaPlaneadaConElClienteSinFormato != "Invalid date")//yo solo el primer if
                {
                    try
                    {
                        LaNuevaSolicitud.FechaPlaneadaCliente = Convert.ToDateTime(LaSolicitudPreventa.FechaPlaneadaCliente);

                    }
                    catch
                    {
                        FechaPlaneadaConElClienteSinFormato = FechaPlaneadaConElClienteSinFormato.Remove(0, 2).Insert(0, DiaFormato);
                        FechaPlaneadaConElClienteSinFormato = FechaPlaneadaConElClienteSinFormato.Remove(3, 3).Insert(3, Mes);
                        String FechaPlaneadaConElCliente = FechaPlaneadaConElClienteSinFormato + ".00";

                        LaNuevaSolicitud.FechaPlaneadaCliente = DateTime.Parse(FechaPlaneadaConElCliente);

                    }
                }
                else
                {
                    LaNuevaSolicitud.FechaPlaneadaCliente = Convert.ToDateTime("01-01-1990 00:00:00");
                }

                if (LaNuevaSolicitud.IdPeticion != 9)
                {
                    //////////////////////////// dar formato a fecha
                    String FechaPlaneadaEnEmpresaSinFormato = LaSolicitudPreventa.FechaPlaneadaEmpresa;
                    String Mes2 = FechaPlaneadaEnEmpresaSinFormato.Substring(0, 2) + "/";
                    String Dia2 = FechaPlaneadaEnEmpresaSinFormato.Substring(3, 3);
                    String DiaFormato2 = Dia2.Replace("/", "");

                    try
                    {

                       // LaNuevaSolicitud.FechaPlaneadaEmpresa = Convert.ToDateTime(LaSolicitudPreventa.FechaPlaneadaEmpresa);
                        LaNuevaSolicitud.FechaPlaneadaEmpresa = DateTime.Parse(Convert.ToDateTime(LaSolicitudPreventa.FechaPlaneadaEmpresa).ToString("MM/dd/yyyy HH:mm:ss"));
                    }
                    catch
                    {
                        FechaPlaneadaEnEmpresaSinFormato = FechaPlaneadaEnEmpresaSinFormato.Remove(0, 2).Insert(0, DiaFormato2);
                        FechaPlaneadaEnEmpresaSinFormato = FechaPlaneadaEnEmpresaSinFormato.Remove(3, 3).Insert(3, Mes2);
                        String FechaPlaneadaEnEmpresa = FechaPlaneadaEnEmpresaSinFormato;

                        LaNuevaSolicitud.FechaPlaneadaEmpresa = DateTime.Parse(FechaPlaneadaEnEmpresa);
                    }



                    //////////////////////// Lista de Servicios de Solicitudes
                    List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> ListaDeTipoDeServicio = new List<TipoDeServicioSolicitud>();
                    foreach (var item in LaSolicitudPreventa.ListaDeServicios)
                    {
                        ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud ElServicio = new TipoDeServicioSolicitud();
                        ElServicio.NumeroDeSolicitud = ConsecutivoDeLaSolicitud;
                        ElServicio.FechaDeRegistro = FechaDeCreacion;
                        ElServicio.Nombre = "";
                        ElServicio.Valor = int.Parse(item);
                        ElServicio.Estado = 1;
                        ListaDeTipoDeServicio.Add(ElServicio);
                    }
                    ////////////////////////// Lista de Colas de Solicitud

                    //String ColasPreventa = "";
                    List<ProyectoMesaDeServicioV2.Models.ColasAsociadasASolicitud> ListaDeTipoDeColas = new List<ColasAsociadasASolicitud>();
                    foreach (var item in LaSolicitudPreventa.ListaDeColas)
                    {
                        ProyectoMesaDeServicioV2.Models.ColasAsociadasASolicitud LaCola = new ColasAsociadasASolicitud();
                        LaCola.NumeroDeSolicitud = ConsecutivoDeLaSolicitud;
                        LaCola.NumeroDeSolicitud = ConsecutivoDeLaSolicitud;
                        LaCola.FechaDeRegistro = FechaDeCreacion;
                        LaCola.Nombre = "";
                        LaCola.IdTecnologia = int.Parse(item);
                        LaCola.Estado = 1;
                        ListaDeTipoDeColas.Add(LaCola);
                    }
                    
                    Resultado = ElCoordinadorDeSolicitudes.AgregarSolicitudPreventa(LaNuevaSolicitud);

                    if (Resultado)
                    {
                        ElCoordinadorDeSolicitudes.AgregarTipoColaAsociadaALaSolicitud(ListaDeTipoDeColas);
                        ElCoordinadorDeSolicitudes.AgregarTipoDeServicioDeSolicitud(ListaDeTipoDeServicio);
                    }
                }

                else
                {
                    LaNuevaSolicitud.FechaPlaneadaCliente = Convert.ToDateTime("01-01-1990 00:00:00");
                    LaNuevaSolicitud.FechaPlaneadaEmpresa = Convert.ToDateTime("01-01-1990 00:00:00");
                    Resultado = ElCoordinadorDeSolicitudes.AgregarSolicitudPreventa(LaNuevaSolicitud);
                }

                if (Resultado)
                {
                    /////////////////////// Historial del Tiquete
                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                    ElHistorial.IdIObjeto = LaNuevaSolicitud.Consecutivo;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Crear;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Solicitudes;
                    ElHistorial.ValorActual = "Crea solicitud";
                    ElHistorial.ValorAnterior = "Crea solcitud";
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
             

                ////// SE AGREGA OBSERVACION AUTOMÁTICA

                List<ProyectoMesaDeServicioV2.Models.ColasAsociadasASolicitud> LaListaDeColas = ElCoordinadorDeSolicitudes.ObtenerColaPorSolicitud(LaNuevaSolicitud.Consecutivo);
                List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> LaListaDeServicios = ElCoordinadorDeSolicitudes.ObtenerServicioPorSolicitud(LaNuevaSolicitud.Consecutivo);
                ///////////////////////////lista de colas
                List<String> Colas = new List<String>();
                foreach (var item in LaListaDeColas)
                {
                    Colas.Add(item.Nombre);
                }

                //////////////////////// lista de servicios
                List<String> Servicios = new List<String>();
                foreach (var item in LaListaDeServicios)
                {
                    Models.ModeloServicios ElServicio = new ModeloServicios();
                    if (item.Valor == 1)
                    {
                        ElServicio.Nombre = "ESTUDIO DE MERCADO";
                    }
                    if (item.Valor == 2)
                    {
                        ElServicio.Nombre = "VISITA A SITIO";
                    }
                    if (item.Valor == 3)
                    {
                        ElServicio.Nombre = "MUESTRA";
                    }
                    if (item.Valor == 4)
                    {
                        ElServicio.Nombre = "CONFIGURACIÓN";
                    }
                    if (item.Valor == 5)
                    {
                        ElServicio.Nombre = "REUNIÓN CON CLIENTE";
                    }
                    if (item.Valor == 6)
                    {
                        ElServicio.Nombre = "CONTACTO CON CLIENTE";
                    }
                    if (item.Valor == 7)
                    {
                        ElServicio.Nombre = "APOYO LICITACIONES";
                    }
                    if (item.Valor == 8)
                    {
                        ElServicio.Nombre = "CONFIGURACIÓN (DISEÑO/PRESUPUESTO)";
                    }
                    if (item.Valor == 9)
                    {
                        ElServicio.Nombre = "INSTALACIÓN DEMO";
                    }
                    if (item.Valor == 10)
                    {
                        ElServicio.Nombre = "CÓMPUTO E IMPRESIÓN";
                    }

                    Servicios.Add(ElServicio.Nombre);

                }

                var Colas_Observacion = String.Join(", ", Colas.ToArray());
                var Servicios_Observacion = String.Join(", ", Servicios.ToArray());
                Usuarios Consultor = ElCoordinadorDeUsuarios.ObtenerUsuarioPorID(LaNuevaSolicitud.IdConsultor);
                String Detalle = "Se agrega observación automática debido a una solicitud. Fecha Cliente:" + LaNuevaSolicitud.FechaPlaneadaCliente.ToString("dd/MM/yyyy") + ". Fecha Font: " +
                                  LaNuevaSolicitud.FechaPlaneadaEmpresa.ToString("dd/MM/yyyy") + ". Tecnologías: " + Colas_Observacion + ". Servicios: " + Servicios_Observacion + ". Solicitante: " + Consultor.Nombre + " " + Consultor.Apellidos + ".";
                AgregarObservacion_Automatica(Detalle, LaNuevaSolicitud.Consecutivo, LaSolicitudPreventa.CorreoElectronicoUsuario);

                ///////////////////// CONSULTA DEL REGISTRO E INSERT SOLICITUD GENERAL

                String titulo = LaNuevaSolicitud.Titulo;
                int idUsuario = LaNuevaSolicitud.IdUsuario;
                String Detalles = LaNuevaSolicitud.Detalle;


                LaNuevaSolicitud.Activo = LaSolicitudPreventa.Activo;
                LaNuevaSolicitud.Serie = LaSolicitudPreventa.Serie;
                LaNuevaSolicitud.NumeroDeTiquete = Convert.ToInt32(LaSolicitudPreventa.NumeroDeTiquete);
                LaNuevaSolicitud.Tipo_Operacion = LaSolicitudPreventa.Tipo_Operacion;
                LaNuevaSolicitud.Autoriza = LaSolicitudPreventa.Autoriza;
                LaNuevaSolicitud.Ubicacion = LaSolicitudPreventa.Ubicacion;
                LaNuevaSolicitud.NumeroParte = LaSolicitudPreventa.NumeroParte;
                LaNuevaSolicitud.DescripcionEquipo = LaSolicitudPreventa.DescripcionEquipo;
                LaNuevaSolicitud.FechaDevolucion = LaSolicitudPreventa.FechaDevolucion;
                LaNuevaSolicitud.Area = LaSolicitudPreventa.Area;
                LaNuevaSolicitud.Cantidad = 0;


                ProyectoMesaDeServicioV2.Models.SolicitudGeneral LaSolicitudGeneral = new ProyectoMesaDeServicioV2.Models.SolicitudGeneral();

                LaSolicitudGeneral.NumeroDeSolicitud = ConsecutivoDeLaSolicitud;
                LaSolicitudGeneral.FechaRegistro = FechaDeCreacion;
                LaSolicitudGeneral.Estado = 1;
                ElCoordinadorDeSolicitudes.AgregarSolicitudGeneral(LaSolicitudGeneral);

                if (LaNuevaSolicitud.IdPeticion == 1 && LaNuevaSolicitud.FechaDevolucion != "Invalid date" && LaNuevaSolicitud.Autoriza != null)
                {
                    ElCoordinadorDeSolicitudes.Agregar_Datos_Solicitud_Equipo(LaNuevaSolicitud, ConsecutivoDeLaSolicitud);
                }

                if (LaNuevaSolicitud.IdPeticion == 9)
                {
                    ProyectoMesaDeServicioV2.Models.Tiquete ElNuevoTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                    LogicaDeNegocios.CoordinadorDeTiquetes CoordinadoDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                    LogicaDeNegocios.CoordinadorDeCorreos ElCoordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                    DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
                    String IdLugarDeAtencion = "";



                    //////////////// AGREGA DATOS DE EQUIPO DE LA SOLICITUD
                    ElCoordinadorDeSolicitudes.Agregar_Datos_Solicitud_Equipo(LaNuevaSolicitud, ConsecutivoDeLaSolicitud);


                    // REGISTRO DEL TIQUETE
                    ////////////////////////////////////////////////////
                    ElNuevoTiquete.NombreDeEmpresa = LaNuevaSolicitud.NombreDeEmpresa;
                    ElNuevoTiquete.NombreDelCliente = LaNuevaSolicitud.NombreDelCliente;
                    ElNuevoTiquete.ApellidoDelCliente = LaNuevaSolicitud.ApellidoDelCliente;
                    ElNuevoTiquete.NumeroDeContrato = LaNuevaSolicitud.NumeroDeContrato;
                    ElNuevoTiquete.CanalDeRecepcion = ""; //LaNuevaSolicitud.CanalDeRecepcion;
                    ElNuevoTiquete.CorreoElectronico = LaNuevaSolicitud.CorreoElectronico;
                    ElNuevoTiquete.TelefonoEmpresa = LaNuevaSolicitud.TelefonoEmpresa;
                    ElNuevoTiquete.ExtensionEmpresa = LaNuevaSolicitud.ExtensionEmpresa;
                    ElNuevoTiquete.Titulo = LaNuevaSolicitud.Titulo;
                    ElNuevoTiquete.TipoDePeticion = LaNuevaSolicitud.IdPeticion.ToString();
                    ElNuevoTiquete.Prioridad = 0;  //LaNuevaSolicitud.Prioridad;
                    ElNuevoTiquete.Detalle = LaNuevaSolicitud.Detalle;
                    ElNuevoTiquete.TipoDeServicio = "";  //LaNuevaSolicitud.TipoDeServicio;
                    ElNuevoTiquete.TiempoEstimado = LaNuevaSolicitud.TiempoEstimado;
                    ElNuevoTiquete.SerieDeEquipo = "";  //LaNuevaSolicitud.SerieDeEquipo;
                    ElNuevoTiquete.Marca = "";  //LaNuevaSolicitud.Marca;
                    ElNuevoTiquete.Modelo = "";  //LaNuevaSolicitud.Modelo;
                    ElNuevoTiquete.DescripcionEquipo = "";  //LaNuevaSolicitud.DescripcionEquipo;
                    ElNuevoTiquete.FechaRegistro = FechaActual;
                    ElNuevoTiquete.FechaEstimada = FechaActual; // ElNuevoTiquete.FechaRegistro.AddHours(int.Parse(LaNuevaSolicitud.TiempoEstimado));

                    ElNuevoTiquete.FechaCierre = ElNuevoTiquete.FechaEstimada;

                    ElNuevoTiquete.IdCola = 0; // LaNuevaSolicitud.IdCola;
                    ElNuevoTiquete.NumeroDeCaso = "";
                    ElNuevoTiquete.NumeroDeActivo = ""; //LaNuevaSolicitud.NumeroDeActivo;
                    ElNuevoTiquete.Linea_Conectividad = 0; //LaNuevaSolicitud.Linea_Conectividad;
                    //////////////////////////Seleccionar Lugar de Atencion
                    ///
                    // Validala asignación automatica si se elige la zona, en este caso se cambia para
                    // que no lo realice
                    //Boolean AsignacionAutomatica = Char.IsNumber(Tiquete.LugarDeAtencion, 0);
                    Boolean AsignacionAutomatica = false;
                    // if (AsignacionAutomatica == true)
                    // {

                    if (ElNuevoTiquete.NombreDeEmpresa == "MULTISERVICIOS FONT S.A" || ElNuevoTiquete.NombreDeEmpresa == "GRUPO FYC S.A.")
                    {
                        LogicaDeNegocios.CoordinadorDeZonas ElCoordinadorDeZonas = new LogicaDeNegocios.CoordinadorDeZonas();
                        IdLugarDeAtencion = LaNuevaSolicitud.LugarDeAtencion;
                        ElNuevoTiquete.LugarDeAtencion = ElCoordinadorDeZonas.ObtenerLugarDeAtencionPorId(int.Parse(LaNuevaSolicitud.LugarDeAtencion));
                        ElNuevoTiquete.Linea_Conectividad = ElCoordinadorDeZonas.ObtenerLinea_ConectividadPorId(int.Parse(LaNuevaSolicitud.LugarDeAtencion));
                    }
                    // }
                    else if (AsignacionAutomatica == false)
                    {
                        ElNuevoTiquete.LugarDeAtencion = LaNuevaSolicitud.LugarDeAtencion.ToUpper();
                        AsignacionAutomatica = true;
                    }

                    // ElNuevoTiquete.FechaDeLlegadaAMesa = Convert.ToDateTime(Tiquete.FechaDeLlegadaAMesa);
                    ElNuevoTiquete.FechaDeLlegadaAMesa = Convert.ToDateTime(LaNuevaSolicitud.FechaRegistro.ToString());


                    ////////////////////////////////////////////////////
                    ///
                    String retorno = CoordinadoDeTiquetes.AgregarTiquete(ElNuevoTiquete);
                    /////////////////////// Historial del Tiquete
                    ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                    ElTiquete = CoordinadoDeTiquetes.ObtenerTiqueteParaAgregarAlHistorialCrear(ElNuevoTiquete.NombreDeEmpresa, ElNuevoTiquete.Titulo, ElNuevoTiquete.Detalle, ElNuevoTiquete.NumeroDeCaso);


                    ElHistorial.IdIObjeto = ElTiquete.Id;
                    ElHistorial.FechaRegistro = FechaActual;
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Crear;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                    ElHistorial.ValorActual = "Crea tiquete";
                    ElHistorial.ValorAnterior = "Crea tiquete";
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    ///////////////////////////////////////
                    ///

                    ///////////////// AGREGA TIQUETE A SOLICITUDES GENERAL

                    ElCoordinadorDeSolicitudes.CambiarAEstadoEnProceso(ConsecutivoDeLaSolicitud, ElTiquete.Id, 5);


                    ////////////////////////////ASIGNACION AUTOMATICA
                    if (AsignacionAutomatica == true)
                    {
                        ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacion = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
                        LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                        LogicaDeNegocios.CoordinadorDeMatrizDeDesiciones CoordinadorDeMatrizDeAsignacion = new LogicaDeNegocios.CoordinadorDeMatrizDeDesiciones();
                        ElNuevoTiquete.LugarDeAtencion = IdLugarDeAtencion;
                        //int IdTecnicoAsignado = CoordinadorDeMatrizDeAsignacion.AsignacionAutomaticaPorZona(ElNuevoTiquete);
                        LaAsignacion.PapelEnElEquipo = "Lider";
                        LaAsignacion.IdTiquete = ElTiquete.Id;
                        //if (LaSolicitudPreventa.Tipo_Operacion == "DEMO")
                        //{
                        //    LaAsignacion.IdTecnico = 84; // Jose Chavarria ID Tecnico en Pruebas
                        //    //LaAsignacion.IdTecnico = 90;  // Jose Chavarria ID Tecnico en Producción

                        //}
                        //else
                        //{

                        //    LaAsignacion.IdTecnico = 84;   // Joel ID Tecnico en Pruebas
                        //    //LaAsignacion.IdTecnico =91; // Joel ID Tecnico en Producción
                        //}
                        //LaAsignacion.IdTecnico = IdTecnicoAsignado;

                        LaAsignacion.IdTecnico = 84;

                        LaAsignacion.FechaDeRegistro = FechaActual;
                        LaAsignacion.PrioridadDelTiquete = ElTiquete.Prioridad;
                        CoordinadorDeAsignaciones.AsignarTecnico(LaAsignacion);

                        LaAsignacion.IdTecnico = 85;
                        CoordinadorDeAsignaciones.AsignarTecnico(LaAsignacion);

                        CoordinadoDeTiquetes.CambiarAEstadoAsignado(ElTiquete.Id);
                    }
                    //else if (AsignacionAutomatica == false) {}
                    ////////////////////////////
                }
                else
                {
                    ///////////////////// ENVIO DE NOTIFICACIONES POR CORREO A MESA DE SERVICIO
                    LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                    ProyectoMesaDeServicioV2.Models.Email ElEmail = new Email();
                    ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                    ElEmail.Contenido = "Se ha creado una nueva solicitud de servicio, favor revisarla y proceder a la asignación respectiva."
                        + "<br/> Solicitud número: " + ConsecutivoDeLaSolicitud
                        + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                    ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                    ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                    /////////////////////
                    ///////////////////// ENVIO DE NOTIFICACIONES POR CORREO A USUARIO
                    ProyectoMesaDeServicioV2.Models.Email ElEmailCliente = new Email();
                    ElEmailCliente.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                    ElEmailCliente.Contenido = "Se ha creado una nueva solicitud de servicio, en un momento se le va a asignar a un técnico para que sea atendida."
                        + "<br/> Solicitud número: " + ConsecutivoDeLaSolicitud
                        + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                    ElEmailCliente.EmailAEnviar = ElUsuario.CorreoElectronico;
                    ElCordinadorDeCorreos.EnviarCorreo(ElEmailCliente);
                    /////////////////////

                }

                return Json(LaNuevaSolicitud.Consecutivo, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    ElCoordinadorDeConsecutivo.DevolverConsecutivoPreventa();
                    return Json(0, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception Error)
            {
                return Json(Error, JsonRequestBehavior.AllowGet);
            }

        }
        public ActionResult VerTodasLasSolicitudesDelClienteInterno(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean AutorizacionGerente = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 6);
            Boolean AutorizacionConsultor = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 9);

            if (AutorizacionGerente == true)
            {
                LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);

                List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerSolicitudesRegistradas();
                List<Models.ModeloVerSolicitud> LaListaConElModeloAMostrar = new List<ModeloVerSolicitud>();

                foreach (var itemSolicitud in LaListaDeSolicitudes)
                {
                    Models.ModeloVerSolicitud ElModeloDePreventa = new ModeloVerSolicitud();
                    ElModeloDePreventa.Id = itemSolicitud.Id;
                    ElModeloDePreventa.Consecutivo = itemSolicitud.Consecutivo;
                    ElModeloDePreventa.Titulo = itemSolicitud.Titulo;
                    ElModeloDePreventa.Consultor = itemSolicitud.NombreConsultor;
                    ElModeloDePreventa.TipoSolicitud = itemSolicitud.TipoSolicitud.ToString();
                    ElModeloDePreventa.TipoPreventa = itemSolicitud.IdPreventa.ToString();
                    ElModeloDePreventa.FechaRegistro = itemSolicitud.FechaRegistro.ToString();
                    ElModeloDePreventa.FechaCorportativa = itemSolicitud.FechaPlaneadaEmpresa.ToString();
                    ElModeloDePreventa.FechaConCliente = itemSolicitud.FechaPlaneadaCliente.ToString();
                    ElModeloDePreventa.Estado = itemSolicitud.Estado;
                    LaListaConElModeloAMostrar.Add(ElModeloDePreventa);
                }
                return View(LaListaConElModeloAMostrar);
            }
            else if (AutorizacionConsultor == true)
            {
                LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);

               // List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerTodasLasSolicitudesDelClienteInterno(ElUsuario.ID);
                List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerSolicitudesRegistradas();
                List<Models.ModeloVerSolicitud> LaListaConElModeloAMostrar = new List<ModeloVerSolicitud>();

                foreach (var itemSolicitud in LaListaDeSolicitudes)
                {
                    Models.ModeloVerSolicitud ElModeloDePreventa = new ModeloVerSolicitud();
                    ElModeloDePreventa.Id = itemSolicitud.Id;
                    ElModeloDePreventa.Consecutivo = itemSolicitud.Consecutivo;
                    ElModeloDePreventa.Titulo = itemSolicitud.Titulo;
                    ElModeloDePreventa.Consultor = itemSolicitud.NombreConsultor;
                    ElModeloDePreventa.TipoSolicitud = itemSolicitud.TipoSolicitud.ToString();
                    ElModeloDePreventa.TipoPreventa = itemSolicitud.IdPreventa.ToString();
                    ElModeloDePreventa.FechaRegistro = itemSolicitud.FechaRegistro.ToString();
                    ElModeloDePreventa.FechaCorportativa = itemSolicitud.FechaPlaneadaEmpresa.ToString();
                    ElModeloDePreventa.FechaConCliente = itemSolicitud.FechaPlaneadaCliente.ToString();
                    ElModeloDePreventa.Estado = itemSolicitud.Estado;
                    LaListaConElModeloAMostrar.Add(ElModeloDePreventa);
                }
                return View(LaListaConElModeloAMostrar);
            }
            else if (Usuario.IDUSER == null)
            {
                return RedirectToAction("Index", "Main");

            }
            else if(AutorizacionGerente == false || AutorizacionConsultor == false) {
                return RedirectToAction("NoAutenticado","Main");
            }
            return View();
            
        }
        public ActionResult VerLasSolicitudesEnProcesoClienteInterno(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {


            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean AutorizacionGerente = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 6);
            Boolean AutorizacionConsultor = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 9);

            if (AutorizacionGerente == true)
            {
                LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);

                List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerSolicitudesEnProceso();
                List<Models.ModeloVerSolicitud> LaListaConElModeloAMostrar = new List<ModeloVerSolicitud>();

                foreach (var itemSolicitud in LaListaDeSolicitudes)
                {
                    Models.ModeloVerSolicitud ElModeloDePreventa = new ModeloVerSolicitud();
                    ElModeloDePreventa.Id = itemSolicitud.Id;
                    ElModeloDePreventa.Consecutivo = itemSolicitud.Consecutivo;
                    ElModeloDePreventa.NumeroDeTiquete = itemSolicitud.NumeroDeTiquete;
                    ElModeloDePreventa.Titulo = itemSolicitud.Titulo;
                    ElModeloDePreventa.Consultor = itemSolicitud.NombreConsultor;
                    ElModeloDePreventa.TipoSolicitud = itemSolicitud.IdPeticion.ToString();
                    ElModeloDePreventa.TipoPreventa = itemSolicitud.IdPreventa.ToString();
                    ElModeloDePreventa.FechaRegistro = itemSolicitud.FechaRegistro.ToString();
                    ElModeloDePreventa.FechaCorportativa = itemSolicitud.FechaPlaneadaEmpresa.ToString();
                    ElModeloDePreventa.FechaConCliente = itemSolicitud.FechaPlaneadaCliente.ToString();
                    ElModeloDePreventa.Estado = itemSolicitud.Estado;
                    ElModeloDePreventa.EstadoDesc = itemSolicitud.Estado_Tiquete;
                    LaListaConElModeloAMostrar.Add(ElModeloDePreventa);
                }
                return View(LaListaConElModeloAMostrar);
            }
            else if (AutorizacionConsultor == true)
            {
                LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);

                //List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerTodasLasSolicitudesEnProcesoPorConsultor(ElUsuario.ID);
                List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerTodasLasSolicitudesEnProcesoSinConsultor();
                List<Models.ModeloVerSolicitud> LaListaConElModeloAMostrar = new List<ModeloVerSolicitud>();

                foreach (var itemSolicitud in LaListaDeSolicitudes)
                {
                    Models.ModeloVerSolicitud ElModeloDePreventa = new ModeloVerSolicitud();
                    ElModeloDePreventa.Id = itemSolicitud.Id;
                    ElModeloDePreventa.Consecutivo = itemSolicitud.Consecutivo;
                    ElModeloDePreventa.NumeroDeTiquete = itemSolicitud.NumeroDeTiquete;
                    ElModeloDePreventa.Titulo = itemSolicitud.Titulo;
                    ElModeloDePreventa.Consultor = itemSolicitud.NombreConsultor;
                    ElModeloDePreventa.TipoSolicitud = itemSolicitud.IdPeticion.ToString();
                    ElModeloDePreventa.TipoPreventa = itemSolicitud.IdPreventa.ToString();
                    ElModeloDePreventa.FechaRegistro = itemSolicitud.FechaRegistro.ToString();
                    ElModeloDePreventa.FechaCorportativa = itemSolicitud.FechaPlaneadaEmpresa.ToString();
                    ElModeloDePreventa.FechaConCliente = itemSolicitud.FechaPlaneadaCliente.ToString();
                    ElModeloDePreventa.EstadoDesc = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemSolicitud.Estado);
                    LaListaConElModeloAMostrar.Add(ElModeloDePreventa);
                }
                return View(LaListaConElModeloAMostrar);
            }
            else if (Usuario.IDUSER == null)
            {
                return RedirectToAction("Index", "Main");

            }
            else if (AutorizacionGerente == false || AutorizacionConsultor == false)
            {
                return RedirectToAction("NoAutenticado", "Main");
            }
            return View();
        }
        public ActionResult VerLasSolicitudesHistorialClienteInterno(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {

            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean AutorizacionGerente = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 6);
            Boolean AutorizacionConsultor = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 9);
            DateTime FechaInicio =  LaFuncion.ObtenerFechaDelServidor();
            String FechaABuscarInicial = FechaInicio.Year + "-" + FechaInicio.Month + "-01";
            FechaInicio = DateTime.Parse(FechaABuscarInicial);
            DateTime FechaFinal = FechaInicio.AddMonths(1).AddDays(-1);
            String FechaABuscarFinal = FechaFinal.Year + "-" + FechaFinal.Month + "-" + FechaFinal.Day;
            if (AutorizacionGerente == true)
            {
                LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);

                List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerTodasSolicitudesTerminadas(FechaABuscarInicial, FechaABuscarFinal);
                List<Models.ModeloVerSolicitud> LaListaConElModeloAMostrar = new List<ModeloVerSolicitud>();

                foreach (var itemSolicitud in LaListaDeSolicitudes)
                {
                    Models.ModeloVerSolicitud ElModeloDePreventa = new ModeloVerSolicitud();
                    ElModeloDePreventa.Id = itemSolicitud.Id;
                    ElModeloDePreventa.Consecutivo = itemSolicitud.Consecutivo;
                    ElModeloDePreventa.NumeroDeTiquete = itemSolicitud.NumeroDeTiquete;
                    ElModeloDePreventa.Titulo = itemSolicitud.Titulo;
                    ElModeloDePreventa.Consultor = itemSolicitud.NombreConsultor;
                    ElModeloDePreventa.TipoSolicitud = itemSolicitud.IdPeticion.ToString();
                    ElModeloDePreventa.TipoPreventa = itemSolicitud.IdPreventa.ToString();
                    ElModeloDePreventa.FechaRegistro = itemSolicitud.FechaRegistro.ToString();
                    ElModeloDePreventa.FechaCorportativa = itemSolicitud.FechaPlaneadaEmpresa.ToString();
                    ElModeloDePreventa.FechaConCliente = itemSolicitud.FechaPlaneadaCliente.ToString();
                    ElModeloDePreventa.Estado = itemSolicitud.Estado;
                    LaListaConElModeloAMostrar.Add(ElModeloDePreventa);
                }
                return View(LaListaConElModeloAMostrar);
            }
            else if (AutorizacionConsultor == true)
            {
                LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);

                List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerTodasSolicitudesTerminadasPorConsultor(ElUsuario.ID, FechaABuscarInicial, FechaABuscarFinal);
                List<Models.ModeloVerSolicitud> LaListaConElModeloAMostrar = new List<ModeloVerSolicitud>();

                foreach (var itemSolicitud in LaListaDeSolicitudes)
                {
                    Models.ModeloVerSolicitud ElModeloDePreventa = new ModeloVerSolicitud();
                    ElModeloDePreventa.Id = itemSolicitud.Id;
                    ElModeloDePreventa.Consecutivo = itemSolicitud.Consecutivo;
                    ElModeloDePreventa.NumeroDeTiquete = itemSolicitud.NumeroDeTiquete;
                    ElModeloDePreventa.Titulo = itemSolicitud.Titulo;
                    ElModeloDePreventa.Consultor = itemSolicitud.NombreConsultor;
                    ElModeloDePreventa.TipoSolicitud = itemSolicitud.IdPeticion.ToString();
                    ElModeloDePreventa.TipoPreventa = itemSolicitud.IdPreventa.ToString();
                    ElModeloDePreventa.FechaRegistro = itemSolicitud.FechaRegistro.ToString();
                    ElModeloDePreventa.FechaCorportativa = itemSolicitud.FechaPlaneadaEmpresa.ToString();
                    ElModeloDePreventa.FechaConCliente = itemSolicitud.FechaPlaneadaCliente.ToString();
                    ElModeloDePreventa.Estado = itemSolicitud.Estado;
                    LaListaConElModeloAMostrar.Add(ElModeloDePreventa);
                }
                return View(LaListaConElModeloAMostrar);
            }
            else if (Usuario.IDUSER == null)
            {
                return RedirectToAction("Index", "Main");

            }
            else if (AutorizacionGerente == false || AutorizacionConsultor == false)
            {
                return RedirectToAction("NoAutenticado", "Main");
            }
            return View();
        }
        public ActionResult ConsultarDetallesSolicitudInterna(int id, Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
            ProyectoMesaDeServicioV2.Models.Solicitud_Preventa LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();
            LaSolicitud = ElCoordinadorDeSolicitudes.ObtenerDetallesSolicitudPreventa(id);
            List<ProyectoMesaDeServicioV2.Models.ColasAsociadasASolicitud> LaListaDeColas = ElCoordinadorDeSolicitudes.ObtenerColaPorSolicitud(id);
            List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> LaListaDeServicios = ElCoordinadorDeSolicitudes.ObtenerServicioPorSolicitud(id);

            Models.ModeloVerDetalleDeSolicitud LaSolicitudAMostrar = new ModeloVerDetalleDeSolicitud();
            LaSolicitudAMostrar.Consecutivo = LaSolicitud.Consecutivo;
            LaSolicitudAMostrar.NumeroDeProyecto = LaSolicitud.NumeroDeProyecto;
            LaSolicitudAMostrar.NombreDeEmpresa = LaSolicitud.NombreDeEmpresa;
            LaSolicitudAMostrar.NombreDelCliente = LaSolicitud.NombreDelCliente;
            LaSolicitudAMostrar.ApellidoDelCliente = LaSolicitud.ApellidoDelCliente;
            LaSolicitudAMostrar.NumeroDeContrato = LaSolicitud.NumeroDeContrato;
            LaSolicitudAMostrar.CorreoElectronico = LaSolicitud.CorreoElectronico;
            LaSolicitudAMostrar.TelefonoEmpresa = LaSolicitud.TelefonoEmpresa;
            LaSolicitudAMostrar.ExtensionEmpresa = LaSolicitud.ExtensionEmpresa;
            LaSolicitudAMostrar.LugarDeAtencion = LaSolicitud.LugarDeAtencion;
            LaSolicitudAMostrar.Titulo = LaSolicitud.Titulo;
            LaSolicitudAMostrar.Detalle = LaSolicitud.Detalle;
            LaSolicitudAMostrar.FechaRegistro = LaSolicitud.FechaRegistro;
            LaSolicitudAMostrar.FechaPlaneadaEmpresa = LaSolicitud.FechaPlaneadaEmpresa;
            LaSolicitudAMostrar.FechaPlaneadaCliente = LaSolicitud.FechaPlaneadaCliente;
            LaSolicitudAMostrar.NumeroDeCompra = LaSolicitud.NumeroDeCompra;
            LaSolicitudAMostrar.IdConsultor = LaSolicitud.NombreConsultor;
            LaSolicitudAMostrar.IdPeticion = LaSolicitud.IdPeticion.ToString();
            LaSolicitudAMostrar.IdPreventa = LaSolicitud.IdPreventa.ToString();

            ///////////////////////////lista de colas
            List<Models.ModeloColaPreventa> Colas = new List<ModeloColaPreventa>();
            foreach (var item in LaListaDeColas)
            {
                Models.ModeloColaPreventa LaCola = new ModeloColaPreventa();
                LaCola.Nombre = item.Nombre;
                Colas.Add(LaCola);
            }

            //////////////////////// lista de servicios
            List<Models.ModeloServicios> Servicios = new List<ModeloServicios>();
            foreach (var item in LaListaDeServicios)
            {
                Models.ModeloServicios ElServicio = new ModeloServicios();
                if (item.Valor == 1)
                {
                    ElServicio.Nombre = "ESTUDIO DE MERCADO";
                }
                if (item.Valor == 2)
                {
                    ElServicio.Nombre = "VISITA A SITIO";
                }
                if (item.Valor == 3)
                {
                    ElServicio.Nombre = "MUESTRA";
                }
                if (item.Valor == 4)
                {
                    ElServicio.Nombre = "CONFIGURACIÓN";
                }
                if (item.Valor == 5)
                {
                    ElServicio.Nombre = "REUNIÓN CON CLIENTE";
                }
                if (item.Valor == 6)
                {
                    ElServicio.Nombre = "CONTACTO CON CLIENTE";
                }
                if (item.Valor == 7)
                {
                    ElServicio.Nombre = "APOYO LICITACIONES";
                }
                if (item.Valor == 8)
                {
                    ElServicio.Nombre = "CONFIGURACIÓN (DISEÑO/PRESUPUESTO)";
                }
                if (item.Valor == 9)
                {
                    ElServicio.Nombre = "INSTALACIÓN DEMO";
                }
                if (item.Valor == 10)
                {
                    ElServicio.Nombre = "CÓMPUTO E IMPRESIÓN";
                }

                Servicios.Add(ElServicio);

            }
            LaSolicitudAMostrar.LaListaDeColas = Colas;
            LaSolicitudAMostrar.LaListaDeServicios = Servicios;

            if (LaSolicitud.ApellidoDelCliente == "")
            {
                LaSolicitud.ApellidoDelCliente = "-";

            }
            if (LaSolicitud.NumeroDeProyecto == "")
            {
                LaSolicitud.NumeroDeProyecto = "-";

            }
            if (LaSolicitud.NumeroDeContrato == "")
            {

                LaSolicitud.NumeroDeContrato = "-";

            }
            if (LaSolicitud.CorreoElectronico == "")
            {

                LaSolicitud.CorreoElectronico = "-";

            }
            if (LaSolicitud.ExtensionEmpresa == "")
            {

                LaSolicitud.ExtensionEmpresa = "-";

            }        
            if (LaSolicitud.NumeroDeCompra == "")
            {

                LaSolicitud.NumeroDeCompra = "-";

            }

            return View(LaSolicitudAMostrar);
        }
        public ActionResult Index(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS ElUsuario)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean Rol = LaAutorizacion.EstaAutorizado(ElUsuario.IDUSER, 9);
            Boolean AutorizacionGerente = LaAutorizacion.EstaAutorizado(ElUsuario.IDUSER, 6);

            if (Rol == true || AutorizacionGerente == true)
            {
                return View();
            } else if (Rol == false) {
                return RedirectToAction("NoAutenticado", "Main", ElUsuario);
            }
            else if (ElUsuario.IDUSER == null)
            {
                return RedirectToAction("Login", "Usuarios");

            }
            return View();
        }
        public ActionResult ConsultarDetallesSolicitudInternaEnProceso(int id, int tiquete ,Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();

            ProyectoMesaDeServicioV2.Models.Solicitud_Preventa LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();
            LaSolicitud = ElCoordinadorDeSolicitudes.ObtenerDetallesSolicitudPreventa(id);
            List<ProyectoMesaDeServicioV2.Models.SubTiquetes.AsignacionDelSubtiquete> LaListaDeColas = ElCoordinadorDeSolicitudes.ObtenerListaDeSubTiquetesPorTiquete(tiquete);
            List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> LaListaDeServicios = ElCoordinadorDeSolicitudes.ObtenerServicioPorSolicitud(id);

            Models.ModeloVerDetalleDeSolicitud LaSolicitudAMostrar = new ModeloVerDetalleDeSolicitud();
            LaSolicitudAMostrar.Consecutivo = tiquete;
            LaSolicitudAMostrar.NumeroDeProyecto = LaSolicitud.NumeroDeProyecto;
            LaSolicitudAMostrar.NombreDeEmpresa = LaSolicitud.NombreDeEmpresa;
            LaSolicitudAMostrar.NombreDelCliente = LaSolicitud.NombreDelCliente;
            LaSolicitudAMostrar.ApellidoDelCliente = LaSolicitud.ApellidoDelCliente;
            LaSolicitudAMostrar.NumeroDeContrato = LaSolicitud.NumeroDeContrato;
            LaSolicitudAMostrar.CorreoElectronico = LaSolicitud.CorreoElectronico;
            LaSolicitudAMostrar.TelefonoEmpresa = LaSolicitud.TelefonoEmpresa;
            LaSolicitudAMostrar.ExtensionEmpresa = LaSolicitud.ExtensionEmpresa;
            LaSolicitudAMostrar.LugarDeAtencion = LaSolicitud.LugarDeAtencion;
            LaSolicitudAMostrar.Titulo = LaSolicitud.Titulo;
            LaSolicitudAMostrar.Detalle = LaSolicitud.Detalle;
            LaSolicitudAMostrar.FechaRegistro = LaSolicitud.FechaRegistro;
            LaSolicitudAMostrar.FechaPlaneadaEmpresa = LaSolicitud.FechaPlaneadaEmpresa;
            LaSolicitudAMostrar.FechaPlaneadaCliente = LaSolicitud.FechaPlaneadaCliente;
            LaSolicitudAMostrar.NumeroDeCompra = LaSolicitud.NumeroDeCompra;
            LaSolicitudAMostrar.IdConsultor = LaSolicitud.NombreConsultor;
            LaSolicitudAMostrar.IdPeticion = LaSolicitud.IdPeticion.ToString();
            LaSolicitudAMostrar.IdPreventa = LaSolicitud.IdPreventa.ToString();

            //////////////////////// lista de servicios
            List<Models.ModeloServicios> Servicios = new List<ModeloServicios>();
            foreach (var item in LaListaDeServicios)
            {
                Models.ModeloServicios ElServicio = new ModeloServicios();
                if (item.Valor == 1)
                {
                    ElServicio.Nombre = "ESTUDIO DE MERCADO";
                }
                if (item.Valor == 2)
                {
                    ElServicio.Nombre = "VISITA A SITIO";
                }
                if (item.Valor == 3)
                {
                    ElServicio.Nombre = "MUESTRA";
                }
                if (item.Valor == 4)
                {
                    ElServicio.Nombre = "CONFIGURACIÓN";
                }
                if (item.Valor == 5)
                {
                    ElServicio.Nombre = "REUNIÓN CON CLIENTE";
                }
                if (item.Valor == 6)
                {
                    ElServicio.Nombre = "CONTACTO CON CLIENTE";
                }
                if (item.Valor == 7)
                {
                    ElServicio.Nombre = "APOYO LICITACIONES";
                }
                if (item.Valor == 8)
                {
                    ElServicio.Nombre = "CONFIGURACIÓN (DISEÑO/PRESUPUESTO)";
                }
                if (item.Valor == 9)
                {
                    ElServicio.Nombre = "INSTALACIÓN DEMO";
                }
                if (item.Valor == 10)
                {
                    ElServicio.Nombre = "CÓMPUTO E IMPRESIÓN";
                }

                Servicios.Add(ElServicio);

            }
            LaSolicitudAMostrar.LaListaDeSubTiquetes = LaListaDeColas;
            LaSolicitudAMostrar.LaListaDeServicios = Servicios;

            if (LaSolicitud.ApellidoDelCliente == "")
            {
                LaSolicitud.ApellidoDelCliente = "-";

            }
            if (LaSolicitud.NumeroDeProyecto == "")
            {
                LaSolicitud.NumeroDeProyecto = "-";

            }
            if (LaSolicitud.NumeroDeContrato == "")
            {

                LaSolicitud.NumeroDeContrato = "-";

            }
            if (LaSolicitud.CorreoElectronico == "")
            {

                LaSolicitud.CorreoElectronico = "-";

            }
            if (LaSolicitud.ExtensionEmpresa == "")
            {

                LaSolicitud.ExtensionEmpresa = "-";

            }
            if (LaSolicitud.NumeroDeCompra == "")
            {

                LaSolicitud.NumeroDeCompra = "-";

            }

            return View(LaSolicitudAMostrar);
        }
        public PartialViewResult VerHistorial(String Usuario, String FechaInicio, String FechaFinal)
        {

            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean AutorizacionGerente = LaAutorizacion.EstaAutorizado(Usuario, 6);
            Boolean AutorizacionConsultor = LaAutorizacion.EstaAutorizado(Usuario, 9);
            if (AutorizacionGerente == true)
            {
                LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);

                List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerTodasSolicitudesTerminadas(FechaInicio, FechaFinal);
                List<Models.ModeloVerSolicitud> LaListaConElModeloAMostrar = new List<ModeloVerSolicitud>();

                foreach (var itemSolicitud in LaListaDeSolicitudes)
                {
                    Models.ModeloVerSolicitud ElModeloDePreventa = new ModeloVerSolicitud();
                    ElModeloDePreventa.Id = itemSolicitud.Id;
                    ElModeloDePreventa.Consecutivo = itemSolicitud.Consecutivo;
                    ElModeloDePreventa.NumeroDeTiquete = itemSolicitud.NumeroDeTiquete;
                    ElModeloDePreventa.Titulo = itemSolicitud.Titulo;
                    ElModeloDePreventa.Consultor = itemSolicitud.NombreConsultor;
                    ElModeloDePreventa.TipoSolicitud = itemSolicitud.IdPeticion.ToString();
                    ElModeloDePreventa.TipoPreventa = itemSolicitud.IdPreventa.ToString();
                    ElModeloDePreventa.FechaRegistro = itemSolicitud.FechaRegistro.ToString();
                    ElModeloDePreventa.FechaCorportativa = itemSolicitud.FechaPlaneadaEmpresa.ToString();
                    ElModeloDePreventa.FechaConCliente = itemSolicitud.FechaPlaneadaCliente.ToString();
                    ElModeloDePreventa.Estado = itemSolicitud.Estado;
                    LaListaConElModeloAMostrar.Add(ElModeloDePreventa);
                }
                return PartialView("_VerHistorial", LaListaConElModeloAMostrar);
            }
            else if (AutorizacionConsultor == true)
            {
                LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);

                List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerTodasSolicitudesTerminadasPorConsultor(ElUsuario.ID, FechaInicio, FechaFinal);
                List<Models.ModeloVerSolicitud> LaListaConElModeloAMostrar = new List<ModeloVerSolicitud>();

                foreach (var itemSolicitud in LaListaDeSolicitudes)
                {
                    Models.ModeloVerSolicitud ElModeloDePreventa = new ModeloVerSolicitud();
                    ElModeloDePreventa.Id = itemSolicitud.Id;
                    ElModeloDePreventa.Consecutivo = itemSolicitud.Consecutivo;
                    ElModeloDePreventa.NumeroDeTiquete = itemSolicitud.NumeroDeTiquete;
                    ElModeloDePreventa.Titulo = itemSolicitud.Titulo;
                    ElModeloDePreventa.Consultor = itemSolicitud.NombreConsultor;
                    ElModeloDePreventa.TipoSolicitud = itemSolicitud.IdPeticion.ToString();
                    ElModeloDePreventa.TipoPreventa = itemSolicitud.IdPreventa.ToString();
                    ElModeloDePreventa.FechaRegistro = itemSolicitud.FechaRegistro.ToString();
                    ElModeloDePreventa.FechaCorportativa = itemSolicitud.FechaPlaneadaEmpresa.ToString();
                    ElModeloDePreventa.FechaConCliente = itemSolicitud.FechaPlaneadaCliente.ToString();
                    ElModeloDePreventa.Estado = itemSolicitud.Estado;
                    LaListaConElModeloAMostrar.Add(ElModeloDePreventa);
                }
                return PartialView("_VerHistorial", LaListaConElModeloAMostrar);
            }
            else if (Usuario == null)
            {
                return PartialView("_VerHistorial", "");

            }
            else if (AutorizacionGerente == false || AutorizacionConsultor == false)
            {
                return PartialView("_VerHistorial", "");
            }
            return PartialView("_VerHistorial", "");
        }
        public JsonResult BuscarNumSolicitud(String Usuario)
        {
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorUsuario = new LogicaDeNegocios.CoordinadorDeUsuarios();
            LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinador = new LogicaDeNegocios.CoordinadoDeSolicitudes();

            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorUsuario.ObtenerUsuario(Usuario);

            List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> LaListaDeAdjuntos = ElCoordinador.BuscarNumSolicitud(ElUsuario.ID);

            List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> LaListaConElModeloAMostrar = new List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa>();

            foreach (var item in LaListaDeAdjuntos)
            {
                ProyectoMesaDeServicioV2.Models.Solicitud_Preventa ElModelo = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();

                ElModelo.Id = item.Id;
                Session["IDSOLICITUD"] = item.Id;
                LaListaConElModeloAMostrar.Add(ElModelo);
            }
            

            return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);

        }

        public JsonResult BuscarAdjuntoSolicitud(int Consecutivo)
        {
            LogicaDeNegocios.CoordinadorDeAdjuntosComercial ElCoordinadorDeAdjuntoObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosComercial();

            List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial> LaListaDeAdjuntos = ElCoordinadorDeAdjuntoObservacion.ObtenerSolicitudesAdjuntos(Consecutivo);

            List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial> LaListaConElModeloAMostrar = new List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial>();

            //if (LaListaDeAdjuntos.Count == 0)
            //{
            //    List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial> LaListaDeAdjuntosTiquete = ElCoordinadorDeAdjuntoObservacion.ObtenerSolicitudesAdjuntosTiquete(Consecutivo);

            //    foreach (var item in LaListaDeAdjuntosTiquete)
            //    {
            //        ProyectoMesaDeServicioV2.Models.AdjuntosComercial ElModeloAd = new ProyectoMesaDeServicioV2.Models.AdjuntosComercial();

            //        ElModeloAd.NumSolicitud = item.NumSolicitud;
            //        LaListaConElModeloAMostrar.Add(ElModeloAd);

            //    }
            //}


            foreach (var item in LaListaDeAdjuntos)
            {
                ProyectoMesaDeServicioV2.Models.AdjuntosComercial ElModelo = new ProyectoMesaDeServicioV2.Models.AdjuntosComercial();

                ElModelo.NumSolicitud = item.NumSolicitud;
                LaListaConElModeloAMostrar.Add(ElModelo);

            }


            return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);

        }

        public ActionResult Solicitar_Equipos(String Usuario, int Id_Solicitud)
        {

            LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
            LogicaDeNegocios.CoordinadorDeInventarioSICOI ElCoordinadorDeInventario = new LogicaDeNegocios.CoordinadorDeInventarioSICOI();
            List<ProyectoMesaDeServicioV2.Models.Inventario.Equipos_Solicitados> LaListaDeEquipos = new List<ProyectoMesaDeServicioV2.Models.Inventario.Equipos_Solicitados>();
            LaListaDeEquipos = ElCoordinadorDeSolicitudes.ObtenerEquiposSolicitados(Id_Solicitud);

            List<Models.ModeloEquipos_Solicitados> LaListaAMostrar = new List<Models.ModeloEquipos_Solicitados>();

            ///////Modelos
            List<ProyectoMesaDeServicioV2.Models.ModelosEquipos> ListaDeModelos = ElCoordinadorDeInventario.ObtenerModelosxProyecto(14);
            SelectList miListaDeModelosView = new SelectList(ListaDeModelos, "Modelo", "Modelo");
            ViewBag.miListaDeModelosView = miListaDeModelosView;


            foreach (var item in LaListaDeEquipos)
            {
                Models.ModeloEquipos_Solicitados ElEquipo = new Models.ModeloEquipos_Solicitados();

                ElEquipo.Id = item.Id;
                ElEquipo.Id_Solicitud = item.Id_Solicitud;
                ElEquipo.Modelo = item.Modelo;
                ElEquipo.Id_Tiquete = item.Id_Tiquete;
                ElEquipo.Fecha_Registro = item.Fecha_Registro;
                ElEquipo.Estado = item.Estado;
                ElEquipo.NumeroParte = item.NumeroParte;

                LaListaAMostrar.Add(ElEquipo);


            }

            ViewBag.NumeroSolicitud = Id_Solicitud;
            return View(LaListaAMostrar);
        }

        public JsonResult Agregar_Solicitar_Equipo(int Id_Solicitud, String Modelo, String NumeroParte, String Usuario, int Cantidad = 0)
        {
            try
            {
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeInventario = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();

                //int ID_Inventario = ElCoordinadorDeInventario.ObtenerIDInventarioxSerieActivoNombre(Serie, Activo, Nombre);

                DateTime FechaDeCreacion = LaFuncion.ObtenerFechaDelServidor();//;
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);
                 if (Modelo != "")
                {
                ElCoordinadorDeSolicitudes.AgregarSolicitarEquipo(Id_Solicitud, Modelo, NumeroParte, FechaDeCreacion, Cantidad); 
               // ElCoordinadorDeSolicitudes.Agregar_Datos_Solicitud_Equipo(LaNuevaSolicitud, ConsecutivoDeLaSolicitud);
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                    ElHistorial.IdIObjeto = Id_Solicitud;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Crear;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Solicitudes;
                    ElHistorial.ValorActual = "Se agrega equipo solicitado";
                    ElHistorial.ValorAnterior = "Numero de Parte: " + NumeroParte;
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
               }
                else
                {
                    return Json(false, JsonRequestBehavior.AllowGet);

                }

                return Json(true, JsonRequestBehavior.AllowGet);

            }
            catch (Exception Error)
            {
                return Json(Error, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult AgregarObservacionesDeSolicitud(int id, String TipoConsulta)
        {
            LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes();
            List<ProyectoMesaDeServicioV2.Models.NotificacionTiquete> LaListaDeNotificaciones = ElCoordinadorDeNotificaciones.ObtenerNotificacionesDelTiquete(id);
            ViewBag.IdTiquete = id;
            ViewBag.TipoConsulta = TipoConsulta;
            return View(LaListaDeNotificaciones);
        }

           [WebMethod]
        public JsonResult AgregarNotificacion(String Detalle, int IdSolicitud, String CorreoUsuario, String TipoConsulta)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes();
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.NotificacionTiquete LaNotificacion = new ProyectoMesaDeServicioV2.Models.NotificacionTiquete();
                ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinardorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();

                //ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = ElCoordinardorDeTiquetes.ObtenerTiquete(IdTiquete);

                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);

                LaNotificacion.Detalle = Detalle;
                LaNotificacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                LaNotificacion.IdTiquete = IdSolicitud;

                int IdTecnico = ElCoordinadorDeTecnicos.ObtenerIdTecnicoConIdUsuario(ElUsuario.ID);

                LaObservacion.Observacion = Detalle;
                LaObservacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                LaObservacion.NumeroSolicitud = IdSolicitud;
                LaObservacion.IdTecnico = IdTecnico;
                LaObservacion.TipoSolicitud = 5;

                String Resultado = "";
                int ObservacionRegistrada = 0;
                int Id_Tabla = 0;
                if (TipoConsulta == "Solicitud")
                {
                    Resultado = ElCoordinadorDeObservaciones.AgregarObservacionSolicitud(LaObservacion);
                    ObservacionRegistrada = ElCoordinadorDeObservaciones.ObtenerUltimaObservacionSolicitud(IdSolicitud, IdTecnico);
                    Id_Tabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Solicitudes_Comercial;
                }
                else
                {
                    LaObservacion.NumeroTiquete = IdSolicitud;
                    Resultado = ElCoordinadorDeObservaciones.AgregarObservacion(LaObservacion);
                    ObservacionRegistrada = ElCoordinadorDeObservaciones.ObtenerUltimaObservacion(IdSolicitud, IdTecnico);
                    Id_Tabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                }

                if (Resultado == "Se ha agregado con éxito.")
                {
                    /////////////////////// Historial del Tiquete
                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                    ElHistorial.IdIObjeto = IdSolicitud;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Agregar;
                    //ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Observaciones;
                    ElHistorial.IdTabla = Id_Tabla;
                    //ElHistorial.ValorActual = "Agrega notificación: " + Detalle;
                    ElHistorial.ValorAnterior = "Registra una observación";

                    //if (ElTiquete.Estado == 1)
                    //{

                    if (TipoConsulta == "Solicitud")
                    {
                        ElHistorial.ValorActual = "Observación #" + ObservacionRegistrada + " de solicitud";
                    }
                    else
                    {
                       ElHistorial.ValorActual = "Observación #" + ObservacionRegistrada + " de tiquete";
                    }
                       ElHistorial.Valor = ObservacionRegistrada;
                    //}
                    //else
                    //{
                    //    ElHistorial.ValorActual = "Registra una observación";
                    //}
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    ///////////////////////////////////////
                }
                LaNotificacion.NombreUsuario = ElUsuario.Nombre;
                LaNotificacion.ApellidoUsuario = ElUsuario.Apellidos;
                //ElCoordinadorDeNotificaciones.AgregarNotificacion(LaNotificacion);

                Models.NotaInternaJson LaNotificacionAMostrar = new NotaInternaJson();
                LaNotificacionAMostrar.NombreUsuario = LaNotificacion.NombreUsuario;
                LaNotificacionAMostrar.ApellidoUsuario = LaNotificacion.ApellidoUsuario;
                LaNotificacionAMostrar.FechaDeRegistro = LaNotificacion.FechaDeRegistro.ToString();
                LaNotificacionAMostrar.IdTiquete = LaNotificacion.IdTiquete;
                LaNotificacionAMostrar.Detalle = LaNotificacion.Detalle;
                LaNotificacionAMostrar.IdObservacion = ObservacionRegistrada;

                return Json(LaNotificacionAMostrar);
            }
            catch (Exception Error)
            {
                ProyectoMesaDeServicioV2.Models.NotificacionTiquete LaNotificacion = new ProyectoMesaDeServicioV2.Models.NotificacionTiquete();
                LaNotificacion.Detalle = "error:" + Error;
                return Json(LaNotificacion);
            }
        }

        private const int ThumbSize = 160;
        public ActionResult VerAdjuntosDeSolicitud(int Id, String Correo, int IdObservacion)
        {
            Session["IDOBSERVACION"] = IdObservacion;
            ViewBag.IdTiquete = Id;
            ViewBag.ThumbSize = ThumbSize;
            return View();
        }

        public ActionResult GetFile(string name, int Id, bool thumbnail = false)
        {
            var file = GetFile(name, Id);
            var contentType = MimeMapping.GetMimeMapping(file.Name);
            if (file.Name == name)
            {
                Response.ClearContent();
                Response.AddHeader("Content-Disposition", "adjunto; filename =" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());
                Response.TransmitFile(file.FullName);
                //Response.End (); Levantará ese error. esto funciona bien localmente, pero no con IIS 
                Response.Flush(); // No se generará un error con Flush (), así que use esto en lugar de End () 

            }

            return thumbnail ? Thumb(file, contentType) : File(file.FullName, contentType);
        }
        private ActionResult Thumb(FileInfo file, string contentType)
        {
            if (contentType.StartsWith("image"))
            {
                try
                {
                    using (var img = Image.FromFile(file.FullName))
                    {
                        var thumbHeight = (int)(img.Height * (ThumbSize / (double)img.Width));

                        using (var thumb = img.GetThumbnailImage(ThumbSize, thumbHeight, () => false, IntPtr.Zero))
                        {
                            var ms = new MemoryStream();
                            thumb.Save(ms, img.RawFormat);
                            ms.Position = 0;
                            return File(ms, contentType);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // todo log exception
                }
            }

            return Redirect($"https://placehold.it/{ThumbSize}?text={Url.Encode(file.Extension)}");
        }
        [HttpPost]
        public ActionResult DeleteFile(string name, int Id, String Usuario)
        {
            var file = GetFile(name, Id);

            LogicaDeNegocios.CoordinadorDeAdjuntos ElCoordinadorDeAdjuntos = new LogicaDeNegocios.CoordinadorDeAdjuntos();
            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ProyectoMesaDeServicioV2.Models.AdjuntosDelTiquete ElAdjunto = new ProyectoMesaDeServicioV2.Models.AdjuntosDelTiquete();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

            /////////////////////// Historial del Tiquete
            ///
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);
            ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

            ElHistorial.IdIObjeto = Id;
            ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
            ElHistorial.IdUsuario = ElUsuario.ID;
            ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Agregar;
            ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Adjuntos;
            ElHistorial.ValorActual = "Elimina el Adjunto: " + name;
            ElHistorial.ValorAnterior = "Elimina el Adjunto: " + name;
            ElCoordinadorDeHistorial.Registrar(ElHistorial);
            ///////////////////////////////////////

            ElAdjunto = ElCoordinadorDeAdjuntos.ObtenerAdjuntosPorRuta(file.FullName);
            ElCoordinadorDeAdjuntos.CambiarAEstadoEliminada(ElAdjunto);
            ///////////////////////////////////////
            file.Delete();
            return Json($"{name} was deleted");
        }
        [HttpGet]
        public ActionResult Upload(int Id, String Usuario, IEnumerable<string> names = null)
        {
            LogicaDeNegocios.CoordinadorDeAdjuntos ElCoordinadorDeAdjuntos = new LogicaDeNegocios.CoordinadorDeAdjuntos();
            var folder = GetUploadFolder(Id);

            var files = from file in folder.GetFiles()
                        where names == null || names.Contains(file.Name, StringComparer.OrdinalIgnoreCase)
                        select new
                        {
                            deleteType = "POST",
                            name = file.Name,
                            size = file.Length,
                            url = Url.Action("GetFile", "SolicitudesInternas", new { file.Name, Id }),
                            thumbnailUrl = Url.Action("GetFile", "SolicitudesInternas", new { file.Name, Id, thumbnail = true }),
                            deleteUrl = Url.Action("DeleteFile", "SolicitudesInternas", new { file.Name, Id, Usuario }),
                            user = ElCoordinadorDeAdjuntos.ObtenerAdjuntosPorRuta(folder.FullName + @"\" + file.Name),
                        };

            return Json(new { files }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult Upload(int Id, String Usuario)
        {
            var files = Request.Files
                .Cast<string>()
                .Select(k => Request.Files[k])
                .ToArray();

            foreach (var file in files)
                SaveFileToDisk(file, Id, Usuario, Convert.ToInt32(Session["IDOBSERVACION"]));
                //SaveFileToDisk(file, Id, Usuario, IdObservacion);

            var names = files.Select(f => f.FileName);
            ViewBag.showSuccessAlert = showSuccessAlert;

            return Upload(Id, Usuario, names);
        }
        private static void SaveFileToDisk(HttpPostedFileBase file, int NumeroTiquete, String Usuario, int Observacion)
        {
            LogicaDeNegocios.CoordinadorDeAdjuntos ElCoordinadorDeAdjuntos = new LogicaDeNegocios.CoordinadorDeAdjuntos();
            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ProyectoMesaDeServicioV2.Models.Tecnico Eltecnico = ElCoordinadorDeUsuarios.ObtenerTecnicoUsuario(Usuario);
            ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();
            LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();

            /////////////////AGREGA LA OBSERCION DEL TIQUETE//////////////////////

            List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> ListObservcionTercnico = ElCoordinadorDeObservaciones.ObtenerObservacionesSolicitud(NumeroTiquete, Eltecnico.ID, 5);

            DateTime UltimaFecha = LaFuncion.ObtenerFechaDelServidor();
            String SUltimaFecha;
            DateTime FechaServidor;
            String SFechaServidor;

            foreach (var item in ListObservcionTercnico)
            {
                UltimaFecha = item.FechaDeRegistro;

            }

            FechaServidor = LaFuncion.ObtenerFechaDelServidor();
            SFechaServidor = FechaServidor.ToShortDateString();
            SUltimaFecha = UltimaFecha.ToShortDateString();

            //if (Convert.ToDateTime(SFechaServidor) > Convert.ToDateTime(SUltimaFecha) || ListObservcionTercnico.Count == 0)
            //if (ListObservcionTercnico.Count < 4|| ListObservcionTercnico.Count == 0)
            //{
            //    LaObservacion.IdTecnico = Eltecnico.ID;
            //    LaObservacion.NumeroTiquete = NumeroTiquete;
            //    LaObservacion.Observacion = Observacion;
            //    LaObservacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
            //    LaObservacion.Estado = 1;

            //    ElCoordinadorDeObservaciones.AgregarObservacion(LaObservacion);
            //}
            ////////////////////////////////////////////////
            ///
            //int IdObservacion = ElCoordinadorDeObservaciones.ObtenerUltimaObservacion(NumeroTiquete, Eltecnico.ID);

            int CantidadAdjuntos = ElCoordinadorDeAdjuntos.ObtenerCantidadAdjuntos(Observacion);


            if (CantidadAdjuntos < 4)
            {

                ///////////////////////////Guarda en el Folder//////////////////////
                var folder = GetUploadFolder(NumeroTiquete);
                var targetPath = Path.Combine(folder.FullName, file.FileName);
                file.SaveAs(targetPath);

                ///////////////////////////////Guarda en Historico
                ///
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                ElHistorial.IdIObjeto = NumeroTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = Eltecnico.ID;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Agregar;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Adjuntos;
                ElHistorial.ValorActual = "Agrega el Adjunto: " + file.FileName;
                ElHistorial.ValorAnterior = "Agrega el Adjunto: " + file.FileName;
                ElCoordinadorDeHistorial.Registrar(ElHistorial);

                ///Guarda en Base de Datos el adjunto 
                ProyectoMesaDeServicioV2.Models.AdjuntoObservacion adjuntoObservacion = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();


                //se realiza la conversion el file en tipo BASE64
                byte[] fileInBytes = new byte[file.ContentLength];
                using (BinaryReader theReader = new BinaryReader(file.InputStream))
                {
                    fileInBytes = theReader.ReadBytes(file.ContentLength);
                }
                string fileAsString = Convert.ToBase64String(fileInBytes);

                string fileExtention = System.IO.Path.GetExtension(file.FileName);

                switch (fileExtention)
                {
                    case ".pdf":
                        fileAsString = "application/pdf," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".jpg":
                        fileAsString = "image/jpeg," + fileAsString;
                        adjuntoObservacion.Tipo = 1; break;
                    case ".png":
                        fileAsString = "image/png," + fileAsString;
                        adjuntoObservacion.Tipo = 1; break;
                    case ".jpeg":
                        fileAsString = "image/jpeg," + fileAsString;
                        adjuntoObservacion.Tipo = 1; break;
                    case ".doc":
                        fileAsString = "application/msword," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".docx":
                        fileAsString = "application/vnd.openxmlformats-officedocument.wordprocessingml.document," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".xls":
                        fileAsString = "application/vnd.ms-excel," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".xlsx":
                        fileAsString = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".csv":
                        fileAsString = "text/csv," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".dotx":
                        fileAsString = "application/vnd.openxmlformats-officedocument.wordprocessingml.template," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".docm":
                        fileAsString = "application/vnd.ms-word.document.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".dotm":
                        fileAsString = "application/vnd.ms-word.template.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".xltx":
                        fileAsString = "application/vnd.openxmlformats-officedocument.spreadsheetml.template," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".xlsm":
                        fileAsString = "application/vnd.ms-excel.sheet.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".xltm":
                        fileAsString = "application/vnd.ms-excel.template.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".xlam":
                        fileAsString = "application/vnd.ms-excel.addin.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".xlsb":
                        fileAsString = "application/vnd.ms-excel.sheet.binary.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".ppt":
                        fileAsString = "application/vnd.ms-powerpoint," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".pptx":
                        fileAsString = "application/vnd.ms-powerpoint," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".potx":
                        fileAsString = "application/vnd.openxmlformats-officedocument.presentationml.template," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".ppsx":
                        fileAsString = "application/vnd.ms-powerpoint.addin.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".ppam":
                        fileAsString = "application/vnd.ms-powerpoint.addin.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".pptm":
                        fileAsString = "application/vnd.ms-powerpoint.presentation.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".potm":
                        fileAsString = "application/vnd.ms-powerpoint.template.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".ppsm":
                        fileAsString = "application/vnd.ms-powerpoint.slideshow.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".mdb":
                        fileAsString = "application/vnd.ms-access," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;

                }

                adjuntoObservacion.IdObservacion = Observacion;
                adjuntoObservacion.Nombre = file.FileName;
                adjuntoObservacion.Adjunto = fileAsString;


                ElCoordinadorDeObservaciones.AgregarAdjuntoObservacion(adjuntoObservacion.IdObservacion, adjuntoObservacion.Tipo, adjuntoObservacion.Nombre, adjuntoObservacion.Adjunto, 0, "", "", 0,0);
                showSuccessAlert = true;
            }
            else
            {

                showSuccessAlert = false;
            }
        }
        private static DirectoryInfo GetUploadFolder(int NumeroTiquete)
        {
            //var desktop = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var desktop = System.Configuration.ConfigurationManager.AppSettings["RUTA"];
            var upload = Path.Combine(desktop, System.Configuration.ConfigurationManager.AppSettings["CARPETA"] + NumeroTiquete); //PARA PRUEBAS
                                                                                                                                  // var upload = Path.Combine(desktop, @"Adjuntos\"+NumeroTiquete); PARA PRODUCCION
            var di = new DirectoryInfo(upload);

            if (!di.Exists)
                di.Create();

            return di;
        }
        private static FileInfo GetFile(string name, int NumeroTiquete)
        {
            var folder = GetUploadFolder(NumeroTiquete);
            var file = folder.GetFiles(name).Single();
            return file;
        }


        public ActionResult BuscarTecnicoObservaciones(int Id, String TipoConsulta)
        {
            ViewBag.IdTiquete = Id;
            ViewBag.ThumbSize = ThumbSize;

            // traigo a los técnicos asociados a este id del tiquete
            LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntoObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();
            if (TipoConsulta == "Solicitud")
            {
                var miLista = ElCoordinadorDeAdjuntoObservacion.ObtenerAdjuntosTecnicoSolicitud(Id);
                SelectList miListaDeTecnicos = new SelectList(miLista, "idTecnico", "NombreTecnico");
                ViewBag.miListaDeTecnicos = miListaDeTecnicos;
            }
            else
            {
                var miLista = ElCoordinadorDeAdjuntoObservacion.ObtenerAdjuntosTecnico(Id);
                SelectList miListaDeTecnicos = new SelectList(miLista, "idTecnico", "NombreTecnico");
                ViewBag.miListaDeTecnicos = miListaDeTecnicos;
            }

            ViewBag.TipoConsulta = TipoConsulta;

            return View();
        }

        public ActionResult AdjuntoObservacionSolicitud(int IdTecnico, int IdSolicitud, int tipoSolicitud)
        {

            LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntosObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();

            List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeObservaciones = ElCoordinadorDeAdjuntosObservacion.ObtenerObservacionesDelTecnicoxSolicitud(IdTecnico, IdSolicitud, tipoSolicitud);

            List<Models.ModeloAdjuntoObservaciones> AdjuntoObservaciones = new List<Models.ModeloAdjuntoObservaciones>();


            foreach (var item in LaListaDeObservaciones)
            {
                Models.ModeloAdjuntoObservaciones ElObservacionAMostrar = new Models.ModeloAdjuntoObservaciones();
                ElObservacionAMostrar.idSolicitud = item.idTiquete;
                ElObservacionAMostrar.NombreTecnico = item.NombreTecnico;
                ElObservacionAMostrar.Observacion = item.Observacion;
                ElObservacionAMostrar.Adjuntos = item.Adjunto;
                ElObservacionAMostrar.FECHAHORA_ADJUNTO = item.FECHAHORA_ADJUNTO;
                ElObservacionAMostrar.Id = item.Id;
                ElObservacionAMostrar.DetalleCierre = item.DetalleCierre;

                AdjuntoObservaciones.Add(ElObservacionAMostrar);
            }

            ViewBag.TipoConsulta = "Solicitud";


            return View(AdjuntoObservaciones);

        }

        [HttpGet]

        public FileResult GetArchive(int id)
        {
            LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes();
            LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntosObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();

            List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeObservaciones = ElCoordinadorDeAdjuntosObservacion.ObtenerArchivoDeObservacion(id);

            byte[] myByte = null;

            string nombreArchivo = "";
            string extension = "";
            string NombreCompleto = "";
            foreach (var item in LaListaDeObservaciones)
            {
                Models.ModeloAdjuntoObservaciones ElObservacionAMostrar = new Models.ModeloAdjuntoObservaciones();

                ElObservacionAMostrar.Adjuntos = item.Adjunto;
                ElObservacionAMostrar.Nombre_Archivo = item.Nombre;
                ElObservacionAMostrar.Extension = item.Extension;

                string archivo = ElObservacionAMostrar.Adjuntos;
                nombreArchivo = ElObservacionAMostrar.Nombre_Archivo;
                extension = ElObservacionAMostrar.Extension;


                //si el archivo tiene extensión se la quita
                int fileExtPos = nombreArchivo.LastIndexOf(".");
                if (fileExtPos >= 0)
                    nombreArchivo = nombreArchivo.Substring(0, fileExtPos);

                NombreCompleto = nombreArchivo + extension;
                myByte = Convert.FromBase64String(archivo);


            }


            return File(myByte, MediaTypeNames.Application.Octet, NombreCompleto);

        }

        public void AgregarObservacion_Automatica(String Detalle, int IdSolicitud, String CorreoUsuario)
        {


            LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes();
            LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            ProyectoMesaDeServicioV2.Models.NotificacionTiquete LaNotificacion = new ProyectoMesaDeServicioV2.Models.NotificacionTiquete();
            ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinardorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            /////////////////////// Historial del Tiquete
            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
            ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);
            LaObservacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();

            try
            {
                //ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = ElCoordinardorDeTiquetes.ObtenerTiquete(IdTiquete);

                LaNotificacion.Detalle = Detalle;
                LaNotificacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                LaNotificacion.IdTiquete = IdSolicitud;

                int IdTecnico = ElCoordinadorDeTecnicos.ObtenerIdTecnicoConIdUsuario(ElUsuario.ID);

                LaObservacion.Observacion = Detalle;
                
                LaObservacion.NumeroSolicitud = IdSolicitud;
                LaObservacion.IdTecnico = IdTecnico;
                LaObservacion.TipoSolicitud = 5;

                String Resultado = "";
                int ObservacionRegistrada = 0;

                    Resultado = ElCoordinadorDeObservaciones.AgregarObservacionSolicitud(LaObservacion);
                    ObservacionRegistrada = ElCoordinadorDeObservaciones.ObtenerUltimaObservacionSolicitud(IdSolicitud, IdTecnico);
             

                if (Resultado == "Se ha agregado con éxito.")
                {
                    ElHistorial.IdIObjeto = IdSolicitud;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Agregar;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Solicitudes_Comercial;
                    ElHistorial.ValorAnterior = "Registra una observación";
                    ElHistorial.Valor = ObservacionRegistrada;
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    ///////////////////////////////////////
                }
            }
            catch (Exception Error)
            {
                LaNotificacion.Detalle = "error:" + Error;

                ElHistorial.IdIObjeto = IdSolicitud;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.ID;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Agregar;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Solicitudes_Comercial;
                ElHistorial.ValorAnterior = "Error al registrar una observación";
                ElHistorial.ValorActual = Error.ToString();
                ElCoordinadorDeHistorial.Registrar(ElHistorial);

            }
        }
    }

}
