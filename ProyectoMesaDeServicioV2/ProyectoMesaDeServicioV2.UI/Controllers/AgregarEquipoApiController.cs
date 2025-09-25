using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class AgregarEquipoApiController : ApiController
    {
        [HttpPost]
        public String PostAgregarEquipo(ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdus ElEquipo)
        {
            String Respuesta = "";
            try
            {
                LogicaDeNegocios.CoordinadorDeInventarioEdus ElCoordinadorDeInventarioEdus = new LogicaDeNegocios.CoordinadorDeInventarioEdus();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                List<ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdusVistaApi> LaListaDeEquipos = ElCoordinadorDeInventarioEdus.ConsultarEquipoSerieAPI(ElEquipo.Serie);

                //////////////////////////////////////////////////
                ///
                if(LaListaDeEquipos.Count == 0)
                {
                    ElEquipo.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElEquipo.FechaEntrega = LaFuncion.ObtenerFechaDelServidor();
                    ElEquipo.FK_IDProyecto = 1;
                    ElCoordinadorDeInventarioEdus.AgregarEquipoApi(ElEquipo);
                    Respuesta = "El equipo se registró con éxito";
                }
                else if(LaListaDeEquipos.Count !=0)
                {
                    Respuesta = "Ya existe un equipo con esta serie revise!";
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
