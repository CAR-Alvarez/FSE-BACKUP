using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class RegistroDeFotosEvidenciaApiController : ApiController
    {
        [HttpPost]
        public String RegistroDeFotosApi(List<ProyectoMesaDeServicioV2.Models.FotosInforme> LasFotos)
        {
            try
            {
                ///////////////
                LogicaDeNegocios.CoordinadorDeFotosInforme ElCoordinadorDeFotos = new LogicaDeNegocios.CoordinadorDeFotosInforme();
                List<ProyectoMesaDeServicioV2.Models.FotosInforme> ListaAMostrar = new List<ProyectoMesaDeServicioV2.Models.FotosInforme>();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

                String Respuesta = "";

                Respuesta = ElCoordinadorDeFotos.AgregarFotosAlInforme(LasFotos);



                return Respuesta;

            }
            catch (Exception Error)
            {
                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }

        }
    }
}
