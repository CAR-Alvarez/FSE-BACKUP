using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class Cierre_CambioParteApiController : ApiController
    {
        [HttpGet]
        public int Get(int IdTiquete)
        {
            LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();

            int Resultado = ElCoordinadorDeObservaciones.Cierre_CambioParte(IdTiquete);

            return Resultado;
        }
    }
}
