using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class EquiposController : Controller
    {
        // GET: Equipos
        public ActionResult VerTodosEquipos()
        {
            int id = 0;
            LogicaDeNegocios.CoordinadorDeEquipos ElCoordinadorDeNegocios = new LogicaDeNegocios.CoordinadorDeEquipos();
            List<ProyectoMesaDeServicioV2.Models.Equipo> LaListaDeEquipos = ElCoordinadorDeNegocios.ObtenerTodosLosEquipos(id);
            return View(LaListaDeEquipos);
        }

        public ActionResult Detalles(int id)
        {
            LogicaDeNegocios.CoordinadorDeEquipos ElCoordinadorDeNegocios = new LogicaDeNegocios.CoordinadorDeEquipos();
            ProyectoMesaDeServicioV2.Models.Equipo ElEquipo = new ProyectoMesaDeServicioV2.Models.Equipo();
            ElEquipo = ElCoordinadorDeNegocios.ObtenerEquipoPorId(id);
            return View(ElEquipo);
        }
        // GET: Equipos/Create
        public ActionResult Crear()
        {
            return View();
        }

        // POST: Equipos/Create
        [HttpPost]
        public ActionResult Crear(ProyectoMesaDeServicioV2.Models.Equipo ElNuevoEquipo)
        {
            try
            {
                // TODO: Add insert logic here
                LogicaDeNegocios.CoordinadorDeEquipos ElCoordinadorDeEquipos = new LogicaDeNegocios.CoordinadorDeEquipos();

                ElCoordinadorDeEquipos.AgregarEquipos(ElNuevoEquipo);
                return RedirectToAction("VerTodosEquipos");
            }
            catch
            {
                return View();
            }
        }

        public JsonResult BusquedaDeEquipos(String tipoEquipo, String Activo, String Serie,String Lugar,String nombreEquipo)
        {
            LogicaDeNegocios.CoordinadorDeEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeEquipos();

            if (tipoEquipo =="Seleccione" )
            {
                tipoEquipo = "";
            }
            List<ProyectoMesaDeServicioV2.Models.Equipo> LaListaDeEquipos = ElCoordinador.BuscarEquipos(tipoEquipo, Activo, Serie, Lugar,nombreEquipo);


            List<Models.Modelo_Equipo> LaListaConElModeloAMostrar = new List<Models.Modelo_Equipo>();



            foreach (var item in LaListaDeEquipos)
            {
                Models.Modelo_Equipo ElModelo = new Models.Modelo_Equipo();
                ElModelo.PROYECTO = item.PROYECTO;
                ElModelo.EDIFICIO = item.EDIFICIO;
                ElModelo.PISO = item.PISO;
                ElModelo.SALA = item.SALA;
                ElModelo.RACK = item.RACK;
                ElModelo.TIPO = item.Tipo;
                ElModelo.MARCA = item.Marca;
                ElModelo.FAMILIA = item.FAMILIA;
                ElModelo.MODELO = item.Modelo;
                ElModelo.NOMBRE = item.NOMBRE;
                ElModelo.IP_INTERNA = item.IP_INTERNA;
                ElModelo.ACTIVO = item.ACTIVO;
                ElModelo.SERIE = item.Serie;
                if (item.MONITOREABLE =="TRUE")
                {
                    ElModelo.MONITOREABLE = "SI";
                }
                else
                {
                    ElModelo.MONITOREABLE = "NO";
                }
               

                ElModelo.FECHAENTREGA = item.FechaEntrega.ToString("dd/MM/yyyy");
                //ElModelo.FECHAENTREGA = Convert.ToDateTime(FechaEntrega);

               ElModelo.UNIDADPROGRAMATICA = item.UNIDADPROGRAMATICA;
                ElModelo.ORDENSERVICIO = item.ORDENSERVICIO;
                ElModelo.NUMEROACTA = item.NUMEROACTA;



                LaListaConElModeloAMostrar.Add(ElModelo);
            }

            return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);

        }


        public JsonResult ObtenerConsolidado()
        {
           

            LogicaDeNegocios.CoordinadorDeEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeEquipos();

        
            List<ProyectoMesaDeServicioV2.Models.Equipo> LaListaDeEquipos = ElCoordinador.BuscarConsolidado();


            List<Models.Modelo_Equipo> LaListaConElModeloAMostrar = new List<Models.Modelo_Equipo>();



            foreach (var item in LaListaDeEquipos)
            {
                Models.Modelo_Equipo ElModelo = new Models.Modelo_Equipo();
                ElModelo.PROYECTO = item.PROYECTO;
                ElModelo.EDIFICIO = item.EDIFICIO;
                ElModelo.PISO = item.PISO;
                ElModelo.SALA = item.SALA;
                ElModelo.RACK = item.RACK;
                ElModelo.TIPO = item.Tipo;
                ElModelo.MARCA = item.Marca;
                ElModelo.FAMILIA = item.FAMILIA;
                ElModelo.MODELO = item.Modelo;
                ElModelo.NOMBRE = item.NOMBRE;
                ElModelo.IP_INTERNA = item.IP_INTERNA;
                ElModelo.ACTIVO = item.ACTIVO;
                ElModelo.SERIE = item.Serie;
                if (item.MONITOREABLE == "TRUE")
                {
                    ElModelo.MONITOREABLE = "SI";
                }
                else
                {
                    ElModelo.MONITOREABLE = "NO";
                }


                ElModelo.FECHAENTREGA = item.FechaEntrega.ToString("dd/MM/yyyy");
                //ElModelo.FECHAENTREGA = Convert.ToDateTime(FechaEntrega);

                ElModelo.UNIDADPROGRAMATICA = item.UNIDADPROGRAMATICA;
                ElModelo.ORDENSERVICIO = item.ORDENSERVICIO;
                ElModelo.NUMEROACTA = item.NUMEROACTA;



                LaListaConElModeloAMostrar.Add(ElModelo);
            }

            JsonResult jsonResult = Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

        }


        public JsonResult BusquedaDeEquiposICE(String tipoEquipo, String Activo, String Serie, String Lugar, String nombreEquipo)
        {
            LogicaDeNegocios.CoordinadorDeEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeEquipos();

            if (tipoEquipo == "Seleccione")
            {
                tipoEquipo = "";
            }
            List<ProyectoMesaDeServicioV2.Models.Equipo> LaListaDeEquipos = ElCoordinador.BuscarEquiposICE(tipoEquipo, Activo, Serie, Lugar, nombreEquipo);


            List<Models.Modelo_Equipo> LaListaConElModeloAMostrar = new List<Models.Modelo_Equipo>();



            foreach (var item in LaListaDeEquipos)
            {
                Models.Modelo_Equipo ElModelo = new Models.Modelo_Equipo();
                ElModelo.PROYECTO = item.PROYECTO;
                ElModelo.EDIFICIO = item.EDIFICIO;
                ElModelo.PISO = item.PISO;
                ElModelo.SALA = item.SALA;
                ElModelo.RACK = item.RACK;
                ElModelo.TIPO = item.Tipo;
                ElModelo.MARCA = item.Marca;
                ElModelo.FAMILIA = item.FAMILIA;
                ElModelo.MODELO = item.Modelo;
                ElModelo.NOMBRE = item.NOMBRE;
                ElModelo.IP_INTERNA = item.IP_INTERNA;
                ElModelo.ACTIVO = item.ACTIVO;
                ElModelo.SERIE = item.Serie;
                if (item.MONITOREABLE == "TRUE")
                {
                    ElModelo.MONITOREABLE = "SI";
                }
                else
                {
                    ElModelo.MONITOREABLE = "NO";
                }


                ElModelo.FECHAENTREGA = item.FechaEntrega.ToString("dd/MM/yyyy");
                //ElModelo.FECHAENTREGA = Convert.ToDateTime(FechaEntrega);

                ElModelo.UNIDADPROGRAMATICA = item.UNIDADPROGRAMATICA;
                ElModelo.ORDENSERVICIO = item.ORDENSERVICIO;
                ElModelo.NUMEROACTA = item.NUMEROACTA;



                LaListaConElModeloAMostrar.Add(ElModelo);
            }

            return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);

        }

        public JsonResult BusquedaDeEquiposxProyecto(String Activo, String Serie, String Usuario,String Contrato )
        {
            LogicaDeNegocios.CoordinadorDeEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeEquipos();

            List<ProyectoMesaDeServicioV2.Models.Equipo> LaListaDeEquipos = ElCoordinador.BuscarEquiposxProyecto( Activo, Serie, Usuario,Contrato);


            List<Models.Modelo_Equipo> LaListaConElModeloAMostrar = new List<Models.Modelo_Equipo>();



            foreach (var item in LaListaDeEquipos)
            {
                Models.Modelo_Equipo ElModelo = new Models.Modelo_Equipo();
                ElModelo.PROYECTO = item.PROYECTO;
                ElModelo.EDIFICIO = item.EDIFICIO;
                ElModelo.PISO = item.PISO;
                ElModelo.SALA = item.SALA;
                ElModelo.RACK = item.RACK;
                ElModelo.TIPO = item.Tipo;
                ElModelo.MARCA = item.Marca;
                ElModelo.FAMILIA = item.FAMILIA;
                ElModelo.MODELO = item.Modelo;
                ElModelo.NOMBRE = item.NOMBRE;
                ElModelo.IP_INTERNA = item.IP_INTERNA;
                ElModelo.ACTIVO = item.ACTIVO;
                ElModelo.SERIE = item.Serie;
                if (item.MONITOREABLE == "TRUE")
                {
                    ElModelo.MONITOREABLE = "SI";
                }
                else
                {
                    ElModelo.MONITOREABLE = "NO";
                }


                ElModelo.FECHAENTREGA = item.FechaEntrega.ToString("dd/MM/yyyy");
                //ElModelo.FECHAENTREGA = Convert.ToDateTime(FechaEntrega);

                ElModelo.UNIDADPROGRAMATICA = item.UNIDADPROGRAMATICA;
                ElModelo.ORDENSERVICIO = item.ORDENSERVICIO;
                ElModelo.NUMEROACTA = item.NUMEROACTA;
                ElModelo.NUMERO_PARTE = item.NUMERO_PARTE;



                LaListaConElModeloAMostrar.Add(ElModelo);
            }

            return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);

        }

        public JsonResult BusquedaDeEquipos_Proyecto(String tipoEquipo, String Activo, String Serie, String Lugar, String nombreEquipo,String Proyecto)
        {
            LogicaDeNegocios.CoordinadorDeEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeEquipos();

            if (tipoEquipo == "Seleccione")
            {
                tipoEquipo = "";
            }
            List<ProyectoMesaDeServicioV2.Models.Equipo> LaListaDeEquipos = ElCoordinador.BuscarEquiposProyecto(tipoEquipo, Activo, Serie, Lugar, nombreEquipo,Proyecto);


            List<Models.Modelo_Equipo> LaListaConElModeloAMostrar = new List<Models.Modelo_Equipo>();



            foreach (var item in LaListaDeEquipos)
            {
                Models.Modelo_Equipo ElModelo = new Models.Modelo_Equipo();
                ElModelo.PROYECTO = item.PROYECTO;
                ElModelo.EDIFICIO = item.EDIFICIO;
                ElModelo.PISO = item.PISO;
                ElModelo.SALA = item.SALA;
                ElModelo.RACK = item.RACK;
                ElModelo.TIPO = item.Tipo;
                ElModelo.MARCA = item.Marca;
                ElModelo.FAMILIA = item.FAMILIA;
                ElModelo.MODELO = item.Modelo;
                ElModelo.NOMBRE = item.NOMBRE;
                ElModelo.IP_INTERNA = item.IP_INTERNA;
                ElModelo.ACTIVO = item.ACTIVO;
                ElModelo.SERIE = item.Serie;
                if (item.MONITOREABLE == "TRUE")
                {
                    ElModelo.MONITOREABLE = "SI";
                }
                else
                {
                    ElModelo.MONITOREABLE = "NO";
                }

                if(item.FechaEntrega.Year == 1900)
                {
                    ElModelo.FECHAENTREGA = "NR";
                }
                else
                {
                    ElModelo.FECHAENTREGA = item.FechaEntrega.ToString("dd/MM/yyyy");
                }

                ElModelo.UNIDADPROGRAMATICA = item.UNIDADPROGRAMATICA;
                ElModelo.ORDENSERVICIO = item.ORDENSERVICIO;
                ElModelo.NUMEROACTA = item.NUMEROACTA;



                LaListaConElModeloAMostrar.Add(ElModelo);
            }

            return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);

        }

        public JsonResult BuscarNumeroPartexModelo(String Modelo, String Usuario)
        {
            LogicaDeNegocios.CoordinadorDeEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeEquipos();

            List<ProyectoMesaDeServicioV2.Models.Equipo> LaListaDeEquipos = ElCoordinador.BuscarNumeroPartexModelo(Modelo, Usuario);


            List<Models.Modelo_Equipo> LaListaConElModeloAMostrar = new List<Models.Modelo_Equipo>();



            foreach (var item in LaListaDeEquipos)
            {
                Models.Modelo_Equipo ElModelo = new Models.Modelo_Equipo();
                ElModelo.PROYECTO = item.PROYECTO;
                ElModelo.FAMILIA = item.FAMILIA;
                ElModelo.MODELO = item.Modelo;
                ElModelo.NUMERO_PARTE = item.NUMERO_PARTE;
                ElModelo.CANTIDAD = item.CANTIDAD;
                ElModelo.CANTIDAD_DISPONIBLE = item.CANTIDAD_DISPONIBLE;

                LaListaConElModeloAMostrar.Add(ElModelo);
            }

            return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);

        }

        public JsonResult BuscarEquiposxModelo(String Modelo, String Usuario)
        {
            LogicaDeNegocios.CoordinadorDeEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeEquipos();

            List<ProyectoMesaDeServicioV2.Models.Equipo> LaListaDeEquipos = ElCoordinador.BuscarEquiposxModelo(Modelo, Usuario);


            List<Models.Modelo_Equipo> LaListaConElModeloAMostrar = new List<Models.Modelo_Equipo>();



            foreach (var item in LaListaDeEquipos)
            {
                Models.Modelo_Equipo ElModelo = new Models.Modelo_Equipo();
                ElModelo.PROYECTO = item.PROYECTO;
                ElModelo.FAMILIA = item.FAMILIA;
                ElModelo.MODELO = item.Modelo;
                ElModelo.NUMERO_PARTE = item.NUMERO_PARTE;
                ElModelo.SERIE = item.Serie;
                ElModelo.ACTIVO = item.ACTIVO;
                ElModelo.ESTADO_DESC = item.ESTADO_DESC;
                ElModelo.FECHA_DEV_DESC = item.FECHA_DEV_DESC;

                LaListaConElModeloAMostrar.Add(ElModelo);
            }

            return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);

        }

        public JsonResult ObtenerFamilia(String Dato)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();

              List<ProyectoMesaDeServicioV2.Models.Tiquete> Familia = ElCoordinador.ObtenerDatosDeFamilia(Dato);
            
            List<Models.ModeloTiquete> LaListaDeInventarioAMostrar = new List<Models.ModeloTiquete>();



            foreach (var item in Familia)
            {
                Models.ModeloTiquete ElInventario = new Models.ModeloTiquete();

                ElInventario.DescripcionDeEquipo = item.DescripcionEquipo;
              
                LaListaDeInventarioAMostrar.Add(ElInventario);
            }



            return Json(LaListaDeInventarioAMostrar, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerFamiliaH(String Dato)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> Familia = ElCoordinador.ObtenerDatosDeFamiliaH(Dato);

            List<Models.ModeloTiquete> LaListaDeInventarioAMostrar = new List<Models.ModeloTiquete>();



            foreach (var item in Familia)
            {
                Models.ModeloTiquete ElInventario = new Models.ModeloTiquete();

                ElInventario.DescripcionDeEquipo = item.DescripcionEquipo;

                LaListaDeInventarioAMostrar.Add(ElInventario);
            }



            return Json(LaListaDeInventarioAMostrar, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerFamiliaE(String Dato)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> Familia = ElCoordinador.ObtenerDatosDeFamiliaE(Dato);

            List<Models.ModeloTiquete> LaListaDeInventarioAMostrar = new List<Models.ModeloTiquete>();



            foreach (var item in Familia)
            {
                Models.ModeloTiquete ElInventario = new Models.ModeloTiquete();

                ElInventario.DescripcionDeEquipo = item.DescripcionEquipo;

                LaListaDeInventarioAMostrar.Add(ElInventario);
            }



            return Json(LaListaDeInventarioAMostrar, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerMarcas(String Dato)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> Marca = ElCoordinador.ObtenerDatosDeMarcas(Dato);

            List<Models.ModeloTiquete> LaListaDeInventarioAMostrar = new List<Models.ModeloTiquete>();



            foreach (var item in Marca)
            {
                Models.ModeloTiquete ElInventario = new Models.ModeloTiquete();

                ElInventario.MarcaDeEquipo = item.Marca;

                LaListaDeInventarioAMostrar.Add(ElInventario);
            }



            return Json(LaListaDeInventarioAMostrar, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerMarcasH(String Dato)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> Marca = ElCoordinador.ObtenerDatosDeMarcasH(Dato);

            List<Models.ModeloTiquete> LaListaDeInventarioAMostrar = new List<Models.ModeloTiquete>();



            foreach (var item in Marca)
            {
                Models.ModeloTiquete ElInventario = new Models.ModeloTiquete();

                ElInventario.MarcaDeEquipo = item.Marca;

                LaListaDeInventarioAMostrar.Add(ElInventario);
            }



            return Json(LaListaDeInventarioAMostrar, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerMarcasE(String Dato)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> Marca = ElCoordinador.ObtenerDatosDeMarcasE(Dato);

            List<Models.ModeloTiquete> LaListaDeInventarioAMostrar = new List<Models.ModeloTiquete>();



            foreach (var item in Marca)
            {
                Models.ModeloTiquete ElInventario = new Models.ModeloTiquete();

                ElInventario.MarcaDeEquipo = item.Marca;

                LaListaDeInventarioAMostrar.Add(ElInventario);
            }



            return Json(LaListaDeInventarioAMostrar, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerModelos(String Dato)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> Marca = ElCoordinador.ObtenerDatosDeModelos(Dato);

            List<Models.ModeloTiquete> LaListaDeInventarioAMostrar = new List<Models.ModeloTiquete>();



            foreach (var item in Marca)
            {
                Models.ModeloTiquete ElInventario = new Models.ModeloTiquete();

                ElInventario.ModeloDeEquipo = item.Modelo;

                LaListaDeInventarioAMostrar.Add(ElInventario);
            }



            return Json(LaListaDeInventarioAMostrar, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerModelosH(String Dato)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> Marca = ElCoordinador.ObtenerDatosDeModelosH(Dato);

            List<Models.ModeloTiquete> LaListaDeInventarioAMostrar = new List<Models.ModeloTiquete>();



            foreach (var item in Marca)
            {
                Models.ModeloTiquete ElInventario = new Models.ModeloTiquete();

                ElInventario.ModeloDeEquipo = item.Modelo;

                LaListaDeInventarioAMostrar.Add(ElInventario);
            }



            return Json(LaListaDeInventarioAMostrar, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ObtenerModelosE(String Dato)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> Marca = ElCoordinador.ObtenerDatosDeModelosE(Dato);

            List<Models.ModeloTiquete> LaListaDeInventarioAMostrar = new List<Models.ModeloTiquete>();



            foreach (var item in Marca)
            {
                Models.ModeloTiquete ElInventario = new Models.ModeloTiquete();

                ElInventario.ModeloDeEquipo = item.Modelo;

                LaListaDeInventarioAMostrar.Add(ElInventario);
            }



            return Json(LaListaDeInventarioAMostrar, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Buscar_Equipo_Filtro(String Activo, String Serie, String Proyecto)
        {
            LogicaDeNegocios.CoordinadorDeEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeEquipos();

            String Filtro = "";

            if (Activo != null && Activo != "")
            {
                Filtro = "ACTIVO = '" + Activo + "'";
            }
            else
            {
                Filtro = "SERIE  = '" + Serie + "'";
            }

            ProyectoMesaDeServicioV2.Models.Equipo ElEquipo = ElCoordinador.Buscar_Equipo_Filtro(Filtro, Proyecto);


                Models.Modelo_Equipo ElModelo = new Models.Modelo_Equipo();
                ElModelo.PROYECTO = ElEquipo.PROYECTO;
                ElModelo.EDIFICIO = ElEquipo.EDIFICIO;
                ElModelo.PISO = ElEquipo.PISO;
                ElModelo.SALA = ElEquipo.SALA;
                ElModelo.RACK = ElEquipo.RACK;
                ElModelo.TIPO = ElEquipo.Tipo;
                ElModelo.MARCA = ElEquipo.Marca;
                ElModelo.FAMILIA = ElEquipo.FAMILIA;
                ElModelo.MODELO = ElEquipo.Modelo;
                ElModelo.NOMBRE = ElEquipo.NOMBRE;
                ElModelo.IP_INTERNA = ElEquipo.IP_INTERNA;
                ElModelo.ACTIVO = ElEquipo.ACTIVO;
                ElModelo.SERIE = ElEquipo.Serie;
                if (ElEquipo.MONITOREABLE == "TRUE")
                {
                    ElModelo.MONITOREABLE = "SI";
                }
                else
                {
                    ElModelo.MONITOREABLE = "NO";
                }


                ElModelo.FECHAENTREGA = ElEquipo.FechaEntrega.ToString("dd/MM/yyyy");
                //ElModelo.FECHAENTREGA = Convert.ToDateTime(FechaEntrega);

                ElModelo.UNIDADPROGRAMATICA = ElEquipo.UNIDADPROGRAMATICA;
                ElModelo.ORDENSERVICIO = ElEquipo.ORDENSERVICIO;
                ElModelo.NUMEROACTA = ElEquipo.NUMEROACTA;


            return Json(ElModelo, JsonRequestBehavior.AllowGet);

        }


    }
}
