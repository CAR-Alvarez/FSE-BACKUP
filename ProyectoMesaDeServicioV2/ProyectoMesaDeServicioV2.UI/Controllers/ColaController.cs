using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class ColaController : Controller
    {
        public ActionResult ObtenerTodasLasColas(String CorreoElectronico)
        {
     
             Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, 1);
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(CorreoElectronico, 0);
            if (CondicionDeAutorizacion == true || CondicionDeAutorizacionJefeTecnico == true)
            {
            LogicaDeNegocios.CoordinadorDeColas ElCoordinador = new LogicaDeNegocios.CoordinadorDeColas();
            List<ProyectoMesaDeServicioV2.Models.Cola> LaListaDeDepartamentos = ElCoordinador.ObtenerColas();
                List<ProyectoMesaDeServicioV2.Models.Cola> LaListaAMostrar = new List<ProyectoMesaDeServicioV2.Models.Cola>();
                foreach (var item in LaListaDeDepartamentos)
                {
                    ProyectoMesaDeServicioV2.Models.Cola LaCola = new ProyectoMesaDeServicioV2.Models.Cola();
                    LaCola.Id = item.Id;
                    LaCola.Nombre = item.Nombre;
                    LaCola.NombreDelResponsable = item.NombreDelResponsable + " " + item.ApellidoDelResponsable;
                    LaCola.CentroDeCostos = item.CentroDeCostos;
                    LaCola.Descripcion = item.Descripcion;
                    LaCola.Estado = item.Estado;
                    LaListaAMostrar.Add(LaCola);
                }
            return View(LaListaAMostrar);

            } else{

                return RedirectToAction("NoAutenticado","Home");

            }
        }


        // GET: Departamentos/Create
        public ActionResult Agregar(String CorreoElectronico)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, 1);
            if (CondicionDeAutorizacion == true)
            {
                return View();

            }
            else
            {

                return RedirectToAction("NoAutenticado", "Home");

            }
        }

        // POST: Departamentos/Create
        [HttpPost]
        public ActionResult Agregar(ProyectoMesaDeServicioV2.Models.Cola LaCola)
        {
            try
            {
                // TODO: Add insert logic here
                LogicaDeNegocios.CoordinadorDeColas ElCoordinador = new LogicaDeNegocios.CoordinadorDeColas();

                ElCoordinador.Agregar(LaCola);
                return RedirectToAction("ObtenerTodasLasColas");
            }
            catch
            {
                return View();
            }
        }

        /////////////////////////////////////////////////////////////////
        ///Servicios///////////////////
        ///

        public ActionResult ObtenerServiciosPorCola(int id, String CorreoElectronico)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, 1);
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(CorreoElectronico, 0);
            if (CondicionDeAutorizacion == true || CondicionDeAutorizacionJefeTecnico == true)
            {
                LogicaDeNegocios.CoordinadorDeServicios ElCoordinadorDeServicios = new LogicaDeNegocios.CoordinadorDeServicios();

                List<ProyectoMesaDeServicioV2.Models.Servicio> LaListaDeServicios = ElCoordinadorDeServicios.ObtenerServicioPorDepartamento(id);
                ViewBag.IdDepartamento = id;
                return View(LaListaDeServicios);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");
            }
        }


        public ActionResult AgregarServicios(int id, String CorreoElectronico)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, 1);
            if (CondicionDeAutorizacion == true)
            {
                ProyectoMesaDeServicioV2.Models.Servicio ElServicio = new ProyectoMesaDeServicioV2.Models.Servicio();
            ElServicio.IdCola = id;
            return View(ElServicio);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");
            }
        }

        // POST: Departamentos/Create
        [HttpPost]
        public ActionResult AgregarServicios(ProyectoMesaDeServicioV2.Models.Servicio ElServicio)
        {
            try
            {
                // TODO: Add insert logic here
                LogicaDeNegocios.CoordinadorDeServicios ElCoordinador = new LogicaDeNegocios.CoordinadorDeServicios();

                ElCoordinador.AgregarServicio(ElServicio);
                return RedirectToAction("ObtenerTodasLasColas");
            }
            catch
            {
                return View();
            }
        }

        public ActionResult ObtenerDetallesDeLaCola(int Id, String CorreoElectronico)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, 1);
            if (CondicionDeAutorizacion == true )
            {
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();

            ProyectoMesaDeServicioV2.Models.Cola LaCola = new ProyectoMesaDeServicioV2.Models.Cola();


            ////////////////////////////////////////////////
            var miListaDeTipoEstadoCola = CoordinadorDeEstados.ObtenerEstadosDeColas();
            SelectList miListaDeTipoDeEstadoColaView = new SelectList(miListaDeTipoEstadoCola, "Valor", "Nombre");
            ViewBag.miListaDeTipoDeEstadoColaView = miListaDeTipoDeEstadoColaView;
            ////////////////////////////////////////////////

            LaCola = ElCoordinadorDeColas.ObtenerDetallesDeCola(Id);


            return View(LaCola);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");
            }
        }

        [HttpPost]
        public ActionResult ObtenerDetallesDeLaCola(ProyectoMesaDeServicioV2.Models.Cola LaCola)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
                
                ElCoordinadorDeColas.EditarDetallesDeCola(LaCola);

                return RedirectToAction("ObtenerTodasLasColas");
            }
            catch (Exception Error)
            {
                return View();
            }
        }

    }
}
