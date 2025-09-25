using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class InventarioSICOIController : Controller
    {
        private String REALACTIVO = "";
        private int IDPISO = 0;
        private int IDMODELO = 0;
        // GET: InventarioSICOI
        public ActionResult CrearInventarioSugerido(String ACTIVO, String SERIE, String Usuario, String Modificable)
        {
            if (Session["MODIFICABLE"] == null)
            {
                Session["MODIFICABLE"] = "";
            }

            REALACTIVO = ACTIVO;

            //busqueda de proyectos
            LogicaDeNegocios.CoordinadorDeInventarioSICOI ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioSICOI();
            var miLista = ElCoordinador.ObtenerProyectos();
            SelectList miListaDeNombres = new SelectList(miLista, "ID", "NOMBRE");
            ViewBag.miListaViewProyectos = miListaDeNombres;
            //busqueda de edificios
            var miListaEdificios = ElCoordinador.ObtenerEdificios(ACTIVO, SERIE);
            if (miListaEdificios.Count <= 0)
            {
                miListaEdificios = ElCoordinador.ObtenerEdificios();
                SelectList misEdificios = new SelectList(miListaEdificios, "ID", "NOMBRE");
                ViewBag.miListaViewEdificios = misEdificios;

            }
            else
            {
                SelectList misEdificios = new SelectList(miListaEdificios, "ID", "NOMBRE");
                ViewBag.miListaViewEdificios = misEdificios;

            }




            //busqueda de modelos equipos
            var miListaModelos = ElCoordinador.ObtenerModelos(ACTIVO, SERIE);
            SelectList misModelos = new SelectList(miListaModelos, "ID", "NOMBRE");
            ViewBag.miListaViewModelos = misModelos;

            //-----------------------------
            ProyectoMesaDeServicioV2.Models.Inventario.InventarioSugerido ElInventario = new ProyectoMesaDeServicioV2.Models.Inventario.InventarioSugerido();
            ElInventario = ElCoordinador.ObtenerRegistroInventario(ACTIVO, SERIE);
            // ElInventario.FECHA_ENTREGA = DateTime.Now.ToString("dd/MM/yyyy"); NO SE OCUPA HACER
            var miListaPisos = ElCoordinador.ObtenerPisos(ElInventario.ID_EDIFICIO);
            SelectList misPisos = new SelectList(miListaPisos, "ID", "NOMBRE");
            ViewBag.miListaViewPisos = misPisos;

            IDPISO = ElInventario.ID_PISO;
            IDMODELO = ElInventario.ID_MODELO;
            if (ElInventario.RACK == "" || ElInventario.RACK == null)
            {
                ElInventario.RACK = "N/A";
            }

            //FAMILIA EN LA QUE PERTENECE MODELO PARA VALIDAR SI SON APs

            int IdFamilia = ElCoordinador.ObtenerIdfamiliaxModelo(ElInventario.ID_MODELO);

            if (IdFamilia == 1498)
            {
                Session["ES_AP"] = 1;
            }
            else
            {
                Session["ES_AP"] = 0;
            }


            // ULTIMO REGISTRO DEL USUARIO LOGUEADO
            ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelInventario ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelInventario();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeInventario = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();

            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);
            ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelInventario InventarioHistorial = ElCoordinador.ObtenerUltimaEntradaUsuario(ElUsuario.ID);
            //String UltimoRegistro = ElCoordinador.ObtenerUltimoRegistroUsuario(ElUsuario.ID);

            if (InventarioHistorial.ValorActual == null)
            {
                ElInventario.ENTRADA = "SALIENTE";
                Session["ENTRADA"] = ElInventario.ENTRADA;
                ViewBag.TipoEntrada = "SALIENTE";
                Session["Siga"] = "";
            }
            else if (InventarioHistorial.ValorActual == "EN CUSTODIA DEL ICE")
            {
                ElInventario.ENTRADA = "ENTRANTE";
                ProyectoMesaDeServicioV2.Models.Inventario.InventarioSugerido ElInventarioAnterior = ElCoordinador.ObtenerInventarioAnteriorxUsuario(ElUsuario.ID);
                //ElInventario.MACADDRESS = ElInventarioAnterior.MACADDRESS;
                ElInventario.NUMERO_ACTA = ElInventarioAnterior.NUMERO_ACTA;
                ElInventario.UNIDAD_PROGRAMATICA = ElInventarioAnterior.UNIDAD_PROGRAMATICA;
                ElInventario.ORDEN_SERVICIO = ElInventarioAnterior.ORDEN_SERVICIO;
                ElInventario.MONITOREABLE = ElInventarioAnterior.MONITOREABLE;
                ElInventario.FECHA_ENTREGA = ElInventarioAnterior.FECHA_ENTREGA;
                ElInventario.RACK = ElInventarioAnterior.RACK;
                ElInventario.ID_PISO = ElInventarioAnterior.ID_PISO;
                ElInventario.ID_PROYECTO = ElInventarioAnterior.ID_PROYECTO;
                ElInventario.SALA = ElInventarioAnterior.SALA;
                ElInventario.NOMBRE = ElInventarioAnterior.NOMBRE;
                ElInventario.SWITCH_ASOCIADO = ElInventarioAnterior.SWITCH_ASOCIADO;
                ElInventario.IP_SWITCH_ASOCIADO = ElInventarioAnterior.IP_SWITCH_ASOCIADO;
                ElInventario.PUERTO_ASOCIADO = ElInventario.PUERTO_ASOCIADO;
                ElInventario.ID_EDIFICIO = ElInventarioAnterior.ID_EDIFICIO;

               miListaEdificios = ElCoordinador.ObtenerEdificios(ElInventarioAnterior.ACTIVO, ElInventarioAnterior.SERIE);
             
                SelectList misEdificios = new SelectList(miListaEdificios, "ID", "NOMBRE");
                ViewBag.miListaViewEdificios = misEdificios;

                miListaPisos = ElCoordinador.ObtenerPisos(ElInventarioAnterior.ID_EDIFICIO);
                 misPisos = new SelectList(miListaPisos, "ID", "NOMBRE");
                ViewBag.miListaViewPisos = misPisos;

                Session["ENTRADA"] = ElInventario.ENTRADA;
                ViewBag.TipoEntrada = "ENTRANTE";
                Session["Siga"] = InventarioHistorial.Siga;
            }
            else if (InventarioHistorial.ValorActual.Contains("INSTALADO EN EL CLIENTE SIGA") && Modificable == "SI")
            {
                ElInventario.ENTRADA = "ACTUALIZACIÓN";
                Session["ENTRADA"] = ElInventario.ENTRADA;
                ViewBag.TipoEntrada = "ACTUALIZACIÓN";
                Session["Siga"] = "";


                Session["MODIFICABLE"] = Modificable;
                ViewBag.Modificable = Modificable;


            }
            else if (InventarioHistorial.ValorActual.Contains("INSTALADO EN EL CLIENTE SIGA"))
            {
                ElInventario.ENTRADA = "SALIENTE";
                Session["ENTRADA"] = ElInventario.ENTRADA;
                ViewBag.TipoEntrada = "SALIENTE";
                Session["Siga"] = "";

            }
            else
            {
                ElInventario.ENTRADA = "SALIENTE";
                ViewBag.TipoEntrada = "SALIENTE";
                Session["ENTRADA"] = ElInventario.ENTRADA;
                Session["Siga"] = "";
                Session["ACTIVOSALIENTE"] = ACTIVO;
                Session["SERIESALIENTE"] = SERIE;
            }


            return View(ElInventario);
        }

        [HttpPost]
        public JsonResult ConsultarPisos(int Edificio)
        {
            //CARGAR LAS SUCURSALES
            LogicaDeNegocios.CoordinadorDeInventarioSICOI ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioSICOI();
            List<ProyectoMesaDeServicioV2.Models.PisosSICOI> ListaPisos = ElCoordinador.ObtenerPisos(Edificio);
            List<Models.ModeloPisos> miListaMostrar = new List<Models.ModeloPisos>();

            foreach (var item in ListaPisos)
            {
                Models.ModeloPisos ELPISO = new Models.ModeloPisos();
                ELPISO.ID = item.ID;
                ELPISO.NOMBRE = item.NOMBRE;
                miListaMostrar.Add(ELPISO);
            }



            return Json(miListaMostrar, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult InsertarInventario(ProyectoMesaDeServicioV2.Models.Inventario.InventarioSugerido ElNuevoInventario, String tipoEntrada, String Usuario, String SIGA)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeInventario = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
            ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelInventario ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelInventario();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();

            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);


            bool Resultado = false;
            try
            {
                // TODO: Add insert logic here
                //SALIDA= 1 
                if (tipoEntrada == "ACTUALIZACIÓN" && Session["MODIFICABLE"].ToString() == "SI")
                {
                    LogicaDeNegocios.CoordinadorDeInventarioSICOI ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioSICOI();
                    Resultado = ElCoordinador.ActualizaInventario(ElNuevoInventario);

                    if (Resultado == true)
                    {
                        ElHistorial.Accion = "ACTUALIZA INVENTARIO";
                        ElHistorial.IdUsuario = ElUsuario.ID;
                        ElHistorial.IdIObjeto = ElNuevoInventario.ID;
                        ElHistorial.ValorAnterior = "INVENTARIO ACTUALIZADO";
                        ElHistorial.ValorActual = "INVENTARIO ACTUALIZADO SIGA:#" + SIGA + "";

                        ElCoordinadorDeInventario.RegistrarHistorial(ElHistorial);
                    }
                }
                else if (tipoEntrada == "SALIENTE")
                {

                    Resultado = ElCoordinadorDeInventario.CambiarEstado(ElNuevoInventario.ID, 12);
                    if (Resultado == true)
                    {
                        ElHistorial.Accion = "ACTUALIZAR ESTADO";
                        ElHistorial.IdUsuario = ElUsuario.ID;
                        ElHistorial.IdIObjeto = ElNuevoInventario.ID;
                        ElHistorial.ValorAnterior = "INSTALADO EN EL CLIENTE SIGA:#" + SIGA + "";
                        ElHistorial.ValorActual = "EN CUSTODIA DEL ICE";

                        ElCoordinadorDeInventario.RegistrarHistorial(ElHistorial);
                    }


                }
                //ENTRADA= 2
                else if (tipoEntrada == "ENTRANTE")
                {
                    //validación pasar si el equipo ya fue agregado al SICOI


                    LogicaDeNegocios.CoordinadorDeInventarioSICOI ElCoordinador = new LogicaDeNegocios.CoordinadorDeInventarioSICOI();
                    ElCoordinador.AgregarInventario(ElNuevoInventario, ElUsuario.ID);

                    Resultado = ElCoordinadorDeInventario.CambiarEstadoEquipoICE(ElNuevoInventario.ID, 4);
                    if (Resultado == true)
                    {

                        ElHistorial.Accion = "ACTUALIZAR ESTADO";
                        ElHistorial.IdUsuario = ElUsuario.ID;
                        ElHistorial.IdIObjeto = ElNuevoInventario.ID;
                        ElHistorial.ValorAnterior = "EN CUSTODIA DEL ICE";
                        ElHistorial.ValorActual = "INSTALADO EN EL CLIENTE SIGA:#" + SIGA + "";

                        String Resultado_Historial = ElCoordinadorDeInventario.RegistrarHistorial(ElHistorial);
                        if (Resultado_Historial == "Se registró el historial del inventario de forma exitosa.")
                        {
                            ElHistorial.Accion = "INSERCIÓN AL INVENTARIO SUGERIDO";
                            ElHistorial.IdUsuario = ElUsuario.ID;
                            ElHistorial.IdIObjeto = ElNuevoInventario.ID;
                            ElHistorial.ValorAnterior = "EN CUSTODIA DEL ICE";
                            ElHistorial.ValorActual = "INVENTARIO NUEVO";
                            ElCoordinadorDeInventario.RegistrarHistorial(ElHistorial);
                        }

                    }
                    else
                    {
                        return Json("Error", JsonRequestBehavior.AllowGet);
                    }



                }

                return Json("Exito", JsonRequestBehavior.AllowGet);
                //return RedirectToAction("VerTodosLosTecnicosMantenimiento");
            }
            catch
            {
                return View();
            }
        }

    }
}
