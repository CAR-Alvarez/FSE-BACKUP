using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorApisAvaya
    {
        public Models.Token ObtenerToken()
        {
                AccesoADatos.ApisAvaya ElGestorDeApis = new AccesoADatos.ApisAvaya();
                return ElGestorDeApis.ObtenerToken();
        }
        public String AgregarToken(Models.Token ElNuevoTiquete)
        {
                AccesoADatos.ApisAvaya ElGestorDeApis = new AccesoADatos.ApisAvaya();
                return ElGestorDeApis.AgregarToken(ElNuevoTiquete);
        }

        public String Crear_Spaces()
        {
            AccesoADatos.ApisAvaya ElGestorDeApis = new AccesoADatos.ApisAvaya();
            return ElGestorDeApis.Crear_Spaces();

        }
        public async Task<Models.Token> GetAccessTokens()
        {
            AccesoADatos.ApisAvaya ElGestorDeApis = new AccesoADatos.ApisAvaya();
            return await ElGestorDeApis.GetAccessTokens();
        }

        public async Task<Models.Token> GetUpdateTokens(String Refresh_Token)
        {
            AccesoADatos.ApisAvaya ElGestorDeApis = new AccesoADatos.ApisAvaya();
            return await ElGestorDeApis.GetUpdateTokens(Refresh_Token);
        }

        public String ActualizarToken(Models.Token ElNuevoTiquete)
        {
            AccesoADatos.ApisAvaya ElGestorDeApis = new AccesoADatos.ApisAvaya();
            return ElGestorDeApis.ActualizarToken(ElNuevoTiquete);
        }

        public async Task<Models.RespuestaSpace> PostInviteSpaces(String Token)
        {
            AccesoADatos.ApisAvaya ElGestorDeApis = new AccesoADatos.ApisAvaya();
            return await ElGestorDeApis.PostInviteSpaces(Token);
        }
    }
}
