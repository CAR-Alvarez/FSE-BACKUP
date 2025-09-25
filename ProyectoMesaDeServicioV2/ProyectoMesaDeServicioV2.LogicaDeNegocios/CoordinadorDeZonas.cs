using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeZonas
    {
        public List<Models.Zonas.LugarDeAtencion> ObtenerLugarDeAtencion(int TipoDeEdificio)
        {
            AccesoADatos.GestorDeZonas ElGestor = new AccesoADatos.GestorDeZonas();
            return ElGestor.ObtenerLugarDeAtencionSegunEdificio(TipoDeEdificio);
        }
        public String ObtenerLugarDeAtencionPorId(int idLugarDeAtencion)
        {
            AccesoADatos.GestorDeZonas ElGestor = new AccesoADatos.GestorDeZonas();
            return ElGestor.ObtenerNombreDeUbicacionPorId(idLugarDeAtencion);
        }

        public int ObtenerLinea_ConectividadPorId(int idLugarDeAtencion)
        {
            AccesoADatos.GestorDeZonas ElGestor = new AccesoADatos.GestorDeZonas();
            return ElGestor.ObtenerLinea_ConectividadPorId(idLugarDeAtencion);
        }

        public String ObtenerLugarDeAtencionPorLineaConectividad(int Linea_Conectividad)
        {
            AccesoADatos.GestorDeZonas ElGestor = new AccesoADatos.GestorDeZonas();
            return ElGestor.ObtenerLugarPorLineaConectividad(Linea_Conectividad);
        }

        public List<Models.Zonas.LugarDeAtencion> ObtenerSucursalesFSE()
        {
            AccesoADatos.GestorDeZonas ElGestor = new AccesoADatos.GestorDeZonas();
            return ElGestor.ObtenerSucursalesFSE();
        }
    }
}
