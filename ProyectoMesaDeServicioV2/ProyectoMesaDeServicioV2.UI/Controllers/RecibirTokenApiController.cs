using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class RecibirTokenApiController : ApiController
    {
        public static string tokenPublico;

        [HttpPost]
        public String PostRebibeToken(ProyectoMesaDeServicioV2.Models.NotificacionApp ElNuevoToken)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeNotificacionesDeApp ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionesDeApp();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                String Respuesta = "";

                ElNuevoToken.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();

                if(ElCoordinadorDeNotificaciones.ObtenerTokenExistenteApi(ElNuevoToken.IdTecnico)== ElNuevoToken.IdTecnico) //valida si el tecnico existe con un token
                {
                    Respuesta = ElCoordinadorDeNotificaciones.ActualizaElTokenExistenteApi(ElNuevoToken); //actualiza el token a ese tecnico
                }
                else
                {
                    Respuesta = ElCoordinadorDeNotificaciones.RegistroDeTokensApi(ElNuevoToken); //si no agregue el token nuevo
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
