using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class CentrosDeCostosController : Controller
    {
        // GET: CentrosDeCostos
        public ActionResult Index()
        {
            return View();
        }

        // GET: CentrosDeCostos/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CentrosDeCostos/Create
        public ActionResult Crear()
        {

            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            var miListaDeEstados = ElCoordinadorDeEstados.ObtenerEstadosDelUsuario();
            SelectList miListaDeEstadosAMostrar = new SelectList(miListaDeEstados, "Valor", "Nombre");
            ViewBag.miListaViewEstados = miListaDeEstadosAMostrar;

            return View();
        }

        // POST: CentrosDeCostos/Create
        [HttpPost]
        public ActionResult Crear(ProyectoMesaDeServicioV2.Models.CentroDeCostos ElNuevoCC)
        {
            try
            {

                LogicaDeNegocios.CoordinadorDeCentroDeCostos ElCoordinadorDeCC = new LogicaDeNegocios.CoordinadorDeCentroDeCostos();
                ElCoordinadorDeCC.AgregarCentroCosto(ElNuevoCC);

                return RedirectToAction("VerTodosLosCentrosDeCostos");


            }
            catch
            {
                return View();
            }
        }

        // GET: CentrosDeCostos/Edit/5
        public ActionResult Editar(int ID)
        {
            LogicaDeNegocios.CoordinadorDeCentroDeCostos ElCoordinadorDeCC = new LogicaDeNegocios.CoordinadorDeCentroDeCostos();
            ProyectoMesaDeServicioV2.Models.CentroDeCostos ElCentroCosto = new ProyectoMesaDeServicioV2.Models.CentroDeCostos();
            ElCentroCosto = ElCoordinadorDeCC.ObtenerCentroCostoPorID(ID);


            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            var miListaDeEstados = ElCoordinadorDeEstados.ObtenerEstadosGenerales();
            SelectList miListaDeEstadosAMostrar = new SelectList(miListaDeEstados, "Valor", "Nombre");
            ViewBag.miListaViewEstados = miListaDeEstadosAMostrar;


            return View(ElCentroCosto);
        }

        // POST: CentrosDeCostos/Edit/5
        [HttpPost]
        public ActionResult Editar(int id, ProyectoMesaDeServicioV2.Models.CentroDeCostos ElCentroDeCostos)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeCentroDeCostos ElCoordinadorDeCentroCostos = new LogicaDeNegocios.CoordinadorDeCentroDeCostos();
                ElCentroDeCostos.ID = id;
                ElCoordinadorDeCentroCostos.ActualizarCentroDeCostos(ElCentroDeCostos);

                return RedirectToAction("VerTodosLosCentrosDeCostos");
            }
            catch
            {
                return View();
            }
        }

        // POST: CentrosDeCostos/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        public ActionResult VerTodosLosCentrosDeCostos()
        {
            LogicaDeNegocios.CoordinadorDeCentroDeCostos ElCoordinadorDeCentrosCostos = new LogicaDeNegocios.CoordinadorDeCentroDeCostos();
            List<ProyectoMesaDeServicioV2.Models.CentroDeCostos> LaListaDeCC = ElCoordinadorDeCentrosCostos.ObtenerCentroDeCostos();
            return View(LaListaDeCC);
        }
        public ActionResult Eliminar(int ID)
        {
            try
            {

                LogicaDeNegocios.CoordinadorDeCentroDeCostos ElCoordinadorDeCentrosDeCostos= new LogicaDeNegocios.CoordinadorDeCentroDeCostos();
                ElCoordinadorDeCentrosDeCostos.EliminarCentroDeCostos(ID);


                return RedirectToAction("VerTodosLosCentrosDeCostos");
            }
            catch
            {
                return View();
            }
        }

    }
}
