using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class AtencionLocalController : Controller
    {
        // GET: AtencionLocal
        public ActionResult RecepcionDeEquipos()
        {
            return View();
        }
    }
}