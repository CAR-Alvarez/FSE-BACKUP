using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class MainController : Controller
    {
        // GET: Main
        [AllowAnonymous]
        public ActionResult Index(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {

            String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
            Session["COMPANIA"] = Compania;

            if (Usuario.IDUSER != null || Usuario.IDUSER != "")
            {
                RedirectToRoute("MapaDelSitio" , Usuario);
            }
            else
            {
                FormsAuthentication.SignOut();
                return View();
            }
            FormsAuthentication.SignOut();
            return View();
        }

        public ActionResult MapaDelSitio(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario) {
            if (Usuario.IDUSER == null || Usuario.IDUSER == "")
            {
                RedirectToRoute("Index", "Main");
            }
            else
            {
                
                Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
                Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 2);
                if (CondicionDeAutorizacionJefeTecnico) {
                    ViewBag.Rol= "2";
                }
                else
                {
                    ViewBag.Rol = "1";
                }

                
                String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
                Session["COMPANIA"] = Compania;

                View("",Usuario);
            }
            return View();
        }
        [AllowAnonymous]
        public ActionResult NoAutenticado()
        {
            return View();
        }
        [AllowAnonymous]
        public ActionResult Error()
        {
            return View();
        }
        
        [AllowAnonymous]
        public ActionResult SesionCaducada()
        {
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SignOut();
            return View("SesionCaducada");
        }

    }
}
