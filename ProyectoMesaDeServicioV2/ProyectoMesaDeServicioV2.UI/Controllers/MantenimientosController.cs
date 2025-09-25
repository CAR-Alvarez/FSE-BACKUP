using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class MantenimientosController : Controller
    {

        public ActionResult Mantenimientos(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            String CorreoElectronico = Usuario.IDUSER.ToString();

            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacionAdministrativa = LaAutorizacion.EstaAutorizado(CorreoElectronico, 1);
            Boolean AutorizacionMesa = LaAutorizacion.EstaAutorizado(CorreoElectronico, 4);
            if (CondicionDeAutorizacionAdministrativa == true || AutorizacionMesa == true)
            {
                return View();

            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");
            }
        }
    }

}
