using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class InventarioEquiposController : Controller
    {
        // GET: InventarioEquipos
        public ActionResult VerTodosElInventarioEquipo()
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeNegocios = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
            List<ProyectoMesaDeServicioV2.Models.InventarioDelEquipo> LaListaDeInventarios = ElCoordinadorDeNegocios.ObtenerTodosElInventarioEquipos();
            return View(LaListaDeInventarios);
        }

        // GET: InventarioEquipos/Details/5
        public ActionResult Detalles(int id)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeNegocios = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
            ProyectoMesaDeServicioV2.Models.InventarioDelEquipo ElInventario = ElCoordinadorDeNegocios.ObtenerInventarioPorId(id);
            return View(ElInventario);
        }

        // GET: InventarioEquipos/Create
        public ActionResult Crear()
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeInventarios = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();



            return View();
        }

        // POST: InventarioEquipos/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

 


    }
}
