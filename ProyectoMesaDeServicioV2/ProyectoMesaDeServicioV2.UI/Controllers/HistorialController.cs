using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Web;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class HistorialController : Controller
    {
        // GET: Historial
      public ActionResult ObtenerHistorialDeTiquetes(int id, int flujo = 0)
        {
            String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
            Session["COMPANIA"] = Compania;

            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinador = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();

            ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiquete(id);
            String CodigoJDE = ElCoordinadorDeClientes.ObtenerCodigoJDE(ElTiquete.NombreDeEmpresa);

            ViewBag.NombreDeEmpresa = CodigoJDE + " - " + ElTiquete.NombreDeEmpresa;
            ViewBag.Detalle = ElTiquete.Detalle;
            ViewBag.NumeroDeCaso = ElTiquete.NumeroDeCaso;
            ViewBag.TipoDePeticion = ElTiquete.TipoDePeticion;
           
                ViewBag.Nombre = ElTiquete.NombreDelCliente + " " + ElTiquete.ApellidoDelCliente;
                ViewBag.Telefono = ElTiquete.TelefonoEmpresa;
                ViewBag.Correo = ElTiquete.CorreoElectronico;
                ViewBag.Lugar_Atencion = ElTiquete.LugarDeAtencion;
                ViewBag.Modelo = ElTiquete.Modelo;
                ViewBag.Serie = ElTiquete.SerieDeEquipo;
            
        

            if (flujo != 0)
            {
                ViewBag.Flujo = "SI";
            }
            else 
            {
                ViewBag.Flujo = "NO";
            }


            List<ProyectoMesaDeServicioV2.Models.Historial.HistoricoVista> ElHistorialDeTiquetes = ElCoordinador.ObtenerHistorialDeTiqueteFSE(id);
            ViewBag.NumeroTiquete = id;
            return View(ElHistorialDeTiquetes);
        }

    }
}
