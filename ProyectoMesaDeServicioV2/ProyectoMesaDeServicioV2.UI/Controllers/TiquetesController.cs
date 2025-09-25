using Aspose.Cells;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using ExcelDataReader;
using ProyectoMesaDeServicioV2.LogicaDeNegocios;
using ProyectoMesaDeServicioV2.Models;
using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.Services;
using Workbook = Aspose.Cells.Workbook;
using Worksheet = Aspose.Cells.Worksheet;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class TiquetesController : Controller
    {
        public static bool showSuccessAlert = true;

        public ActionResult VerTodosLosTiquetes(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {

            var autorizacion = new Models.CustomAuthorizeAttribute();
            var coordinadorColas = new LogicaDeNegocios.CoordinadorDeColas();
            bool autorizadoAdmin = autorizacion.EstaAutorizado(Usuario.IDUSER, 1);
            bool autorizadoJefeTecnico = autorizacion.EstaAutorizado(Usuario.IDUSER, 2);
            bool autorizadoTecnicoEnGuardia = autorizacion.EstaAutorizado(Usuario.IDUSER, 12);

            string compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
            Session["COMPANIA"] = compania;


            if (autorizadoAdmin && compania == "FSE")
            {
                var listaColas = coordinadorColas.ObtenerColas();

                ViewBag.listaDeDepartamentos = new SelectList(listaColas, "Id", "Nombre");
                var coordinadorTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                var funcionesGenerales = new LogicaDeNegocios.FuncionesGenerales();
                var fechaActualServidor = funcionesGenerales.ObtenerFechaDelServidor();

                // 🔹 Estados de tiquetes "Sin asignar"
                var estadosSinAsignar = new[] { 1, 7, 8, 9, 21 };

                var listaTiquetes = coordinadorTiquetes.ObtenerTiquetesSegunEstado(estadosSinAsignar);

                var listaModelos = listaTiquetes.Select(t => new ModeloTiqueteAsignacion
                {
                    Id = t.Id,
                    NombreDeEmpresa = t.NombreDeEmpresa?.Trim(),
                    Duracion = t.Duracion,
                    Tipo_Peticion = t.Tipo_Peticion,
                    Titulo = t.Titulo,
                    Cola = t.Cola,
                    Codigo_Cliente = t.Codigo_Cliente,
                    Estado = t.Estado,
                    NumeroDeCaso = t.NumeroDeCaso,
                    Detalle = t.Detalle,
                    Prioridad = t.Prioridad,
                    ActivoDelEquipo = t.ActivoDelEquipo,
                    ModeloDeEquipo = t.ModeloDeEquipo,
                    SerieDelEquipo = t.SerieDelEquipo,
                    DescripcionDeEquipo = t.DescripcionDeEquipo,
                    MarcaDeEquipo = t.MarcaDeEquipo,
                    TiempoEstimado = t.TiempoEstimado,
                    FechaDeRegistro = t.FechaDeRegistro,
                    FechaActual = fechaActualServidor,
                    TiempoTranscurrido = (fechaActualServidor - t.FechaDeRegistro).Days + " días",
                    FechaEstimada = t.FechaEstimada,
                    Nombre_Contacto = t.Nombre_Contacto,
                    Apellido_Contacto = t.Apellido_Contacto,
                    Cumplimiento_SLA = t.Cumplimiento_SLA
                }).ToList();

                return View(listaModelos);
            }
            else if (autorizadoJefeTecnico || autorizadoTecnicoEnGuardia)
            {
                return RedirectToAction("VerTodosLosTiquetesJefeTecnico", Usuario);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");
            }
        }

        public ActionResult VerTodosLosTiquetesJefeTecnico(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 2);
            Boolean AutorizacionTecnicoEnGuardia = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 12);
            if (CondicionDeAutorizacionJefeTecnico == true)
            {

                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);

                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
                List<ProyectoMesaDeServicioV2.Models.Cola> miLista = ElCoordinadorDeColas.ObtenerColasPorCentroDeCostos(ElUsuario.CentroDeCostos);
                SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
                ViewBag.miLista = miListaDeNombres;

                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();

                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesEnColaJefeTecnico(ElUsuario.CentroDeCostos, miLista);
                List<Models.ModeloTiqueteAsignacion> LaListaConElModeloAMostrar = new List<ModeloTiqueteAsignacion>();

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiqueteAsignacion ElModeloDeTiquete = new ModeloTiqueteAsignacion();
                    ElModeloDeTiquete.Id = itemTiquete.Id;
                    ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.NumeroDeContrato = itemTiquete.NumeroDeContrato;
                    ElModeloDeTiquete.FechaDeRegistro = itemTiquete.FechaRegistro;
                    ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa.Trim();
                    ElModeloDeTiquete.TipoDeServicio = itemTiquete.TipoDeServicio;
                    ElModeloDeTiquete.Titulo = itemTiquete.Titulo;
                    ElModeloDeTiquete.Cola = ElCoordinadorDeColas.ObtenerNombreDeCola(itemTiquete.IdCola);
                    ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                    ElModeloDeTiquete.Prioridad = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                    ElModeloDeTiquete.TiempoEstimado = itemTiquete.TiempoEstimado;
                    ElModeloDeTiquete.DescripcionDeEquipo = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.ModeloDeEquipo = itemTiquete.Modelo;
                    ElModeloDeTiquete.FechaActual = LaFuncion.ObtenerFechaDelServidor();
                    ElModeloDeTiquete.FechaEstimada = itemTiquete.FechaEstimada;
                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }
                return View(LaListaConElModeloAMostrar);
                if (Compania == "FSE")
                {
                    List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesFSE = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesEnColaJefeTecnicoFSE(ElUsuario.CentroDeCostos, miLista);
                    List<Models.ModeloTiqueteAsignacion> LaListaConElModeloAMostrarFSE = new List<ModeloTiqueteAsignacion>();

                    foreach (var itemTiquete in LaListaDeTiquetesFSE)
                    {
                        Models.ModeloTiqueteAsignacion ElModeloDeTiquete = new ModeloTiqueteAsignacion();
                        ElModeloDeTiquete.Id = itemTiquete.Id;
                        ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                        ElModeloDeTiquete.NumeroDeContrato = itemTiquete.NumeroDeContrato;
                        ElModeloDeTiquete.FechaDeRegistro = itemTiquete.FechaRegistro;
                        ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa.Trim();
                        ElModeloDeTiquete.TipoDeServicio = itemTiquete.TipoDeServicio;
                        ElModeloDeTiquete.Titulo = itemTiquete.Titulo;
                        ElModeloDeTiquete.Cola = ElCoordinadorDeColas.ObtenerNombreDeCola(itemTiquete.IdCola);
                        ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                        ElModeloDeTiquete.Prioridad = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                        ElModeloDeTiquete.TiempoEstimado = itemTiquete.TiempoEstimado;
                        ElModeloDeTiquete.DescripcionDeEquipo = itemTiquete.DescripcionEquipo;
                        ElModeloDeTiquete.ModeloDeEquipo = itemTiquete.Modelo;
                        ElModeloDeTiquete.FechaActual = LaFuncion.ObtenerFechaDelServidor();
                        ElModeloDeTiquete.FechaLimite = itemTiquete.FechaLimite;
                        LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                    }
                    return View(LaListaConElModeloAMostrarFSE);
                }
            }
            else if (AutorizacionTecnicoEnGuardia == true)
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();

                var miLista = ElCoordinadorDeDepartamentos.ObtenerColasPorCentroDeCostos(ElUsuario.CentroDeCostos);
                SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
                ViewBag.miLista = miListaDeNombres;

                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesEnCola();
                List<Models.ModeloTiqueteAsignacion> LaListaConElModeloAMostrar = new List<ModeloTiqueteAsignacion>();

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiqueteAsignacion ElModeloDeTiquete = new ModeloTiqueteAsignacion();
                    ElModeloDeTiquete.Id = itemTiquete.Id;
                    ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.NumeroDeContrato = itemTiquete.NumeroDeContrato;
                    ElModeloDeTiquete.FechaDeRegistro = itemTiquete.FechaRegistro;
                    ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa.Trim();
                    ElModeloDeTiquete.TipoDeServicio = itemTiquete.TipoDeServicio;
                    ElModeloDeTiquete.Titulo = itemTiquete.Titulo;
                    ElModeloDeTiquete.Cola = ElCoordinadorDeColas.ObtenerNombreDeCola(itemTiquete.IdCola);
                    ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                    ElModeloDeTiquete.Prioridad = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                    ElModeloDeTiquete.TiempoEstimado = itemTiquete.TiempoEstimado;
                    ElModeloDeTiquete.DescripcionDeEquipo = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.ModeloDeEquipo = itemTiquete.Modelo;
                    ElModeloDeTiquete.FechaActual = LaFuncion.ObtenerFechaDelServidor();
                    ElModeloDeTiquete.FechaEstimada = itemTiquete.FechaEstimada;
                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }



                return View(LaListaConElModeloAMostrar);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");
            }

        }
        public ActionResult VertodosLosTiquetesEnAtencion(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS usuario)
        {
            // ----- Autenticación -----
            var autorizacion = new Models.CustomAuthorizeAttribute();
            bool autorizado = autorizacion.EstaAutorizado(usuario.IDUSER, 1);
            bool autorizadoJefeTecnico = autorizacion.EstaAutorizado(usuario.IDUSER, 2);
            bool autorizadoTecnicoEnGuardia = autorizacion.EstaAutorizado(usuario.IDUSER, 12);

            string compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
            Session["COMPANIA"] = compania;

            var coordinadorTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            var funcionesGenerales = new LogicaDeNegocios.FuncionesGenerales();
            var fechaActualServidor = funcionesGenerales.ObtenerFechaDelServidor();

            var listaModelos = new List<ModeloTiquete>();

            if (autorizado && compania == "FSE")
            {
                var estadosEnAtencion = new[] { 2, 3, 4, 5, 6, 19 };
                var listaTiquetes = coordinadorTiquetes.ObtenerTiquetesSegunEstado(estadosEnAtencion);

                listaModelos = listaTiquetes.Select(t => new ModeloTiquete
                {
                    Id = t.Id,
                    NombreDeEmpresa = t.NombreDeEmpresa?.Trim(),
                    Duracion = t.Duracion,
                    Tipo_Peticion = t.Tipo_Peticion,
                    Titulo = t.Titulo,
                    Cola = t.Cola,
                    Estado = t.NombreEstado, 
                    NumeroDeCaso = t.NumeroDeCaso,
                    Detalle = t.Detalle,
                    Prioridad = t.Prioridad.ToString(),
                    ActivoDelEquipo = t.ActivoDelEquipo,
                    ModeloDeEquipo = t.ModeloDeEquipo,
                    SerieDelEquipo = t.SerieDelEquipo,
                    DescripcionDeEquipo = t.DescripcionDeEquipo,
                    MarcaDeEquipo = t.MarcaDeEquipo,
                    TiempoEstimado = t.TiempoEstimado,
                    FechaDeRegistro = t.FechaDeRegistro,
                    FechaActual = fechaActualServidor,
                    TiempoTranscurrido = (fechaActualServidor - t.FechaDeRegistro).Days + " días",
                    FechaEstimada = t.FechaEstimada,
                    Nombre_Contacto = t.Nombre_Contacto,
                    Apellido_Contacto = t.Apellido_Contacto,
                    TecnicoLider = t.TecnicoLider,
                    EstadoAsignacion = t.EstadoAsignacion,
                    Cumplimiento_SLA = t.Cumplimiento_SLA
                }).ToList();

                return View(listaModelos);
            }
            else if (autorizadoJefeTecnico || autorizadoTecnicoEnGuardia)
            {
                return RedirectToAction("VerTodosLosTiquetesEnAtencionJefeTecnico", usuario);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");
            }
        }









        public ActionResult VerTodosLosTiquetesEnAtencionJefeTecnico(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
            Session["COMPANIA"] = Compania;

            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 2);
            Boolean AutorizacionTecnicoEnGuardia = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 12);
            if (CondicionDeAutorizacion == true)
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);


                var miLista = ElCoordinadorDeDepartamentos.ObtenerColasPorCentroDeCostos(ElUsuario.CentroDeCostos);
                SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
                ViewBag.miLista = miListaDeNombres;
                if (Compania != "FSE")
                {
                    List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesSGS = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesEnAtencionJefeTecnicoSGS(miLista);
                    List<Models.ModeloTiquete> LaListaConElModeloAMostrarSGS = new List<ModeloTiquete>();

                    foreach (var itemTiquete in LaListaDeTiquetesSGS)
                    {
                        Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();
                        ElModeloDeTiquete.Id = itemTiquete.Id;
                        ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                        ElModeloDeTiquete.FechaDeRegistro = itemTiquete.FechaRegistro;
                        ElModeloDeTiquete.Ubicacion = itemTiquete.LugarDeAtencion;
                        ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa;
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
                        LaListaConElModeloAMostrarSGS.Add(ElModeloDeTiquete);
                    }



                    return View(LaListaConElModeloAMostrarSGS);
                }
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesEnAtencionJefeTecnico(miLista);
                List<Models.ModeloTiquete> LaListaConElModeloAMostrar = new List<ModeloTiquete>();

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();
                    ElModeloDeTiquete.Id = itemTiquete.Id;
                    ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.FechaDeRegistro = itemTiquete.FechaRegistro;
                    ElModeloDeTiquete.Ubicacion = itemTiquete.LugarDeAtencion;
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
                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }



                return View(LaListaConElModeloAMostrar);
            }
            else if (AutorizacionTecnicoEnGuardia == true)
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);


                var miLista = ElCoordinadorDeDepartamentos.ObtenerColasPorCentroDeCostos(ElUsuario.CentroDeCostos);
                SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
                ViewBag.miLista = miListaDeNombres;

                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTiquetesEnAtencion();
                List<Models.ModeloTiquete> LaListaConElModeloAMostrar = new List<ModeloTiquete>();

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();
                    ElModeloDeTiquete.Id = itemTiquete.Id;
                    ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.FechaDeRegistro = itemTiquete.FechaRegistro;
                    ElModeloDeTiquete.Ubicacion = itemTiquete.LugarDeAtencion;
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
                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }



                return View(LaListaConElModeloAMostrar);
            }

            else
            {
                return RedirectToAction("NoAutenticado", "Home");

            }

        }
        public ActionResult VerTodosLosTiquetesEnColaAdministrativa(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario) ////////////////////Cambiar logica
        {

            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 1);
            if (CondicionDeAutorizacion == true)
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();

                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTiquetesEnColaAdminsitrativa();
                List<Models.ModeloTiquete> LaListaConElModeloAMostrar = new List<ModeloTiquete>();

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();
                    ElModeloDeTiquete.Id = itemTiquete.Id;
                    ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa.Trim();
                    ElModeloDeTiquete.Titulo = itemTiquete.Titulo;
                    ElModeloDeTiquete.Prioridad = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                    ElModeloDeTiquete.TiempoEstimado = itemTiquete.TiempoEstimado;
                    ElModeloDeTiquete.Cola = ElCoordinadorDeColas.ObtenerNombreDeCola(itemTiquete.IdCola);
                    ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                    ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.FechaActual = LaFuncion.ObtenerFechaDelServidor();
                    ElModeloDeTiquete.FechaEstimada = itemTiquete.FechaEstimada;
                    ElModeloDeTiquete.Linea_Conectividad = itemTiquete.Linea_Conectividad;
                    ElModeloDeTiquete.SerieDelEquipo = itemTiquete.SerieDeEquipo;
                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }



                return View(LaListaConElModeloAMostrar);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");

            }

        }
        public ActionResult VerTiquetesEnAtencionSinDepartamento()
        {
            //String CorreoElectronico
            //  Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            //   Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, "Administrador");
            //    if (CondicionDeAutorizacion == true)
            ///   {
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTiquetesEnAtencion();
            List<Models.ModeloTiquete> LaListaConElModeloAMostrar = new List<ModeloTiquete>();

            foreach (var itemTiquete in LaListaDeTiquetes)
            {
                Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();
                ElModeloDeTiquete.Id = itemTiquete.Id;
                ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa.Trim();
                ElModeloDeTiquete.Titulo = itemTiquete.Titulo;
                ElModeloDeTiquete.Prioridad = itemTiquete.Prioridad.ToString();
                ElModeloDeTiquete.TiempoEstimado = itemTiquete.TiempoEstimado;
                ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                ElModeloDeTiquete.FechaActual = LaFuncion.ObtenerFechaDelServidor();
                ElModeloDeTiquete.FechaEstimada = itemTiquete.FechaEstimada;
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
            }



            return View(LaListaConElModeloAMostrar);
            //}
            //       else
            //     {
            //        return Redirect("NoAutenticado");

            //  }


        }
        public ActionResult VerTodosLosTiquetesNuevos(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 1);

            if (CondicionDeAutorizacion == true)
            {
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
                var miLista = ElCoordinadorDeColas.ObtenerColas();
                SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
                ViewBag.miLista = miListaDeNombres;

                LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();

                List<ProyectoMesaDeServicioV2.Models.SolicitudGeneral> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerTodasLasSolicitudesPortal();
                List<Models.ModeloSolicitudGeneral> LaListaConElModeloAMostrar = new List<ModeloSolicitudGeneral>();

                foreach (var itemSolicitud in LaListaDeSolicitudes)
                {
                    Models.ModeloSolicitudGeneral ElModeloDeSolicitud = new ModeloSolicitudGeneral();
                    ElModeloDeSolicitud.Id = itemSolicitud.Id;
                    ElModeloDeSolicitud.NumeroDeSolicitud = itemSolicitud.NumeroDeSolicitud;
                    if (itemSolicitud.TipoSolicitud == 1)
                    { ElModeloDeSolicitud.TipoSolicitud = "PREVENTA"; }
                    else if (itemSolicitud.TipoSolicitud == 2)
                    { ElModeloDeSolicitud.TipoSolicitud = "IMPLEMENTACION"; }
                    else if (itemSolicitud.TipoSolicitud == 3)
                    { ElModeloDeSolicitud.TipoSolicitud = "INCIDENTE"; }
                    else if (itemSolicitud.TipoSolicitud == 4)
                    { ElModeloDeSolicitud.TipoSolicitud = "CONSULTA"; }
                    else if (itemSolicitud.TipoSolicitud == 5)
                    { ElModeloDeSolicitud.TipoSolicitud = "INSTALACIÓN"; }
                    else if (itemSolicitud.TipoSolicitud == 6)
                    { ElModeloDeSolicitud.TipoSolicitud = "REPARACIÓN EN TALLER"; }
                    else if (itemSolicitud.TipoSolicitud == 7)
                    { ElModeloDeSolicitud.TipoSolicitud = "SOPORTE INTERNO"; }
                    else if (itemSolicitud.TipoSolicitud == 8)
                    { ElModeloDeSolicitud.TipoSolicitud = "PROYECTO"; }
                    else if (itemSolicitud.TipoSolicitud == 9)
                    { ElModeloDeSolicitud.TipoSolicitud = "SOLICITUD DE EQUIPOS"; }
                    ElModeloDeSolicitud.FechaRegistro = itemSolicitud.FechaRegistro;
                    ElModeloDeSolicitud.Solicitante = itemSolicitud.Solicitante;
                    ElModeloDeSolicitud.Titulo = itemSolicitud.Titulo;
                    ElModeloDeSolicitud.TipoSolicitante = ElCoordinadorDeEstados.ObtenerEstadosDeSolicitud(itemSolicitud.TipoDeSolicitante);

                    LaListaConElModeloAMostrar.Add(ElModeloDeSolicitud);
                }

                List<ProyectoMesaDeServicioV2.Models.SolicitudGeneral> LaListaDeSolicitudesClientes = ElCoordinadorDeSolicitudes.ObtenerTodosLasSolicitudesClientes();

                foreach (var itemSolicitud in LaListaDeSolicitudesClientes)
                {
                    Models.ModeloSolicitudGeneral ElModeloDeSolicitud2 = new ModeloSolicitudGeneral();
                    ElModeloDeSolicitud2.Id = itemSolicitud.Id;
                    ElModeloDeSolicitud2.NumeroDeSolicitud = itemSolicitud.NumeroDeSolicitud;
                    if (itemSolicitud.TipoSolicitud == 6)
                    { ElModeloDeSolicitud2.TipoSolicitud = "INCIDENTE"; }
                    else { ElModeloDeSolicitud2.TipoSolicitud = "-"; }
                    ElModeloDeSolicitud2.FechaRegistro = itemSolicitud.FechaRegistro;
                    ElModeloDeSolicitud2.Solicitante = itemSolicitud.Solicitante;
                    ElModeloDeSolicitud2.Titulo = itemSolicitud.Titulo;
                    ElModeloDeSolicitud2.TipoSolicitante = ElCoordinadorDeEstados.ObtenerEstadosDeSolicitud(itemSolicitud.TipoSolicitud);

                    LaListaConElModeloAMostrar.Add(ElModeloDeSolicitud2);
                }
                return View(LaListaConElModeloAMostrar);
            }
            else
            {

                return RedirectToAction("NoAutenticado", "Home");

            }

        }
        public ActionResult BuscarDetallesDelTiqueteNuevo(int id, int numeroSolicitud, string tipoSolicitud, DateTime fechaCreacion, String CorreoElectronicoUsuario)
        {
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
            LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
            LogicaDeNegocios.CoordinadorDeSubTiquetes ElCoordinadorDeSubTiquetes = new LogicaDeNegocios.CoordinadorDeSubTiquetes();

            ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
            int tipoDeSolicitud = CoordinadorDeEstados.ObtenerEstadosDeSolicitudPorNombre(tipoSolicitud);

            List<ProyectoMesaDeServicioV2.Models.ColasAsociadasASolicitud> LaListaDeColasSolicitud = ElCoordinadorDeSolicitudes.ObtenerColaPorSolicitud(numeroSolicitud);
            List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> LaListaDeServiciosSolicitud = ElCoordinadorDeSolicitudes.ObtenerServicioPorSolicitud(numeroSolicitud);


            List<ProyectoMesaDeServicioV2.Models.SubTiquetes.ServiciosParaSubTiquetes> LaListaDeColas = ElCoordinadorDeSubTiquetes.ObtenerColasPorCentroDeCostos(numeroSolicitud);
            ViewBag.miListaDeColasView = LaListaDeColas;

            ViewBag.LaListaDeColas = LaListaDeColasSolicitud;
            ViewBag.LaListaDeServicios = LaListaDeServiciosSolicitud;

            if (tipoDeSolicitud == 5)
            {
                //BUSQUE LA SOLICITUD INTERNA//
                ProyectoMesaDeServicioV2.Models.Solicitud_Preventa LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Preventa();
                LaSolicitud = ElCoordinadorDeSolicitudes.ObtenerDetallesSolicitudPreventa(numeroSolicitud);

                //BUSCAR EL CONTRATO
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeContratos CoordinadorDeContratos = new LogicaDeNegocios.CoordinadorDeContratos();
                ProyectoMesaDeServicioV2.Models.Contrato ElContrato = new ProyectoMesaDeServicioV2.Models.Contrato();
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeClientes CoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
                ProyectoMesaDeServicioV2.Models.Cliente ElCliente = new ProyectoMesaDeServicioV2.Models.Cliente();
                Models.ModeloJSonCliente ElClienteAMostrar = new ModeloJSonCliente();

                ElTiquete.Id = LaSolicitud.Id;
                ElTiquete.NumeroDeCaso = LaSolicitud.NumeroDeProyecto;
                ElTiquete.NombreDeEmpresa = LaSolicitud.NombreDeEmpresa.Trim();
                ElTiquete.NombreDelCliente = LaSolicitud.NombreDelCliente;
                ElTiquete.ApellidoDelCliente = LaSolicitud.ApellidoDelCliente;
                ElTiquete.NumeroDeContrato = LaSolicitud.NumeroDeContrato;
                ElTiquete.CorreoElectronico = LaSolicitud.CorreoElectronico;
                ElTiquete.TelefonoEmpresa = LaSolicitud.TelefonoEmpresa;
                ElTiquete.ExtensionEmpresa = LaSolicitud.ExtensionEmpresa;
                ElTiquete.LugarDeAtencion = LaSolicitud.LugarDeAtencion;
                ElTiquete.Titulo = LaSolicitud.Titulo;
                ElTiquete.Detalle = LaSolicitud.Detalle;
                ElTiquete.Fecha_Cliente = LaSolicitud.FechaPlaneadaCliente.ToString("dd-MM-yyyy HH:mm:ss");
                ElTiquete.Fecha_Font = LaSolicitud.FechaPlaneadaEmpresa.ToString("dd-MM-yyyy HH:mm:ss");
                ElTiquete.CorreoElectronicoUsuario = CorreoElectronicoUsuario;

                DateTime FechaRegistro = Convert.ToDateTime(LaSolicitud.FechaRegistro.ToString("dd-MM-yyyy HH:mm:ss"));

                //ElContrato = CoordinadorDeContratos.ObtenerContrato(ElTiquete.NumeroDeContrato);
                // ElTiquete.TiempoEstimado = ElContrato.TiempoDeDuracion;
                if (LaSolicitud.IdPeticion == 1)
                {
                    ElTiquete.TipoDePeticion = "PREVENTA";
                }
                else if (LaSolicitud.IdPeticion == 2)
                {
                    ElTiquete.TipoDePeticion = "IMPLEMENTACION";
                }

                ElTiquete.TiempoEstimado = ObtenerSLA_Solicitudes(LaSolicitud.FechaPlaneadaEmpresa, FechaRegistro);
                ElTiquete.FechaLimite = Convert.ToDateTime(LaSolicitud.FechaPlaneadaEmpresa.ToString("dd-MM-yyyy HH:mm:ss"));

                List<ProyectoMesaDeServicioV2.Models.TipoDeServicioSolicitud> LaListaDeServicios = ElCoordinadorDeSolicitudes.ObtenerServicioPorSolicitud(numeroSolicitud);
                ViewBag.miListaDeServiciosView = LaListaDeServicios;

                ViewBag.LugarDeAtencion = ElTiquete.LugarDeAtencion;
                ViewBag.Descripcion = ElTiquete.DescripcionEquipo;
                ViewBag.Detalle = ElTiquete.Detalle;
                ViewBag.numeroSolicitud = numeroSolicitud;
                ViewBag.tipoSolicitud = tipoDeSolicitud;
                ViewBag.fechaCreacion = fechaCreacion;
                ViewBag.TipoDeTiquete = LaSolicitud.IdPreventa;
                ViewBag.TiempoEstimado = ElTiquete.TiempoEstimado;



            }
            else if (tipoDeSolicitud == 6)
            {
                //BUSQUE LA SOLICITUD EXTERNA//



                ProyectoMesaDeServicioV2.Models.Solicitud_Cliente LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Cliente();
                LaSolicitud = ElCoordinadorDeSolicitudes.ObtenerDetalleDeSolicitudExterna(id, numeroSolicitud, tipoDeSolicitud);

                //BUSCAR EL CONTRATO
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeContratos CoordinadorDeContratos = new LogicaDeNegocios.CoordinadorDeContratos();
                ProyectoMesaDeServicioV2.Models.Contrato ElContrato = new ProyectoMesaDeServicioV2.Models.Contrato();
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeClientes CoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
                ProyectoMesaDeServicioV2.Models.Cliente ElCliente = new ProyectoMesaDeServicioV2.Models.Cliente();
                Models.ModeloJSonCliente ElClienteAMostrar = new ModeloJSonCliente();

                ElTiquete.Id = LaSolicitud.Id;

                ElTiquete.NombreDeEmpresa = LaSolicitud.NombreDeEmpresa.Trim();
                ElTiquete.NombreDelCliente = LaSolicitud.NombreDelCliente;
                ElTiquete.ApellidoDelCliente = LaSolicitud.ApellidoDelCliente;
                ElTiquete.NumeroDeContrato = LaSolicitud.NumeroDeContrato;
                ElTiquete.CorreoElectronico = LaSolicitud.CorreoElectronico;
                ElTiquete.TelefonoEmpresa = LaSolicitud.TelefonoEmpresa;
                ElTiquete.ExtensionEmpresa = LaSolicitud.ExtensionEmpresa;
                ElTiquete.LugarDeAtencion = LaSolicitud.LugarDeAtencion;
                ElTiquete.Titulo = LaSolicitud.Titulo;
                ElTiquete.Detalle = LaSolicitud.Detalle;
                //
                ElTiquete.Marca = LaSolicitud.Marca;
                ElTiquete.Modelo = LaSolicitud.Modelo;
                ElTiquete.SerieDeEquipo = LaSolicitud.Serie;
                ElTiquete.NumeroDeActivo = LaSolicitud.Activo;
                ElTiquete.DescripcionEquipo = LaSolicitud.Familia;
                ElContrato = CoordinadorDeContratos.ObtenerContrato(ElTiquete.NumeroDeContrato);
                ElTiquete.TiempoEstimado = ElContrato.TiempoDeDuracion;
                ElTiquete.Linea_Conectividad = ElCoordinadorDeSolicitudes.ObtenerLineaConectividadDeSolicitud(LaSolicitud.Id);


                ViewBag.LugarDeAtencion = ElTiquete.LugarDeAtencion;
                ViewBag.Descripcion = ElTiquete.DescripcionEquipo;
                ViewBag.Detalle = ElTiquete.Detalle;
                ViewBag.numeroSolicitud = numeroSolicitud;
                ViewBag.tipoSolicitud = tipoDeSolicitud;
                ViewBag.fechaCreacion = fechaCreacion;

            }



            ////////////////////////////////////////////////
            var miListaDeTipoDePeticion = CoordinadorDeEstados.ObtenerEstadosTipoDePeticion();
            SelectList miListaDeTipoDePeticionView = new SelectList(miListaDeTipoDePeticion, "Nombre", "Nombre");
            ViewBag.miListaDeTipoDePeticionView = miListaDeTipoDePeticionView;
            ////////////////////////////////////////////////
            ///LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            //////////////////////////////////////////////////
            var miListaDePrioridades = CoordinadorDeEstados.ObtenerEstadosDePrioridad();
            SelectList miListaDePrioridadesView = new SelectList(miListaDePrioridades, "Valor", "Nombre");
            ViewBag.miListaDePrioridadesView = miListaDePrioridadesView;
            ///////////////////////////////////////////////// 
            var miListaDeCanales = CoordinadorDeEstados.ObtenerEstadosDeCanal();
            SelectList miListaDeCanalesView = new SelectList(miListaDeCanales, "Nombre", "Nombre");
            ViewBag.miListaDeCanalesView = miListaDeCanalesView;
            ////////////////////////////////////////////////
            var miListaDeTipoDeServicio = CoordinadorDeEstados.ObtenerEstadosDeTipoServicio();
            SelectList miListaDeTipoDeServicioView = new SelectList(miListaDeTipoDeServicio, "Nombre", "Nombre");
            ViewBag.miListaDeTipoDeServicioView = miListaDeTipoDeServicioView;
            ////////////////////////////////////////////////
            var miListaDeDepartamentos = ElCoordinadorDeColas.ObtenerColas();
            SelectList miListaDeDepartamentosView = new SelectList(miListaDeDepartamentos, "Id", "Nombre");
            ViewBag.miListaDeDepartamentosView = miListaDeDepartamentosView;

            return View(ElTiquete);
        }
        public JsonResult BusquedaGeneralDeTiquetes(String tipoParametro, String valorABuscar, String mes, DateTime fechaInicio, DateTime fechaFinal)
        {
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinador = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();

            List<Models.ModeloTiquete> LaListaConElModeloAMostrar = new List<ModeloTiquete>();

            if (tipoParametro == "Tiquete" && valorABuscar != "")
            {
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinador.BuscarGeneralPorTiqute(int.Parse(valorABuscar));

                foreach (var item in LaListaDeTiquetes)
                {
                    Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();

                    ElModeloDeTiquete.Id = item.Id;
                    ElModeloDeTiquete.NumeroDeCaso = item.NumeroDeCaso;
                    ElModeloDeTiquete.NombreDeEmpresa = item.NombreDeEmpresa.Trim();
                    ElModeloDeTiquete.Cola = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(item.IdCola);
                    ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(item.Estado);
                    ElModeloDeTiquete.FechaDeRegistro = item.FechaRegistro;

                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }

            }
            else if (tipoParametro == "Tiquete" && valorABuscar == "")
            {
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinador.BuscarGeneralPorTiquteFechas(fechaInicio, fechaFinal);

                foreach (var item in LaListaDeTiquetes)
                {
                    Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();

                    ElModeloDeTiquete.Id = item.Id;
                    ElModeloDeTiquete.NumeroDeCaso = item.NumeroDeCaso;
                    ElModeloDeTiquete.NombreDeEmpresa = item.NombreDeEmpresa;
                    ElModeloDeTiquete.Cola = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(item.IdCola);
                    ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(item.Estado);
                    ElModeloDeTiquete.FechaDeRegistro = item.FechaRegistro;

                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }

            }
            else if (tipoParametro == "Caso externo")
            {
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinador.BuscarGeneralPorCasoExterno(valorABuscar);

                foreach (var item in LaListaDeTiquetes)
                {
                    Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();

                    ElModeloDeTiquete.Id = item.Id;
                    ElModeloDeTiquete.NumeroDeCaso = item.NumeroDeCaso;
                    ElModeloDeTiquete.NombreDeEmpresa = item.NombreDeEmpresa;
                    ElModeloDeTiquete.Cola = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(item.IdCola);
                    ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(item.Estado);
                    ElModeloDeTiquete.FechaDeRegistro = item.FechaRegistro;

                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }
            }
            if (tipoParametro == "Cliente")
            {
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinador.BuscarGeneralPorClienteFechas(valorABuscar, fechaInicio, fechaFinal);

                foreach (var item in LaListaDeTiquetes)
                {
                    Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();

                    ElModeloDeTiquete.Id = item.Id;
                    ElModeloDeTiquete.NumeroDeCaso = item.NumeroDeCaso;
                    ElModeloDeTiquete.NombreDeEmpresa = item.NombreDeEmpresa;
                    ElModeloDeTiquete.Cola = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(item.IdCola);
                    ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(item.Estado);
                    ElModeloDeTiquete.FechaDeRegistro = item.FechaRegistro;

                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }

            }
            if (tipoParametro == "Linea de Conectividad")
            {
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinador.BuscarGeneralPorLineaConectividadFechas(valorABuscar, fechaInicio, fechaFinal);

                foreach (var item in LaListaDeTiquetes)
                {
                    Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();

                    ElModeloDeTiquete.Id = item.Id;
                    ElModeloDeTiquete.NumeroDeCaso = item.NumeroDeCaso;
                    ElModeloDeTiquete.NombreDeEmpresa = item.NombreDeEmpresa;
                    ElModeloDeTiquete.Cola = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(item.IdCola);
                    ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(item.Estado);
                    ElModeloDeTiquete.FechaDeRegistro = item.FechaRegistro;

                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }

            }
            if (tipoParametro == "Serie")
            {
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinador.BuscarGeneralPorSerie(valorABuscar, mes);

                foreach (var item in LaListaDeTiquetes)
                {
                    Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();

                    ElModeloDeTiquete.Id = item.Id;
                    ElModeloDeTiquete.NumeroDeCaso = item.NumeroDeCaso;
                    ElModeloDeTiquete.NombreDeEmpresa = item.NombreDeEmpresa;
                    ElModeloDeTiquete.Cola = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(item.IdCola);
                    ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(item.Estado);
                    ElModeloDeTiquete.FechaDeRegistro = item.FechaRegistro;

                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }
            }
            else if (tipoParametro == "Activo")
            {
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinador.BuscarGeneralPorActivo(valorABuscar, mes);

                foreach (var item in LaListaDeTiquetes)
                {
                    Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();

                    ElModeloDeTiquete.Id = item.Id;
                    ElModeloDeTiquete.NumeroDeCaso = item.NumeroDeCaso;
                    ElModeloDeTiquete.NombreDeEmpresa = item.NombreDeEmpresa;
                    ElModeloDeTiquete.Cola = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(item.IdCola);
                    ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(item.Estado);
                    ElModeloDeTiquete.FechaDeRegistro = item.FechaRegistro;

                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }
            }

            return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CrearSolicitudATiqueteNuevo(ProyectoMesaDeServicioV2.Models.Tiquete ElNuevoRegistro, int numeroSolicitud, int tipoSolicitud, List<Models.ModeloSubTiquete> LaListaSubTiquetes)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
                LogicaDeNegocios.CoordinadorDeSubTiquetes ElCoordinadorDeSubTiquetes = new LogicaDeNegocios.CoordinadorDeSubTiquetes();
                LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntosObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();
                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
                ///////////////Agrega tiquete general
                ElNuevoRegistro.CanalDeRecepcion = "WEB";
                ElNuevoRegistro.FechaRegistro = FechaActual;

                //ElNuevoRegistro.FechaEstimada = ElNuevoRegistro.FechaRegistro.AddHours(int.Parse(ElNuevoRegistro.TiempoEstimado));
                //ElNuevoRegistro.FechaEstimada = ElNuevoRegistro.FechaLimite.AddHours(int.Parse(ElNuevoRegistro.TiempoEstimado));
                ElNuevoRegistro.FechaEstimada = ElNuevoRegistro.FechaLimite;

                ElNuevoRegistro.FechaCierre = ElNuevoRegistro.FechaEstimada;
                ElNuevoRegistro.FechaDeLlegadaAMesa = FechaActual;
                ElNuevoRegistro.NumeroDeSolicitud = numeroSolicitud;
                //ViewBag.FechaLimite = ElNuevoRegistro.FechaEstimada;
                String Correo = ElNuevoRegistro.CorreoElectronicoUsuario;
                //se comenta para que salga en bd y detalle del tiquete
                //DateTime Fecha_Nula = new DateTime(1900, 1, 1);
                //ElNuevoRegistro.FechaLimite = Fecha_Nula;

                if (tipoSolicitud == 6)
                {
                    ElCoordinadorDeTiquetes.AgregarTiquete(ElNuevoRegistro);
                    ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiqueteParaAgregarAlHistorialCrearSolicitudRegistrada(ElNuevoRegistro.NombreDeEmpresa, ElNuevoRegistro.Titulo, ElNuevoRegistro.Detalle, ElNuevoRegistro.NumeroDeCaso);
                    ElCoordinadorDeSolicitudes.CambiarAEstadoEnProceso(numeroSolicitud, ElTiquete.Id, tipoSolicitud);

                }
                else
                {

                    // ElCoordinadorDeTiquetes.AgregarTiqueteEstadoAsignado(ElNuevoRegistro); 
                    //ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiqueteParaAgregarAlHistorialCrearSolicitudAsignada(ElNuevoRegistro.NombreDeEmpresa, ElNuevoRegistro.Titulo, ElNuevoRegistro.Detalle, ElNuevoRegistro.NumeroDeCaso);
                    /**SE COMENTA PARA PONER EL TIQUETE COMO REGISTRADO
                    YA QUE NO SE ASIGNÓ**/

                    ElCoordinadorDeTiquetes.AgregarTiquete(ElNuevoRegistro);
                    ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiqueteParaAgregarAlHistorialCrearSolicitudRegistrada(ElNuevoRegistro.NombreDeEmpresa, ElNuevoRegistro.Titulo, ElNuevoRegistro.Detalle, ElNuevoRegistro.NumeroDeCaso);
                    ElCoordinadorDeSolicitudes.CambiarAEstadoEnProceso(numeroSolicitud, ElTiquete.Id, tipoSolicitud);


                }
                ///////////////////////////
                ///


                /////////// ACTUALIZAR OBSERVACIONES DE SOLICITUD (AGREGAR ID TIQUETE)
                ElCoordinadorDeAdjuntosObservacion.AgregarTiquete_ObservacionesSolicitud(ElTiquete.Id, numeroSolicitud, tipoSolicitud);


                ////////Busqueda de usuarios
                int IdUsuarioQueRegistroLaSolicitud = ElCoordinadorDeSolicitudes.ObtenerusuarioDeLaSolicitud(numeroSolicitud);
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(ElNuevoRegistro.CorreoElectronicoUsuario);
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuarioDeLaSolicitud = ElCoordinadorDeUsuarios.ObtenerUsuarioPorID(IdUsuarioQueRegistroLaSolicitud);
                ///COSNSULTA AL CONSULTOR/////////////////////

                int IdUsuarioConsultorLaSolicitud = ElCoordinadorDeSolicitudes.ObtenerusuarioDeLaSolicitud(numeroSolicitud);
                ProyectoMesaDeServicioV2.Models.Usuarios ElConsultor = ElCoordinadorDeSolicitudes.ObtenerConsultorDeLaSolicitud(IdUsuarioConsultorLaSolicitud);
                ///////////////////// ENVIO DE NOTIFICACIONES A USUARIO QUE REALIZA LA SOLICITUD
                LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                ElEmail.Contenido = "Se ha creado la asignación de la solicitud de atención, puede consultarla con siguiente número de tiquete."
                    + "<br/> - Tiquete número: " + ElTiquete.Id
                    + "<br/> - Solicitud número: " + numeroSolicitud
                    + "<br/> - Consultor: " + ElConsultor.Nombre + " " + ElConsultor.Apellidos
                    + "<br/> - Contrato número: " + ElNuevoRegistro.NumeroDeContrato
                    + "<br/> - Cliente: " + ElNuevoRegistro.NombreDeEmpresa.Trim()
                    + "<br/> - Contacto: " + ElNuevoRegistro.NombreDelCliente + " " + ElNuevoRegistro.ApellidoDelCliente
                    + "<br/> - Nuúmero de Teléfono: " + ElNuevoRegistro.TelefonoEmpresa
                    + "<br/> - Fecha Solicitud: " + ElNuevoRegistro.FechaRegistro + "    /     " + "- Fecha Estimada:" + ElNuevoRegistro.FechaEstimada
                    + "<br/> - Tiempo esperado de atención: " + ElNuevoRegistro.TiempoEstimado + " hras"
                    + "<br/> - Tipo de Servicio: " + ElNuevoRegistro.TipoDeServicio
                    + "<br/> - Detalle: " + ElNuevoRegistro.Detalle
                    + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                ElEmail.EmailAEnviar = ElUsuarioDeLaSolicitud.CorreoElectronico;
                ElCordinadorDeCorreos.EnviarCorreo(ElEmail);


                ///////////////////// ENVIO DE NOTIFICACIONES MESA DE SERVICIO

                ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                ElEmail.Contenido = "Se ha creado un tiquete apartir de una solicitud de atención, puede consultarla con información."
                    + "<br/> - Tiquete número: " + ElTiquete.Id
                    + "<br/> - Solicitud número: " + numeroSolicitud
                    + "<br/> - Consultor: " + ElConsultor.Nombre + " " + ElConsultor.Apellidos
                      + "<br/> - Contrato número: " + ElNuevoRegistro.NumeroDeContrato
                          + "<br/> - Cliente: " + ElNuevoRegistro.NombreDeEmpresa.Trim()
                          + "<br/> - Contacto: " + ElNuevoRegistro.NombreDelCliente + " " + ElNuevoRegistro.ApellidoDelCliente
                         + "<br/> - Nuúmero de Teléfono: " + ElNuevoRegistro.TelefonoEmpresa
                          + "<br/> - Fecha Solicitud: " + ElNuevoRegistro.FechaRegistro + "    /     " + "- Fecha Estimada:" + ElNuevoRegistro.FechaEstimada
                          + "<br/> - Tiempo esperado de atención: " + ElNuevoRegistro.TiempoEstimado + " hras"
                          + "<br/> - Tipo de Servicio: " + ElNuevoRegistro.TipoDeServicio
                          + "<br/> - Detalle: " + ElNuevoRegistro.Detalle
                    + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                ElCordinadorDeCorreos.EnviarCorreo(ElEmail);


                ///////////////////// SE COMENTA LOS SUBTIQUETES POR QUE NO SE VA A ASIGNAR DE UNA VEZ
                //////////////////////////Registro de SubTiquetes
                //int Contador = 1;
                //List<ProyectoMesaDeServicioV2.Models.SubTiquetes.SubTiquete> LaListaDeSubTiquetes = new List<ProyectoMesaDeServicioV2.Models.SubTiquetes.SubTiquete>();
                //LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                //foreach (var item in LaListaSubTiquetes)
                //{
                //    ProyectoMesaDeServicioV2.Models.SubTiquetes.SubTiquete SubTiquete = new ProyectoMesaDeServicioV2.Models.SubTiquetes.SubTiquete();
                //    SubTiquete.Consecutivo = Contador;
                //    SubTiquete.DetalleDeTerminado = "";
                //    SubTiquete.Detalle = item.Detalle;
                //    SubTiquete.IdServicio = item.IdServicio;
                //    SubTiquete.IdTiquete = ElTiquete.Id;
                //    SubTiquete.TipoDeSubTiquete = 1;
                //    SubTiquete.FechaRegistro = FechaActual;
                //    SubTiquete.FechaLimite = DateTime.Parse(item.FechaLimite);
                //    SubTiquete.FechaTerminado = DateTime.Parse(item.FechaLimite);
                //    TimeSpan DiferenciaDeHoras = SubTiquete.FechaLimite - SubTiquete.FechaRegistro;
                //    SubTiquete.SLA = DiferenciaDeHoras.Hours;
                //    SubTiquete.Estado = 1;
                //    LaListaDeSubTiquetes.Add(SubTiquete);

                //    ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacion = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
                //    LaAsignacion.IdSubTiquete = Contador;
                //    // LaAsignacion.IdTecnico = item.IdAsignacion;
                //    LaAsignacion.IdUsuario = item.IdAsignacion;
                //    LaAsignacion.PapelEnElEquipo = "Lider";
                //    LaAsignacion.PrioridadDelTiquete = ElNuevoRegistro.Prioridad;
                //    LaAsignacion.IdTiquete = ElTiquete.Id;
                //    LaAsignacion.Estado = 1;
                //    LaAsignacion.FechaDeRegistro = FechaActual;
                //    ElCoordinadorDeAsignaciones.ObtenerIdTecnico(LaAsignacion);
                //    ElCoordinadorDeAsignaciones.AsignarTecnico(LaAsignacion);
                //    ////////Busqueda de usuarios
                //    ProyectoMesaDeServicioV2.Models.Usuarios ElUsuarioDeLaAsignacion = ElCoordinadorDeUsuarios.ObtenerUsuarioPorID(item.IdAsignacion);
                //    ////////////////////////

                //    ///////////////////// ENVIO DE NOTIFICACIONES POR CORREO A USUARIO
                //    ProyectoMesaDeServicioV2.Models.Email ElEmailCliente = new ProyectoMesaDeServicioV2.Models.Email();
                //    ElEmailCliente.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                //    ElEmailCliente.Contenido = "Se le ha asignado una solicitud de atención, ya puede verla y gestionar el proceso respectivo."
                //          + "<br/> - Tiquete número: " + ElTiquete.Id +
                //          "<br/> - Sub Tiquete número: " + Contador
                //          + "<br/> - Solicitud número: " + numeroSolicitud
                //          + "<br/> - Consultor: " + ElConsultor.Nombre + " " + ElConsultor.Apellidos + "<br/> - Contrato número: " + ElNuevoRegistro.NumeroDeContrato
                //          + "<br/> - Cliente: " + ElNuevoRegistro.NombreDeEmpresa
                //          + "<br/> - Contacto: " + ElNuevoRegistro.NombreDelCliente + " " + ElNuevoRegistro.ApellidoDelCliente
                //          + "<br/> - Tiempo esperado de atención: " + SubTiquete.SLA + " hras"
                //          + "<br/> - Tipo de Servicio: " + ElNuevoRegistro.TipoDeServicio
                //          + "<br/> - Detalle: " + ElNuevoRegistro.Detalle
                //        + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                //    ElEmailCliente.EmailAEnviar = ElUsuarioDeLaAsignacion.CorreoElectronico;
                //    ElCordinadorDeCorreos.EnviarCorreo(ElEmailCliente);
                //    /////////////////////
                //    Contador++;
                //}
                //ElCoordinadorDeSubTiquetes.Registrar_SubTiquete(LaListaDeSubTiquetes);
                /////////////////////////////////////////////////////

                /////////////////////// Historial del Tiquete

                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                ElHistorial.IdIObjeto = ElTiquete.Id;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.ID;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Crear;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                ElHistorial.ValorActual = "Crea tiquete a base de solicitud";
                ElHistorial.ValorAnterior = "Crea tiquete a base de solicitud";
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                ///////////////////////////////////////

                //return RedirectToAction("VerTodosLosTiquetes", new { CorreoElectronico = Correo });
                ////////////////////////
                return Json("Éxito", JsonRequestBehavior.AllowGet);
            }
            catch (Exception Error)
            {
                String ElError = "El Error es: " + Error;
                return Json(ElError, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        public PartialViewResult VerTiquetesPorDepartamento(int IdDepartamento)
        {
            //String CorreoElectronico
            //  Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            //   Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, "Administrador");
            //    if (CondicionDeAutorizacion == true)
            ///   {
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTiquetesPorDepartamentoEnCola(IdDepartamento);
            List<Models.ModeloTiquete> LaListaConElModeloAMostrar = new List<ModeloTiquete>();

            foreach (var itemTiquete in LaListaDeTiquetes)
            {
                Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();
                ElModeloDeTiquete.Id = itemTiquete.Id;
                ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa;
                ElModeloDeTiquete.Titulo = itemTiquete.Titulo;
                ElModeloDeTiquete.Prioridad = ElCoordinadorDeEstados.ObtenerPrioridadTiquete(itemTiquete.Prioridad);
                ElModeloDeTiquete.TiempoEstimado = itemTiquete.TiempoEstimado;
                ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                ElModeloDeTiquete.Cola = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
            }


            return PartialView("_VerTiquetesPorDepartamento", LaListaConElModeloAMostrar);
            //}
            //       else
            //     {
            //        return Redirect("NoAutenticado");

            //  }

        }
        [HttpGet]
        public PartialViewResult VerTiquetesPorDepartamentoEnAsignacion(int IdDepartamento)
        {
            //String CorreoElectronico
            //  Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            //   Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, "Administrador");
            //    if (CondicionDeAutorizacion == true)
            ///   {
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTiquetesPorDepartamentoEnAtencion(IdDepartamento);
            List<Models.ModeloTiquete> LaListaConElModeloAMostrar = new List<ModeloTiquete>();

            foreach (var itemTiquete in LaListaDeTiquetes)
            {
                Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();
                ElModeloDeTiquete.Id = itemTiquete.Id;
                ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa;
                ElModeloDeTiquete.Titulo = itemTiquete.Titulo;
                ElModeloDeTiquete.Prioridad = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                ElModeloDeTiquete.TiempoEstimado = itemTiquete.TiempoEstimado;
                ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                ElModeloDeTiquete.Cola = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                ElModeloDeTiquete.FechaActual = LaFuncion.ObtenerFechaDelServidor();
                ElModeloDeTiquete.FechaEstimada = itemTiquete.FechaEstimada;
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
            }



            return PartialView("_VerTiquetesPorDepartamentoEnAsignacion", LaListaConElModeloAMostrar);
            //}
            //       else
            //     {
            //        return Redirect("NoAutenticado");

            //  }

        }
        [HttpGet]
        public PartialViewResult VerTiquetesPorDepartamentoCerrado( DateTime FechaAComparar, DateTime FechaFin)
        {
            var coordinadorTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            var coordinadorEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            var coordinadorDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            var coordinadorTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            var funciones = new LogicaDeNegocios.FuncionesGenerales();
            var coordinadorAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();

            
            List<ProyectoMesaDeServicioV2.Models.ModeloTiqueteDTO> listaTiquetes =
                coordinadorTiquetes.ObtenerTodosLosTiquetesCerradosRangoSP(FechaAComparar, FechaFin);

            List<Models.ModeloTiquete> listaModelos = listaTiquetes.Select(t => new Models.ModeloTiquete
            {
                Id = t.Id,
                NumeroDeCaso = t.NumeroDeCaso,
                FechaDeRegistro = t.FechaDeRegistro,
                NombreDeEmpresa = t.NombreDeEmpresa,
                Linea_Conectividad = t.Linea_Conectividad,
                Titulo = t.Titulo,
                Cola = t.Cola,
                Estado = t.Estado,
                Prioridad = t.Prioridad,
                Detalle = t.DetalleCierre,
                TiempoEstimado = t.TiempoEstimado,
                DescripcionDeEquipo = t.DescripcionDeEquipo,
                ModeloDeEquipo = t.ModeloDeEquipo,
                TecnicoLider = t.TecnicoLider,
                FechaActual = t.FechaActual,
                FechaEstimada = t.FechaEstimada
            }).ToList();

            return PartialView("_VerTiquetesPorDepartamentoCerrado", listaModelos);
        }


        public ActionResult VerTiquetesTerminados(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            var autorizacion = new Models.CustomAuthorizeAttribute();
            bool autorizadoAdmin = autorizacion.EstaAutorizado(Usuario.IDUSER, 1);
            bool autorizadoJefeTecnico = autorizacion.EstaAutorizado(Usuario.IDUSER, 2);

            string compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
            Session["COMPANIA"] = compania;

            if (autorizadoAdmin && compania == "FSE")
            {
                var coordinadorTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                var funcionesGenerales = new LogicaDeNegocios.FuncionesGenerales();
                var fechaActualServidor = funcionesGenerales.ObtenerFechaDelServidor();

                // 🔹 Estados de tiquetes terminados
                var estadosTerminados = new[] { 10, 17 };

                var listaTiquetes = coordinadorTiquetes.ObtenerTiquetesSegunEstado(estadosTerminados);

                var listaModelos = listaTiquetes.Select(t => new ModeloTiquete
                {
                    Id = t.Id,
                    NombreDeEmpresa = t.NombreDeEmpresa?.Trim(),
                    Duracion = t.Duracion,
                    Tipo_Peticion = t.Tipo_Peticion,
                    Titulo = t.Titulo,
                    Cola = t.Cola,
                    Codigo_Cliente = t.Codigo_Cliente,
                    Estado = t.NombreEstado,
                    NumeroDeCaso = t.NumeroDeCaso,
                    Detalle = t.Detalle,
                    Prioridad = t.Prioridad,
                    ActivoDelEquipo = t.ActivoDelEquipo,
                    ModeloDeEquipo = t.ModeloDeEquipo,
                    SerieDelEquipo = t.SerieDelEquipo,
                    DescripcionDeEquipo = t.DescripcionDeEquipo,
                    MarcaDeEquipo = t.MarcaDeEquipo,
                    TiempoEstimado = t.TiempoEstimado,
                    FechaDeRegistro = t.FechaDeRegistro,
                    FechaActual = fechaActualServidor,
                    TiempoTranscurrido = (fechaActualServidor - t.FechaDeRegistro).Days + " días",
                    FechaEstimada = t.FechaEstimada,
                    Nombre_Contacto = t.Nombre_Contacto,
                    Apellido_Contacto = t.Apellido_Contacto,
                    TecnicoLider = t.TecnicoLider,
                    EstadoAsignacion = t.EstadoAsignacion,
                    Cumplimiento_SLA = t.Cumplimiento_SLA,
                    Observacion = "N/R" 
                }).ToList();

                // 🔹 Cargar listas auxiliares en ViewBag si la vista las necesita
                var coordinadorColas = new LogicaDeNegocios.CoordinadorDeColas();
                var listaColas = coordinadorColas.ObtenerColas();
                ViewBag.listaDeDepartamentos = new SelectList(listaColas, "Id", "Nombre");

                var coordinadorEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                var motivosCierre = coordinadorEstados.ObtenerEstadosMotivoDeCierreMesa();
                ViewBag.miListaMotivosCierre = new SelectList(motivosCierre, "Nombre", "Nombre");

                return View(listaModelos);
            }
            else if (autorizadoJefeTecnico)
            {
                return RedirectToAction("VerTodosLosTiquetesTerminadosJefeTecnico", Usuario);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");
            }
        }



        public ActionResult VerTodosLosTiquetesTerminadosJefeTecnico(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {


            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 2);
            if (CondicionDeAutorizacion == true)
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);


                var miLista = ElCoordinadorDeDepartamentos.ObtenerColasPorCentroDeCostos(ElUsuario.CentroDeCostos);
                SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
                ViewBag.miLista = miListaDeNombres;

                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesTerminadosJefeTecnico(miLista);
                List<Models.ModeloTiquete> LaListaConElModeloAMostrar = new List<ModeloTiquete>();

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();
                    ElModeloDeTiquete.Id = itemTiquete.Id;
                    ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.FechaDeRegistro = itemTiquete.FechaRegistro;
                    ElModeloDeTiquete.Ubicacion = itemTiquete.LugarDeAtencion;
                    ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa;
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
                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }



                return View(LaListaConElModeloAMostrar);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");

            }

        }
        //public ActionResult VerTiquetesCerrados(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        //{

        //    Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
        //    Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 1);
        //    Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 2);

        //    String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];

        //    if (CondicionDeAutorizacion == true || CondicionDeAutorizacionJefeTecnico == true)
        //    {
        //        LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
        //        LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
        //        LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
        //        LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
        //        LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
        //        LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
        //        LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
        //        LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
        //        var miLista = ElCoordinadorDeDepartamentos.ObtenerColas();
        //        SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
        //        ViewBag.miLista = miListaDeNombres;

        //        DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
        //        if (Compania != "FSE")
        //        {
        //            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesSGS = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesCerradosGeneralSGS(FechaActual);
        //            List<Models.ModeloTiquete> LaListaConElModeloAMostrarSGS = new List<ModeloTiquete>();

        //            foreach (var itemTiquete in LaListaDeTiquetesSGS)
        //            {
        //                Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();
        //                ElModeloDeTiquete.Id = itemTiquete.Id;
        //                ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
        //                ElModeloDeTiquete.FechaDeRegistro = itemTiquete.FechaRegistro;
        //                ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa;
        //                ElModeloDeTiquete.Titulo = itemTiquete.Titulo;
        //                ElModeloDeTiquete.Cola = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
        //                ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
        //                ElModeloDeTiquete.Prioridad = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
        //                ElModeloDeTiquete.TiempoEstimado = itemTiquete.TiempoEstimado;
        //                ElModeloDeTiquete.DescripcionDeEquipo = itemTiquete.DescripcionEquipo;
        //                ElModeloDeTiquete.ModeloDeEquipo = itemTiquete.Modelo;
        //                ElModeloDeTiquete.TecnicoLider = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLiderCerrado(itemTiquete.Id));
        //                ElModeloDeTiquete.FechaActual = LaFuncion.ObtenerFechaDelServidor();
        //                ElModeloDeTiquete.FechaEstimada = itemTiquete.FechaEstimada;
        //                ElModeloDeTiquete.Linea_Conectividad = itemTiquete.Linea_Conectividad;
        //                ElModeloDeTiquete.NumContrato = itemTiquete.NumeroDeContrato;
        //                ElModeloDeTiquete.Tipo_Peticion = itemTiquete.TipoDePeticion;
        //                ElModeloDeTiquete.SerieDelEquipo = itemTiquete.SerieDeEquipo;

        //                if (Compania == "FSE")
        //                {
        //                    List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> LaObservacion = ElCoordinadorDeObservaciones.ObtenerObservacionesPorTiquete_Ultima_Observacion(itemTiquete.Id);

        //                    ElModeloDeTiquete.Codigo_Cliente = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
        //                    ElModeloDeTiquete.Detalle = itemTiquete.Detalle;
        //                    ElModeloDeTiquete.TiempoTranscurrido = (ElModeloDeTiquete.FechaActual - ElModeloDeTiquete.FechaDeRegistro).Days.ToString() + " días";
        //                    ElModeloDeTiquete.Nombre_Contacto = itemTiquete.NombreDelCliente;
        //                    ElModeloDeTiquete.Apellido_Contacto = itemTiquete.ApellidoDelCliente;

        //                    int IdTecnico = ElCoordinadorDeTecnicos.ObtenerIdTecnicoConNombre(ElModeloDeTiquete.TecnicoLider);

        //                    ElModeloDeTiquete.EstadoAsignacion = ElCoordinadorDeAsignaciones.ObtenerEstadosDeAsignacion(itemTiquete.Id);

        //                    if (ElModeloDeTiquete.FechaActual <= ElModeloDeTiquete.FechaEstimada)
        //                    {
        //                        ElModeloDeTiquete.Cumplimiento_SLA = "Cumple SLA";
        //                    }
        //                    else
        //                    {
        //                        ElModeloDeTiquete.Cumplimiento_SLA = "No Cumple SLA";
        //                    }


        //                    if (LaObservacion.Count > 1)
        //                    {
        //                        foreach (var a in LaObservacion)
        //                        {
        //                            ElModeloDeTiquete.Observacion = a.Observacion;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        ElModeloDeTiquete.Observacion = "N/R";
        //                    }

        //                }

        //                LaListaConElModeloAMostrarSGS.Add(ElModeloDeTiquete);
        //            }

        //        }



        //        List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesCerradosGeneral(FechaActual);
        //        List<Models.ModeloTiquete> LaListaConElModeloAMostrar = new List<ModeloTiquete>();

        //        foreach (var itemTiquete in LaListaDeTiquetes)
        //        {
        //            Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();
        //            ElModeloDeTiquete.Id = itemTiquete.Id;
        //            ElModeloDeTiquete.Duracion = itemTiquete.Duracion;
        //            ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
        //            ElModeloDeTiquete.FechaDeRegistro = itemTiquete.FechaRegistro;
        //            ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa;
        //            ElModeloDeTiquete.Duracion = itemTiquete.Duracion;
        //            ElModeloDeTiquete.Titulo = itemTiquete.Titulo;
        //            ElModeloDeTiquete.Cola = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
        //            ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
        //            ElModeloDeTiquete.Prioridad = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
        //            ElModeloDeTiquete.TiempoEstimado = itemTiquete.TiempoEstimado;
        //            ElModeloDeTiquete.DescripcionDeEquipo = itemTiquete.DescripcionEquipo;
        //            ElModeloDeTiquete.ModeloDeEquipo = itemTiquete.Modelo;
        //            ElModeloDeTiquete.TecnicoLider = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLiderCerrado(itemTiquete.Id));
        //            ElModeloDeTiquete.FechaActual = LaFuncion.ObtenerFechaDelServidor();
        //            ElModeloDeTiquete.FechaEstimada = itemTiquete.FechaEstimada;
        //            ElModeloDeTiquete.Linea_Conectividad = itemTiquete.Linea_Conectividad;
        //            ElModeloDeTiquete.NumContrato = itemTiquete.NumeroDeContrato;
        //            ElModeloDeTiquete.Tipo_Peticion = itemTiquete.TipoDePeticion;
        //            ElModeloDeTiquete.SerieDelEquipo = itemTiquete.SerieDeEquipo;

        //            if (Compania == "FSE")
        //            {
        //                List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> LaObservacion = ElCoordinadorDeObservaciones.ObtenerObservacionesPorTiquete_Ultima_Observacion(itemTiquete.Id);
        //                ElModeloDeTiquete.FechaLimite = itemTiquete.FechaLimite;
        //                ElModeloDeTiquete.Codigo_Cliente = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
        //                ElModeloDeTiquete.Detalle = itemTiquete.Detalle;
        //                ElModeloDeTiquete.TiempoTranscurrido = (ElModeloDeTiquete.FechaActual - ElModeloDeTiquete.FechaDeRegistro).Days.ToString() + " días";
        //                ElModeloDeTiquete.Nombre_Contacto = itemTiquete.NombreDelCliente;
        //                ElModeloDeTiquete.Apellido_Contacto = itemTiquete.ApellidoDelCliente;

        //                int IdTecnico = ElCoordinadorDeTecnicos.ObtenerIdTecnicoConNombre(ElModeloDeTiquete.TecnicoLider);

        //                ElModeloDeTiquete.EstadoAsignacion = ElCoordinadorDeAsignaciones.ObtenerEstadosDeAsignacion(itemTiquete.Id);

        //                if (ElModeloDeTiquete.FechaActual <= ElModeloDeTiquete.FechaEstimada)
        //                {
        //                    ElModeloDeTiquete.Cumplimiento_SLA = "Cumple SLA";
        //                }
        //                else
        //                {
        //                    ElModeloDeTiquete.Cumplimiento_SLA = "No Cumple SLA";
        //                }


        //                if (LaObservacion.Count > 1)
        //                {
        //                    foreach (var a in LaObservacion)
        //                    {
        //                        ElModeloDeTiquete.Observacion = a.Observacion;
        //                    }
        //                }
        //                else
        //                {
        //                    ElModeloDeTiquete.Observacion = "N/R";
        //                }

        //            }

        //            LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
        //        }


        //        ViewBag.FechaActual = FechaActual.Year + "-" + FechaActual.Month;
        //        return View(LaListaConElModeloAMostrar);
        //    }
        //    //else if (CondicionDeAutorizacionJefeTecnico == true)
        //    //{
        //    //    return RedirectToAction("VerTiquetesCerradosJefeTecnico", Usuario);
        //    //}
        //    else
        //    {

        //        return RedirectToAction("NoAutenticado", "Home");

        //    }

        //}

        public ActionResult VerTiquetesCerrados(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS usuario)
        {
            var autorizacion = new Models.CustomAuthorizeAttribute();
            bool autorizadoAdmin = autorizacion.EstaAutorizado(usuario.IDUSER, 1);
            bool autorizadoJefeTecnico = autorizacion.EstaAutorizado(usuario.IDUSER, 2);

            if (!autorizadoAdmin && !autorizadoJefeTecnico)
                return RedirectToAction("NoAutenticado", "Home");

            string compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
            var coordinadorTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            var funcionesGenerales = new LogicaDeNegocios.FuncionesGenerales();
            var coordinadorColas = new LogicaDeNegocios.CoordinadorDeColas();
            var coordinadorEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            var coordinadorTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            var coordinadorAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();

            // Lista de colas para la vista
            var miLista = coordinadorColas.ObtenerColas();
            ViewBag.miLista = new SelectList(miLista, "Id", "Nombre");

            // Fechas del mes actual (por defecto al entrar en Cerrados)
            DateTime fechaActual = funcionesGenerales.ObtenerFechaDelServidor();
            DateTime fechaInicio = new DateTime(fechaActual.Year, fechaActual.Month, 1);
            DateTime fechaFin = fechaInicio.AddMonths(1).AddDays(-1);

            // 🔹 Reutilizamos el DAO de rango de fechas
            var listaTiquetes = coordinadorTiquetes.ObtenerTodosLosTiquetesCerradosRangoSP(fechaInicio, fechaFin);

            var listaModelos = listaTiquetes.Select(t => new ModeloTiquete
            {
                Id = t.Id,
                NumeroDeCaso = t.NumeroDeCaso,
                FechaDeRegistro = t.FechaDeRegistro,
                NombreDeEmpresa = t.NombreDeEmpresa,
                Titulo = t.Titulo,
                Cola = t.Cola,
                Estado = t.Estado,
                Detalle = t.DetalleCierre,
                Prioridad = t.Prioridad,
                TiempoTranscurrido = t.TiempoTranscurrido,
                TiempoEstimado = t.TiempoEstimado,
                DescripcionDeEquipo = t.DescripcionDeEquipo,
                ModeloDeEquipo = t.ModeloDeEquipo,
                TecnicoLider = t.TecnicoLider,
                FechaActual = t.FechaActual,
                FechaEstimada = t.FechaEstimada,
                Linea_Conectividad = t.Linea_Conectividad,
                NumContrato = t.NumContrato,
                Tipo_Peticion = t.Tipo_Peticion,
                SerieDelEquipo = t.SerieDelEquipo,
                Nombre_Contacto = t.Nombre_Contacto,
                Apellido_Contacto = t.Apellido_Contacto,
                Cumplimiento_SLA = t.Cumplimiento_SLA,
                Duracion = t.Duracion,
                
                
            }).ToList();

            ViewBag.FechaActual = $"{fechaActual:yyyy-MM}";
            return View(listaModelos);
        }




        public ActionResult VerTiquetesCerradosJefeTecnico(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {

            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 2);
            if (CondicionDeAutorizacion == true)
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);


                var miLista = ElCoordinadorDeDepartamentos.ObtenerColasPorCentroDeCostos(ElUsuario.CentroDeCostos);
                SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
                ViewBag.miLista = miListaDeNombres;

                DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesCerradosJefeTecnico(miLista, FechaActual);
                List<Models.ModeloTiquete> LaListaConElModeloAMostrar = new List<ModeloTiquete>();

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();
                    ElModeloDeTiquete.Id = itemTiquete.Id;
                    ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.FechaDeRegistro = itemTiquete.FechaRegistro;
                    ElModeloDeTiquete.Ubicacion = itemTiquete.LugarDeAtencion;
                    ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa;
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
                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }



                return View(LaListaConElModeloAMostrar);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");

            }

        }
        public ActionResult VerTodosLosTiquetesDiferidos(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {


            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 1);
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 2);

            String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
            Session["COMPANIA"] = Compania;

            if (CondicionDeAutorizacion == true || Compania == "FSE")
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
                LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
                var miLista = ElCoordinadorDeDepartamentos.ObtenerColas();
                SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
                ViewBag.miLista = miListaDeNombres;


                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTiquetesEnColaDiferidos();
                List<Models.ModeloTiquete> LaListaConElModeloAMostrar = new List<ModeloTiquete>();

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();

                    ElModeloDeTiquete.Id = itemTiquete.Id;
                    ElModeloDeTiquete.Duracion = itemTiquete.Duracion;
                    ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.FechaDeRegistro = itemTiquete.FechaRegistro;
                    ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa;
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
                    ElModeloDeTiquete.SerieDelEquipo = itemTiquete.SerieDeEquipo;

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



                return View(LaListaConElModeloAMostrar);
            }
            else if (CondicionDeAutorizacionJefeTecnico == true)
            {
                return RedirectToAction("VerTodosLosTiquetesEnAtencionJefeTecnico", Usuario);
            }
            else
            {

                return RedirectToAction("NoAutenticado", "Home");
            }
        }
        public ActionResult VerTodosLosTiquetesCancelados(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            var autorizacion = new Models.CustomAuthorizeAttribute();
            bool autorizadoAdmin = autorizacion.EstaAutorizado(Usuario.IDUSER, 1);
            bool autorizadoJefeTecnico = autorizacion.EstaAutorizado(Usuario.IDUSER, 2);

            string compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
            Session["COMPANIA"] = compania;

            if (autorizadoAdmin && compania == "FSE")
            {
                var coordinadorTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                var funcionesGenerales = new LogicaDeNegocios.FuncionesGenerales();
                var fechaActualServidor = funcionesGenerales.ObtenerFechaDelServidor();

                // 🔹 Estados de tiquetes “Cancelados”
                var estadosCancelados = new[] { 23 };

                var listaTiquetes = coordinadorTiquetes.ObtenerTiquetesSegunEstado(estadosCancelados);

                var listaModelos = listaTiquetes.Select(t => new ModeloTiquete
                {
                    Id = t.Id,
                    NombreDeEmpresa = t.NombreDeEmpresa?.Trim(),
                    Duracion = t.Duracion,
                    Tipo_Peticion = t.Tipo_Peticion,
                    Titulo = t.Titulo,
                    Cola = t.Cola,
                    Estado = "CANCELADO",   // etiqueta fija para cancelados
                    NumeroDeCaso = t.NumeroDeCaso,
                    Detalle = t.Detalle,
                    Prioridad = t.Prioridad,
                    ActivoDelEquipo = t.ActivoDelEquipo,
                    ModeloDeEquipo = t.ModeloDeEquipo,
                    SerieDelEquipo = t.SerieDelEquipo,
                    DescripcionDeEquipo = t.DescripcionDeEquipo,
                    MarcaDeEquipo = t.MarcaDeEquipo,
                    TiempoEstimado = t.TiempoEstimado,
                    FechaDeRegistro = t.FechaDeRegistro,
                    FechaActual = fechaActualServidor,
                    TiempoTranscurrido = (fechaActualServidor - t.FechaDeRegistro).Days + " días",
                    FechaEstimada = t.FechaEstimada,
                    Nombre_Contacto = t.Nombre_Contacto,
                    Apellido_Contacto = t.Apellido_Contacto,
                    TecnicoLider = t.TecnicoLider,
                    EstadoAsignacion = t.EstadoAsignacion,
                    Cumplimiento_SLA = (fechaActualServidor <= t.FechaEstimada)
                                        ? "Cumple SLA"
                                        : "No Cumple SLA",
                    Observacion = "N/R" // 🔹 se podría mapear si tu SP devuelve observaciones
                }).ToList();

                // 🔹 ViewBag para colas
                var coordinadorColas = new LogicaDeNegocios.CoordinadorDeColas();
                var listaColas = coordinadorColas.ObtenerColas();
                ViewBag.miLista = new SelectList(listaColas, "Id", "Nombre");

                return View(listaModelos);
            }
            else if (autorizadoJefeTecnico)
            {
                return RedirectToAction("VerTodosLosTiquetesEnAtencionJefeTecnico", Usuario);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");
            }
        }

        public ActionResult Detalles(int id)
        {
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
            ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiquete(id);
            ECPDSTiqueteDesc ECPDS = ElCoordinadorDeTiquetes.ObtenerECPDS(id);

            ElTiquete.ECPDS = ECPDS;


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
            if (ElTiquete.Nombre_Equipo == "")
            {

                ElTiquete.Nombre_Equipo = "-";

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
        public ActionResult AgregarTiquete(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacionMesaDeServicio = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 1);
            Boolean AutorizacionTecnicoEnGuardia = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 12);

            if (CondicionDeAutorizacionMesaDeServicio == true || AutorizacionTecnicoEnGuardia == true)
            {
                LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.CoordinadorDeEquipos CoordinadorDeEquipos = new LogicaDeNegocios.CoordinadorDeEquipos();
                LogicaDeNegocios.CoordinadorDeZonas CoordinadorDeZonas = new LogicaDeNegocios.CoordinadorDeZonas();
                LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeInventarioEquipos CoordinadorEquipos = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();

                String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
                Session["COMPANIA"] = Compania;
                if (Compania == "FSE")
                {
                    var miListaDeSucursales = CoordinadorDeZonas.ObtenerSucursalesFSE();
                    SelectList miListaDeSucursalesView = new SelectList(miListaDeSucursales, "SitioDeAtencion", "SitioDeAtencion");
                    ViewBag.miListaDeSucursalesView = miListaDeSucursalesView;
                }
                //////////////////////////////////////////////////
                var miListaDePrioridades = CoordinadorDeEstados.ObtenerEstadosDePrioridad();
                SelectList miListaDePrioridadesView = new SelectList(miListaDePrioridades, "Valor", "Nombre");
                ViewBag.miListaDePrioridadesView = miListaDePrioridadesView;
                ///////////////////////////////////////////////// 
                var miListaDeCanales = CoordinadorDeEstados.ObtenerEstadosDeCanal();
                SelectList miListaDeCanalesView = new SelectList(miListaDeCanales, "Nombre", "Nombre");
                ViewBag.miListaDeCanalesView = miListaDeCanalesView;
                ////////////////////////////////////////////////
                var miListaDeTipoDeServicio = CoordinadorDeEstados.ObtenerEstadosDeTipoServicio();
                SelectList miListaDeTipoDeServicioView = new SelectList(miListaDeTipoDeServicio, "Nombre", "Nombre");
                ViewBag.miListaDeTipoDeServicioView = miListaDeTipoDeServicioView;
                ////////////////////////////////////////////////
                var miListaDeTipoDePeticion = CoordinadorDeEstados.ObtenerEstadosTipoDePeticion();
                SelectList miListaDeTipoDePeticionView = new SelectList(miListaDeTipoDePeticion, "Nombre", "Nombre");
                ViewBag.miListaDeTipoDePeticionView = miListaDeTipoDePeticionView;
                ////////////////////////////////////////////////
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
                var miListaDeDepartamentos = ElCoordinadorDeColas.ObtenerColas();
                SelectList miListaDeDepartamentosView = new SelectList(miListaDeDepartamentos, "Id", "Nombre");
                ViewBag.miListaDeDepartamentosView = miListaDeDepartamentosView;

                var miListaDeTipoMoneda = CoordinadorDeTiquetes.ObtenerTodosTipoMoneda();
                SelectList miListaDeTipoMonedaView = new SelectList(miListaDeTipoMoneda, "IdMoneda", "Nombre");
                ViewBag.miListaDeTipoMonedaView = miListaDeTipoMonedaView;

                var miListaDeCondicionComercial = CoordinadorDeTiquetes.ObtenerCondicionComercial();
                SelectList miListaDeCondicionComercialView = new SelectList(miListaDeCondicionComercial, "Id", "Nombre");
                ViewBag.miListaDeCondicionComercialView = miListaDeCondicionComercialView;
                ////////////////////////////////////////////////////////
                //////////////////////////////////////////////// Lista Para rellenar zonas de hospitales
                ///

                var miListaDeLugaresDeAtencion = CoordinadorDeZonas.ObtenerLugarDeAtencion(1);
                SelectList miListaDeLugaresView = new SelectList(miListaDeLugaresDeAtencion, "Id", "SitioDeAtencion");
                ViewBag.miListaDeLugaresDeAtencion = miListaDeLugaresView;

                //////////////////////////////////////////////// Lista Para rellenar zonas de ebais
                var miListaDeLugaresDeAtencionE = CoordinadorDeZonas.ObtenerLugarDeAtencion(2);
                SelectList miListaDeLugaresEView = new SelectList(miListaDeLugaresDeAtencionE, "Id", "SitioDeAtencion");
                ViewBag.miListaDeLugaresDeAtencionE = miListaDeLugaresEView;


                //////////////////////////////////////////////// Lista Para rellenar Serie,Activo y Nombre
                var miListaDeSeries = CoordinadorEquipos.ObtenerListadeSeries();
                SelectList miListaDeSeriesView = new SelectList(miListaDeSeries, "SERIE", "SERIE");
                ViewBag.miListaDeSeries = miListaDeSeriesView;

                var miListaDeActivos = CoordinadorEquipos.ObtenerListasParaInventario();
                SelectList miListaDeActivosView = new SelectList(miListaDeActivos, "ACTIVO", "ACTIVO");
                ViewBag.miListaDeActivos = miListaDeActivosView;

                var miListaDeNombre = CoordinadorEquipos.ObtenerListasParaInventario();
                SelectList miListaDeNombreView = new SelectList(miListaDeNombre, "NOMBRE", "NOMBRE");
                ViewBag.miListaDeNombre = miListaDeNombreView;

                //TIPOS
                var miListaDeTipos = CoordinadorEquipos.ObtenerTipos();
                SelectList miListaDeTiposView = new SelectList(miListaDeTipos, "NombreTipo", "NombreTipo");
                ViewBag.miListaDeTiposEquipos = miListaDeTiposView;



                var miListaDeTiposE = CoordinadorEquipos.ObtenerTipos(1);
                SelectList miListaDeTiposViewE = new SelectList(miListaDeTiposE, "NombreTipo", "NombreTipo");
                ViewBag.miListaDeTiposE = miListaDeTiposViewE;

                var miListaDeTiposD = CoordinadorEquipos.ObtenerTipos(2);
                SelectList miListaDeTiposViewD = new SelectList(miListaDeTiposD, "NombreTipo", "NombreTipo");
                ViewBag.miListaDeTiposD = miListaDeTiposViewD;

                ////FAMILIAS
                //var miListaDeFamilias = CoordinadorEquipos.ObtenerFamilias();
                //SelectList miListaDeFamiliaView = new SelectList(miListaDeFamilias, "Nombre", "Nombre");
                //ViewBag.miListaDeFamilias = miListaDeFamiliaView;

                ////MARCAS
                //var miListaDeMarcas = CoordinadorEquipos.ObtenerMarcas();
                //SelectList miListaDeMarcasView = new SelectList(miListaDeMarcas, "NombreMarca", "NombreMarca");
                //ViewBag.miListaDeMarcas = miListaDeMarcasView;

                ////MODELOS
                //var miListaDeModelos = CoordinadorEquipos.ObtenerTodosLosModelos();
                //SelectList miListaDeModelosView = new SelectList(miListaDeModelos, "NombreModelo", "NombreModelo");
                //ViewBag.miListaDeModelos = miListaDeModelosView;


                //////////////////////////////////////////////// Listas para llenar equipos
                ///
                /*
                List<ProyectoMesaDeServicioV2.Models.Marca> LaListaDeMarcas = CoordinadorDeEquipos.ObtenerMarcas(); 
                SelectList miListaDeMarcas = new SelectList(LaListaDeMarcas, "Nombre", "Nombre");
                ViewBag.miListaDeMarcas = miListaDeMarcas;
                ////////////////////////////////////////////////;
                ///

                List<ProyectoMesaDeServicioV2.Models.Modelo> LaListaDeModelos = CoordinadorDeEquipos.ObtenerModelos();
                SelectList miListaDeModelos = new SelectList(LaListaDeModelos, "Nombre", "Nombre");
                ViewBag.miListaDeModelos = miListaDeModelos;
                ////////////////////////////////////////////////
                ///

                List<ProyectoMesaDeServicioV2.Models.Familia> LaListaDeFamilia = CoordinadorDeEquipos.ObtenerFamilias();
                SelectList miListaDeFamilias = new SelectList(LaListaDeFamilia, "Nombre", "Nombre");
                ViewBag.miListaDeFamilias = miListaDeFamilias;
                */
                Tiquete tiquete = new Tiquete();
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                tiquete.Equipos = ElCoordinadorDeTiquetes.ECPDS_ObtenerEquipos();
                tiquete.Categorias = new List<SelectListItem>();
                tiquete.Problemas = new List<SelectListItem>();
                tiquete.Diagnosticos = new List<SelectListItem>();
                tiquete.Soluciones = new List<SelectListItem>();
                return View(tiquete);
            }
            else
            {

                return RedirectToAction("NoAutenticado", "Home");

            }
        }
        [HttpPost]
        public JsonResult ObtenerCategorias(int id)
        {
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            IEnumerable<System.Web.Mvc.SelectListItem> Categorias = ElCoordinadorDeTiquetes.ECPDS_ObtenerCategorias(id);
            return Json(Categorias);
        }

        [HttpPost]
        public JsonResult ObtenerProblemas(int idEquipo, int idcategoria)
        {
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            IEnumerable<System.Web.Mvc.SelectListItem> Problemas = ElCoordinadorDeTiquetes.ECPDS_ObtenerProblemas(idEquipo, idcategoria);
            return Json(Problemas);
        }

        [HttpPost]
        public JsonResult ObtenerDiagnosticos(int idProblema)
        {
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            IEnumerable<System.Web.Mvc.SelectListItem> Diagnosticos = ElCoordinadorDeTiquetes.ECPDS_ObtenerDiagnosticos(idProblema);
            return Json(Diagnosticos);
        }
        [HttpPost]
        public JsonResult ObtenerSoluciones(int idDiagnostico)
        {
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            IEnumerable<System.Web.Mvc.SelectListItem> Soluciones = ElCoordinadorDeTiquetes.ECPDS_ObtenerSoluciones(idDiagnostico);
            return Json(Soluciones);
        }
        public JsonResult AgregarTiquetePrueba(Models.ModeloTiqueteAgregar Tiquete)
        {
            LogicaDeNegocios.CoordinadorDeEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeEquipos();
            try
            {
                ProyectoMesaDeServicioV2.Models.Tiquete ElNuevoTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                LogicaDeNegocios.CoordinadorDeTiquetes CoordinadoDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeCorreos ElCoordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
                String IdLugarDeAtencion = "";

                // REGISTRO DEL TIQUETE

                ElNuevoTiquete.NombreDeEmpresa = Tiquete.NombreDeEmpresa;
                ElNuevoTiquete.NombreDelCliente = Tiquete.NombreDelCliente;
                ElNuevoTiquete.ApellidoDelCliente = Tiquete.ApellidoDelCliente;
                ElNuevoTiquete.NumeroDeContrato = Tiquete.NumeroDeContrato;
                ElNuevoTiquete.CanalDeRecepcion = Tiquete.CanalDeRecepcion;
                ElNuevoTiquete.CorreoElectronico = Tiquete.CorreoElectronico;
                ElNuevoTiquete.TelefonoEmpresa = Tiquete.TelefonoEmpresa;
                ElNuevoTiquete.ExtensionEmpresa = Tiquete.ExtensionEmpresa;
                ElNuevoTiquete.Titulo = Tiquete.Titulo;
                ElNuevoTiquete.TipoDePeticion = Tiquete.TipoDePeticion;
                ElNuevoTiquete.Prioridad = Tiquete.Prioridad;
                ElNuevoTiquete.Detalle = Tiquete.Detalle;
                ElNuevoTiquete.TipoDeServicio = Tiquete.TipoDeServicio;
                ElNuevoTiquete.TiempoEstimado = Tiquete.TiempoEstimado;
                ElNuevoTiquete.SerieDeEquipo = Tiquete.SerieDeEquipo;
                ElNuevoTiquete.Tipo_Equipo = Tiquete.Tipo_Equipo;
                ElNuevoTiquete.Tipo_EquipoH = Tiquete.Tipo_EquipoH;
                ElNuevoTiquete.Tipo_EquipoE = Tiquete.Tipo_EquipoE;
                ElNuevoTiquete.FechaRegistro = FechaActual;
                ElNuevoTiquete.TipoMoneda = Tiquete.TipoMoneda;
                ElNuevoTiquete.IdCondicionComercial = Tiquete.CondicionComercial;

                ElNuevoTiquete.IdEquipo = Tiquete.IdEquipo;
                ElNuevoTiquete.IdCategoria = Tiquete.IdCategoria;
                ElNuevoTiquete.IdProblema = Tiquete.IdProblema;
                ElNuevoTiquete.IdDiagnostico = Tiquete.IdDiagnostico;
                ElNuevoTiquete.IdSolucion = Tiquete.IdSolucion;

                if (Tiquete.Modelo == "SELECCIONE" && Tiquete.Marca == "SELECCIONE" && Tiquete.DescripcionEquipo == "SELECCIONE")
                {
                    ElNuevoTiquete.Marca = "";
                    ElNuevoTiquete.Modelo = "";
                    ElNuevoTiquete.DescripcionEquipo = "";
                }
                else
                {
                    ElNuevoTiquete.Marca = Tiquete.Marca;
                    ElNuevoTiquete.Modelo = Tiquete.Modelo;
                    ElNuevoTiquete.DescripcionEquipo = Tiquete.DescripcionEquipo;
                }


                if (Tiquete.FechaLimite != "Invalid date")
                {
                    try
                    {
                        ElNuevoTiquete.FechaLimite = DateTime.Parse(Convert.ToDateTime(Tiquete.FechaLimite).ToString("MM/dd/yyyy HH:mm:ss"));
                    }
                    catch
                    {
                        String FechaLimiteSinFormato = Tiquete.FechaLimite.ToString();
                        String MesFechaLimite = FechaLimiteSinFormato.Substring(0, 2) + "/";
                        String DiaFechaLimite = FechaLimiteSinFormato.Substring(3, 3);
                        String DiaFormatoFechaLImite = DiaFechaLimite.Replace("/", "");

                        FechaLimiteSinFormato = FechaLimiteSinFormato.Remove(0, 2).Insert(0, DiaFormatoFechaLImite);
                        FechaLimiteSinFormato = FechaLimiteSinFormato.Remove(3, 3).Insert(3, MesFechaLimite);
                        String FechaDeLimite = FechaLimiteSinFormato;

                        ElNuevoTiquete.FechaLimite = DateTime.Parse(FechaDeLimite);
                    }

                }

                else
                {
                    ElNuevoTiquete.FechaLimite = Convert.ToDateTime("01-01-1990 00:00:00");
                }

                String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
                Session["COMPANIA"] = Compania;

                if (ElNuevoTiquete.TipoDePeticion != " " && ElNuevoTiquete.FechaLimite != Convert.ToDateTime("01-01-1990 00:00:00"))
                {

                    if (Tiquete.TiempoEstimado == "0")
                    {
                        if (Compania == "FSE")
                        {
                            DateTime fechaUno = ElNuevoTiquete.FechaRegistro;
                            DateTime fechaDos = ElNuevoTiquete.FechaLimite;
                            TimeSpan difFechas = fechaDos - fechaUno;
                            int dias = difFechas.Days;
                            ElNuevoTiquete.TiempoEstimado = dias.ToString();
                        }
                        else
                        {
                            ElNuevoTiquete.TiempoEstimado = ObtenerSLA_Solicitudes(ElNuevoTiquete.FechaLimite, ElNuevoTiquete.FechaRegistro);
                        }

                        ElNuevoTiquete.FechaEstimada = ElNuevoTiquete.FechaLimite;

                    }
                    else
                    {
                        ElNuevoTiquete.FechaEstimada = ElNuevoTiquete.FechaLimite;
                    }

                }
                else
                {
                    ElNuevoTiquete.FechaEstimada = ElNuevoTiquete.FechaRegistro.AddHours(int.Parse(Tiquete.TiempoEstimado));

                }



                ElNuevoTiquete.FechaCierre = ElNuevoTiquete.FechaEstimada;

                ElNuevoTiquete.IdCola = Tiquete.IdCola;
                ElNuevoTiquete.NumeroDeCaso = Tiquete.NumeroDeCaso;
                ElNuevoTiquete.NumeroDeActivo = Tiquete.NumeroDeActivo;
                ElNuevoTiquete.Linea_Conectividad = Tiquete.Linea_Conectividad;
                ElNuevoTiquete.Sucursal = Tiquete.Sucursal;

                Boolean AsignacionAutomatica = false;
                Tiquete.LugarDeAtencion = (Tiquete.LugarDeAtencion == null) ? "" : Tiquete.LugarDeAtencion;

                if ((ElNuevoTiquete.NombreDeEmpresa == "MULTISERVICIOS FONT S.A" || ElNuevoTiquete.NombreDeEmpresa == "GRUPO FYC S.A." || ElNuevoTiquete.NombreDeEmpresa == "SERVICIOS TECNOLOGICOS MODERNOS INTEGRADOS / SETEMI S.A.") 
                    && (Compania !="FSE"))
                {
                    LogicaDeNegocios.CoordinadorDeZonas ElCoordinadorDeZonas = new LogicaDeNegocios.CoordinadorDeZonas();
                    IdLugarDeAtencion = Tiquete.LugarDeAtencion;
                    ElNuevoTiquete.LugarDeAtencion = ElCoordinadorDeZonas.ObtenerLugarDeAtencionPorId(int.Parse(Tiquete.LugarDeAtencion));
                    ElNuevoTiquete.Linea_Conectividad = ElCoordinadorDeZonas.ObtenerLinea_ConectividadPorId(int.Parse(Tiquete.LugarDeAtencion));
                }
                else if (AsignacionAutomatica == false)
                {
                    ElNuevoTiquete.LugarDeAtencion = Tiquete.LugarDeAtencion.ToUpper();
                }

                /////////////////// dar formato a la fecha
                String FechaDeLlegadaAMesaSinFormato = Tiquete.FechaDeLlegadaAMesa;
                String Mes = FechaDeLlegadaAMesaSinFormato.Substring(0, 2) + "/";
                String Dia = FechaDeLlegadaAMesaSinFormato.Substring(3, 3);
                String DiaFormato = Dia.Replace("/", "");


                try
                {
                    ElNuevoTiquete.FechaDeLlegadaAMesa = DateTime.Parse(Convert.ToDateTime(Tiquete.FechaDeLlegadaAMesa).ToString("MM/dd/yyyy HH:mm:ss"));
                }
                catch
                {

                    FechaDeLlegadaAMesaSinFormato = FechaDeLlegadaAMesaSinFormato.Remove(0, 2).Insert(0, DiaFormato);
                    FechaDeLlegadaAMesaSinFormato = FechaDeLlegadaAMesaSinFormato.Remove(3, 3).Insert(3, Mes);
                    String FechaDeLlegadaAMesa = FechaDeLlegadaAMesaSinFormato;

                    ElNuevoTiquete.FechaDeLlegadaAMesa = DateTime.Parse(FechaDeLlegadaAMesa);
                }


                ////////////////////////////////////////////////////
                ///
                String retorno = CoordinadoDeTiquetes.AgregarTiquete(ElNuevoTiquete);
                /////////////////////// Historial del Tiquete
                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                ElTiquete = CoordinadoDeTiquetes.ObtenerTiqueteParaAgregarAlHistorialCrear(ElNuevoTiquete.NombreDeEmpresa, ElNuevoTiquete.Titulo, ElNuevoTiquete.Detalle, ElNuevoTiquete.NumeroDeCaso);
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Tiquete.CorreoElectronicoUsuario);

                if (retorno == "Exito")
                {
                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                    ElHistorial.IdIObjeto = ElTiquete.Id;
                    ElHistorial.FechaRegistro = FechaActual;
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Crear;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                    ElHistorial.ValorActual = "Crea tiquete";
                    ElHistorial.ValorAnterior = "Crea tiquete";
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                }

                else
                {
                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                    ElHistorial.IdIObjeto = ElTiquete.Id;
                    ElHistorial.FechaRegistro = FechaActual;
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Crear;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                    ElHistorial.ValorActual = "Error al crear tiquete";
                    ElHistorial.ValorAnterior = retorno;
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);

                }

                ///////////////////////////////////////
                ///

                if (Tiquete.Compania == "FSE")
                {
                    CoordinadoDeTiquetes.CambiarSLA_FSE(ElTiquete.Id);
                }



                ////////////////////////////ASIGNACION AUTOMATICA
                if (AsignacionAutomatica)
                {
                    ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacion = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
                    LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                    LogicaDeNegocios.CoordinadorDeMatrizDeDesiciones CoordinadorDeMatrizDeAsignacion = new LogicaDeNegocios.CoordinadorDeMatrizDeDesiciones();
                    ElNuevoTiquete.LugarDeAtencion = IdLugarDeAtencion;
                    int IdTecnicoAsignado = CoordinadorDeMatrizDeAsignacion.AsignacionAutomaticaPorZona(ElNuevoTiquete);
                    LaAsignacion.PapelEnElEquipo = "Lider";
                    LaAsignacion.IdTiquete = ElTiquete.Id;
                    LaAsignacion.IdTecnico = IdTecnicoAsignado;
                    LaAsignacion.FechaDeRegistro = FechaActual;
                    LaAsignacion.PrioridadDelTiquete = ElTiquete.Prioridad;
                    CoordinadorDeAsignaciones.AsignarTecnico(LaAsignacion);

                    CoordinadoDeTiquetes.CambiarAEstadoAsignado(ElTiquete.Id);
                }


                //if ((ElNuevoTiquete.NombreDeEmpresa == "SERVICIOS TECNOLOGICOS MODERNOS INTEGRADOS / SETEMI S.A.")
                //    && (Compania != "FSE") && (retorno == "Exito") && (ElNuevoTiquete.TipoDePeticion == "INCIDENTE"))
                //{

                //    ProyectoMesaDeServicioV2.Models.Email ElEmailCliente = new Email();
                //    ElEmailCliente.Asunto = "Solicitud de atención - Reporte " + ElNuevoTiquete.NumeroDeCaso + " -- Tiquete " + ElTiquete.Id;
                //    ElEmailCliente.Contenido = "<br/> Estimado cliente,"
                //        + "<br/><br/>Hemos generado la orden de trabajo número " + ElTiquete.Id + " para atender su necesidad de servicio. Por favor refiérase a este número si desea realizar consultas relacionadas."
                //        + "<br/><br/>En breve personal técnico se pondrá en contacto para coordinar la atención."
                //        + "<br/><br/>Cordialmente la Mesa de Servicio."
                //        + "<br/><br/><br/> ¡ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA!"
                //        + "<br/><br/>";
                //    ElEmailCliente.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOICE"].ToString();
                //    String RutaFirma = System.Configuration.ConfigurationManager.AppSettings["FIRMA_MESA"];
                //    ElCoordinadorDeCorreos.EnviarCorreoDeMesa(ElEmailCliente, RutaFirma);

                //}

                return Json(retorno, JsonRequestBehavior.AllowGet);
            }
            catch (Exception Error)
            {
                String ElError = "El Error es: " + Error;
                return Json(ElError, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public JsonResult CambiarEstadoDiferido(int idTiquete, String justificacionDiferido, String IDUSER)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinador = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.TiemposEjecucion ElTiempoARegistrar = new ProyectoMesaDeServicioV2.Models.TiemposEjecucion();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaDeTecnicos = ElCoordinadorDeAsignacion.ObtenerTecnicosPorTiquete(idTiquete);

                LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

                //////CAMBIAR ESTADO DEL TIQUETE 
                ElCoordinador.CambiaEstadoDiferido(idTiquete);

                ///CAMBIAR ESTADO DE LA ASIGNACIÓN
                foreach (var item in LaListaDeTecnicos)
                {
                    ElCoordinadorDeAsignacion.CambiarAsignacionADiferido(item.IdTecnico, idTiquete);
                }
                ///////

                //////////////  TIEMPOS EJECUCION
                DateTime fechaHora = LaFuncion.ObtenerFechaDelServidor();
                int descripcion = (int)LogicaDeNegocios.EstadoDeTiempoEjecucion.FechaDiferido;

                ElTiempoARegistrar.Fecha = fechaHora;
                ElTiempoARegistrar.FK_Tiquete = idTiquete;
                ElTiempoARegistrar.Descripcion = descripcion;
                ElTiempoARegistrar.Justificacion = justificacionDiferido;

                ElCoordinador.RegistrarTiempoEjecucion(ElTiempoARegistrar);
                //////////////


                /////////////////////// Historial del Tiquete
                ///
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(IDUSER);
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();


                ElHistorial.IdIObjeto = idTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.ID;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                ElHistorial.ValorActual = "Cambio estado";
                ElHistorial.ValorAnterior = "Cambio estado diferido";
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                ///////////////////////////////////////
                ///

                return Json("1");

            }
            catch (Exception e)
            {
                return Json("Ah ocurrido un error en el servidor: " + e);
            }
        }
        [HttpPost]
        public JsonResult CambiarEstadoCancelado(int idTiquete, String justificacionCancelar, String IDUSER)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinador = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.TiemposEjecucion ElTiempoARegistrar = new ProyectoMesaDeServicioV2.Models.TiemposEjecucion();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaDeTecnicos = ElCoordinadorDeAsignacion.ObtenerTecnicosPorTiquete(idTiquete);

                LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

                ///CAMBIAR ESTADO DEL TIQUETE 
                ElCoordinador.CambiaEstadoCancelado(idTiquete);

                ///CAMBIAR ESTADO DE LA ASIGNACIÓN
                foreach (var item in LaListaDeTecnicos)
                {
                    ElCoordinadorDeAsignacion.CambiarAsignacionPorCancelacionDelTiquete(item.IdTecnico, idTiquete);
                }
                //////


                //////////////  TIEMPOS EJECUCION
                DateTime fechaHora = LaFuncion.ObtenerFechaDelServidor();
                int descripcion = (int)LogicaDeNegocios.EstadoDeTiempoEjecucion.FechaCancelado;

                ElTiempoARegistrar.Fecha = fechaHora;
                ElTiempoARegistrar.FK_Tiquete = idTiquete;
                ElTiempoARegistrar.Descripcion = descripcion;
                ElTiempoARegistrar.Justificacion = justificacionCancelar;

                ElCoordinador.RegistrarTiempoEjecucion(ElTiempoARegistrar);
                //////////////
                ///

                /////////////////////// Historial del Tiquete
                ///
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(IDUSER);
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();


                ElHistorial.IdIObjeto = idTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.ID;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                ElHistorial.ValorActual = "Cambio estado cancelado";
                ElHistorial.ValorAnterior = "Cambio estado";
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                ///////////////////////////////////////


                return Json("1");

            }
            catch (Exception e)
            {
                return Json("Ah ocurrido un error en el servidor: " + e);
            }
        }
        [HttpPost]
        public JsonResult CambiarEstadorReactivarTiquete(int idTiquete, String Usuario)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinador = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.TiemposEjecucion ElTiempoARegistrar = new ProyectoMesaDeServicioV2.Models.TiemposEjecucion();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();


                //////////////  TIEMPOS EJECUCION
                DateTime fechaHora = LaFuncion.ObtenerFechaDelServidor();
                int descripcion = (int)LogicaDeNegocios.EstadoDeTiempoEjecucion.FechaCancelado;

                ElTiempoARegistrar.Fecha = fechaHora;
                ElTiempoARegistrar.FK_Tiquete = idTiquete;
                ElTiempoARegistrar.Descripcion = descripcion;
                ElTiempoARegistrar.Justificacion = "SE REACTIVA TIQUETE PARA CONTINUAR ATENCIÓN";
                ElCoordinador.RegistrarTiempoEjecucion(ElTiempoARegistrar);
                //////////////
                ///

                /////////////////////// Historial del Tiquete
                ///
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();


                ElHistorial.IdIObjeto = idTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.ID;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                ElHistorial.ValorActual = "Cambio estado";
                ElHistorial.ValorAnterior = "Cambio estado diferido";
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                ///////////////////////////////////////

                ElCoordinador.CambiaEstadoReactivar(idTiquete);
                ElCoordinadorDeAsignacion.CambiarAsignacionAReasignado(ElUsuario.ID, idTiquete);


                return Json("1");

            }
            catch (Exception e)
            {
                return Json("Ah ocurrido un error en el servidor: " + e);
            }
        }
        public ActionResult CerrarTiquete(String Detalle, int IdTiquete, String CorreoUsuario)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();

                ElTiquete.Id = IdTiquete;
                ElTiquete.DetalleCierre = Detalle;
                ElTiquete.FechaCierre = LaFuncion.ObtenerFechaDelServidor();


                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);


                ///
                if (ElCoordinadorDeTiquetes.CerrarTiquete(ElTiquete))
                {
                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                    ElHistorial.IdIObjeto = IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                    ElHistorial.ValorActual = "Cierra tiquete";
                    ElHistorial.ValorAnterior = "Cierra tiquete";
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    ///////////////////////////
                }
                ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiquete(ElTiquete.Id);

                if (ElTiquete.TipoDePeticion == "HURTO" && ElTiquete.NombreDeEmpresa == "MULTISERVICIOS FONT S.A")
                {
                    //ENVÍO DE CORREO A GESTIÓN CUANDO EL TIPO DE PETICÓN SEA HURTO

                    LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeTecnico = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                    ProyectoMesaDeServicioV2.Models.TecnicoTiquete Eltecnico = ElCoordinadorDeTecnico.ObtenerTecnicoTiquete(IdTiquete);

                    LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                    LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntosObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();
                    List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeObservaciones = ElCoordinadorDeAdjuntosObservacion.ObtenerObservacionesDelTecnico_Tiquete(Eltecnico.IdTecnico, IdTiquete);

                    string observacion = "";
                    string nombreTecnico = "";
                    if (LaListaDeObservaciones.Count < 0)
                    {
                        observacion = "";
                    }
                    else
                    {
                        foreach (var item in LaListaDeObservaciones)
                        {
                            nombreTecnico = item.NombreTecnico;
                            observacion = item.Observacion;
                        }
                    }


                    ProyectoMesaDeServicioV2.Models.Email ElEmailCliente = new Email();
                    ElEmailCliente.Asunto = "CIERRE DE TIQUETE SISTEMA DE GESTIÓN DE SERVICIOS(SGS)";
                    ElEmailCliente.Contenido = "<br/> Atención de tiquete número:" + IdTiquete + ""
                        + "<br/><br/>Tipo de Petición: " + ElTiquete.TipoDePeticion + ""
                        + "<br/><br/>Cliente: " + ElTiquete.NombreDeEmpresa.Trim() + ""
                        + "<br/><br/>Lugar de atención: " + ElTiquete.LugarDeAtencion + ""
                        + "<br/><br/>Fecha de registro: " + ElTiquete.FechaRegistro + ""
                        + "<br/><br/>Fecha de cierre: " + ElTiquete.FechaCierre + ""
                        + "<br/><br/>Número de activo: " + ElTiquete.NumeroDeActivo + ""
                        + "<br/><br/>Serie: " + ElTiquete.SerieDeEquipo + ""
                        + "<br/><br/>Nombre del equipo: " + ElTiquete.DescripcionEquipo + ""
                        + "<br/><br/>Nombre del técnico: " + nombreTecnico + ""
                        + "<br/><br/>Detalle de cierre: " + ElTiquete.DetalleCierre + ""
                        + "<br/><br/>Comentarios del técnico: " + observacion + ""

                        + "<br/><br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                    ElEmailCliente.EmailAEnviar = "facturas.edus@font.co.cr";
                    ElCordinadorDeCorreos.EnviarCorreo(ElEmailCliente);

                }

                return RedirectToAction("NoAutenticado", "Home");
            }
            catch
            {
                return View();
            }
        }
        public ActionResult CerrarTiqueteAdministrativo(String Detalle, int IdTiquete, String CorreoUsuario)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);

                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();

                ElTiquete.Id = IdTiquete;
                ElTiquete.DetalleCierre = Detalle;
                ElTiquete.FechaCierre = LaFuncion.ObtenerFechaDelServidor();


                int IdTecnico = ElCoordinadorDeTecnicos.ObtenerIdTecnicoConIdUsuario(ElUsuario.ID);
                ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();

                LaObservacion.Observacion = Detalle;
                LaObservacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                LaObservacion.NumeroTiquete = IdTiquete;
                LaObservacion.IdTecnico = IdTecnico;
                String Resultado = ElCoordinadorDeObservaciones.AgregarObservacion(LaObservacion);
                int ObservacionRegistrada = ElCoordinadorDeObservaciones.ObtenerUltimaObservacion(IdTiquete, IdTecnico);


                if (Resultado == "Se ha agregado con éxito.")
                {
                    /////////////////////// Historial del Tiquete

                    ElHistorial.IdIObjeto = IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Agregar;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    //ElHistorial.ValorActual = "Agrega notificación: " + Detalle;
                    ElHistorial.ValorAnterior = "Registra una observación";
                    ElHistorial.ValorActual = "Observación #" + ObservacionRegistrada + " de tiquete cerrado desde Sitio Web SGS";
                    ElHistorial.Valor = ObservacionRegistrada;
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    ///////////////////////////////////////
                }

                if (ElCoordinadorDeTiquetes.CerrarTiquete(ElTiquete))
                {
                    /////////////////////// Historial del Tiquete

                    ElHistorial.IdIObjeto = IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                    ElHistorial.ValorActual = "Cierra tiquete";
                    ElHistorial.ValorAnterior = "Cierra tiquete";
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    ///////////////////////////
                }
                ElCoordinadorDeAsignaciones.DesasignarTiquete(ElTiquete.Id);
                //ElCoordinadorDeAsignaciones.CambiarAEstadoTerminada(0, ElTiquete.Id);
                return RedirectToAction("NoAutenticado", "Home");
            }
            catch
            {
                return View();
            }
        }
        public ActionResult CerrarTiqueteJefeTecnico(String Detalle, int IdTiquete, String CorreoUsuario)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();

                ElTiquete.Id = IdTiquete;
                ElTiquete.DetalleCierre = Detalle;
                ElTiquete.FechaCierre = LaFuncion.ObtenerFechaDelServidor();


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
                ElHistorial.ValorActual = "Cierra tiquete";
                ElHistorial.ValorAnterior = "Cierra tiquete";
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                ///////////////////////////

                ElCoordinadorDeTiquetes.CerrarTiqueteJefeTecnico(ElTiquete);
                return RedirectToAction("NoAutenticado", "Home");
            }
            catch
            {
                return View();
            }
        }
        public ActionResult CambiarCola(int id, String CorreoUsuario)
        {
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
            ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiqueteF(id);

            if (ElTiquete.NumeroDeCaso == "")
            {
                ElTiquete.NumeroDeCaso = "-";

            }
            if (ElTiquete.NombreDelCliente == "")
            {
                ElTiquete.NombreDelCliente = "-";

            }
            if (ElTiquete.ApellidoDelCliente == "")
            {
                ElTiquete.ApellidoDelCliente = "-";

            }
            if (ElTiquete.TelefonoEmpresa == "")
            {
                ElTiquete.TelefonoEmpresa = "-";

            }
            if (ElTiquete.Titulo == "")
            {
                ElTiquete.Titulo = "-";

            }
            if (ElTiquete.TipoDePeticion == "")
            {
                ElTiquete.TipoDePeticion = "-";

            }
            if (ElTiquete.TipoDeServicio == "")
            {
                ElTiquete.TipoDeServicio = "-";

            }
            if (ElTiquete.Familia == "")
            {
                ElTiquete.Familia = "-";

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
            if (ElTiquete.LugarDeAtencion == "")
            {

                ElTiquete.LugarDeAtencion = "-";

            }


            ViewBag.NombreDeCola = ElCoordinadorDeColas.ObtenerNombreDeCola(ElTiquete.IdCola);

            ////////////////////////////////////////////////
            var miListaDeDepartamentos = ElCoordinadorDeColas.ObtenerColas();
            SelectList miListaDeDepartamentosView = new SelectList(miListaDeDepartamentos, "Id", "Nombre");
            ViewBag.miListaDeDepartamentosView = miListaDeDepartamentosView;

            return View(ElTiquete);
        }
        public ActionResult CambiarColaPost(int IdTiquete, int IdCola, String CorreoUsuario)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();


                ElCoordinadorDeTiquetes.CambiarDeCola(IdCola, IdTiquete);

                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);

                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                ElHistorial.IdIObjeto = IdTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.ID;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Editar;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                ElHistorial.ValorActual = "Cambia de cola a " + IdCola;
                ElHistorial.ValorAnterior = "Cambia de cola";
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                ///////////////////////////
                return RedirectToAction("VerTodosLosTiquetes", new { CorreoUsuario });
            }
            catch
            {
                return View();
            }
        }
        public void CambiaACotizado(int IdTiquete, String CorreoUsuario)
        {

            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();


            ElCoordinadorDeTiquetes.CambiaEstadoACotizado(IdTiquete);

            /////////////////////// Historial del Tiquete
            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ProyectoMesaDeServicioV2.Models.HistorialDeTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.HistorialDeTiquete();
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);

            ElHistorial.NumeroDeTiquete = IdTiquete;
            ElHistorial.TipoDeAccion = "Cotizado Cliente";
            ElHistorial.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
            ElHistorial.NombreDelUsuario = ElUsuario.Nombre;
            ElHistorial.ApellidoDeuUsuario = ElUsuario.Apellidos;
            ElHistorial.Estado = 1;
            ElCoordinadorDeHistorial.Agregar(ElHistorial);
            ///////////////////////////////////////

        }
        public void CambiaACotizacionRechazada(int IdTiquete, String CorreoUsuario)
        {

            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();


            ElCoordinadorDeTiquetes.CambiaEstadoACotizacionRechazada(IdTiquete);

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
            ElHistorial.ValorActual = "Se actualiza estado a cotizacion rechazada";
            ElHistorial.ValorAnterior = "Se actualiza estado a cotizacion rechazada";
            ElCoordinadorDeHistorial.Registrar(ElHistorial);
            ///////////////////////////

        }
        [WebMethod]
        public JsonResult ConsultarClientePorContrato(String NumeroDeContrato)
        {
            try
            {
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeContratos CoordinadorDeContratos = new LogicaDeNegocios.CoordinadorDeContratos();
                ProyectoMesaDeServicioV2.Models.Contrato ElContrato = new ProyectoMesaDeServicioV2.Models.Contrato();
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeClientes CoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
                ProyectoMesaDeServicioV2.Models.Cliente ElCliente = new ProyectoMesaDeServicioV2.Models.Cliente();
                Models.ModeloJSonCliente ElClienteAMostrar = new ModeloJSonCliente();
                ProyectoMesaDeServicioV2.Models.Contactos ElContacto = new ProyectoMesaDeServicioV2.Models.Contactos();
                ProyectoMesaDeServicioV2.Models.TelefonosDeClientes ElTelefono = new ProyectoMesaDeServicioV2.Models.TelefonosDeClientes();



                ElContrato = CoordinadorDeContratos.ObtenerContrato(NumeroDeContrato);
                ElCliente = CoordinadorDeClientes.ObtenerCliente(ElContrato.IdCliente);
                List<ProyectoMesaDeServicioV2.Models.Contactos> LaListaDeContactos = CoordinadorDeClientes.ObtenerContactosDeCliente(ElContrato.IdCliente);
                List<ProyectoMesaDeServicioV2.Models.TelefonosDeClientes> LaListaDeTelefonos = CoordinadorDeClientes.ObtenerTelefonos(ElContrato.IdCliente);
                if (LaListaDeContactos.Count > 0)
                {
                    ElContacto = LaListaDeContactos.First();
                }
                if (LaListaDeTelefonos.Count > 0)
                {

                    ElTelefono = LaListaDeTelefonos.First();
                }

                if (ElContrato.TiempoDeDuracion != null && ElContrato.TiempoDeDuracion != "" && ElContrato.TiempoDeDuracion != "NULL")
                {
                    int SLA = int.Parse(ElContrato.TiempoDeDuracion);
                    DateTime FechaEstimada = DateTime.Now.AddHours(SLA);
                    ElClienteAMostrar.SLA = FechaEstimada.ToString();
                }
                else
                {
                    ElClienteAMostrar.SLA = "NO HAY SLA REGISTRADO";
                }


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
        [WebMethod]
        public JsonResult ConsultarClientePorCodigoJDE(String CodigoJDE)
        {
            try
            {
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeContratos CoordinadorDeContratos = new LogicaDeNegocios.CoordinadorDeContratos();
                ProyectoMesaDeServicioV2.Models.Contrato ElContrato = new ProyectoMesaDeServicioV2.Models.Contrato();
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeClientes CoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
                ProyectoMesaDeServicioV2.Models.Cliente ElCliente = new ProyectoMesaDeServicioV2.Models.Cliente();
                Models.ModeloJSonCliente ElClienteAMostrar = new ModeloJSonCliente();
                ProyectoMesaDeServicioV2.Models.Contactos ElContacto = new ProyectoMesaDeServicioV2.Models.Contactos();
                ProyectoMesaDeServicioV2.Models.TelefonosDeClientes ElTelefono = new ProyectoMesaDeServicioV2.Models.TelefonosDeClientes();


                ElCliente = CoordinadorDeClientes.ObtenerClientePorCodigoJDE(CodigoJDE);
                ElContrato = CoordinadorDeContratos.ObtenerContratoDelClienteJDE(ElCliente.Id);

                List<ProyectoMesaDeServicioV2.Models.Contactos> LaListaDeContactos = CoordinadorDeClientes.ObtenerContactosDeCliente(ElCliente.Id);
                List<ProyectoMesaDeServicioV2.Models.TelefonosDeClientes> LaListaDeTelefonos = CoordinadorDeClientes.ObtenerTelefonos(ElCliente.Id);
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

                return Json(ElClienteAMostrar);
            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        [WebMethod]
        public JsonResult ConsultarEquipoPorContrato(String NumeroDeSerie)
        {
            try
            {
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeEquipos CoordinadorDeEquipos = new LogicaDeNegocios.CoordinadorDeEquipos();
                ProyectoMesaDeServicioV2.Models.Equipo ElEquipo = new ProyectoMesaDeServicioV2.Models.Equipo();

                ElEquipo = CoordinadorDeEquipos.ObtenerEquipo(NumeroDeSerie);

                return Json(ElEquipo);

            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        [WebMethod]
        public JsonResult ConsultarTecnico(int IdTecnico)
        {
            try
            {
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeTecnicos CoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = new ProyectoMesaDeServicioV2.Models.Tecnico();

                ElTecnico = CoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

                return Json(ElTecnico);
            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        [WebMethod]
        public JsonResult TerminarTiquete(int IdTiquete, String CorreoUsuario)
        {
            try
            {
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinador = new LogicaDeNegocios.CoordinadorDeTiquetes();
                ProyectoMesaDeServicioV2.LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

                ElCoordinador.CambiarAEstadoTerminada(IdTiquete);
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
                ElHistorial.ValorActual = "Se edita el tiquete";
                ElHistorial.ValorAnterior = "Se edita el tiquete";
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                ///////////////////////////
                String Estado = "Correcto";
                return Json(Estado, JsonRequestBehavior.AllowGet);
            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        public ActionResult EditarTiquete(int id, String CorreoElectronicoUsuario)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacionJefe = LaAutorizacion.EstaAutorizado(CorreoElectronicoUsuario, 2);
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronicoUsuario, 1);

            if (CondicionDeAutorizacion == true || CondicionDeAutorizacionJefe == true)
            {
                LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();

                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();

                ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiquete(id);

                ElTiquete.CorreoElectronicoUsuario = CorreoElectronicoUsuario;
                var miListaDeTipoDePeticion = CoordinadorDeEstados.ObtenerEstadosTipoDePeticion();
                SelectList miListaDeTipoDePeticionView = new SelectList(miListaDeTipoDePeticion, "Nombre", "Nombre");
                ViewBag.miListaDeTipoDePeticionView = miListaDeTipoDePeticionView;

                var miListaDeTipoDeServicio = CoordinadorDeEstados.ObtenerEstadosDeTipoServicio();
                SelectList miListaDeTipoDeServicioView = new SelectList(miListaDeTipoDeServicio, "Nombre", "Nombre");
                ViewBag.miListaDeTipoDeServicioView = miListaDeTipoDeServicioView;

                var miListaDePrioridades = CoordinadorDeEstados.ObtenerEstadosDePrioridad();
                SelectList miListaDePrioridadesView = new SelectList(miListaDePrioridades, "Valor", "Nombre");
                ViewBag.miListaDePrioridadesView = miListaDePrioridadesView;

                var miListaDeTipoMoneda = ElCoordinadorDeTiquetes.ObtenerTodosTipoMoneda();
                SelectList miListaDeTipoMonedaView = new SelectList(miListaDeTipoMoneda, "IdMoneda", "Nombre");
                ViewBag.miListaDeTipoMonedaView = miListaDeTipoMonedaView;

                var miListaDeCondicionComercial = ElCoordinadorDeTiquetes.ObtenerCondicionComercial();
                SelectList miListaDeCondicionComercialView = new SelectList(miListaDeCondicionComercial, "Id", "Nombre");
                ViewBag.miListaDeCondicionComercialView = miListaDeCondicionComercialView;

                //var miListaDeClientes = CoordinadorDeEstados.ObtenerClientes();
                //SelectList miListaDeClientesView = new SelectList(miListaDeClientes, "Nombre", "Nombre");
                //ViewBag.miListaDeClientesView = miListaDeClientesView;
                ////////////////////////////////////////////////

                ViewBag.id = id;

                return View(ElTiquete);
            }
            else
            {
                RedirectToAction("NoAutenticado", "Home");
            }
            return View();
        }
        [WebMethod]
        public JsonResult EditarElTiquete(Models.ModeloTiqueteAgregar ElTiquete)
        {
            String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
            Session["COMPANIA"] = Compania;
            try
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.Tiquete ElNuevoTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                ProyectoMesaDeServicioV2.Models.Tiquete ElAntiguoTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();

                ElNuevoTiquete.Id = ElTiquete.Id;
                ElNuevoTiquete.NombreDeEmpresa = ElTiquete.NombreDeEmpresa.Trim();
                ElNuevoTiquete.NombreDelCliente = ElTiquete.NombreDelCliente;
                ElNuevoTiquete.ApellidoDelCliente = ElTiquete.ApellidoDelCliente;
                ElNuevoTiquete.NumeroDeContrato = ElTiquete.NumeroDeContrato;
                ElNuevoTiquete.CorreoElectronico = ElTiquete.CorreoElectronico;
                ElNuevoTiquete.TelefonoEmpresa = ElTiquete.TelefonoEmpresa;
                ElNuevoTiquete.ExtensionEmpresa = ElTiquete.ExtensionEmpresa;
                ElNuevoTiquete.LugarDeAtencion = ElTiquete.LugarDeAtencion;
                ElNuevoTiquete.Titulo = ElTiquete.Titulo;
                ElNuevoTiquete.TipoDePeticion = ElTiquete.TipoDePeticion;
                ElNuevoTiquete.Prioridad = ElTiquete.Prioridad;
                ElNuevoTiquete.TiempoEstimado = ElTiquete.TiempoEstimado;
                ElNuevoTiquete.Detalle = ElTiquete.Detalle;
                ElNuevoTiquete.TipoDeServicio = ElTiquete.TipoDeServicio;
                ElNuevoTiquete.SerieDeEquipo = ElTiquete.SerieDeEquipo;
                ElNuevoTiquete.NumeroDeCaso = ElTiquete.NumeroDeCaso;
                ElNuevoTiquete.NumeroDeActivo = ElTiquete.NumeroDeActivo;
                ElNuevoTiquete.NumeroDeContrato = ElTiquete.NumeroDeContrato;
                ElNuevoTiquete.Linea_Conectividad = ElTiquete.Linea_Conectividad;
                ElNuevoTiquete.DescripcionEquipo = ElTiquete.DescripcionEquipo;
                ElNuevoTiquete.Modelo = ElTiquete.Modelo;
                ElNuevoTiquete.Marca = ElTiquete.Marca;
                ElNuevoTiquete.IdCondicionComercial = ElTiquete.CondicionComercial;
                ElNuevoTiquete.TipoMoneda = ElTiquete.TipoMoneda;
                if (Compania == "FSE")
                {
                    ElNuevoTiquete.FechaLimite = Convert.ToDateTime(ElTiquete.FechaLimite);
                }
                else
                {
                    if (ElTiquete.FechaLimite != "Invalid date")
                    {
                        try
                        {

                            // ElNuevoTiquete.FechaDeLlegadaAMesa = Convert.ToDateTime(Tiquete.FechaDeLlegadaAMesa);
                            ElNuevoTiquete.FechaLimite = DateTime.Parse(Convert.ToDateTime(ElTiquete.FechaLimite).ToString("MM/dd/yyyy HH:mm:ss"));
                        }
                        catch
                        {
                            String FechaLimiteSinFormato = ElTiquete.FechaLimite.ToString();
                            String MesFechaLimite = FechaLimiteSinFormato.Substring(0, 2) + "/";
                            String DiaFechaLimite = FechaLimiteSinFormato.Substring(3, 3);
                            String DiaFormatoFechaLImite = DiaFechaLimite.Replace("/", "");

                            FechaLimiteSinFormato = FechaLimiteSinFormato.Remove(0, 2).Insert(0, DiaFormatoFechaLImite);
                            FechaLimiteSinFormato = FechaLimiteSinFormato.Remove(3, 3).Insert(3, MesFechaLimite);
                            String FechaDeLimite = FechaLimiteSinFormato;

                            ElNuevoTiquete.FechaLimite = DateTime.Parse(FechaDeLimite);
                        }

                    }

                    else
                    {
                        ElNuevoTiquete.FechaLimite = Convert.ToDateTime("01-01-1990 00:00:00");
                    }
                }
                

                String Resultado = "";

                String AtributosEditados = "";
                ElAntiguoTiquete = ElCoordinadorDeTiquetes.ObtenerTiquete(ElTiquete.Id);

                //VALIDAR NULOS
                if (ElNuevoTiquete.NombreDeEmpresa == null) ElNuevoTiquete.NombreDeEmpresa = ElAntiguoTiquete.NombreDeEmpresa.Trim();
                if (ElNuevoTiquete.NombreDelCliente == null) ElNuevoTiquete.NombreDelCliente = ElAntiguoTiquete.NombreDelCliente;
                if (ElNuevoTiquete.ApellidoDelCliente == null) ElNuevoTiquete.ApellidoDelCliente = ElAntiguoTiquete.ApellidoDelCliente;
                if (ElNuevoTiquete.NumeroDeContrato == null) { if (ElAntiguoTiquete.NumeroDeContrato == null) { ElNuevoTiquete.NumeroDeContrato = "0"; } else { ElNuevoTiquete.NumeroDeContrato = ElAntiguoTiquete.NumeroDeContrato; } }
                if (ElNuevoTiquete.TelefonoEmpresa == null) { ElNuevoTiquete.TelefonoEmpresa = ElAntiguoTiquete.TelefonoEmpresa; }
                if (ElNuevoTiquete.Titulo == null) { ElNuevoTiquete.Titulo = ElAntiguoTiquete.Titulo; }
                if (ElNuevoTiquete.TipoDePeticion == null) { ElNuevoTiquete.TipoDePeticion = ElAntiguoTiquete.TipoDePeticion; }
                if (ElNuevoTiquete.TiempoEstimado == null) { ElNuevoTiquete.TiempoEstimado = ElAntiguoTiquete.TiempoEstimado; }
                if (ElNuevoTiquete.Detalle == null) { ElNuevoTiquete.Detalle = ElAntiguoTiquete.Detalle; }
                if (ElNuevoTiquete.TipoDeServicio == null) { ElNuevoTiquete.TipoDeServicio = ElAntiguoTiquete.TipoDeServicio; }
                if (ElNuevoTiquete.SerieDeEquipo == null) { ElNuevoTiquete.SerieDeEquipo = ElAntiguoTiquete.SerieDeEquipo; }
                if (ElNuevoTiquete.NumeroDeCaso == null) { ElNuevoTiquete.NumeroDeCaso = ElAntiguoTiquete.NumeroDeCaso; }
                if (ElNuevoTiquete.NumeroDeActivo == null) { ElNuevoTiquete.NumeroDeActivo = ElAntiguoTiquete.NumeroDeActivo; }
                if (ElNuevoTiquete.DescripcionEquipo == null) { ElNuevoTiquete.DescripcionEquipo = ElAntiguoTiquete.DescripcionEquipo; }
                if (ElNuevoTiquete.Modelo == null) { ElNuevoTiquete.Modelo = ElAntiguoTiquete.Modelo; }
                if (ElNuevoTiquete.Marca == null) { ElNuevoTiquete.Marca = ElAntiguoTiquete.Marca; }
                //VALIDAR CAMPOS EDITADOS

                if (!ElNuevoTiquete.NombreDeEmpresa.Trim().Equals(ElAntiguoTiquete.NombreDeEmpresa.Trim()) && ElNuevoTiquete.NombreDeEmpresa != null) AtributosEditados = "Nombre De Empresa";
                if (!ElNuevoTiquete.NombreDelCliente.Equals(ElAntiguoTiquete.NombreDelCliente) && ElNuevoTiquete.NombreDelCliente != null) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Nombre Del Cliente"; }
                if (!ElNuevoTiquete.ApellidoDelCliente.Equals(ElAntiguoTiquete.ApellidoDelCliente) && ElNuevoTiquete.ApellidoDelCliente != null) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Apellido Del Cliente"; }
                if (!ElNuevoTiquete.NumeroDeContrato.Equals(ElAntiguoTiquete.NumeroDeContrato) && ElNuevoTiquete.NumeroDeContrato != null) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Numero De Contrato"; }
                if (!ElNuevoTiquete.TelefonoEmpresa.Equals(ElAntiguoTiquete.TelefonoEmpresa) && ElNuevoTiquete.TelefonoEmpresa != null) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Teléfono Empresa"; }
                if (!ElNuevoTiquete.Titulo.Equals(ElAntiguoTiquete.Titulo) && ElNuevoTiquete.Titulo != null) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Título"; }
                if (!ElNuevoTiquete.TipoDePeticion.Equals(ElAntiguoTiquete.TipoDePeticion) && ElNuevoTiquete.TipoDePeticion != null) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Tipo De Petición"; }
                if (!ElNuevoTiquete.Prioridad.Equals(ElAntiguoTiquete.Prioridad)) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Prioridad"; }
                if (!ElNuevoTiquete.TiempoEstimado.Equals(ElAntiguoTiquete.TiempoEstimado) && ElNuevoTiquete.TiempoEstimado != null) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Tiempo Estimado"; }
                if (!ElNuevoTiquete.Detalle.Equals(ElAntiguoTiquete.Detalle) && ElNuevoTiquete.Detalle != null) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Detalle"; }
                if (!ElNuevoTiquete.TipoDeServicio.Equals(ElAntiguoTiquete.TipoDeServicio) && ElNuevoTiquete.TipoDeServicio != null) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Tipo De Servicio"; }
                if (!ElNuevoTiquete.SerieDeEquipo.Equals(ElAntiguoTiquete.SerieDeEquipo) && ElNuevoTiquete.SerieDeEquipo != null) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Serie De Equipo"; }
                if (!ElNuevoTiquete.NumeroDeCaso.Equals(ElAntiguoTiquete.NumeroDeCaso) && ElNuevoTiquete.NumeroDeCaso != null) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Número De Caso"; }
                if (!ElNuevoTiquete.NumeroDeActivo.Equals(ElAntiguoTiquete.NumeroDeActivo) && ElNuevoTiquete.NumeroDeActivo != null) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Numero De Activo"; }
                if (!ElNuevoTiquete.Linea_Conectividad.Equals(ElAntiguoTiquete.Linea_Conectividad)) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Línea Conectividad"; }
                if (!ElNuevoTiquete.DescripcionEquipo.Equals(ElAntiguoTiquete.DescripcionEquipo) && ElNuevoTiquete.DescripcionEquipo != null) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Descripción Equipo"; }
                if (!ElNuevoTiquete.Modelo.Equals(ElAntiguoTiquete.Modelo) && ElNuevoTiquete.Modelo != null) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Modelo"; }
                if (!ElNuevoTiquete.Marca.Equals(ElAntiguoTiquete.Marca) && ElNuevoTiquete.Marca != null) { if (AtributosEditados.Length > 0) { AtributosEditados = AtributosEditados + ", "; } AtributosEditados = AtributosEditados + "Marca"; }

                ////////////////////
                if (Compania == "FSE")
                {
                    Resultado = ElCoordinadorDeTiquetes.EditarTiqueteFSE(ElNuevoTiquete);
                }
                else
                {
                    Resultado = ElCoordinadorDeTiquetes.EditarTiquete(ElNuevoTiquete);
                }



                /////////////////////// Historial del Tiquete
                ProyectoMesaDeServicioV2.Models.Tiquete Tiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                //Tiquete = ElCoordinadorDeTiquetes.O(ElNuevoTiquete.NombreDeEmpresa, ElNuevoTiquete.Titulo, ElNuevoTiquete.Detalle, ElNuevoTiquete.NumeroDeCaso);
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(ElTiquete.CorreoElectronicoUsuario);
                if(Resultado == "Exito")
                {
                    ElHistorial.IdIObjeto = ElTiquete.Id;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Editar;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                    if (ElTiquete.MotivoEditar == null)
                    {
                        ElHistorial.ValorActual = "Campos Editados: " + AtributosEditados;
                    }
                    else
                    {
                        ElHistorial.ValorActual = ElTiquete.MotivoEditar + ". Campos Editados: " + AtributosEditados;
                    }

                    ElHistorial.ValorAnterior = "Se edita el tiquete";
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    ///////////////////////////
                    return Json("Éxito", JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json("Error", JsonRequestBehavior.AllowGet);
                }
              
            }
            catch (Exception Error)
            {
                String ElError = "El Error es: " + Error;
                return Json(ElError, JsonRequestBehavior.AllowGet);
            }
        }
        /////SUBTIQUETES
        //////////////////////////////////////////////////////
        //ASIGNACIONES
        ////////////////////////////////////////////////////////
        public ActionResult AsignarTecnico(int id)
        {
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
            ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiquete(id);

            if (ElTiquete.NumeroDeContrato == "")
            {

                ElTiquete.NumeroDeContrato = "-";

            }
            if (ElTiquete.SerieDeEquipo == "")
            {

                ElTiquete.SerieDeEquipo = "-";

            }



            ////////////////////////////////////////////////
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            var miListaDeTecnicos = ElCoordinadorDeTecnicos.ObtenerTodosLosTecnicos();
            SelectList miListaDeTecnicosView = new SelectList(miListaDeTecnicos, "Id", "NumeroDeEmpleado");
            ViewBag.miListaDeTecnicosView = miListaDeTecnicosView;

            ////////////////////////////////////////////////
            List<String> miListaDePapeles = new List<string>();
            miListaDePapeles.Add("LIDER");
            miListaDePapeles.Add("TECNICO");
            SelectList miListaDePapelesView = new SelectList(miListaDePapeles);
            ViewBag.miListaDePapelesView = miListaDePapelesView;

            return View(ElTiquete);
        }
        public ActionResult AsignarTecnicos(String PapelEnElEquipo, int IDTiquete, int IdTecnico, String CorreoUsuario)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacion = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();

                ElTiquete = CoordinadorDeTiquetes.ObtenerTiquete(IDTiquete);

                LaAsignacion.PapelEnElEquipo = PapelEnElEquipo;
                LaAsignacion.IdTiquete = IDTiquete;
                LaAsignacion.IdTecnico = IdTecnico;
                LaAsignacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                LaAsignacion.PrioridadDelTiquete = ElTiquete.Prioridad;
                CoordinadorDeAsignaciones.AsignarTecnico(LaAsignacion);


                CoordinadorDeTiquetes.CambiarAEstadoAsignado(IDTiquete);

                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                ElHistorial.IdIObjeto = ElTiquete.Id;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.ID;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Agregar;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                ElHistorial.ValorActual = "Asigna Técnico con Id: " + IdTecnico;
                ElHistorial.ValorAnterior = "Asigna Técnico con id: " + IdTecnico;
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                ///////////////////////////////////////



                ///////////////////////// ENVIO DE NOTIFICACIÓN A LA APLICACIÓN
                ///
                LogicaDeNegocios.CoordinadorDeNotificacionesDeApp ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionesDeApp();
                String TokenDelTecnico = "";

                TokenDelTecnico = ElCoordinadorDeNotificaciones.ObtenerTokenPorTecnico(LaAsignacion.IdTecnico);


                ElCoordinadorDeNotificaciones.SendNotificationFromFirebaseCloud(TokenDelTecnico);

                ////////////////////////////////////////


                return RedirectToAction("VerTodosLosTiquetes");
            }
            catch
            {
                return View();
            }
        }
        public ActionResult VerAsignacionesDeTecnicos(int Id)
        {
            //String CorreoElectronico
            //  Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            //   Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, "Administrador");
            //    if (CondicionDeAutorizacion == true)
            ///   {
            ///   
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
        public ActionResult VerAsignacionesDeTecnicosCerrados(int Id)
        {
            //String CorreoElectronico
            //  Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            //   Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, "Administrador");
            //    if (CondicionDeAutorizacion == true)
            ///   {
            ///   
            ViewBag.IdTiquete = Id;
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaDeAsignaciones = ElCoordinadorDeAsignaciones.ObtenerListaDeAsignaciones(Id);
            List<Models.ModeloAsignacion> LaListaConElModeloAMostrar = new List<ModeloAsignacion>();

            foreach (var itemTiquete in LaListaDeAsignaciones)
            {
                ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = new ProyectoMesaDeServicioV2.Models.Tecnico();
                ElTecnico = ElCoordinadorDeTecnicos.ObtenerTecnico(itemTiquete.IdTecnico);

                Models.ModeloAsignacion ElModeloDeAsignacion = new ModeloAsignacion();
                ElModeloDeAsignacion.Id = itemTiquete.Id;
                ElModeloDeAsignacion.PapelEnElEquipo = itemTiquete.PapelEnElEquipo;
                ElModeloDeAsignacion.IdTiquete = itemTiquete.IdTiquete;
                ElModeloDeAsignacion.IdTecnico = itemTiquete.IdTecnico;
                ElModeloDeAsignacion.FechaDeRegistro = itemTiquete.FechaDeRegistro;
                ElModeloDeAsignacion.NombreDelTecnico = ElTecnico.Nombre;
                ElModeloDeAsignacion.ApellidoDelTecnico = ElTecnico.Apellidos;
                ElModeloDeAsignacion.Estado = ElCoordinadorDeEstados.ObtenerEstadosDeAsignacionDeTecnico(itemTiquete.Estado);
                LaListaConElModeloAMostrar.Add(ElModeloDeAsignacion);
            }


            return View(LaListaConElModeloAMostrar);
        }
        public ActionResult DesAsignarTecnicos(int IdAsignacion, int IdTiquete, String CorreoUsuario)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacion = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LaAsignacion = CoordinadorDeAsignaciones.ObtenerAsignacion(IdAsignacion, IdTiquete);
                CoordinadorDeAsignaciones.Desasignar(LaAsignacion);
                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();

                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                ElHistorial.IdIObjeto = IdTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.ID;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                ElHistorial.ValorActual = "Desasigna el técnico con el ID: " + IdAsignacion;
                ElHistorial.ValorAnterior = "Técnico asignado con el ID: " + IdAsignacion;
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                ///////////////////////////////////////

                return RedirectToAction("NoAutenticado", "Home");
            }
            catch
            {
                return View();
            }
        }
        public ActionResult VerRegistroDeTraslados(int NumeroTiquete, int IdTecnico)
        {
            //String CorreoElectronico
            //  Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            //   Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, "Administrador");
            //    if (CondicionDeAutorizacion == true)
            ///   {
            ///   
            LogicaDeNegocios.CoordinadorDeRegistroDeTransporte ElCoordinador = new LogicaDeNegocios.CoordinadorDeRegistroDeTransporte();
            List<ProyectoMesaDeServicioV2.Models.TiemposDeTraslado> LaListaDeTransportes = new List<ProyectoMesaDeServicioV2.Models.TiemposDeTraslado>();

            LaListaDeTransportes = ElCoordinador.ObtenerTiemposDeTrasladoPorAsignacion(NumeroTiquete, IdTecnico);


            return View(LaListaDeTransportes);
        }
        public ActionResult VerRegistroDeObservaciones(int NumeroTiquete, int IdTecnico)
        {
            //String CorreoElectronico
            //  Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            //   Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, "Administrador");
            //    if (CondicionDeAutorizacion == true)
            ///   {
            ///   
            LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinador = new LogicaDeNegocios.CoordinadorDeObservaciones();
            List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> LaListaDeObservaciones = new List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico>();

            LaListaDeObservaciones = ElCoordinador.ObtenerObservaciones(NumeroTiquete, IdTecnico);


            return View(LaListaDeObservaciones);
        }
        //NOTIFICACIONES
        ////////////////////////////////////////////////////////
        public ActionResult VerNotificacionDelTiquete(int id)
        {
            LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes();
            List<ProyectoMesaDeServicioV2.Models.NotificacionTiquete> LaListaDeNotificaciones = ElCoordinadorDeNotificaciones.ObtenerNotificacionesDelTiquete(id);
            ViewBag.IdTiquete = id;
            return View(LaListaDeNotificaciones);
        }
        public ActionResult VerNotificacionDelTiqueteCerrados(int id)
        {
            LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes();
            List<ProyectoMesaDeServicioV2.Models.NotificacionTiquete> LaListaDeNotificaciones = ElCoordinadorDeNotificaciones.ObtenerNotificacionesDelTiquete(id);
            ViewBag.IdTiquete = id;
            return View(LaListaDeNotificaciones);
        }
        public ActionResult AgregarNotificacionDelTiquete(int Id)
        {
            ProyectoMesaDeServicioV2.Models.NotificacionTiquete LaNotificacion = new ProyectoMesaDeServicioV2.Models.NotificacionTiquete();
            LaNotificacion.IdTiquete = Id;

            return View(LaNotificacion);
        }
        [WebMethod]
        public JsonResult AgregarNotificacion(String Detalle, int IdTiquete, String CorreoUsuario)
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
                LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();

                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = ElCoordinardorDeTiquetes.ObtenerTiquete(IdTiquete);

                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);

                LaNotificacion.Detalle = Detalle;
                LaNotificacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                LaNotificacion.IdTiquete = IdTiquete;

                int IdTecnico = ElCoordinadorDeTecnicos.ObtenerIdTecnicoConIdUsuario(ElUsuario.ID);

                LaObservacion.Observacion = Detalle;
                LaObservacion.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                LaObservacion.NumeroTiquete = IdTiquete;
                LaObservacion.IdTecnico = IdTecnico;
                String Resultado = ElCoordinadorDeObservaciones.AgregarObservacion(LaObservacion);

                int ObservacionRegistrada = ElCoordinadorDeObservaciones.ObtenerUltimaObservacion(IdTiquete, IdTecnico);

                if (Resultado == "Se ha agregado con éxito.")
                {
                    String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
                    LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                    ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                    ProyectoMesaDeServicioV2.Models.Cliente ElCliente = ElCoordinadorDeClientes.ObtenerClientesPorNombre(ElTiquete.NombreDeEmpresa);
                    if (Compania == "FSE")
                    {


                        // Enviar correo de finalización
                        ElEmail.Asunto = "SISTEMA MESA SERVICIO FSE TIQUETE #" + IdTiquete + " CLIENTE " + ElCliente.CodigoJDE + " - " + ElTiquete.NombreDeEmpresa.Trim()+". "; 
                        ElEmail.Contenido = "Se ha agregado una observación para el tiquete:"
                            + "<br/><br/> - Número de Tiquete: " + IdTiquete
                            + "<br/> - Correo del Usuario: " + CorreoUsuario
                            + "<br/> - Observación: " + Detalle
                            + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                        ElEmail.EmailAEnviar = System.Configuration.ConfigurationManager.AppSettings["CORREOMESA"];
                        ElCordinadorDeCorreos.EnviarCorreo(ElEmail);

                    }

                    /////////////////////// Historial del Tiquete
                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                    ElHistorial.IdIObjeto = IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Agregar;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    //ElHistorial.ValorActual = "Agrega notificación: " + Detalle;
                    ElHistorial.ValorAnterior = "Registra una observación";

                    if (ElTiquete.Estado == 1)
                    {
                        ElHistorial.ValorActual = "Observación #" + ObservacionRegistrada + " de tiquete sin asignar";
                    }
                    else
                    {
                        ElHistorial.ValorActual = "Observación #" + ObservacionRegistrada + " de tiquete";
                    }
                    ElHistorial.Valor = ObservacionRegistrada;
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
        public ActionResult VerInformeDeTecnicos(int Id)
        {
            //String CorreoElectronico
            //  Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            //   Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, "Administrador");
            //    if (CondicionDeAutorizacion == true)
            ///   {
            LogicaDeNegocios.CoordinadorDeInformesDeTecnico ElCoordinadorDeInformes = new LogicaDeNegocios.CoordinadorDeInformesDeTecnico();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            List<ProyectoMesaDeServicioV2.Models.InformeDelTecnico> LaListaDeInformes = ElCoordinadorDeInformes.ObtenerInformes(Id);
            List<Models.ModeloInforme> LaListaAMostrar = new List<ModeloInforme>();
            foreach (var item in LaListaDeInformes)
            {
                Models.ModeloInforme ElInformeAMostrar = new ModeloInforme();
                ElInformeAMostrar.Id = item.Id;
                ElInformeAMostrar.Detalle = item.Detalle;
                ElInformeAMostrar.Estado = item.Estado;
                ElInformeAMostrar.FechaDeRegistro = item.FechaDeRegistro;
                ElInformeAMostrar.FirmaCliente = item.FirmaCliente;
                ElInformeAMostrar.DocumentoDeFinalizacion = item.DocumentoDeFinalizacion;
                ElInformeAMostrar.IdTecnico = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(item.IdTecnico);
                ElInformeAMostrar.IdTiquete = item.IdTiquete;
                ElInformeAMostrar.ObservacionDelTecnico = item.ObservacionDelTecnico;
                ElInformeAMostrar.TipoDeRegistro = item.TipoDeRegistro;
                ElInformeAMostrar.ValidacionDeFirma = item.ValidacionDeFirma;
                LaListaAMostrar.Add(ElInformeAMostrar);

            }

            return View(LaListaAMostrar);
            //}
            //       else
            //     {
            //        return Redirect("NoAutenticado");

            //  }

        }
        public ActionResult VerInformeDeTecnicosCerrados(int Id)
        {
            //String CorreoElectronico
            //  Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            //   Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, "Administrador");
            //    if (CondicionDeAutorizacion == true)
            ///   {
            LogicaDeNegocios.CoordinadorDeInformesDeTecnico ElCoordinadorDeInformes = new LogicaDeNegocios.CoordinadorDeInformesDeTecnico();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            List<ProyectoMesaDeServicioV2.Models.InformeDelTecnico> LaListaDeInformes = ElCoordinadorDeInformes.ObtenerInformes(Id);
            List<Models.ModeloInforme> LaListaAMostrar = new List<ModeloInforme>();
            foreach (var item in LaListaDeInformes)
            {
                Models.ModeloInforme ElInformeAMostrar = new ModeloInforme();
                ElInformeAMostrar.Id = item.Id;
                ElInformeAMostrar.Detalle = item.Detalle;
                ElInformeAMostrar.Estado = item.Estado;
                ElInformeAMostrar.FechaDeRegistro = item.FechaDeRegistro;
                ElInformeAMostrar.FirmaCliente = item.FirmaCliente;
                ElInformeAMostrar.IdTecnico = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(item.IdTecnico);
                ElInformeAMostrar.IdTiquete = item.IdTiquete;
                ElInformeAMostrar.ObservacionDelTecnico = item.ObservacionDelTecnico;
                ElInformeAMostrar.TipoDeRegistro = item.TipoDeRegistro;
                ElInformeAMostrar.ValidacionDeFirma = item.ValidacionDeFirma;
                LaListaAMostrar.Add(ElInformeAMostrar);

            }

            return View(LaListaAMostrar);
            //}
            //       else
            //     {
            //        return Redirect("NoAutenticado");

            //  }

        }
        //ADJUNTOS
        /////////////////////////////////////////////////////
        private const int ThumbSize = 160;
        public ActionResult VerAdjuntosDelTiquete(int Id, String Correo, int IdObservacion, String vista = "")
        {
            Session["IDOBSERVACION"] = IdObservacion;
            ViewBag.IdTiquete = Id;
            if (vista == null || vista == "")
            {
                ViewBag.Vista = "Tiquetes";
            }
            else
            {
                ViewBag.Vista = vista;
            }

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
                            url = Url.Action("GetFile", "Tiquetes", new { file.Name, Id }),
                            thumbnailUrl = Url.Action("GetFile", "Tiquetes", new { file.Name, Id, thumbnail = true }),
                            deleteUrl = Url.Action("DeleteFile", "Tiquetes", new { file.Name, Id, Usuario }),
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
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);
            /////////////////AGREGA LA OBSERCION DEL TIQUETE//////////////////////

            List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> ListObservcionTercnico = ElCoordinadorDeObservaciones.ObtenerObservaciones(NumeroTiquete, Eltecnico.ID);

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
                ElHistorial.IdUsuario = ElUsuario.ID;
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

                string fileExtention = System.IO.Path.GetExtension(file.FileName).ToLower();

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
                    case ".ods":
                        fileAsString = "application/vnd.oasis.opendocument.spreadsheet," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;

                }

                adjuntoObservacion.IdObservacion = Observacion;
                adjuntoObservacion.Nombre = file.FileName;
                adjuntoObservacion.Adjunto = fileAsString;


                ElCoordinadorDeObservaciones.AgregarAdjuntoObservacion(adjuntoObservacion.IdObservacion, adjuntoObservacion.Tipo, adjuntoObservacion.Nombre, adjuntoObservacion.Adjunto, 0, "", "", 0, 0);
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

    
        public JsonResult ObtenerDatosDeinventario(String Dato)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> Inventario = ElCoordinador.ObtenerDatosDeInventario(Dato);
            //List<ProyectoMesaDeServicioV2.Models.Tiquete> Familia = ElCoordinador.ObtenerDatosDeFamilia(Dato);
            //List<ProyectoMesaDeServicioV2.Models.Tiquete> Marca = ElCoordinador.ObtenerDatosDeMarcas(Dato);

            List<Models.ModeloTiquete> LaListaDeInventarioAMostrar = new List<Models.ModeloTiquete>();



            foreach (var item in Inventario)
            {
                Models.ModeloTiquete ElInventario = new Models.ModeloTiquete();

                ElInventario.DescripcionDeEquipo = item.DescripcionEquipo;
                ElInventario.MarcaDeEquipo = item.Marca;
                ElInventario.ModeloDeEquipo = item.Modelo;

                LaListaDeInventarioAMostrar.Add(ElInventario);
            }



            return Json(LaListaDeInventarioAMostrar, JsonRequestBehavior.AllowGet);
        }

        public ActionResult PonerEnEjecucion(int NumeroDeTiquete, int IdTecnico, String Usuario)
        {
            try
            {

                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();


                ElCoordinadorDeTiquetes.PonerEnEjecucionTiquete(NumeroDeTiquete);
                ElCoordinadorDeTiquetes.PonerEnEjecucionTecnico(NumeroDeTiquete, IdTecnico);


                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();


                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuarioCorreo(Usuario);
                ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                ElHistorial.IdIObjeto = NumeroDeTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.ID;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Crear;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                ElHistorial.ValorActual = "Se crea reasignación para el técnico:" + ElTecnico.Nombre + " " + ElTecnico.Apellidos + "" + " con id: " + IdTecnico;
                ElHistorial.ValorAnterior = "Se crea reasignación para el técnico:" + ElTecnico.Nombre + " " + ElTecnico.Apellidos + "" + " con id: " + IdTecnico; ;
                ElCoordinadorDeHistorial.Registrar(ElHistorial);


                //return View();
                return RedirectToAction("VerAsignacionesDeTecnicos", new { id = NumeroDeTiquete });
            }
            catch
            {
                return View();
            }
        }


        public ActionResult VerTiquetesPausados(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 1);
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 2);

            String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
            Session["COMPANIA"] = Compania;

            if (CondicionDeAutorizacion == true || Compania == "FSE")
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
                LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
                var miLista = ElCoordinadorDeDepartamentos.ObtenerColas();
                SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
                ViewBag.miLista = miListaDeNombres;


                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesPausados();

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
                    ElModeloDeTiquete.Motivo_Pausa = itemTiquete.Motivo_Pausa;
                    ElModeloDeTiquete.SerieDelEquipo = itemTiquete.SerieDeEquipo;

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



                return View(LaListaConElModeloAMostrar);
            }

            else
            {

                return RedirectToAction("NoAutenticado", "Home");

            }
        }

        public JsonResult CerrarSolicitudInterna(int numeroSolicitud, int tipoSolicitud, ProyectoMesaDeServicioV2.Models.Tiquete ElNuevoRegistro, String CorreoUsuario)
        {
            try
            {
                if (tipoSolicitud == 6)
                {


                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                    LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                    ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);

                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                    ElHistorial.IdIObjeto = numeroSolicitud;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Solicitudes_Clientes;
                    ElHistorial.ValorActual = "Solicitud de cliente";
                    ElHistorial.ValorAnterior = "Cierre de solicitud de cliente";
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);

                    /////////////////////////////////////////////////////
                    LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();
                    ElCoordinadorDeSolicitudes.CambiarAEstadoCerrado(numeroSolicitud, tipoSolicitud);


                    ///////////////////// ENVIO DE NOTIFICACIONES AL CLIENTE QUE REALIZA LA SOLICITUD
                    LogicaDeNegocios.CoordinadorDeCorreos ElCordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                    ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                    ElEmail.Asunto = "SISTEMA DE MESA DE SERVICIO DE CORPORACIÓN FONT";
                    ElEmail.Contenido = "Se ha cerrado la solicitud de atención, puede consultarla con la siguiente información."
                        + "<br/> - Solicitud número: " + numeroSolicitud
                          + "<br/> - Contrato número: " + ElNuevoRegistro.NumeroDeContrato
                              + "<br/> - Empresa: " + ElNuevoRegistro.NombreDeEmpresa.Trim() + ". "
                              + "<br/> - Contacto: " + ElNuevoRegistro.NombreDelCliente + " " + ElNuevoRegistro.ApellidoDelCliente
                              + "<br/> - Detalle: " + ElNuevoRegistro.Detalle
                        + "<br/><br/> ESTE ES UN CORREO AUTO GENERADO POR EL SISTEMA, NO RESPONDA AL MISMO.";
                    ElEmail.EmailAEnviar = ElNuevoRegistro.CorreoElectronico;
                    ElCordinadorDeCorreos.EnviarCorreo(ElEmail);
                }

                return Json("Éxito", JsonRequestBehavior.AllowGet);
            }

            catch (Exception Error)
            {
                String ElError = "El Error es: " + Error;
                return Json(ElError, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult VerLosTiquetes(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {

            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 1);
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 2);

            String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];

            if (CondicionDeAutorizacion == true || Compania == "FSE")
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
                LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();

                var miLista = ElCoordinadorDeDepartamentos.ObtenerColas();
                SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
                ViewBag.miLista = miListaDeNombres;

                DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
                String FechaInicio = DateTime.Now.ToString("yyyy-MM-dd");
                String FechaFinal = DateTime.Now.ToString("yyyy-MM-dd");
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesPorFechas(FechaInicio, FechaFinal);
                List<Models.ModeloTiquete> LaListaConElModeloAMostrar = new List<ModeloTiquete>();

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiquete ElModeloDeTiquete = new ModeloTiquete();
                    ElModeloDeTiquete.Id = itemTiquete.Id;
                    ElModeloDeTiquete.Duracion = itemTiquete.Duracion;
                    ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.FechaDeRegistro = itemTiquete.FechaRegistro;
                    ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa.Trim();
                    ElModeloDeTiquete.Titulo = itemTiquete.Titulo;
                    ElModeloDeTiquete.Cola = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                    ElModeloDeTiquete.Estado = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                    ElModeloDeTiquete.EstadoAsignacion = itemTiquete.Estado_Asignacion;
                    ElModeloDeTiquete.Observacion = itemTiquete.Observacion;
                    ElModeloDeTiquete.Prioridad = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                    ElModeloDeTiquete.TiempoEstimado = itemTiquete.TiempoEstimado;
                    ElModeloDeTiquete.DescripcionDeEquipo = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.ModeloDeEquipo = itemTiquete.Modelo;
                    ElModeloDeTiquete.TecnicoLider = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLiderCerrado(itemTiquete.Id));
                    ElModeloDeTiquete.FechaActual = LaFuncion.ObtenerFechaDelServidor();
                    ElModeloDeTiquete.FechaEstimada = itemTiquete.FechaEstimada;
                    ElModeloDeTiquete.Linea_Conectividad = itemTiquete.Linea_Conectividad;
                    ElModeloDeTiquete.SerieDelEquipo = itemTiquete.SerieDeEquipo;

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


                ViewBag.FechaActual = FechaActual.Year + "-" + FechaActual.Month;
                return View(LaListaConElModeloAMostrar);
            }
            else if (CondicionDeAutorizacionJefeTecnico == true)
            {
                return RedirectToAction("VerTiquetesCerradosJefeTecnico", Usuario);
            }
            else
            {

                return RedirectToAction("NoAutenticado", "Home");

            }

        }

        public PartialViewResult VerTiquetesPorFechas(DateTime FechaInicial, DateTime FechaFinal)
        {

            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();

            String FechaInicio = FechaInicial.ToString("yyyy-MM-dd");
            String FechaFin = FechaFinal.ToString("yyyy-MM-dd");

            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesPorFechas(FechaInicio, FechaFin);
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
                ElModeloDeTiquete.EstadoAsignacion = itemTiquete.Estado_Asignacion;
                ElModeloDeTiquete.Observacion = itemTiquete.Observacion;
                ElModeloDeTiquete.Prioridad = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                ElModeloDeTiquete.TiempoEstimado = itemTiquete.TiempoEstimado;
                ElModeloDeTiquete.DescripcionDeEquipo = itemTiquete.DescripcionEquipo;
                ElModeloDeTiquete.ModeloDeEquipo = itemTiquete.Modelo;
                ElModeloDeTiquete.TecnicoLider = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                ElModeloDeTiquete.FechaActual = LaFuncion.ObtenerFechaDelServidor();
                ElModeloDeTiquete.FechaEstimada = itemTiquete.FechaEstimada;
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
            }



            return PartialView("_VerTiquetes", LaListaConElModeloAMostrar);

        }

        public JsonResult VerTodasNotificacion()
        {
            LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes();
            List<ProyectoMesaDeServicioV2.Models.NotificacionTiquete> LaListaDeNotificaciones = ElCoordinadorDeNotificaciones.VerTodasLasNotificaciones();

            // ViewBag.IdTiquete = id;
            return Json(LaListaDeNotificaciones, JsonRequestBehavior.AllowGet);
        }

        public ActionResult AgregarObservacionesDelTiquete(int id)
        {
            LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes();
            List<ProyectoMesaDeServicioV2.Models.NotificacionTiquete> LaListaDeNotificaciones = ElCoordinadorDeNotificaciones.ObtenerNotificacionesDelTiquete(id);
            ViewBag.IdTiquete = id;
            return View(LaListaDeNotificaciones);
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
        public JsonResult AgregarNotificacionSolicitud(String Detalle, int IdSolicitud, String CorreoUsuario)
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
                String Resultado = ElCoordinadorDeObservaciones.AgregarObservacionSolicitud(LaObservacion);

                int ObservacionRegistrada = ElCoordinadorDeObservaciones.ObtenerUltimaObservacionSolicitud(IdSolicitud, IdTecnico);

                if (Resultado == "Se ha agregado con éxito.")
                {
                    /////////////////////// Historial del Tiquete
                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                    ElHistorial.IdIObjeto = IdSolicitud;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Agregar;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Solicitudes_Comercial;
                    //ElHistorial.ValorActual = "Agrega notificación: " + Detalle;
                    ElHistorial.ValorAnterior = "Registra una observación";

                    //if (ElTiquete.Estado == 1)
                    //{
                    //    ElHistorial.ValorActual = "Observación #" + ObservacionRegistrada + " de tiquete sin asignar";
                    ElHistorial.Valor = ObservacionRegistrada;
                    //}
                    //else
                    //{
                    ElHistorial.ValorActual = "Observación #" + ObservacionRegistrada + " de solicitud";
                    //}
                    ElHistorial.Valor = ObservacionRegistrada;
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

        public ActionResult VerAdjuntosDeSolicitud(int Id, String Correo, int IdObservacion)
        {
            Session["IDOBSERVACION"] = IdObservacion;
            ViewBag.IdTiquete = Id;
            ViewBag.ThumbSize = ThumbSize;
            return View();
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

        public JsonResult ObtenerSLACLiente(int IdPrioridad, String Cliente)
        {
            String Prioridad = "";

            switch (IdPrioridad)
            {
                case 1: Prioridad = "CRITICO"; break;
                case 2: Prioridad = "ALTO"; break;
                case 3: Prioridad = "MEDIO"; break;
                case 4: Prioridad = "BAJO"; break;
            }

            LogicaDeNegocios.CoordinadorDeClientes ElCoordinador = new LogicaDeNegocios.CoordinadorDeClientes();
            List<Models.ModelJsonCliente> ELJsonAEnviar = new List<Models.ModelJsonCliente>();
            double SLA = ElCoordinador.ObtenerSlaPorPrioridad(Prioridad, Cliente);

            List<ProyectoMesaDeServicioV2.Models.Cliente> LaListaDeClientes = new List<ProyectoMesaDeServicioV2.Models.Cliente>();
            LaListaDeClientes = ElCoordinador.ObtenerClientesPorPatron(Cliente);

            foreach (var item in LaListaDeClientes)
            {
                Models.ModelJsonCliente ElModeloCliente = new Models.ModelJsonCliente();
                ElModeloCliente.ElCliente = item;
                ElModeloCliente.ElCliente.Sla = SLA;
                ElModeloCliente.SLACliente = SLA;
                ELJsonAEnviar.Add(ElModeloCliente);
            }


            return Json(ELJsonAEnviar, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ObtenerSLACalculado(DateTime FechaInicial, DateTime FechaFinal)
        {

            String FechaInicio = FechaInicial.ToString("yyyy-MM-dd");
            String FechaFin = FechaFinal.ToString("yyyy-MM-dd");



            LogicaDeNegocios.CoordinadorDeClientes ElCoordinador = new LogicaDeNegocios.CoordinadorDeClientes();
            List<Models.ModelJsonCliente> ELJsonAEnviar = new List<Models.ModelJsonCliente>();


            Models.ModelJsonCliente ElModeloCliente = new Models.ModelJsonCliente();
            //ElModeloCliente.ElCliente = item;
            //ElModeloCliente.ElCliente.Sla = SLA;
            //ElModeloCliente.SLACliente = SLA;
            ELJsonAEnviar.Add(ElModeloCliente);


            return Json(ELJsonAEnviar, JsonRequestBehavior.AllowGet);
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
        public JsonResult ObtenerSLA_Calculado(DateTime FechaInicial, DateTime FechaFinal)
        {

            String SLA = "";

            DateTime FECHAINI = DateTime.Parse(Convert.ToDateTime(FechaInicial).ToString("MM/dd/yyyy HH:mm:ss"));
            DateTime FECHAFIN = DateTime.Parse(Convert.ToDateTime(FechaFinal).ToString("MM/dd/yyyy HH:mm:ss"));

            TimeSpan result = FECHAFIN.Subtract(FECHAINI);
            SLA = result.TotalHours.ToString();


            return Json(SLA, JsonRequestBehavior.AllowGet);
        }

        public String ObtenerSLA_Solicitudes(DateTime FechaInicial, DateTime FechaFinal)
        {

            String SLA = "";

            DateTime FECHAINI = DateTime.Parse(Convert.ToDateTime(FechaInicial).ToString("dd/MM/yyyy HH:mm:ss"));
            DateTime FECHAFIN = DateTime.Parse(Convert.ToDateTime(FechaFinal).ToString("dd/MM/yyyy HH:mm:ss"));

            TimeSpan result = FECHAINI.Subtract(FECHAFIN);
            Double hours = Math.Round(result.TotalHours);

            SLA = hours.ToString();

            return SLA;
        }


        public ActionResult Nuevo_AgregarTiquete(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            //Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            //Boolean CondicionDeAutorizacionMesaDeServicio = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 1);
            //Boolean AutorizacionTecnicoEnGuardia = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 12);

            //if (CondicionDeAutorizacionMesaDeServicio == true || AutorizacionTecnicoEnGuardia == true)
            //{
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeEquipos CoordinadorDeEquipos = new LogicaDeNegocios.CoordinadorDeEquipos();
            LogicaDeNegocios.CoordinadorDeZonas CoordinadorDeZonas = new LogicaDeNegocios.CoordinadorDeZonas();
            LogicaDeNegocios.CoordinadorDeInventarioEquipos CoordinadorEquipos = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();

            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();

            String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
            Session["COMPANIA"] = Compania;
            if (Compania == "FSE")
            {
                var miListaDeSucursales = CoordinadorDeZonas.ObtenerSucursalesFSE();
                SelectList miListaDeSucursalesView = new SelectList(miListaDeSucursales, "SitioDeAtencion", "SitioDeAtencion");
                ViewBag.miListaDeSucursalesView = miListaDeSucursalesView;
            }
            //////////////////////////////////////////////////
            var miListaDePrioridades = CoordinadorDeEstados.ObtenerEstadosDePrioridad();
            SelectList miListaDePrioridadesView = new SelectList(miListaDePrioridades, "Valor", "Nombre");
            ViewBag.miListaDePrioridadesView = miListaDePrioridadesView;
            ///////////////////////////////////////////////// 
            var miListaDeCanales = CoordinadorDeEstados.ObtenerEstadosDeCanal();
            SelectList miListaDeCanalesView = new SelectList(miListaDeCanales, "Nombre", "Nombre");
            ViewBag.miListaDeCanalesView = miListaDeCanalesView;
            ////////////////////////////////////////////////
            var miListaDeTipoDeServicio = CoordinadorDeEstados.ObtenerEstadosDeTipoServicio();
            SelectList miListaDeTipoDeServicioView = new SelectList(miListaDeTipoDeServicio, "Nombre", "Nombre");
            ViewBag.miListaDeTipoDeServicioView = miListaDeTipoDeServicioView;
            ////////////////////////////////////////////////
            var miListaDeTipoDePeticion = CoordinadorDeEstados.ObtenerEstadosTipoDePeticion();
            SelectList miListaDeTipoDePeticionView = new SelectList(miListaDeTipoDePeticion, "Nombre", "Nombre");
            ViewBag.miListaDeTipoDePeticionView = miListaDeTipoDePeticionView;
            ////////////////////////////////////////////////
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
            var miListaDeDepartamentos = ElCoordinadorDeColas.ObtenerColas();
            SelectList miListaDeDepartamentosView = new SelectList(miListaDeDepartamentos, "Id", "Nombre");
            ViewBag.miListaDeDepartamentosView = miListaDeDepartamentosView;
            ////////////////////////////////////////////////////////
            //////////////////////////////////////////////// Lista Para rellenar zonas de hospitales
            var miListaDeLugaresDeAtencion = CoordinadorDeZonas.ObtenerLugarDeAtencion(1);
            SelectList miListaDeLugaresView = new SelectList(miListaDeLugaresDeAtencion, "Id", "SitioDeAtencion");
            ViewBag.miListaDeLugaresDeAtencion = miListaDeLugaresView;

            //////////////////////////////////////////////// Lista Para rellenar zonas de ebais
            var miListaDeLugaresDeAtencionE = CoordinadorDeZonas.ObtenerLugarDeAtencion(2);
            SelectList miListaDeLugaresEView = new SelectList(miListaDeLugaresDeAtencionE, "Id", "SitioDeAtencion");
            ViewBag.miListaDeLugaresDeAtencionE = miListaDeLugaresEView;

            var miListaEstados = ElCoordinadorDeEstados.ObtenerEstadosCasosCCSS();
            SelectList miListaEstadosView = new SelectList(miListaEstados, "VALOR", "NOMBRE");
            ViewBag.miListaEstados = miListaEstadosView;

            var miListaEstadosTIPOS = ElCoordinadorDeEstados.ObtenerEstadosTIPOSCCSS();
            SelectList miListaEstadosTIPOSView = new SelectList(miListaEstadosTIPOS, "VALOR", "NOMBRE");
            ViewBag.miListaEstadosTIPOS = miListaEstadosTIPOSView;


            //////////////////////////////////////////////// Lista Para rellenar Serie,Activo y Nombre
            var miListaDeSeries = CoordinadorEquipos.ObtenerListadeSeries();
            SelectList miListaDeSeriesView = new SelectList(miListaDeSeries, "SERIE", "SERIE");
            ViewBag.miListaDeSeries = miListaDeSeriesView;

            var miListaDeActivos = CoordinadorEquipos.ObtenerListasParaInventario();
            SelectList miListaDeActivosView = new SelectList(miListaDeActivos, "ACTIVO", "ACTIVO");
            ViewBag.miListaDeActivos = miListaDeActivosView;

            var miListaDeNombre = CoordinadorEquipos.ObtenerListasParaInventario();
            SelectList miListaDeNombreView = new SelectList(miListaDeNombre, "NOMBRE", "NOMBRE");
            ViewBag.miListaDeNombre = miListaDeNombreView;

            //TIPOS

            var miListaDeTipos = CoordinadorEquipos.ObtenerTipos();
            SelectList miListaDeTiposView = new SelectList(miListaDeTipos, "NombreTipo", "NombreTipo");
            ViewBag.miListaDeTiposEquipos = miListaDeTiposView;

            ////FAMILIAS
            //var miListaDeFamilias = CoordinadorEquipos.ObtenerFamilias();
            //SelectList miListaDeFamiliaView = new SelectList(miListaDeFamilias, "Nombre", "Nombre");
            //ViewBag.miListaDeFamilias = miListaDeFamiliaView;

            ////MARCAS
            //var miListaDeMarcas = CoordinadorEquipos.ObtenerMarcas();
            //SelectList miListaDeMarcasView = new SelectList(miListaDeMarcas, "NombreMarca", "NombreMarca");
            //ViewBag.miListaDeMarcas = miListaDeMarcasView;

            ////MODELOS
            //var miListaDeModelos = CoordinadorEquipos.ObtenerTodosLosModelos();
            //SelectList miListaDeModelosView = new SelectList(miListaDeModelos, "NombreModelo", "NombreModelo");
            //ViewBag.miListaDeModelos = miListaDeModelosView;


            //////////////////////////////////////////////// Listas para llenar equipos
            ///
            /*
            List<ProyectoMesaDeServicioV2.Models.Marca> LaListaDeMarcas = CoordinadorDeEquipos.ObtenerMarcas(); 
            SelectList miListaDeMarcas = new SelectList(LaListaDeMarcas, "Nombre", "Nombre");
            ViewBag.miListaDeMarcas = miListaDeMarcas;
            ////////////////////////////////////////////////;
            ///

            List<ProyectoMesaDeServicioV2.Models.Modelo> LaListaDeModelos = CoordinadorDeEquipos.ObtenerModelos();
            SelectList miListaDeModelos = new SelectList(LaListaDeModelos, "Nombre", "Nombre");
            ViewBag.miListaDeModelos = miListaDeModelos;
            ////////////////////////////////////////////////
            ///

            List<ProyectoMesaDeServicioV2.Models.Familia> LaListaDeFamilia = CoordinadorDeEquipos.ObtenerFamilias();
            SelectList miListaDeFamilias = new SelectList(LaListaDeFamilia, "Nombre", "Nombre");
            ViewBag.miListaDeFamilias = miListaDeFamilias;
            */
            return View();
            //}
            //else
            //{

            //    return RedirectToAction("NoAutenticado", "Home");

            //}
        }
        public ActionResult MantenimientosPreventivos(String resultado)
        {

            //result = null;
            if (resultado == "Fallo Tipo de Excel")
            {
                ViewBag.Error = "Error al subir el excel, el formato de Excel es incorrecto,por favor verifique";
            }
            else if (resultado == "Fallo Operacion")
            {
                ViewBag.Fallo = "Error al cargar la información,comunicarse con el administrador";
            }
            else if (resultado == "Exito")
            {
                ViewBag.Message = "El archivo ha sido cargado correctamente";
            }else if (resultado != "")
            {
                ViewBag.Error = resultado;
            }
                
           
                
            

            return View();
        }

        [HttpPost]
        public JsonResult Eliminar_Observacion(int IdObservacion, String Usuario)
        {
            LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();

            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();

            String Resultado = ElCoordinadorDeObservaciones.EliminarObservacion(IdObservacion);
            int NumTiquete = ElCoordinadorDeObservaciones.ObtenerTiquetexOservacion(IdObservacion);

            ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);

            bool Result = false;
            if (Resultado.Equals("Se ha eliminado con éxito."))
            {
                Result = true;

                if (NumTiquete != 0)
                {

                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                    ElHistorial.IdIObjeto = NumTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.ID;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                    ElHistorial.ValorActual = "Borra una observación";
                    ElHistorial.ValorAnterior = "Borra una observación";
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);

                }
            }
            else
            {
                Result = false;

            }

            return Json(Result, JsonRequestBehavior.AllowGet);

        }
      

        [HttpPost]
        public ActionResult UploadExcelTiquetesAutomaticos(HttpPostedFileBase FileUpload)
        {
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();

            ProyectoMesaDeServicioV2.Models.Tiquete _Tiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();


            String resultado;

            bool result = ElCoordinadorDeTiquetes.EliminarTiquetes(); 

            if (result)
            {
                ViewBag.Resultado = "No se eliminaron los tiquetes";
            }
            try
            {

          
            List<string> data = new List<string>();
                if (FileUpload != null)
                {
                    // tdata.ExecuteCommand("truncate table OtherCompanyAssets");  
                    if (FileUpload.ContentType == "application/vnd.ms-excel" || FileUpload.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                    {


                        string filename = FileUpload.FileName;
                        string targetpath = System.Configuration.ConfigurationManager.AppSettings["RUTA"].ToString() +  "/DOCS_MANT_PREVENTIVOS/";
                        if (!Directory.Exists(targetpath))
                        {
                            Directory.CreateDirectory(targetpath);
                        }

                        FileUpload.SaveAs(targetpath + filename);
                        string pathToExcelFile = targetpath + filename;


                        var connectionString = "";


                        if (filename.EndsWith(".xls"))
                        {
                            connectionString = string.Format("Provider=Microsoft.Jet.OLEDB.4.0; data source={0}; Extended Properties=Excel 8.0;", pathToExcelFile);
                        }
                        else if (filename.EndsWith(".xlsx"))
                        {
                            connectionString = string.Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1\";", pathToExcelFile);
                        }

                        XLWorkbook ArchivoExcel = new XLWorkbook(pathToExcelFile);//ruta del libro excel
                        var HojaExcel = ArchivoExcel.Worksheet(1);//hojas del libro        

                        foreach (IXLRow fila in HojaExcel.Rows())//recorrer las filas
                        {
                            String Linea_Conectividad = fila.Cell(1).GetValue<String>();
                            if (Linea_Conectividad != "LineaConectividad" )/* && Linea_Conectividad != ""*/
                            {
                                if ( Linea_Conectividad !="")
                                {
                                    if (!ElCoordinadorDeTiquetes.ExisteLineaConectividad(Linea_Conectividad))
                                    {
                                        resultado = "La Línea de Conectividad #: " + Linea_Conectividad + " no está registrada.";
                                        return RedirectToAction("MantenimientosPreventivos", new { resultado });
                                    }
                                  
                                }
                                else
                                {
                                    Workbook workbook = new Workbook(pathToExcelFile);


                                    // Iterar sobre las hojas de trabajo.
                                    foreach (Worksheet sheet in workbook.Worksheets)
                                    {
                                        // Elimine las filas en blanco de la hoja de cálculo.
                                        sheet.Cells.DeleteBlankRows();
                                    }

                                    // Guarde el archivo de Excel.
                                    workbook.Save(pathToExcelFile);

                                }
                               

                            } 

                           
                        }

                    


                        DataTable dt = new DataTable();
                        connectionString = string.Format(connectionString, pathToExcelFile);

                        using (OleDbConnection connExcel = new OleDbConnection(connectionString))
                        {
                            using (OleDbCommand cmdExcel = new OleDbCommand())
                            {
                                using (OleDbDataAdapter odaExcel = new OleDbDataAdapter())
                                {
                                    cmdExcel.Connection = connExcel;
                                    
                                    //Get the name of First Sheet.
                                    connExcel.Open();
                                    DataTable dtExcelSchema;
                                    dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                                    string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                                   // string sheetName = "Sheet1";
                                    connExcel.Close();

                                    //Read Data from First Sheet.
                                    connExcel.Open();
                                    cmdExcel.CommandText = "SELECT * From [Hoja1$]";
                                    odaExcel.SelectCommand = cmdExcel;
                                    odaExcel.Fill(dt);
                                    connExcel.Close();
                                }
                            }
                        }

                        //your database connection string

                        //connectionString = @"Server=Provider=SQLNCLI11;Data Source=tcp:10.254.2.31,7522; Initial Catalog=FDB_HELPDESK;User ID=testing;password=Desa2022$;Connection Timeout=60;";
                        //connectionString = @"Server=Provider=SQLNCLI11;Data Source=tcp:sgs-database.font.co.cr,6247; Initial Catalog=FDB_HELPDESK;User ID=LocacionExterna;password=HelpDesk123;";
                       connectionString = ConfigurationManager.ConnectionStrings["ReporteConnection"].ConnectionString;

                        using (SqlConnection con = new SqlConnection(connectionString))
                        {                            
                            
                            using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(connectionString, SqlBulkCopyOptions.FireTriggers))
                            {
                                //Set the database table name.
                                sqlBulkCopy.DestinationTableName = "dbo.CARGA_DATOS_TIQUETES_PREV";

                                // Map the Excel columns with that of the database table, this is optional but good if you do
                                // 
                                sqlBulkCopy.ColumnMappings.Add("LineaConectividad", "LINEA_CONECTIVIDAD");
                                sqlBulkCopy.ColumnMappings.Add("FechaLimite", "FECHA_LIMITE");
                                sqlBulkCopy.ColumnMappings.Add("Título", "TITULO");

                                con.Open();
                                sqlBulkCopy.WriteToServer(dt);
                                con.Close();
                            }

                        }
                        //deleting excel file from folder  
                        if ((System.IO.File.Exists(pathToExcelFile)))
                        {
                            System.IO.File.Delete(pathToExcelFile);
                        }

                        //return Json(new
                        //{
                        //    redirectUrl = Url.Action("PDF", "Reportes"),

                        //    JsonRequestBehavior.AllowGet
                        //});
                        resultado = "Exito";
 
                        return RedirectToAction("MantenimientosPreventivos", new { resultado });

                    }
                
                else
                {
                    resultado = "Fallo Tipo de Excel";

                    return RedirectToAction("MantenimientosPreventivos", new { resultado });
                }
            }

            else
            {
                resultado = "Fallo Operacion";
                return RedirectToAction("MantenimientosPreventivos", resultado);

            }
            }
            catch (Exception e )
            {
                return RedirectToAction("Error", "Main");
            }
        }


    }
}
