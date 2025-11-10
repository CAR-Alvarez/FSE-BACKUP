using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class UsuariosController : Controller
    {
        public ActionResult RegistroCorrecto(String NombreDeUsuario)
        {

            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
            ElUsuario.Nombre = NombreDeUsuario;
            return View(ElUsuario);
        }
        public ActionResult Registrar(String CorreoElectronico)
        {

            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, 1);
            //if (CondicionDeAutorizacion == true)
            // {
            LogicaDeNegocios.CoodinadorDeRoles ElCoordinadorDeRoles = new LogicaDeNegocios.CoodinadorDeRoles();
            var miLista = ElCoordinadorDeRoles.ObtenerRoles();
            SelectList miListaDeNombres = new SelectList(miLista, "ID", "NOMBRE");
            ViewBag.miLista = miListaDeNombres;

            /*LogicaDeNegocios.CoordinadorDeCentroDeCostos ElCoordinadorDeCentroDeCostos = new LogicaDeNegocios.CoordinadorDeCentroDeCostos();
            var miListaDeDepartamentos = ElCoordinadorDeCentroDeCostos.ObtenerCentroDeCostos();
            SelectList miListaDeDepartamentosAMostrar = new SelectList(miListaDeDepartamentos, "Identificador", "Identificador");
            ViewBag.miListaViewDepartamentos = miListaDeDepartamentosAMostrar;*/

            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            var miListaDeDepartamentos = ElCoordinadorDeDepartamentos.ObtenerColasMantenimiento();
            SelectList miListaDeDepartamentosAMostrar = new SelectList(miListaDeDepartamentos, "CentroDeCostos", "Nombre");
            ViewBag.miListaViewDepartamentos = miListaDeDepartamentosAMostrar;




            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            var miListaDeEstados = ElCoordinadorDeEstados.ObtenerEstadosDelUsuario();
            SelectList miListaDeEstadosAMostrar = new SelectList(miListaDeEstados, "Valor", "Nombre");
            ViewBag.miListaViewEstados = miListaDeEstadosAMostrar;

            return View();
            // }
            // else
            //{
            //return RedirectToAction("NoAutenticado","Home");

            //}
        }
        [HttpPost]
        public ActionResult Registrar(ProyectoMesaDeServicioV2.Models.Usuarios ElNuevoUsuario)
        {
            try
            {
                if (ElNuevoUsuario.Rol == 3)
                {
                    LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinador = new LogicaDeNegocios.CoordinadorDeUsuarios();
                    LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                    LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                    ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = new ProyectoMesaDeServicioV2.Models.Tecnico();
                    ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();

                    ElNuevoUsuario.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    String NombreDeUsuario = ElNuevoUsuario.Nombre;
                    ElCoordinador.RegistrarUsuario(ElNuevoUsuario);
                    ElUsuario = ElCoordinador.ObtenerUsuario(ElNuevoUsuario.CorreoElectronico);

                  /* ElTecnico.Apellidos = ElUsuario.Apellidos;
                    ElTecnico.Cedula = ElUsuario.Cedula;
                    ElTecnico.CorreoElectronico = ElUsuario.CorreoElectronico;
                    ElTecnico.IdUsuario = ElUsuario.ID;
                    ElTecnico.Nombre = ElUsuario.Nombre;
                    ElTecnico.NombreDelDepartamento = ElUsuario.CentroDeCostos;
                    ElTecnico.NumeroDeEmpleado = ElUsuario.NumeroDeEmpleado;
                    ElTecnico.Telefono = ElUsuario.Telefono;

                    ElCoordinadorDeTecnicos.AgregarTecnico(ElTecnico);*/

                    return RedirectToAction("RegistroCorrecto", new { NombreDeUsuario });
                }
                else
                {

                    LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinador = new LogicaDeNegocios.CoordinadorDeUsuarios();
                    LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                    DateTime LaFechaActual = LaFuncion.ObtenerFechaDelServidor();
                    ElNuevoUsuario.FechaRegistro = LaFechaActual;
                    String NombreDeUsuario = ElNuevoUsuario.Nombre;
                    ElNuevoUsuario.Estado = 1;
                    ElNuevoUsuario.IdUsuario = LaFuncion.ObtenerClaveHashUsuario(ElNuevoUsuario.CorreoElectronico, LaFechaActual.ToString());
                    ElCoordinador.RegistrarUsuario(ElNuevoUsuario);

                    return RedirectToAction("RegistroCorrecto", new { NombreDeUsuario });
                }

            }
            catch
            {
                return View();
            }
        }
        public ActionResult VerTodosLosUsuarios(String CorreoElectronico)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, 1);

            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            List<ProyectoMesaDeServicioV2.Models.Usuarios> LaListaDeUsuarios = ElCoordinadorDeUsuarios.ObtenerTodosLosUsuarios();
            List<Models.ModeloUsuario> LaListaConElModeloAMostrar = new List<ModeloUsuario>();


            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();

            foreach (var itemUsuario in LaListaDeUsuarios)
            {
                Models.ModeloUsuario ElModeloDeUsuario = new Models.ModeloUsuario();
                ElModeloDeUsuario.ID = itemUsuario.ID;
                ElModeloDeUsuario.NumeroDeEmpleado = itemUsuario.NumeroDeEmpleado;
                ElModeloDeUsuario.Cedula = itemUsuario.Cedula;
                ElModeloDeUsuario.Nombre = itemUsuario.Nombre;
                ElModeloDeUsuario.Apellidos = itemUsuario.Apellidos;
                ElModeloDeUsuario.CorreoElectronico = itemUsuario.CorreoElectronico;
                ElModeloDeUsuario.Telefono = itemUsuario.Telefono;
                ElModeloDeUsuario.Estado = ElCoordinadorDeEstados.ObtenerPorEstadosUsuarios(itemUsuario.Estado);
                ElModeloDeUsuario.CorreoElectronico = itemUsuario.CorreoElectronico;

                LaListaConElModeloAMostrar.Add(ElModeloDeUsuario);
            }
            return View(LaListaConElModeloAMostrar);
        }
        public ActionResult VerTodosLosUsuariosMantenimientos(String CorreoElectronico)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(CorreoElectronico, 1);

            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            List<ProyectoMesaDeServicioV2.Models.Usuarios> LaListaDeUsuarios = ElCoordinadorDeUsuarios.ObtenerTodosLosUsuarios();
            List<Models.ModeloUsuario> LaListaConElModeloAMostrar = new List<ModeloUsuario>();


            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();

            foreach (var itemUsuario in LaListaDeUsuarios)
            {
                Models.ModeloUsuario ElModeloDeUsuario = new Models.ModeloUsuario();
                ElModeloDeUsuario.ID = itemUsuario.ID;
                ElModeloDeUsuario.NumeroDeEmpleado = itemUsuario.NumeroDeEmpleado;
                ElModeloDeUsuario.Cedula = itemUsuario.Cedula;
                ElModeloDeUsuario.Nombre = itemUsuario.Nombre;
                ElModeloDeUsuario.Apellidos = itemUsuario.Apellidos;
                ElModeloDeUsuario.CorreoElectronico = itemUsuario.CorreoElectronico;
                ElModeloDeUsuario.Telefono = itemUsuario.Telefono;
                ElModeloDeUsuario.Estado = ElCoordinadorDeEstados.ObtenerPorEstadosUsuarios(itemUsuario.Estado);
                ElModeloDeUsuario.CentroDeCostos = itemUsuario.CentroDeCostos;

                LaListaConElModeloAMostrar.Add(ElModeloDeUsuario);
            }
            return View(LaListaConElModeloAMostrar);
        }
        
        public ActionResult BuscarUsuario(string numeroDeEmpleado)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuarioNumeroEmpleado(numeroDeEmpleado);

                return Json(ElUsuario);

            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        //POST

        public ActionResult BuscarUsuarioCorreo(string correoEmpleado)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuarioCorreo(correoEmpleado);

                return Json(ElUsuario);

            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }

        //public JsonResult BuscarUsuarioCCSS(String Correo)
        //{

        //    LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
        //    //List<ProyectoMesaDeServicioV2.Models.Usuarios> 
        //       var LaListaDeUsuarios = ElCoordinadorDeUsuarios.ObtenerUsuarioCorreoCCSS(Correo);
        //    List<Models.ModeloUsuario> LaListaConElModeloAMostrar = new List<ModeloUsuario>();



        //    foreach (var itemUsuario in LaListaDeUsuarios)
        //    {
        //        Models.ModeloUsuario ElModeloDeUsuario = new Models.ModeloUsuario();
                
          
        
        //        ElModeloDeUsuario.Nombre = itemUsuario.Nombre;
        //        ElModeloDeUsuario.CorreoElectronico = itemUsuario.CorreoElectronico;
        //        ElModeloDeUsuario.Telefono = itemUsuario.Telefono;
         
              

        //        LaListaConElModeloAMostrar.Add(ElModeloDeUsuario);
        //    }
        //    return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);
        //}


        // GET: Tecnicos/Edit/5
        public ActionResult Editar(int id)
        {

            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
            ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuarioPorID(id);

            LogicaDeNegocios.CoodinadorDeRoles ElCoordinadorDeRoles = new LogicaDeNegocios.CoodinadorDeRoles();
            var miLista = ElCoordinadorDeRoles.ObtenerRoles();
            SelectList miListaDeNombres = new SelectList(miLista, "ID", "NOMBRE");
            ViewBag.miLista = miListaDeNombres;

            //**************
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            var miListaDeDepartamentos = ElCoordinadorDeDepartamentos.ObtenerColas();
            SelectList miListaDeDepartamentosAMostrar = new SelectList(miListaDeDepartamentos, "CentroDeCostos", "Nombre");
            ViewBag.miListaViewDepartamentos = miListaDeDepartamentosAMostrar;

            //**************
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            var miListaDeEstados = ElCoordinadorDeEstados.ObtenerEstadosGenerales();
            SelectList miListaDeEstadosAMostrar = new SelectList(miListaDeEstados, "Valor", "Nombre");
            ViewBag.miListaViewEstados = miListaDeEstadosAMostrar;

            return View(ElUsuario);
        }
        //POST
        [HttpPost]
        public ActionResult Editar(int id, ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario)
        {
            try
            {
                // TODO: Add update logic here

                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ElCoordinadorDeUsuarios.ActualizarUsuario(id, ElUsuario);
             
                return RedirectToAction("VerTodosLosUsuariosMantenimientos");
            }
            catch
            {
                return View();
            }
        }
        [HttpPost]
        public ActionResult ActivarInactivarUsuario(int usuario, ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario)
        {
            try
            {
                // TODO: Add update logic here

                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ElCoordinadorDeUsuarios.ActivarInactivarUsuario(usuario, ElUsuario);

                return RedirectToAction("VerTodosLosUsuarios");
            }
            catch
            {
                return View();
            }
        }
        /////////////////////////////////////
        [AllowAnonymous]
        public ActionResult LogIn()
        {
            String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
            Session["COMPANIA"] = Compania;

            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public ActionResult LogIn(Models.LogInUsuario ElUsuario)
        {
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            try
            {
                if (ModelState.IsValid)
                {
                    Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario = new Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS();
                    ProyectoMesaDeServicioV2.Models.Usuarios ElUsuarioLogeado = ElCoordinadorDeUsuarios.ValidarUsuario(ElUsuario.CorreoElectronico, ElUsuario.Clave);
                    
                    String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
                    Session["COMPANIA"] = Compania;

                    if (ElUsuarioLogeado.Rol == 13 || ElUsuarioLogeado.Rol == 8)
                    {
                        FormsAuthentication.SetAuthCookie(ElUsuario.CorreoElectronico, ElUsuario.Recuerdame);
                        Session["Usuario"] = ElUsuario.CorreoElectronico;
                        Usuario.IDUSER = ElUsuario.CorreoElectronico;
                        Session["ROL"] = ElUsuarioLogeado.Rol;
                        return RedirectToAction("Index", "SolicitudesClientes", Usuario);

                    }
                 

                    if (ElUsuarioLogeado.Rol != 0)
                    {
                        FormsAuthentication.SetAuthCookie(ElUsuario.CorreoElectronico, ElUsuario.Recuerdame);
                        Usuario.IDUSER = ElUsuario.CorreoElectronico;
                        Session["Usuario"] = ElUsuario.CorreoElectronico;
                        Session["ROL"] = ElUsuarioLogeado.Rol;
                        return RedirectToAction("MapaDelSitio", "Main", Usuario);

                    }
                    else if (ElUsuarioLogeado.Rol == 0)
                    {
                        ProyectoMesaDeServicioV2.Models.UsuariosExternos ElusuarioExterno = ElCoordinadorDeUsuarios.ValidarUsuarioExterno(ElUsuario.CorreoElectronico, ElUsuario.Clave);
                        if (ElusuarioExterno.Rol == 9)
                        {
                            FormsAuthentication.SetAuthCookie(ElUsuario.CorreoElectronico, ElUsuario.Recuerdame);
                            Usuario.IDUSER = ElUsuario.CorreoElectronico;
                            Session["Usuario"] = ElUsuario.CorreoElectronico;
                            Session["ROL"] = ElUsuarioLogeado.Rol;
                            return RedirectToAction("Index", "PortalWeb", Usuario);
                        }
                        else
                        {
                            ModelState.AddModelError("", "El correo o la clave son incorrectos!\nO no existe el usuario!");
                        }
                    }

                }
                return View(ElUsuario);
            }
            catch (Exception e)
            {
                return View();
            }
        }
        [AllowAnonymous]
        public ActionResult LogOut()
        {
            try
            {

                FormsAuthentication.SignOut();
                return RedirectToAction("Index", "Main");

            }
            catch
            {
                return View();
            }
        }
        public ActionResult CambioDeClave(String Correo)
        {

            Models.CambioDeClave ElUsuario = new Models.CambioDeClave();
            ElUsuario.CorreoElectronico = Correo;
            return View(ElUsuario);
        }
        [HttpPost]
        public ActionResult CambioDeClave(Models.CambioDeClave ElUsuarioModelo)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                if (ModelState.IsValid)
                {
                    ProyectoMesaDeServicioV2.Models.Usuarios ElUsuarioLogeado = ElCoordinadorDeUsuarios.ValidarUsuario(ElUsuarioModelo.CorreoElectronico, ElUsuarioModelo.ClaveAnterior);

                    if (ElUsuarioLogeado.Rol != 0)
                    {

                        if (ElUsuarioModelo.ClaveNueva.Equals(ElUsuarioModelo.ConfirmacionDeClave))
                        {

                            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinador = new LogicaDeNegocios.CoordinadorDeUsuarios();
                            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                            ElUsuario.CorreoElectronico = ElUsuarioModelo.CorreoElectronico;
                            ElUsuario.Clave = ElUsuarioModelo.ClaveNueva;
                            ElCoordinador.CambioClave(ElUsuario);
                            FormsAuthentication.SignOut();
                            return RedirectToAction("CambioDeClaveValidacion", "Usuarios");

                        }
                        else
                        {

                            ModelState.AddModelError("", "Debe coincidir la su nueva clave con la confirmación.");
                        }

                    }
                    else
                    {
                        ModelState.AddModelError("", "Su clave anterior no coincide con la que ingreso.");

                    }

                }
                return View(ElUsuarioModelo);
            }
            catch
            {
                return View(ElUsuarioModelo);
            }
        }
        public ActionResult GestionDeUsuario()
        {

            return View();
        }
        public ActionResult CambioDeClaveValidacion()
        {

            return View();
        }
        public JsonResult ObtenerUsuarioConPatron(String Patron)
        {
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinador = new LogicaDeNegocios.CoordinadorDeUsuarios();
            List<ProyectoMesaDeServicioV2.Models.Usuarios> LaListaDeClientes = new List<ProyectoMesaDeServicioV2.Models.Usuarios>();
            LaListaDeClientes = ElCoordinador.ObtenerUsuarioPorPatron(Patron);
            return Json(LaListaDeClientes, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Eliminar(int ID)
        {
            try
            {

                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuario = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ElCoordinadorDeUsuario.EliminarUsuario(ID);


                return RedirectToAction("VerTodosLosUsuariosMantenimientos");
            }
            catch
            {
                return View();
            }
        }
        //+++++++++++++++++++++
        [AllowAnonymous]
        public ActionResult LogInClientes()
        {
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public ActionResult LogInClientes(Models.LogInUsuario ElUsuario)
        {
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            try
            {
                if (ModelState.IsValid)
                {
                    Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario = new Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS();
                    ProyectoMesaDeServicioV2.Models.Usuarios ElUsuarioLogeado = ElCoordinadorDeUsuarios.ValidarUsuario(ElUsuario.CorreoElectronico, ElUsuario.Clave);
                    int UsuarioRolCliente = ElCoordinadorDeUsuarios.UsuarioRolCliente(ElUsuarioLogeado.ID);
                    if (ElUsuarioLogeado.Rol == 13 || ElUsuarioLogeado.Rol == 8 || UsuarioRolCliente == 8 || UsuarioRolCliente == 13 || UsuarioRolCliente == 14)
                    {
                        FormsAuthentication.SetAuthCookie(ElUsuario.CorreoElectronico, ElUsuario.Recuerdame);
                        Usuario.IDUSER = ElUsuario.CorreoElectronico;
                        if (ElUsuarioLogeado.Rol == 13 || ElUsuarioLogeado.Rol == 8)
                        {
                            Session["Usuario"] = ElUsuario.CorreoElectronico;
                            Session["ROL"] = ElUsuarioLogeado.Rol;
                        }
                        //else if (UsuarioRolCliente == 14)
                        //{
                        //    Session["ROL"] = UsuarioRolCliente;
                        //    return RedirectToAction("Index", "SolicitudesExternas", Usuario);
                        //}
                        else
                        {
                            Session["ROL"] = UsuarioRolCliente;
                        }
                        
                        return RedirectToAction("Index", "SolicitudesClientes", Usuario);

                    }

                }
                return View(ElUsuario);
            }
            catch
            {
                return View();
            }
        }
    }
}
