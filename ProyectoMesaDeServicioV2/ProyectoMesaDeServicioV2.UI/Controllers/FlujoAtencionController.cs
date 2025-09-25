using ProyectoMesaDeServicioV2.Models;
using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.Services;
using System.Threading;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class FlujoAtencionController : Controller
    {

        // GET: FlujoAtencion

        public ActionResult FlujoTiquetes(String UsuarioLogueado, String Usuario)
        {
            String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
            Session["COMPANIA"] = Compania;
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
            Session["Usuario"] = Usuario;
            Boolean CondicionDeAutorizacionAdministrativa = LaAutorizacion.EstaAutorizado(UsuarioLogueado, 1);
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(UsuarioLogueado, 2);
            Boolean AutorizacionTecnicoEnGuardia = LaAutorizacion.EstaAutorizado(UsuarioLogueado, 12);
            Boolean AutorizacionTecnico = LaAutorizacion.EstaAutorizado(UsuarioLogueado, 3);
            LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes();

            ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);

            if (CondicionDeAutorizacionJefeTecnico)
            {
                ViewBag.Rol = "2";
            }
            else
            {
                ViewBag.Rol = "1";
            }
            if (Compania != "FSE")
            {
                ViewBag.miLista = "";

                if (CondicionDeAutorizacionJefeTecnico)
                {
                    var miLista = ElCoordinadorDeUsuarios.ObtenerNombreUsuarioPorCola(ElUsuario.ID, ElUsuario.CentroDeCostos);
                    SelectList miListaDeNombres = new SelectList(miLista, "CorreoElectronico", "Nombre");
                    ViewBag.miLista = miListaDeNombres;
                }

            }
            else
            {
                var miLista = ElCoordinadorDeUsuarios.ObtenerUsuarioPorNombre();
                SelectList miListaDeNombres = new SelectList(miLista, "Nombre", "CorreoElectronico");
                ViewBag.miLista = miListaDeNombres;
            }


            if (CondicionDeAutorizacionAdministrativa || AutorizacionTecnico || CondicionDeAutorizacionJefeTecnico)
            {
                ////////////////////////////////////////////////
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();

                LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                if (Compania == "FSE")
                {
                    List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = CoordinadorDeAsignaciones.ObtenerCantidadEstadoTiqueteFSE(ElUsuario.ID_Tecnico);
                    int CantidadAsignados = 0; int CantidadAsignadosSSLA = 0; int CantidadAsignadosNSLA = 0;
                    int CantidadEnProceso = 0; int CantidadEnProcesoSSLA = 0; int CantidadEnProcesoNSLA = 0;
                    int CantidadEnTraslado = 0; int CantidadEnTrasladoSSLA = 0; int CantidadEnTrasladoNSLA = 0;
                    int CantidadEnAtencion = 0; int CantidadEnAtencionSSLA = 0; int CantidadEnAtencionNSLA = 0;
                    int CantidadPausados = 0; int CantidadPausadosSSLA = 0; int CantidadPausadosNSLA = 0;

                    foreach (var item in LaListaDeEstados)
                    {

                        if (item.Valor == 1 || item.Valor == 10)
                        {
                            CantidadAsignados += item.Cantidad;
                            CantidadAsignadosSSLA += item.Cumple_SLA;
                            CantidadAsignadosNSLA += item.No_Cumple_SLA;
                        }
                        else if (item.Valor == 2)
                        {
                            CantidadEnProceso += item.Cantidad;
                            CantidadEnProcesoSSLA += item.Cumple_SLA;
                            CantidadEnProcesoNSLA += item.No_Cumple_SLA;
                        }
                        else if (item.Valor == 11)
                        {
                            CantidadEnTraslado += item.Cantidad;
                            CantidadEnTrasladoSSLA += item.Cumple_SLA;
                            CantidadEnTrasladoNSLA += item.No_Cumple_SLA;
                        }
                        else if (item.Valor == 3)
                        {
                            CantidadEnAtencion += item.Cantidad;
                            CantidadEnAtencionSSLA += item.Cumple_SLA;
                            CantidadEnAtencionNSLA += item.No_Cumple_SLA;
                        }
                        else if (item.Valor == 12)
                        {
                            CantidadPausados += item.Cantidad;
                            CantidadPausadosSSLA += item.Cumple_SLA;
                            CantidadPausadosNSLA += item.No_Cumple_SLA;
                        }



                    }

                    ViewBag.Tecnico = ElUsuario.Nombre + " " + ElUsuario.Apellidos;
                    ViewBag.Flujos = 0;
                    ViewBag.CantidadAsignados = CantidadAsignados; ViewBag.CantidadAsignadosSSLA = CantidadAsignadosSSLA; ViewBag.CantidadAsignadosNSLA = CantidadAsignadosNSLA;
                    ViewBag.CantidadEnProceso = CantidadEnProceso; ViewBag.CantidadEnProcesoSSLA = CantidadEnProcesoSSLA; ViewBag.CantidadEnProcesoNSLA = CantidadEnProcesoNSLA;
                    ViewBag.CantidadEnTraslado = CantidadEnTraslado; ViewBag.CantidadEnTrasladoSSLA = CantidadEnTrasladoSSLA; ViewBag.CantidadEnTrasladoNSLA = CantidadEnTrasladoNSLA;
                    ViewBag.CantidadEnAtencion = CantidadEnAtencion; ViewBag.CantidadEnAtencionSSLA = CantidadEnAtencionSSLA; ViewBag.CantidadEnAtencionNSLA = CantidadEnAtencionNSLA;
                    ViewBag.CantidadPausados = CantidadPausados; ViewBag.CantidadPausadosSSLA = CantidadPausadosSSLA; ViewBag.CantidadPausadosNSLA = CantidadPausadosNSLA;

                    List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstadosFSE = CoordinadorDeAsignaciones.ObtenerCantidadEstadoTiquete(ElUsuario.ID_Tecnico);

                    int NCantidadAsignados = 0;
                    int NCantidadEnProceso = 0;
                    int NCantidadEnTraslado = 0;
                    int NCantidadEnAtencion = 0;
                    int NCantidadPausados = 0;

                    foreach (var item in LaListaDeEstadosFSE)
                    {

                        if (item.Valor == 1 || item.Valor == 10)
                        {
                            NCantidadAsignados += item.Cantidad;
                        }
                        else if (item.Valor == 2)
                        {
                           NCantidadEnProceso += item.Cantidad;
                        }
                        else if (item.Valor == 11)
                        {
                            NCantidadEnTraslado += item.Cantidad;
                        }
                        else if (item.Valor == 3)
                        {
                            NCantidadEnAtencion += item.Cantidad;
                        }
                        else if (item.Valor == 12)
                        {
                            NCantidadPausados += item.Cantidad;
                        }



                    }

                    //ViewBag.Tecnico = ElUsuario.Nombre + " " + ElUsuario.Apellidos;
                    //ViewBag.Flujos = 1;

                    Session["Asignados"] = NCantidadAsignados;
                    Session["Proceso"] = NCantidadEnProceso;
                    Session["Atencion"] = NCantidadEnAtencion;
                    Session["Pausados"] = NCantidadPausados;
                }
                






                return View();
            }

            else
            {
                return RedirectToAction("NoAutenticado", "Main");
            }

        }

        public ActionResult VerTiquetesFlujo(String Usuario, String EstadoSolicitud, String UsuarioLogueado)
        {
            if (Session["CantObservaciones"] == null)
            {

            }
            else
            {
                ViewBag.RetornoObservaciones = RetornoCantidadObservaciones((int)Session["CantObservaciones"]);
            }

            String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
            Session["COMPANIA"] = Compania;
            Session["UsuarioLogueado"] = Usuario;

            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(Usuario, 1);
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(Usuario, 2);
            Boolean AutorizacionTecnico = LaAutorizacion.EstaAutorizado(Usuario, 3);
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();

            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);

            if (CondicionDeAutorizacion || AutorizacionTecnico || CondicionDeAutorizacionJefeTecnico)
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();

                var miLista = ElCoordinadorDeDepartamentos.ObtenerColas();
                SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
                ViewBag.miLista = miListaDeNombres;

                List<ProyectoMesaDeServicioV2.Models.Estados> MotivosPausa = new List<ProyectoMesaDeServicioV2.Models.Estados>();

                MotivosPausa = ElCoordinadorDeEstados.ObtenerEstadosMotivoEnPausa();

                List<ProyectoMesaDeServicioV2.Models.Estados> MotivosCierre = new List<ProyectoMesaDeServicioV2.Models.Estados>();

                MotivosCierre = ElCoordinadorDeEstados.ObtenerEstadosMotivoDeCierre();



                var miListaMotivosPausa = MotivosPausa;
                SelectList miListaMotivos = new SelectList(miListaMotivosPausa, "Nombre", "Nombre");
                ViewBag.miListaMotivosPausa = miListaMotivos;

                var miListaMotivosCierre = MotivosCierre;
                SelectList miListaMotivosC = new SelectList(miListaMotivosCierre, "Nombre", "Nombre");
                ViewBag.miListaMotivosCierre = miListaMotivosC;

                bool Atender = ElCoordinadorDeTiquetes.PuedeAtender(ElUsuario.ID_Tecnico);
                ViewBag.AtenderTiquete = Atender;

                if (Compania == "FSE" && (EstadoSolicitud == "1,10" || EstadoSolicitud == "3"))
                {

                    List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesFSE = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesxFSE(EstadoSolicitud, ElUsuario.ID_Tecnico);
                    List<Models.ModeloTiquete> LaListaConElModeloAMostrarFSE = new List<ModeloTiquete>();

                    foreach (var itemTiquete in LaListaDeTiquetesFSE)
                    {
                        Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();
                        ElModeloDeTiquete.Id = itemTiquete.Id;
                        ElModeloDeTiquete.Duracion = itemTiquete.Duracion;
                        ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                        ElModeloDeTiquete.FechaDeRegistro = itemTiquete.FechaRegistro;
                        ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa.Trim();
                        ElModeloDeTiquete.Tipo_Servicio = itemTiquete.TipoDeServicio;
                        ElModeloDeTiquete.Titulo = itemTiquete.Titulo;
                        ElModeloDeTiquete.Tipo_Peticion = itemTiquete.TipoDePeticion;
                        ElModeloDeTiquete.Cola = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                        ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                        ElModeloDeTiquete.Prioridad = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                        ElModeloDeTiquete.TiempoEstimado = itemTiquete.TiempoEstimado;
                        ElModeloDeTiquete.DescripcionDeEquipo = itemTiquete.DescripcionEquipo;
                        ElModeloDeTiquete.ModeloDeEquipo = itemTiquete.Modelo;
                        ElModeloDeTiquete.TecnicoLider = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                        ElModeloDeTiquete.FechaActual = LaFuncion.ObtenerFechaDelServidor();
                        ElModeloDeTiquete.FechaLimite = itemTiquete.FechaLimite;
                        ElModeloDeTiquete.Linea_Conectividad = itemTiquete.Linea_Conectividad;

                        if (Compania == "FSE")
                        {

                            List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> LaObservacion = ElCoordinadorDeObservaciones.ObtenerObservacionesPorTiquete_Ultima_Observacion(itemTiquete.Id);

                            ElModeloDeTiquete.Codigo_Cliente = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                            ElModeloDeTiquete.Detalle = itemTiquete.Detalle;
                            ElModeloDeTiquete.TiempoTranscurrido = (ElModeloDeTiquete.FechaActual - ElModeloDeTiquete.FechaDeRegistro).Days.ToString() + " días";
                            ElModeloDeTiquete.Nombre_Contacto = itemTiquete.NombreDelCliente;
                            ElModeloDeTiquete.Apellido_Contacto = itemTiquete.ApellidoDelCliente;

                            int IdTecnico = ElCoordinadorDeTecnicos.ObtenerIdTecnicoConNombre(ElModeloDeTiquete.TecnicoLider);

                            ElModeloDeTiquete.EstadoAsignacion = ElCoordinadorDeAsignaciones.ObtenerEstadosDeAsignacion(itemTiquete.Id);

                            if (ElModeloDeTiquete.FechaActual <= ElModeloDeTiquete.FechaLimite)
                            {
                                ElModeloDeTiquete.Cumplimiento_SLA = "Cumple SLA";
                            }
                            else
                            {
                                ElModeloDeTiquete.Cumplimiento_SLA = "No Cumple SLA";
                            }


                            if (LaObservacion.Count > 1)
                            {
                                foreach (var a in LaObservacion)
                                {
                                    ElModeloDeTiquete.Observacion = a.Observacion;
                                }
                            }
                            else
                            {
                                ElModeloDeTiquete.Observacion = "N/R";
                            }

                        }



                        LaListaConElModeloAMostrarFSE.Add(ElModeloDeTiquete);

                    }
                    if (EstadoSolicitud == "1,10")
                    {
                        ViewBag.EstadoTiquete = "ASIGNADOS";
                    }
                    else if (EstadoSolicitud == "2")
                    {
                        ViewBag.EstadoTiquete = "EN PROCESO";
                    }
                    else if (EstadoSolicitud == "11")
                    {
                        ViewBag.EstadoTiquete = "EN TRASLADO";
                    }
                    else if (EstadoSolicitud == "3")
                    {
                        ViewBag.EstadoTiquete = "EN ATENCION";
                    }
                    else if (EstadoSolicitud == "6")
                    {
                        ViewBag.EstadoTiquete = "TERMINADOS";
                    }
                    else if (EstadoSolicitud == "12")
                    {
                        ViewBag.EstadoTiquete = "EN PAUSA";
                    }


                    List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstadosFSE = CoordinadorDeAsignaciones.ObtenerCantidadEstadoTiquete(ElUsuario.ID_Tecnico);

                    int CantidadAsignados = 0;
                    int CantidadEnProceso = 0;
                    int CantidadEnTraslado = 0;
                    int CantidadEnAtencion = 0;
                    int CantidadPausados = 0;

                    foreach (var item in LaListaDeEstadosFSE)
                    {

                        if (item.Valor == 1 || item.Valor == 10)
                        {
                            CantidadAsignados += item.Cantidad;
                        }
                        else if (item.Valor == 2)
                        {
                            CantidadEnProceso += item.Cantidad;
                        }
                        else if (item.Valor == 11)
                        {
                            CantidadEnTraslado += item.Cantidad;
                        }
                        else if (item.Valor == 3)
                        {
                            CantidadEnAtencion += item.Cantidad;
                        }
                        else if (item.Valor == 12)
                        {
                            CantidadPausados += item.Cantidad;
                        }



                    }

                    ViewBag.Tecnico = ElUsuario.Nombre + " " + ElUsuario.Apellidos;
                    ViewBag.Flujos = 1;

                    Session["Asignados"] = CantidadAsignados;
                    Session["Proceso"] = CantidadEnProceso;
                    Session["Atencion"] = CantidadEnAtencion;
                    Session["Pausados"] = CantidadPausados;



                    return View(LaListaConElModeloAMostrarFSE);
                }
                else
                {

                    List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesxEstado(EstadoSolicitud, ElUsuario.ID_Tecnico);
                    List<Models.ModeloTiquete> LaListaConElModeloAMostrar = new List<ModeloTiquete>();

                    foreach (var itemTiquete in LaListaDeTiquetes)
                    {
                        Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();
                        ElModeloDeTiquete.Id = itemTiquete.Id;
                        ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                        ElModeloDeTiquete.FechaDeRegistro = itemTiquete.FechaRegistro;
                        ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa.Trim();
                        ElModeloDeTiquete.Titulo = itemTiquete.Titulo;
                        ElModeloDeTiquete.Cola = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                        ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                        ElModeloDeTiquete.Prioridad = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                        ElModeloDeTiquete.TiempoEstimado = itemTiquete.TiempoEstimado;
                        ElModeloDeTiquete.DescripcionDeEquipo = itemTiquete.DescripcionEquipo;
                        ElModeloDeTiquete.ModeloDeEquipo = itemTiquete.Modelo;
                        ElModeloDeTiquete.TecnicoLider = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                        ElModeloDeTiquete.FechaActual = LaFuncion.ObtenerFechaDelServidor();
                        ElModeloDeTiquete.FechaEstimada = itemTiquete.FechaEstimada;
                        ElModeloDeTiquete.Linea_Conectividad = itemTiquete.Linea_Conectividad;

                        if (Compania == "FSE")
                        {

                            List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> LaObservacion = ElCoordinadorDeObservaciones.ObtenerObservacionesPorTiquete_Ultima_Observacion(itemTiquete.Id);

                            ElModeloDeTiquete.Codigo_Cliente = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                            ElModeloDeTiquete.Detalle = itemTiquete.Detalle;
                            ElModeloDeTiquete.TiempoTranscurrido = (ElModeloDeTiquete.FechaActual - ElModeloDeTiquete.FechaDeRegistro).Days.ToString() + " días";
                            ElModeloDeTiquete.Nombre_Contacto = itemTiquete.NombreDelCliente;
                            ElModeloDeTiquete.Apellido_Contacto = itemTiquete.ApellidoDelCliente;

                            int IdTecnico = ElCoordinadorDeTecnicos.ObtenerIdTecnicoConNombre(ElModeloDeTiquete.TecnicoLider);

                            ElModeloDeTiquete.EstadoAsignacion = ElCoordinadorDeAsignaciones.ObtenerEstadosDeAsignacion(itemTiquete.Id);

                            if (ElModeloDeTiquete.FechaActual <= ElModeloDeTiquete.FechaEstimada)
                            {
                                ElModeloDeTiquete.Cumplimiento_SLA = "Cumple SLA";
                            }
                            else
                            {
                                ElModeloDeTiquete.Cumplimiento_SLA = "No Cumple SLA";
                            }


                            if (LaObservacion.Count > 1)
                            {
                                foreach (var a in LaObservacion)
                                {
                                    ElModeloDeTiquete.Observacion = a.Observacion;
                                }
                            }
                            else
                            {
                                ElModeloDeTiquete.Observacion = "N/R";
                            }

                        }



                        LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                    }

                    if (EstadoSolicitud == "1,10")
                    {
                        ViewBag.EstadoTiquete = "ASIGNADOS";
                    }
                    else if (EstadoSolicitud == "2")
                    {
                        ViewBag.EstadoTiquete = "EN PROCESO";
                    }
                    else if (EstadoSolicitud == "11")
                    {
                        ViewBag.EstadoTiquete = "EN TRASLADO";
                    }
                    else if (EstadoSolicitud == "3")
                    {
                        ViewBag.EstadoTiquete = "EN ATENCION";
                    }
                    else if (EstadoSolicitud == "6")
                    {
                        ViewBag.EstadoTiquete = "TERMINADOS";
                    }
                    else if (EstadoSolicitud == "12")
                    {
                        ViewBag.EstadoTiquete = "EN PAUSA";
                    }


                    List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = CoordinadorDeAsignaciones.ObtenerCantidadEstadoTiquete(ElUsuario.ID_Tecnico);

                    int CantidadAsignados = 0;
                    int CantidadEnProceso = 0;
                    int CantidadEnTraslado = 0;
                    int CantidadEnAtencion = 0;
                    int CantidadPausados = 0;

                    foreach (var item in LaListaDeEstados)
                    {

                        if (item.Valor == 1 || item.Valor == 10)
                        {
                            CantidadAsignados += item.Cantidad;
                        }
                        else if (item.Valor == 2)
                        {
                            CantidadEnProceso += item.Cantidad;
                        }
                        else if (item.Valor == 11)
                        {
                            CantidadEnTraslado += item.Cantidad;
                        }
                        else if (item.Valor == 3)
                        {
                            CantidadEnAtencion += item.Cantidad;
                        }
                        else if (item.Valor == 12)
                        {
                            CantidadPausados += item.Cantidad;
                        }



                    }

                    ViewBag.Tecnico = ElUsuario.Nombre + " " + ElUsuario.Apellidos;
                    ViewBag.Flujos = 1;

                    Session["Asignados"] = CantidadAsignados;
                    Session["Proceso"] = CantidadEnProceso;
                    Session["Atencion"] = CantidadEnAtencion;
                    Session["Pausados"] = CantidadPausados;



                    return View(LaListaConElModeloAMostrar);
                }
            }

            else
            {

                return RedirectToAction("NoAutenticado", "Home");

            }
        }

        public ActionResult CambiarEstadoTiquete(String Usuario, String EstadoSolicitud, int IdTiquete, String Motivo)
        {
            int CantidadObservaciones = 0;
            try
            {


                //LogicaDeNegocios.CoordinadorDeInformesDeTecnico ElCoordinadoInformes = new LogicaDeNegocios.CoordinadorDeInformesDeTecnico();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.TiemposEjecucion ElTiempoARegistrar = new ProyectoMesaDeServicioV2.Models.TiemposEjecucion();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

                LogicaDeNegocios.CoordinadorDeInformesDeTecnico ElCoordinadoInformes = new LogicaDeNegocios.CoordinadorDeInformesDeTecnico();
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadoObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
                LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
                LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeTecnicos CoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();

                String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
                
                string Cliente = "";


                ElTiquete = CoordinadorDeTiquetes.ObtenerTiquete(IdTiquete);

                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);
                ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = CoordinadorDeTecnicos.ObtenerTecnico(ElUsuario.ID_Tecnico);
                ProyectoMesaDeServicioV2.Models.Cliente ElCliente = ElCoordinadorDeClientes.ObtenerClientesPorNombre(ElTiquete.NombreDeEmpresa);

                if (EstadoSolicitud.Equals("2")) //EN PROCESO
                {
                    /////////////////////// Historial del Tiquete
                    ElHistorial.IdIObjeto = IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    ElHistorial.ValorActual = "Coloco tiquete en proceso";
                    ElHistorial.ValorAnterior = "Coloco tiquete en proceso";
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    //////////////////////////////////////////////////

                    ElCoordinadorDeTiquetes.CambiarAEstadoAEnProceso(IdTiquete);
                    ElCoordinadorDeAsignacion.CambiarAEstadoAEnProceso(ElUsuario.ID_Tecnico, IdTiquete);

                    return RedirectToAction("VerTiquetesFlujo", "FlujoAtencion", new { Usuario = ElUsuario.CorreoElectronico, EstadoSolicitud = 2 });
                }
                else if (EstadoSolicitud.Equals("3")) // EN ATENCION
                {

                    int EstadoTecnicoTiquete = ElCoordinadorDeAsignacion.ObtenerEstadoTecnicoAsignacion(IdTiquete, ElUsuario.ID_Tecnico);

                    ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiquete(IdTiquete);
                    String MotivoPausa = ElCoordinadorDeHistorial.ObtenerMotivoPausa(IdTiquete, ElUsuario.ID_Tecnico);

                    if (((MotivoPausa == "DIFERIDO" || MotivoPausa == "ESPERA DE CLIENTE") && ElTiquete.TipoDePeticion == "INCIDENTE") ||
                                        ((ElTiquete.NombreDeEmpresa == "MULTISERVICIOS FONT S.A" || ElTiquete.NombreDeEmpresa == "GRUPO FYC S.A." || ElTiquete.NombreDeEmpresa == "SERVICIOS TECNOLOGICOS MODERNOS INTEGRADOS / SETEMI S.A.") && EstadoTecnicoTiquete == 12 && MotivoPausa == "ESPERA DE REPUESTOS"))
                    {
                        int HoasAcumuladas = ElCoordinadorDeHistorial.ObtenerCantidadHorasPausado(IdTiquete, ElUsuario.ID_Tecnico);
                        ElCoordinadorDeTiquetes.CambiarSLA_AjustePausa(IdTiquete, HoasAcumuladas);
                    }
                    /////////////////////// Historial del Tiquete
                    ElHistorial.IdIObjeto = IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    ElHistorial.ValorActual = "Coloco tiquete en atención";
                    ElHistorial.ValorAnterior = "Coloco tiquete en atención";
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    //////////////////////////////////////////////////


                    ElCoordinadorDeTiquetes.CambiarAEstadoAtenciendo(IdTiquete);
                    ElCoordinadorDeAsignacion.CambiarAEstadoAAtendiendo(ElUsuario.ID_Tecnico, IdTiquete);

                    return RedirectToAction("VerTiquetesFlujo", "FlujoAtencion", new { Usuario = ElUsuario.CorreoElectronico, EstadoSolicitud = 3 });
                }
                else if (EstadoSolicitud.Equals("11")) // EN TRASLADO
                {
                    int EstadoTecnicoTiquete = ElCoordinadorDeAsignacion.ObtenerEstadoTecnicoAsignacion(IdTiquete, ElUsuario.ID_Tecnico);

                    ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiquete(IdTiquete);
                    String MotivoPausa = ElCoordinadorDeHistorial.ObtenerMotivoPausa(IdTiquete, ElUsuario.ID_Tecnico);

                    if (((MotivoPausa == "DIFERIDO" || MotivoPausa == "ESPERA DE CLIENTE") && ElTiquete.TipoDePeticion == "INCIDENTE") ||
                                        ((ElTiquete.NombreDeEmpresa == "MULTISERVICIOS FONT S.A" || ElTiquete.NombreDeEmpresa == "GRUPO FYC S.A." || ElTiquete.NombreDeEmpresa == "SERVICIOS TECNOLOGICOS MODERNOS INTEGRADOS / SETEMI S.A.") && EstadoTecnicoTiquete == 12 && MotivoPausa == "ESPERA DE REPUESTOS"))
                    {
                        int HoasAcumuladas = ElCoordinadorDeHistorial.ObtenerCantidadHorasPausado(IdTiquete, ElUsuario.ID_Tecnico);
                        ElCoordinadorDeTiquetes.CambiarSLA_AjustePausa(IdTiquete, HoasAcumuladas);
                    }
                    ElHistorial.IdIObjeto = IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    ElHistorial.ValorActual = "Coloca en traslado";
                    ElHistorial.ValorAnterior = "Coloca en traslado";
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    //////////////////////////////////////////////////
                    //ElTraslado.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                    //Respuesta = ElCoordinadorDeHoras.AgregarTiempo(ElTraslado);

                    ElCoordinadorDeTiquetes.CambiaEstadoATraslado(IdTiquete);
                    ElCoordinadorDeAsignacion.CambiarAEstadoEnTraslado(ElUsuario.ID_Tecnico, IdTiquete);

                    return RedirectToAction("VerTiquetesFlujo", "FlujoAtencion", new { Usuario = ElUsuario.CorreoElectronico, EstadoSolicitud = 11 });
                }
                else if (EstadoSolicitud.Equals("12")) // EN PAUSA
                {
                    /////////////////////// Historial del Tiquete
                    ProyectoMesaDeServicioV2.Models.Estados LaListaDeEstados = ElCoordinadorDeAsignacion.ObtenerEstadoTiquete(ElUsuario.ID_Tecnico, IdTiquete);

                    if (LaListaDeEstados.Valor == 11)
                    {

                        ElHistorial.IdIObjeto = IdTiquete;
                        ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                        ElHistorial.IdUsuario = ElUsuario.ID;
                        ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                        ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                        ElHistorial.ValorActual = "Traslado Interrumpido";
                        ElHistorial.ValorAnterior = "Traslado Interrumpido";
                        ElCoordinadorDeHistorial.Registrar(ElHistorial);
                        Thread.Sleep(500);

                    }

                    ElHistorial.IdIObjeto = IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    ElHistorial.ValorActual = Motivo;
                    ElHistorial.ValorAnterior = "Se pone en pausa la asignación";
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    //////////////////////////////////////////////////

                    ElCoordinadorDeAsignacion.CambiarAEstadoEnPausa(ElUsuario.ID_Tecnico, IdTiquete);

                    if (Compania == "FSE")
                    {
                        LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                        ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();

                        ElEmail.Asunto = "SISTEMA MESA SERVICIO FSE TIQUETE #" + IdTiquete + " CLIENTE " + ElCliente.CodigoJDE + " - " + ElCliente.Nombre + ". ";
                        ElEmail.Contenido = "Se ha pausado la atención del tiquete por motivo de " + Motivo.ToLower()
                            + "<br/> - Solicitante: " + ElUsuario.Nombre + ' ' + ElUsuario.Apellidos + ". "
                            + "<br/> - Referencia: " + ElTiquete.NumeroDeCaso + ". "
                            + "<br/> - Tiquete número: " + IdTiquete + ". "
                            + "<br/> - Cliente: " + ElCliente.CodigoJDE + " - " + ElCliente.Nombre + ". "
                            + "<br/> - Tipo de servicio: " + ElTiquete.TipoDeServicio + ". "
                            + "<br/> - Detalle: " + ElTiquete.Detalle + ". "
                        + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                        ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                        ElCordinadorDeCorreos.EnviarCorreo(ElEmail);


                    }


                    return RedirectToAction("VerTiquetesFlujo", "FlujoAtencion", new { Usuario = ElUsuario.CorreoElectronico, EstadoSolicitud = 12 });
                }
                else if (EstadoSolicitud.Equals("6")) // TERMINAR
                {



                    CantidadObservaciones = ElCoordinadoObservaciones.ObtenerObservacionesPorTiquete(IdTiquete).Count();

                    if (CantidadObservaciones > 0)
                    {

                        /////////////////////// Historial del Tiquete
                        ElHistorial.IdIObjeto = IdTiquete;
                        ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                        ElHistorial.IdUsuario = ElUsuario.ID;
                        ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                        ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                        ElHistorial.ValorActual = "Motivo de terminación: " + Motivo;
                        ElHistorial.ValorAnterior = "Termina la asignación";
                        ElCoordinadorDeHistorial.Registrar(ElHistorial);
                        if (Motivo== "OFERTA ENVIADA AL CLIENTE FINAL")
                        {
                            List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> ListaAsignados = ElCoordinadorDeAsignacion.ObtenerListaDeAsignaciones(IdTiquete);
                            foreach (var item in ListaAsignados)
                            {
                                ElCoordinadorDeAsignacion.CambiarAEstadoTerminada(item.IdTecnico, IdTiquete);
                            }
                        }
                        else
                        {
                            ElCoordinadorDeAsignacion.CambiarAEstadoTerminada(ElUsuario.ID_Tecnico, IdTiquete);
                        }
                        
                        

                        List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaDeTiquetes = ElCoordinadorDeAsignacion.AsignacionesSinEstadoTerminada(IdTiquete);
                        ProyectoMesaDeServicioV2.Models.Tecnico TecnicoInfo = ElCoordinadorDeAsignacion.ObtenerInfoTecnico(ElUsuario.ID_Tecnico);


                        bool Pasa = false;

                       
                        LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinador = new LogicaDeNegocios.CoordinadorDeTiquetes();
                        ProyectoMesaDeServicioV2.Models.Tiquete ElTiqueteBuscado = ElCoordinador.ObtenerTiquete(IdTiquete);

                        //ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                        LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();
                        ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();

                        //    ///////////////////// ENVIO DE NOTIFICACIONES A MESA DE SERVICIO
                        LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                        ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                        if (LaListaDeTiquetes.Count != 0)
                        {
                            ElEmail.Asunto = "SISTEMA MESA SERVICIO FSE TIQUETE #" + IdTiquete + " CLIENTE " + ElCliente.CodigoJDE + " - " + ElTiquete.NombreDeEmpresa.Trim() + ". ";
                            ElEmail.Contenido = "Se ha terminado la asignación de orden de trabajo por parte del tecnico: "+ TecnicoInfo.Nombre + " " + TecnicoInfo.Apellidos + ", con el siguiente número de tiquete."
                                + "<br/> - Tiquete número: " + IdTiquete
                                + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                            ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                            ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                        }
                        else
                        {
                            ElCoordinadorDeTiquetes.CambiarAEstadoTerminada(IdTiquete);

                            ElEmail.Asunto = "SISTEMA MESA SERVICIO FSE TIQUETE #" + IdTiquete + " CLIENTE " + ElCliente.CodigoJDE + " - " + ElTiquete.NombreDeEmpresa.Trim() + ". ";
                            ElEmail.Contenido = "Se ha terminado la asignación de orden de trabajo por parte del tecnico: "+ TecnicoInfo.Nombre + " " + TecnicoInfo.Apellidos + ", con el siguiente número de tiquete."
                                + "<br/> - Tiquete número: " + IdTiquete
                                + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                            ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                            ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                        }
                        

                        return RedirectToAction("VerTiquetesFlujo", "FlujoAtencion", new { Usuario = ElUsuario.CorreoElectronico, EstadoSolicitud = 6 });

                    }
                    else
                    {

                        return Json(CantidadObservaciones, JsonRequestBehavior.AllowGet);
                        //return RedirectToAction("VerTiquetesFlujo", "FlujoAtencion", new { Usuario = ElUsuario.CorreoElectronico, EstadoSolicitud = 6 });

                    }
                }
            }

            catch (Exception Error)
            {
                //return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
                return View();
            }

            return Json(CantidadObservaciones, JsonRequestBehavior.AllowGet);
            //return RedirectToAction("VerTiquetesFlujo", "FlujoAtencion");

        }
        private int RetornoCantidadObservaciones(int cantidad)
        {
            return cantidad;
        }

        public ActionResult Detalles(int id)
        {
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
            ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiquete(id);
            if (ElTiquete.ApellidoDelCliente == "")
            {
                ElTiquete.ApellidoDelCliente = "-";

            }
            if (ElTiquete.NumeroDeCaso == "")
            {
                ElTiquete.NumeroDeCaso = "-";

            }
            if (ElTiquete.NumeroDeContrato == "")
            {

                ElTiquete.NumeroDeContrato = "-";

            }
            if (ElTiquete.CorreoElectronico == "")
            {

                ElTiquete.CorreoElectronico = "-";

            }
            if (ElTiquete.ExtensionEmpresa == "")
            {

                ElTiquete.ExtensionEmpresa = "-";

            }
            if (ElTiquete.SerieDeEquipo == "")
            {

                ElTiquete.SerieDeEquipo = "-";

            }
            if (ElTiquete.Modelo == "")
            {

                ElTiquete.Modelo = "-";

            }
            if (ElTiquete.Marca == "")
            {

                ElTiquete.Marca = "-";

            }
            if (ElTiquete.NumeroDeActivo == "")
            {

                ElTiquete.NumeroDeActivo = "-";

            }
            if (ElTiquete.DetalleCierre == "")
            {

                ElTiquete.DetalleCierre = "-";

            }
            if (ElTiquete.DescripcionEquipo == "")
            {

                ElTiquete.DescripcionEquipo = "-";

            }
            if (ElTiquete.TipoMonedaDesc == "")
            {

                ElTiquete.TipoMonedaDesc = "-";

            }
            if (ElTiquete.CondicionComercialDesc == "")
            {

                ElTiquete.CondicionComercialDesc = "-";

            }

            return View(ElTiquete);
        }

        public ActionResult VerObservacionesDelTiquete(int id)
        {
            LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes();
            List<ProyectoMesaDeServicioV2.Models.NotificacionTiquete> LaListaDeNotificaciones = ElCoordinadorDeNotificaciones.ObtenerNotificacionesDelTiquete(id);
            ViewBag.IdTiquete = id;
            return View(LaListaDeNotificaciones);
        }


        private const int ThumbSize = 160;

        public ActionResult VerAdjuntosDelTiquete(int Id, String Correo, int IdObservacion)
        {
            Session["IDOBSERVACION"] = IdObservacion;
            ViewBag.IdTiquete = Id;
            ViewBag.ThumbSize = ThumbSize;
            return View();
        }

        public ActionResult ObtenerHistorialDeTiquetes(int id)
        {

            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinador = new LogicaDeNegocios.CoordinadorDeHistorias();
            List<ProyectoMesaDeServicioV2.Models.Historial.HistoricoVista> ElHistorialDeTiquetes = ElCoordinador.ObtenerHistorialDeTiquete(id);
            ViewBag.NumeroTiquete = id;
            return View(ElHistorialDeTiquetes);
        }

        private const int Thumb_Size = 160;
        public ActionResult BuscarTecnicoObservaciones(int Id)
        {
            ViewBag.IdTiquete = Id;
            ViewBag.ThumbSize = Thumb_Size;

            // traigo a los técnicos asociados a este id del tiquete
            LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntoObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();
            var miLista = ElCoordinadorDeAdjuntoObservacion.ObtenerAdjuntosTecnico(Id);
            SelectList miListaDeTecnicos = new SelectList(miLista, "idTecnico", "NombreTecnico");
            ViewBag.miListaDeTecnicos = miListaDeTecnicos;

            return View();
        }

        public ActionResult AgregarObservacionesDelTiquete(int id)
        {

            LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes();
            List<ProyectoMesaDeServicioV2.Models.NotificacionTiquete> LaListaDeNotificaciones = ElCoordinadorDeNotificaciones.ObtenerNotificacionesDelTiquete(id);
            ViewBag.IdTiquete = id;


            return View(LaListaDeNotificaciones);
        }

        public ActionResult VerAsignacionesDeTecnicos(int Id)
        {
            ViewBag.IdTiquete = Id;

            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaDeAsignaciones = ElCoordinadorDeAsignaciones.ObtenerListaDeAsignaciones(Id);
            List<Models.ModeloAsignacion> LaListaConElModeloAMostrar = new List<ModeloAsignacion>();
            List<String> ListaDePapeles = new List<string>();
            ListaDePapeles.Add("LIDER");
            ListaDePapeles.Add("TECNICO");
            SelectList miLista = new SelectList(ListaDePapeles);
            ViewBag.ListaDePapeles = miLista;
            foreach (var itemTiquete in LaListaDeAsignaciones)
            {
                ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = new ProyectoMesaDeServicioV2.Models.Tecnico();
                ElTecnico = ElCoordinadorDeTecnicos.ObtenerTecnico(itemTiquete.IdTecnico);
                Models.ModeloAsignacion ElModeloDeAsignacion = new ModeloAsignacion();

                ElModeloDeAsignacion.Id = itemTiquete.Id;
                ElModeloDeAsignacion.PapelEnElEquipo = itemTiquete.PapelEnElEquipo;
                ElModeloDeAsignacion.IdTiquete = itemTiquete.IdTiquete;
                ElModeloDeAsignacion.IdTecnico = itemTiquete.IdTecnico;
                ElModeloDeAsignacion.NombreDelTecnico = ElTecnico.Nombre;
                ElModeloDeAsignacion.ApellidoDelTecnico = ElTecnico.Apellidos;
                ElModeloDeAsignacion.FechaDeRegistro = itemTiquete.FechaDeRegistro;
                ElModeloDeAsignacion.Estado = ElCoordinadorDeEstados.ObtenerEstadosDeAsignacionDeTecnico(itemTiquete.Estado);
                LaListaConElModeloAMostrar.Add(ElModeloDeAsignacion);
            }


            return View(LaListaConElModeloAMostrar);
        }

        public ActionResult PonerEnEjecucion(int NumeroDeTiquete, int IdTecnico, String Usuario)
        {
            try
            {

                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                string Cliente = "";

                ElCoordinadorDeTiquetes.PonerEnEjecucionTiquete(NumeroDeTiquete);
                ElCoordinadorDeTiquetes.PonerEnEjecucionTecnico(NumeroDeTiquete, IdTecnico);


                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuarioCorreo(Usuario);
                ElTiquete = CoordinadorDeTiquetes.ObtenerTiquete(NumeroDeTiquete);
                ProyectoMesaDeServicioV2.Models.Cliente ElCliente = ElCoordinadorDeClientes.ObtenerClientesPorNombre(ElTiquete.NombreDeEmpresa);
                
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                ElHistorial.IdIObjeto = NumeroDeTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.ID;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Crear;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                ElHistorial.ValorActual = "Se crea reasignación para el técnico:" + ElTecnico.Nombre + " " + ElTecnico.Apellidos + "" + " con id: " + IdTecnico;
                ElHistorial.ValorAnterior = "Se crea reasignación para el técnico:" + ElTecnico.Nombre + " " + ElTecnico.Apellidos + "" + " con id: " + IdTecnico; ;
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                
                String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
                if (Compania == "FSE")
                {


                    // ENVIAR NOTIOFICIÓN A MESA
                    LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                    ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                    ElEmail.Asunto = "SISTEMA MESA SERVICIO FSE TIQUETE #" + NumeroDeTiquete + " CLIENTE " + ElCliente.CodigoJDE + " - " + ElTiquete.NombreDeEmpresa + ". ";
                    ElEmail.Contenido = "Se crea reasignación para la atención del tiquete."
                            + "<br/> - Solicitante: " + ElUsuario.Nombre + ' ' + ElUsuario.Apellidos + ". "
                            + "<br/> - Referencia: " + ElTiquete.NumeroDeCaso + ". "
                            + "<br/> - Tiquete número: " + NumeroDeTiquete + ". "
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
                //return View();
                return RedirectToAction("VerAsignacionesDeTecnicos", new { id = NumeroDeTiquete });
            }
            catch
            {
                return View();
            }
        }

        public JsonResult EditarRolDelTecnico(int IdTecnico, int IdTiquete, String Rol, String CorreoUsuario)
        {
            ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeLaAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            String RespuestaAlCliente = "";
            ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacionDelTecnico = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
            ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeAgendaDelTecnico ElCoordinadorDeAgenda = new LogicaDeNegocios.CoordinadorDeAgendaDelTecnico();
            ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacion = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
            LaAsignacion = ElCoordinadorDeLaAsignacion.ObtenerAsignacion(IdTecnico, IdTiquete);
            LaAsignacion.PapelEnElEquipo = Rol;
            ElCoordinadorDeLaAsignacion.ActualizarRolAsignacion(LaAsignacion);


            RespuestaAlCliente = "1";
            /////////////////////// Historial del Tiquete
            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);
            ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

            ElHistorial.IdIObjeto = IdTiquete;
            ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
            ElHistorial.IdUsuario = ElUsuario.ID;
            ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
            ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
            ElHistorial.ValorActual = "Edita Rol " + Rol + " al técnico con id: " + IdTecnico;
            ElHistorial.ValorAnterior = "Edita Rol " + Rol + " al técnico con id: " + IdTecnico;
            ElCoordinadorDeHistorial.Registrar(ElHistorial);
            ///////////////////////////////////////
            return Json(RespuestaAlCliente);
        }

    }
}