using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class PortalCCSSController : Controller
    {
        [AllowAnonymous]
        public ActionResult Index()
        {

            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeEquipos CoordinadorDeEquipos = new LogicaDeNegocios.CoordinadorDeEquipos();
            LogicaDeNegocios.CoordinadorDeZonas CoordinadorDeZonas = new LogicaDeNegocios.CoordinadorDeZonas();
            LogicaDeNegocios.CoordinadorDeInventarioEquipos CoordinadorEquipos = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();



            //////////////////////////////////////////////// Lista Para rellenar Serie,Activo y Nombre
            var miListaEstados = ElCoordinadorDeEstados.ObtenerEstadosCasosCCSS();
            SelectList miListaEstadosView = new SelectList(miListaEstados, "VALOR", "NOMBRE");
            ViewBag.miListaEstados = miListaEstadosView;

            var miListaEstadosTIPOS = ElCoordinadorDeEstados.ObtenerEstadosTIPOSCCSS();
            SelectList miListaEstadosTIPOSView = new SelectList(miListaEstadosTIPOS, "VALOR", "NOMBRE");
            ViewBag.miListaEstadosTIPOS = miListaEstadosTIPOSView;

            var miListaDeLugaresDeAtencion = CoordinadorDeZonas.ObtenerLugarDeAtencion(1);
            SelectList miListaDeLugaresView = new SelectList(miListaDeLugaresDeAtencion, "Id", "SitioDeAtencion");
            ViewBag.miListaDeLugaresDeAtencion = miListaDeLugaresView;

            //////////////////////////////////////////////// Lista Para rellenar zonas de ebais
            var miListaDeLugaresDeAtencionE = CoordinadorDeZonas.ObtenerLugarDeAtencion(2);
            SelectList miListaDeLugaresEView = new SelectList(miListaDeLugaresDeAtencionE, "Id", "SitioDeAtencion");
            ViewBag.miListaDeLugaresDeAtencionE = miListaDeLugaresEView;


            var miListaDeTipos = CoordinadorEquipos.ObtenerTipos();
            SelectList miListaDeTiposView = new SelectList(miListaDeTipos, "NombreTipo", "NombreTipo");
            ViewBag.miListaDeTiposEquipos = miListaDeTiposView;


            //FAMILIAS
            var miListaDeFamilias = CoordinadorEquipos.ObtenerFamilias();
            SelectList miListaDeFamiliaView = new SelectList(miListaDeFamilias, "Nombre", "Nombre");
            ViewBag.miListaDeFamilias = miListaDeFamiliaView;

            ////MARCAS
            //var miListaDeMarcas = CoordinadorEquipos.ObtenerMarcas();
            //SelectList miListaDeMarcasView = new SelectList(miListaDeMarcas, "NombreMarca", "NombreMarca");
            //ViewBag.miListaDeMarcas = miListaDeMarcasView;

            //MODELOS
            var miListaDeModelos = CoordinadorEquipos.ObtenerTodosLosModelos();
            SelectList miListaDeModelosView = new SelectList(miListaDeModelos, "NombreModelo", "NombreModelo");
            ViewBag.miListaDeModelos = miListaDeModelosView;

            //////////////////////////////////////////////// Lista Para rellenar Serie,Activo y Nombre
            //var miListaDeSeries = CoordinadorEquipos.ObtenerListadeSeries();
            //SelectList miListaDeSeriesView = new SelectList(miListaDeSeries, "SERIE", "SERIE");
            //ViewBag.miListaDeSeries = miListaDeSeriesView;

            //var miListaDeActivos = CoordinadorEquipos.ObtenerListasParaInventario();
            //SelectList miListaDeActivosView = new SelectList(miListaDeActivos, "ACTIVO", "ACTIVO");
            //ViewBag.miListaDeActivos = miListaDeActivosView;

            return View();
        }
        // GET: PortalCCSS
        [AllowAnonymous]
        public ActionResult PortalClientes()
        {
            return View();
        }
        [AllowAnonymous]
        public ActionResult LogIn()
        {
            return View();
        }
    }
}