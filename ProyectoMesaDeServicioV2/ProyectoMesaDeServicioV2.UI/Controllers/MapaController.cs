using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class MapaController : Controller
    {
        // GET: Mapa
        public ActionResult VerMapa()
        {
            LogicaDeNegocios.CoordinadorDeUbicaciones ElCoordinadorDeUbicaciones = new LogicaDeNegocios.CoordinadorDeUbicaciones();
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            ///////////////////////////////////////////////////////
            var miListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTiquetesParaMapa();
            SelectList miListaDeTiquetesView = new SelectList(miListaDeTiquetes, "Id", "Id");
            ViewBag.miListaDeTiquetesView = miListaDeTiquetesView;
            ///////////////////////////////////////////////////////

            return View();
        }

        public JsonResult ObtenerUbicaciones(int NumeroDeTiquete)
        {
            LogicaDeNegocios.CoordinadorDeUbicaciones ElCoordinadorDeUbicaciones = new LogicaDeNegocios.CoordinadorDeUbicaciones();
            Models.ModeloRuta LaRuta = new Models.ModeloRuta();
            List<ProyectoMesaDeServicioV2.Models.Ubicacion> LaListaDeUbicaciones = new List<ProyectoMesaDeServicioV2.Models.Ubicacion>();
            List<Models.WayPoints> WayPoints = new List<Models.WayPoints>();
            LaListaDeUbicaciones = ElCoordinadorDeUbicaciones.ObtenerRutaDelTecnico(NumeroDeTiquete);
            int contador = 0;
            foreach (var item in LaListaDeUbicaciones)
            {

                int Final = LaListaDeUbicaciones.Count()-1;
         
                if (contador == 0)
                {
                    Models.WayPoints Location = new Models.WayPoints();
                    Location.lat = item.Latitud;
                    Location.lng = item.Longitud;
                    Location.name = "Inicio";
                    WayPoints.Add(Location);
                    contador++;
                } else if (contador == Final)
                {
                    Models.WayPoints Location = new Models.WayPoints();
                    Location.lat = item.Latitud;
                    Location.lng = item.Longitud;
                    Location.name = "Fin";
                    WayPoints.Add(Location);

                }
                else
                {
                    Models.WayPoints Location = new Models.WayPoints();
                    Location.lat = item.Latitud;
                    Location.lng = item.Longitud;
                    Location.name = "Medio";
                    WayPoints.Add(Location);
                    contador++;
                }
            }
            LaRuta.WayPoints = WayPoints;
            return Json(LaRuta, JsonRequestBehavior.AllowGet);

        }

        ////////////////////////////////////////////////
        public ActionResult VerMapaDeTodasLasUbicaciones()
        {
            LogicaDeNegocios.CoordinadorDeUbicaciones ElCoordinadorDeUbicaciones = new LogicaDeNegocios.CoordinadorDeUbicaciones();

            ///////////////////////////////////////////////////////
            var miListaDeDispositivos = ElCoordinadorDeUbicaciones.ObtenerListaDeDispositivos();
            SelectList miListaDeDispositivosView = new SelectList(miListaDeDispositivos, "IdDispositivo", "IdDispositivo");
            ViewBag.miListaDeDispositivosView = miListaDeDispositivosView;
            ///////////////////////////////////////////////////////

            return View();
        }

        public JsonResult ObtenerListaDeUbicaciones(string idDispositivo)
        {
            LogicaDeNegocios.CoordinadorDeUbicaciones ElCoordinadorDeUbicaciones = new LogicaDeNegocios.CoordinadorDeUbicaciones();
            List<ProyectoMesaDeServicioV2.Models.Ubicacion> LaListaDeUbicaciones = new List<ProyectoMesaDeServicioV2.Models.Ubicacion>();
            // List<ProyectoMesaDeServicioV2.Models.Ubicacion> LaListaDeUbicaciones = new List<ProyectoMesaDeServicioV2.Models.Ubicacion>();


            // LaUbicacion = ElCoordinadorDeUbicaciones.ObtenerUbicacionTecnico(idDispositivo);


            LaListaDeUbicaciones = ElCoordinadorDeUbicaciones.ObtenerListaDeUbicacionesPorDispositivo(idDispositivo);

            return Json(LaListaDeUbicaciones, JsonRequestBehavior.AllowGet);

        }



    }
}
