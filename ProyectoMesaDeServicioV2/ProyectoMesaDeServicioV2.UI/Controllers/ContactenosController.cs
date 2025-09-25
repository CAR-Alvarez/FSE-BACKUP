using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class ContactenosController : Controller
    {
        // GET: Contactenos
        public ActionResult RegistrosSinAtender(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacionAdministrativa = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 1);
          //  Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(CorreoElectronico, "Jefe Tecnico");

            if (CondicionDeAutorizacionAdministrativa == true)
            {
                LogicaDeNegocios.CoordinadorDeContactenos ElCoordinador = new LogicaDeNegocios.CoordinadorDeContactenos();
                List<ProyectoMesaDeServicioV2.Models.Contactenos> LaListaDeClientes = ElCoordinador.ObtenerListaDeContactenos();
                return View(LaListaDeClientes);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");
            }
        }

        // GET: Contactenos/Details/5
        public ActionResult RegistrosAtendidos(String Email)
        {
                Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
                Boolean CondicionDeAutorizacionAdministrativa = LaAutorizacion.EstaAutorizado(Email,1);
            //   Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(CorreoElectronico, "Jefe Tecnico");

            if (CondicionDeAutorizacionAdministrativa == true)
            {
                LogicaDeNegocios.CoordinadorDeContactenos ElCoordinador = new LogicaDeNegocios.CoordinadorDeContactenos();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
                List<ProyectoMesaDeServicioV2.Models.Contactenos> LaListaDeClientes = ElCoordinador.ObtenerListaDeContactenoAtendidos(FechaActual);
                return View(LaListaDeClientes);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");
            }
        }

        public String AtenderCliente(int id) {

            LogicaDeNegocios.CoordinadorDeContactenos ElCoordinador = new LogicaDeNegocios.CoordinadorDeContactenos();
            ElCoordinador.CambiarEstadoAtendido(id);
            return "1";
        }
       
    }
}
