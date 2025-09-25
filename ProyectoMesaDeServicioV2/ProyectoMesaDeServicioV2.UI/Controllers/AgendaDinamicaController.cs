using DocumentFormat.OpenXml.ExtendedProperties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class AgendaDinamicaController : Controller
    {
        // GET: AgendaDinamica
        public ActionResult Index()
        {
            String link = System.Configuration.ConfigurationManager.AppSettings["ApiFEAgendaDinamica"];
            Session["Link"] = link;
            return View();
        }
    }
}