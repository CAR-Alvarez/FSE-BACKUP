using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoodinadorDeRoles
    {
        public List<Models.Roles> ObtenerRoles()
        {
            try
            {
                AccesoADatos.GestorDeRoles ElGestorDeRoles = new AccesoADatos.GestorDeRoles();
                return ElGestorDeRoles.ObtenerListaDeRoles();
            }
            catch (Exception e)
            {
                return null;
            }
        }
    }

}
