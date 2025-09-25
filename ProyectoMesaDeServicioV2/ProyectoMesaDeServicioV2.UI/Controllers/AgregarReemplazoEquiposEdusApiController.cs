using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class AgregarReemplazoEquiposEdusApiController : ApiController
    {
        
        [HttpPost]
        public String PostReemplazoEquipo(ProyectoMesaDeServicioV2.Models.Inventario.ReemplazoEquipo ElReemplazo)
        {
            String Respuesta = "";
            try
            {
                LogicaDeNegocios.CoordinadorDeInventarioEdus ElCoordinadorDeInventarioEdus = new LogicaDeNegocios.CoordinadorDeInventarioEdus();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.Inventario.BitacoraEquipo ElEquipoB = new ProyectoMesaDeServicioV2.Models.Inventario.BitacoraEquipo();
                ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdus ElEquipo = new ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdus();

                List<ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdusVistaApi> LaListaDeEquipoSerieSaliente = ElCoordinadorDeInventarioEdus.ConsultarEquipoSerieAPI(ElReemplazo.SerieSaliente);

                //////////////////////////////////////////////////
                ///
                if (LaListaDeEquipoSerieSaliente.Count != 0)
                {
                    //////BITACORA DEL EQUIPO REEMPLAZO SERIE
                    ElEquipoB.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElEquipoB.FKIdEquipo = ElReemplazo.FKIdEquipo;
                    ElEquipoB.FKIdUsuario = ElReemplazo.FKIdUsuario;
                    ElEquipoB.ValorAnterior = ElReemplazo.SerieSaliente;
                    ElEquipoB.NuevoValor = ElReemplazo.SerieEntrante;
                    ElEquipoB.TipoAccion= (int)ProyectoMesaDeServicioV2.Models.Inventario.TiposDeAccionBitacora.CambioSerie;
                    ElCoordinadorDeInventarioEdus.AgregarBitacora(ElEquipoB);


                    /////BITACORA DEL EQUIPO CAMBIO DE ACTIVO
                    foreach (var item in LaListaDeEquipoSerieSaliente)
                    {
                        ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdus ElEquipoAModificar = new ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdus();

                        ElEquipoAModificar.Activo = item.Activo;

                        ElEquipoB.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                        ElEquipoB.FKIdEquipo = ElReemplazo.FKIdEquipo;
                        ElEquipoB.FKIdUsuario = ElReemplazo.FKIdUsuario;
                        ElEquipoB.ValorAnterior = ElEquipoAModificar.Activo;
                        ElEquipoB.NuevoValor = ElReemplazo.activoNuevo;
                        ElEquipoB.TipoAccion = (int)ProyectoMesaDeServicioV2.Models.Inventario.TiposDeAccionBitacora.EditoDatosDelEquipo;
                        ElCoordinadorDeInventarioEdus.AgregarBitacora(ElEquipoB);
                    }

                    //AGREGAR REEMPLAZO
                    ElReemplazo.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElCoordinadorDeInventarioEdus.AgregarReeemplazoEquipoApi(ElReemplazo);


                    ///MODIFICAR SERIE Y ACTIVO
                    ElEquipo.Serie = ElReemplazo.SerieEntrante;

                    foreach (var item in LaListaDeEquipoSerieSaliente)
                    {
                        ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdus ElEquipoAModificar = new ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdus();

                        ElEquipoAModificar.Id = item.Id;
                        ElEquipoAModificar.Serie = ElReemplazo.SerieEntrante;
                        ElEquipoAModificar.Activo = ElReemplazo.activoNuevo;
                        ElCoordinadorDeInventarioEdus.ModificarSerieEquiposSalienteApi(ElEquipoAModificar);
                    }

                    Respuesta = "Se registró con éxito";
                }
                else if (LaListaDeEquipoSerieSaliente.Count == 0)
                {
                    Respuesta = "La serie entrante no existe en el inventario!";
                }

         


                return Respuesta;
            }
            catch (Exception Error)
            {
                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }

        }
    }
}
