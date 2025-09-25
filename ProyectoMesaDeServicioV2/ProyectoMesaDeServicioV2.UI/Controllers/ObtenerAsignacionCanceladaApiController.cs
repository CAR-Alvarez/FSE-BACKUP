using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class ObtenerAsignacionCanceladaApiController : ApiController
    {
        [HttpGet]
        public int VerDetallesDeTiqueteDiferido(int IdTiquete, int IdTecnico)
        {
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsiganciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();

            int estadoAsignacion = CoordinadorDeAsiganciones.ObtenerEstadoAsignacionAPI(IdTiquete, IdTecnico);

            return estadoAsignacion;
        }
    }
}
