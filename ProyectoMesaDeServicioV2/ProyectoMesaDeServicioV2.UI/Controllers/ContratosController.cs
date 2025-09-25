using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class ContratosController : Controller
    {
        public ActionResult ObtenerDetallesDelContrato(int id)
        {
            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            ProyectoMesaDeServicioV2.Models.Cliente ElCliente = new ProyectoMesaDeServicioV2.Models.Cliente();
            ElCliente = ElCoordinadorDeClientes.ObtenerCliente(id);
            return View(ElCliente);
        }
        public ActionResult ObtenerDetallesDelContratoMantenimiento(int id)
        {
            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            ProyectoMesaDeServicioV2.Models.Cliente ElCliente = new ProyectoMesaDeServicioV2.Models.Cliente();
            ElCliente = ElCoordinadorDeClientes.ObtenerCliente(id);
            return View(ElCliente);
        }
        public ActionResult VerTodosLosContratos()
        {
            LogicaDeNegocios.CoordinadorDeContratos ElCoordinadorDeNegocios = new LogicaDeNegocios.CoordinadorDeContratos();
            List<ProyectoMesaDeServicioV2.Models.Contrato> LaListaDeContratos = ElCoordinadorDeNegocios.ObtenerTodosLosContratos();
            return View(LaListaDeContratos);
        }
        public ActionResult VerContratosDelCliente(int id)
        {
            LogicaDeNegocios.CoordinadorDeContratos ElCoordinadorDeContratos = new LogicaDeNegocios.CoordinadorDeContratos();
            LogicaDeNegocios.CoordinadorDeProyectos ElCoordinadorDeProyectos = new LogicaDeNegocios.CoordinadorDeProyectos();
            List<ProyectoMesaDeServicioV2.Models.Contrato> LaListaDeContratos = ElCoordinadorDeContratos.ObtenerContratosDelCliente(id);
            List<Models.ModeloContrato> LaListaDeContratosAMostrar = new List<Models.ModeloContrato>();
          

            foreach (var item in LaListaDeContratos)
            {
                Models.ModeloContrato ElContratoAMostrar = new Models.ModeloContrato();
                ElContratoAMostrar.Id = item.Id;
                ElContratoAMostrar.Numero = item.Numero;
                ElContratoAMostrar.Detalle = item.Detalle;
                ElContratoAMostrar.TiempoDeDuracion = item.TiempoDeDuracion;
                ElContratoAMostrar.FechaDeRegistro = item.FechaDeRegistro;
                ElContratoAMostrar.FechaFinalizacion = item.FechaFinalizacion;
                ElContratoAMostrar.Sector = item.Sector;
                ElContratoAMostrar.IdCliente = item.IdCliente;
                ElContratoAMostrar.IdProyecto = ElCoordinadorDeProyectos.ObtenerNombreDeProyecto(item.IdProyecto);
                ElContratoAMostrar.Estado = item.Estado;
                LaListaDeContratosAMostrar.Add(ElContratoAMostrar);
    }
            return View(LaListaDeContratosAMostrar);
        }
        public ActionResult VerContratosDelClienteMantenimiento(int id)
        {
            LogicaDeNegocios.CoordinadorDeContratos ElCoordinadorDeContratos = new LogicaDeNegocios.CoordinadorDeContratos();
            LogicaDeNegocios.CoordinadorDeProyectos ElCoordinadorDeProyectos = new LogicaDeNegocios.CoordinadorDeProyectos();
            List<ProyectoMesaDeServicioV2.Models.Contrato> LaListaDeContratos = ElCoordinadorDeContratos.ObtenerContratosDelCliente(id);
            List<Models.ModeloContrato> LaListaDeContratosAMostrar = new List<Models.ModeloContrato>();


            foreach (var item in LaListaDeContratos)
            {
                Models.ModeloContrato ElContratoAMostrar = new Models.ModeloContrato();
                ElContratoAMostrar.Id = item.Id;
                ElContratoAMostrar.Numero = item.Numero;
                ElContratoAMostrar.Detalle = item.Detalle;
                ElContratoAMostrar.TiempoDeDuracion = item.TiempoDeDuracion;
                ElContratoAMostrar.FechaDeRegistro = item.FechaDeRegistro;
                ElContratoAMostrar.FechaFinalizacion = item.FechaFinalizacion;
                ElContratoAMostrar.Sector = item.Sector;
                ElContratoAMostrar.IdCliente = item.IdCliente;
                ElContratoAMostrar.IdProyecto = ElCoordinadorDeProyectos.ObtenerNombreDeProyecto(item.IdProyecto);
                ElContratoAMostrar.Estado = item.Estado;
                LaListaDeContratosAMostrar.Add(ElContratoAMostrar);
            }
            return View(LaListaDeContratosAMostrar);
        }
        public ActionResult VerTodosEquipos(int id)
        {
            LogicaDeNegocios.CoordinadorDeEquipos ElCoordinadorDeEquipos = new LogicaDeNegocios.CoordinadorDeEquipos();
            List<ProyectoMesaDeServicioV2.Models.Equipo> LaListaDeEquipos = ElCoordinadorDeEquipos.ObtenerTodosLosEquipos(id);
            List<Models.ModeloEquipo> laListaAMostrar = new List<Models.ModeloEquipo>();


            foreach (var item in LaListaDeEquipos)
            {
                Models.ModeloEquipo ELEquipoAMostrar = new Models.ModeloEquipo();
                ELEquipoAMostrar.Serie = item.Serie;
                ELEquipoAMostrar.Codigo = item.Codigo;
                ELEquipoAMostrar.Estado = item.Estado;
                ELEquipoAMostrar.Id = item.ID;
                ELEquipoAMostrar.IdContrato = item.IdContrato;
                ELEquipoAMostrar.IdProyecto = item.IdProyecto;
                ELEquipoAMostrar.Marca = item.Marca;
                ELEquipoAMostrar.Modelo = item.Modelo;
                ELEquipoAMostrar.NumeroDeIngreso = item.NumeroDeIngreso;
                ELEquipoAMostrar.Tipo = item.Tipo;
                laListaAMostrar.Add(ELEquipoAMostrar);
            }
            return View(laListaAMostrar);
        }
        public ActionResult VerTodosLosProyectos()
        {
            LogicaDeNegocios.CoordinadorDeProyectos ElGestorDeProyectos = new LogicaDeNegocios.CoordinadorDeProyectos();

            List<ProyectoMesaDeServicioV2.Models.Proyecto> LaListaDeProyectos = ElGestorDeProyectos.ObtenerListaDeProyectos();

            return View(LaListaDeProyectos);
        }
        public ActionResult VerTodosLosProyectosMantenimiento()
        {
            LogicaDeNegocios.CoordinadorDeProyectos ElGestorDeProyectos = new LogicaDeNegocios.CoordinadorDeProyectos();

            List<ProyectoMesaDeServicioV2.Models.Proyecto> LaListaDeProyectos = ElGestorDeProyectos.ObtenerListaDeProyectos();

            return View(LaListaDeProyectos);
        }

        public ActionResult Crear()
        {
            try
            {


                LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                var miListaDeEstados = ElCoordinadorDeEstados.ObtenerEstadosGenerales();
                SelectList miListaDeEstadosAMostrar = new SelectList(miListaDeEstados, "Valor", "Nombre");
                ViewBag.miListaViewEstados = miListaDeEstadosAMostrar;

                return View();
            }
            catch
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult Crear(ProyectoMesaDeServicioV2.Models.Cliente ElNuevoCliente)
        {
            try
            {
                // TODO: Add insert logic here
                LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();


              
                ElNuevoCliente.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElCoordinadorDeClientes.AgregarCliente(ElNuevoCliente);
                return RedirectToAction("VerTodosLosClientesMantenimiento");
            }
            catch
            {
                return View();
            }
        }
     
        public ActionResult Editar(int ID)
        {
            LogicaDeNegocios.CoordinadorDeContratos ElCoordinadorDeContratos = new LogicaDeNegocios.CoordinadorDeContratos();
            ProyectoMesaDeServicioV2.Models.Contrato ElContrato = new ProyectoMesaDeServicioV2.Models.Contrato();
            ElContrato = ElCoordinadorDeContratos.ObtenerContratoPorID(ID);
            String Tabla = "CONTRATOS";

            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            var miListaDeEstados = ElCoordinadorDeEstados.ObtenerEstadosGeneralesOrdenados(ID, Tabla);
            SelectList miListaDeEstadosAMostrar = new SelectList(miListaDeEstados, "Valor", "Nombre");
            ViewBag.miListaViewEstados = miListaDeEstadosAMostrar;


            return View(ElContrato
                );
        }

        [HttpPost]
        public ActionResult Editar(int id, ProyectoMesaDeServicioV2.Models.Contrato ElContrato)
        {
            try
            {
                // TODO: Add update logic here

                LogicaDeNegocios.CoordinadorDeContratos ElCoordinadorDeContrato = new LogicaDeNegocios.CoordinadorDeContratos();
                ElContrato.Id = id;
                ElCoordinadorDeContrato.ActualizarContrato(ElContrato);

                return RedirectToAction("VerTodosLosContratos");
            }
            catch
            {
                return View();
            }
        }
        /* public ActionResult Editar(int id, ProyectoMesaDeServicioV2.Models.Cliente ElCliente)
         {
             try
             {
                 // TODO: Add update logic here

                 LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeCliente = new LogicaDeNegocios.CoordinadorDeClientes();
                 ElCliente.Id = id;
                 ElCoordinadorDeCliente.ActualizarCliente(ElCliente);

                 return RedirectToAction("VerTodosLosTecnicos");
             }
             catch
             {
                 return View();
             }
         }*/
        public JsonResult ObtenerClientesConPatron(String Patron)
        {
            LogicaDeNegocios.CoordinadorDeClientes ElCoordinador = new LogicaDeNegocios.CoordinadorDeClientes();
            LogicaDeNegocios.CoordinadorDeContratos CoordinadoDeContratos = new LogicaDeNegocios.CoordinadorDeContratos();
            List<Models.ModelJsonCliente> ELJsonAEnviar = new List<Models.ModelJsonCliente>();
            List<ProyectoMesaDeServicioV2.Models.Cliente> LaListaDeClientes = new List<ProyectoMesaDeServicioV2.Models.Cliente>();
            LaListaDeClientes = ElCoordinador.ObtenerClientesPorPatron(Patron);

            foreach (var item in LaListaDeClientes)
            {
                Models.ModelJsonCliente ElModeloCliente = new Models.ModelJsonCliente();
                ElModeloCliente.ElCliente = item;
                ElModeloCliente.ListaDeContratos = CoordinadoDeContratos.ObtenerContratosDelCliente(item.Id);
                ELJsonAEnviar.Add(ElModeloCliente);
            }
            return Json(ELJsonAEnviar, JsonRequestBehavior.AllowGet);
        }

        public JsonResult VerTodosLosClientesBuscador()
        {
            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeNegocios = new LogicaDeNegocios.CoordinadorDeClientes();
            List<ProyectoMesaDeServicioV2.Models.Cliente> LaListaDeClientes = ElCoordinadorDeNegocios.ObtenerTodosLosClientes();
            List<Models.ModelJsonCliente> ELJsonAEnviar = new List<Models.ModelJsonCliente>();

            foreach (var item in LaListaDeClientes)
            {
                Models.ModelJsonCliente ElModeloCliente = new Models.ModelJsonCliente();
                ElModeloCliente.NombreCliente = item.Nombre;
                ELJsonAEnviar.Add(ElModeloCliente);
            }
            return Json(ELJsonAEnviar, JsonRequestBehavior.AllowGet);

        }

        public ActionResult Eliminar(int Id)
        {
            try
            {

                LogicaDeNegocios.CoordinadorDeContratos ElCoordinadorDeContratos = new LogicaDeNegocios.CoordinadorDeContratos();
                ElCoordinadorDeContratos.DesactivarContrato(Id);

                return RedirectToAction("VerTodosLosContratos");
            }
            catch
            {
                return View();
            }
        }
        

    }
}
