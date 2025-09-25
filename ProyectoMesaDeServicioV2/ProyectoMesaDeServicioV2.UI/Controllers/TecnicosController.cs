using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services;
//using CrystalDecisions.Shared;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class TecnicosController : Controller
    {
        // GET: Tecnicos
        public ActionResult VerTodosLosTecnicos(String CorreoElectronico)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacionAdministrativa = LaAutorizacion.EstaAutorizado(CorreoElectronico, 1);
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(CorreoElectronico, 2);

            if (CondicionDeAutorizacionAdministrativa == true || CondicionDeAutorizacionJefeTecnico == true)
            {
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeNegocios = new LogicaDeNegocios.CoordinadorDeTecnicos();
            List<ProyectoMesaDeServicioV2.Models.Tecnico> LaListaDeTecnicos = ElCoordinadorDeNegocios.ObtenerTodosLosTecnicos();
            return View(LaListaDeTecnicos);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Home");
            }
        }
        public ActionResult VerTodosLosTecnicosMantenimiento(String CorreoElectronico)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacionAdministrativa = LaAutorizacion.EstaAutorizado(CorreoElectronico, 1);
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(CorreoElectronico, 2);

            //if (CondicionDeAutorizacionAdministrativa == true || CondicionDeAutorizacionJefeTecnico == true)
            //{
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeNegocios = new LogicaDeNegocios.CoordinadorDeTecnicos();
                List<ProyectoMesaDeServicioV2.Models.Tecnico> LaListaDeTecnicos = ElCoordinadorDeNegocios.ObtenerTodosLosTecnicos();
                return View(LaListaDeTecnicos);
           // }
            //else
            //{
              //  return RedirectToAction("NoAutenticado", "Home");
            //}
        }
        [WebMethod]
        public JsonResult ConsultarUsuarioTecnico(String NumeroDeEmpleado)
        {

            ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeTecnicos CoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuarioTecnico = new ProyectoMesaDeServicioV2.Models.Usuarios();

            ElUsuarioTecnico = CoordinadorDeTecnicos.ObtenerUsuarioTecnico(NumeroDeEmpleado);

            return Json(ElUsuarioTecnico);
        }

        // GET: Tecnicos/Create
        public ActionResult Crear()
        {
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            var miLista = ElCoordinadorDeDepartamentos.ObtenerColas();
            SelectList miListaDeNombres = new SelectList(miLista, "Nombre", "Nombre");
            ViewBag.miLista = miListaDeNombres;

            LogicaDeNegocios.CoordinadorDeUsuarios CoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            var miListaDeCedulas = CoordinadorDeUsuarios.ObtenerTecnicoSinAsignar();
            SelectList miListaDeNombresAMostrar = new SelectList(miListaDeCedulas, "NumeroDeEmpleado", "NumeroDeEmpleado");
            ViewBag.miListaDeCedulas = miListaDeNombresAMostrar;
            
            return View();
        }

        // POST: Tecnicos/Create
        [HttpPost]
        public ActionResult Crear(ProyectoMesaDeServicioV2.Models.Tecnico ElNuevoTecnico)
        {
            try
            {
                // TODO: Add insert logic here
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();

                ElUsuario.Cedula = ElNuevoTecnico.Cedula;
                ElCoordinadorDeTecnicos.AgregarTecnico(ElNuevoTecnico);
                ElCoordinadorDeUsuarios.CambiarEstadoPorCedula(ElUsuario);
                return RedirectToAction("VerTodosLosTecnicosMantenimiento");
            }
            catch
            {
                return View();
            }
        }

        // GET: Tecnicos/Edit/5
        public ActionResult Editar(int id)
        {

            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = new ProyectoMesaDeServicioV2.Models.Tecnico();
            ElTecnico = ElCoordinadorDeTecnicos.ObtenerTecnico(id);

            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            var miLista = ElCoordinadorDeDepartamentos.ObtenerColas();
            SelectList miListaDeNombres = new SelectList(miLista, "Nombre", "Nombre");
            ViewBag.miLista = miListaDeNombres;

            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            var miListaDeEstados = ElCoordinadorDeEstados.ObtenerEstadosGenerales();
            SelectList miListaDeEstadosAMostrar = new SelectList(miListaDeEstados, "Valor", "Nombre");
            ViewBag.miListaViewEstados = miListaDeEstadosAMostrar;


            return View(ElTecnico);
        }

        // POST: Tecnicos/Edit/5
        [HttpPost]
        public ActionResult Editar(int id, ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico)
        {
            try
            {
                // TODO: Add update logic here

                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                ElTecnico.ID = id;
                ElCoordinadorDeTecnicos.ActualizarTecnico(ElTecnico);

                return RedirectToAction("VerTodosLosTecnicosMantenimiento");
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Eliminar(int id)
        {
            try
            {

                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                ElCoordinadorDeTecnicos.EliminarTecnico(id);

                return RedirectToAction("VerTodosLosTecnicosMantenimiento");
            }
            catch
            {
                return View();
            }
        }
    }
}
