using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class RegistroDeUbicacionApiController : ApiController
    {
        // GET: api/RegistroDeUbicacionesApi
        [HttpPost]
        public String Post(List<ProyectoMesaDeServicioV2.Models.Ubicacion> LaListaDeUbicaciones)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeUbicaciones ElCoordinadorDeUbicaciones = new LogicaDeNegocios.CoordinadorDeUbicaciones();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

                String Respuesta = "";

                Respuesta = ElCoordinadorDeUbicaciones.RegistroDeUbicacionesTecnico(LaListaDeUbicaciones);

                return Respuesta;

            }
            catch (Exception Error)
            {
                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }

        }

    }
}
