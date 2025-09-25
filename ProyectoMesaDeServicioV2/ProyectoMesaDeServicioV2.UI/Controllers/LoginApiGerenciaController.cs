using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class LoginApiGerenciaController : ApiController
    {
        [HttpGet]
        [ActionName("getUserInfo")]
        // GET: api/LoginAPI
        public int Get(string Correo, string Clave)
        {

            try
            {
                LogicaDeNegocios.CoordinadorDeUsuarios Coordinador = new LogicaDeNegocios.CoordinadorDeUsuarios();
                LogicaDeNegocios.CoordinadorDeTecnicos CoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                int CondicionDeApi = 0;
                int IdUsuario = Coordinador.ValidarUsuarioAPI(Correo, Clave);

                if (IdUsuario == 0)
                {
                    CondicionDeApi = 0;
                }
                else if (IdUsuario != 0)
                {
                    CondicionDeApi = IdUsuario;

                }

                return CondicionDeApi;

            }
            catch (Exception Error)
            {
                return 0;
            }
        }
    }
}
