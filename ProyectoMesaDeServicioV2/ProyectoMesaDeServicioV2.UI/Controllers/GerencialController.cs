using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class GerencialController : Controller
    {
        public ActionResult TiquetesPendientes(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {

            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacionAdministrativa = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 11);

            if (CondicionDeAutorizacionAdministrativa == true)
            {
                
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
                var miLista = ElCoordinadorDeColas.ObtenerColas();
                SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
                ViewBag.miLista = miListaDeNombres;

                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);

                DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
                List<ProyectoMesaDeServicioV2.Models.Cola> LaListaDeColas = ElCoordinadorDeColas.ObtenerColasPorCentroDeCostos(ElUsuario.CentroDeCostos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTiquetesPendientesPorCola(LaListaDeColas);
                List<Models.ModeloTiqueteAsignacion> LaListaConElModeloAMostrar = new List<ModeloTiqueteAsignacion>();

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiqueteAsignacion ElModeloDeTiquete = new ModeloTiqueteAsignacion();
                    ElModeloDeTiquete.Id = itemTiquete.Id;
                    ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.FechaDeRegistro = itemTiquete.FechaRegistro;
                    ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa;
                    ElModeloDeTiquete.Titulo = itemTiquete.Titulo;
                    ElModeloDeTiquete.Cola = ElCoordinadorDeColas.ObtenerNombreDeCola(itemTiquete.IdCola);
                    ElModeloDeTiquete.Estado = "PENDIENTE";
                    ElModeloDeTiquete.Prioridad = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                    ElModeloDeTiquete.FechaActual = FechaActual;
                    ElModeloDeTiquete.FechaEstimada = itemTiquete.FechaEstimada;
                    if (itemTiquete.CanalDeRecepcion == "WEB")
                    {
                        ElModeloDeTiquete.TipoDeServicio = "ÁREA DE COMERCIAL";
                    } else {
                        ElModeloDeTiquete.TipoDeServicio = "INCIDENTE";
                    }
                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }
                return View(LaListaConElModeloAMostrar);


            } else
            {
                return RedirectToAction("NoAutenticado", "Main");
            }

        }
        public ActionResult ObtenerTiquetesTerminados(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {

            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacionAdministrativa = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 11);

            if (CondicionDeAutorizacionAdministrativa == true)
            {
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
                var miLista = ElCoordinadorDeColas.ObtenerColas();
                SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
                ViewBag.miLista = miListaDeNombres;

                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);

                DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
                List<ProyectoMesaDeServicioV2.Models.Cola> LaListaDeColas = ElCoordinadorDeColas.ObtenerColasPorCentroDeCostos(ElUsuario.CentroDeCostos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTiquetesTerminadosPorCola(LaListaDeColas);
                List<Models.ModeloTiqueteAsignacion> LaListaConElModeloAMostrar = new List<ModeloTiqueteAsignacion>();

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiqueteAsignacion ElModeloDeTiquete = new ModeloTiqueteAsignacion();
                    ElModeloDeTiquete.Id = itemTiquete.Id;
                    ElModeloDeTiquete.NumeroDeCaso = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.NumeroDeContrato = itemTiquete.NumeroDeContrato;
                    ElModeloDeTiquete.FechaDeRegistro = itemTiquete.FechaRegistro;
                    ElModeloDeTiquete.NombreDeEmpresa = itemTiquete.NombreDeEmpresa;
                    ElModeloDeTiquete.Titulo = itemTiquete.Titulo;
                    ElModeloDeTiquete.Cola = ElCoordinadorDeColas.ObtenerNombreDeCola(itemTiquete.IdCola);
                    ElModeloDeTiquete.Estado = "TERMINADA";
                    ElModeloDeTiquete.Prioridad = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                    ElModeloDeTiquete.DescripcionDeEquipo = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.ModeloDeEquipo = itemTiquete.Modelo;
                    ElModeloDeTiquete.FechaActual = FechaActual;
                    ElModeloDeTiquete.FechaEstimada = itemTiquete.FechaEstimada;
                    if (itemTiquete.CanalDeRecepcion == "WEB")
                    {
                        ElModeloDeTiquete.TipoDeServicio = "ÁREA DE COMERCIAL";
                    }
                    else
                    {
                        ElModeloDeTiquete.TipoDeServicio = "INCIDENTE";
                    }
                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }
                return View(LaListaConElModeloAMostrar);


            }
            else
            {
                return RedirectToAction("NoAutenticado", "Main");
            }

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

            return View(ElTiquete);
        }
    }
}
