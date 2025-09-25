using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorSolicitudCliente
    {
        public String AgregarSolicitudCliente(Models.Solicitud_Cliente LaNuevaSolicitud)
        {
            try
            {
                AccesoADatos.GestorDeSolicitudesCliente ElGestor = new AccesoADatos.GestorDeSolicitudesCliente();
                ElGestor.AgregarSolicitudCliente(LaNuevaSolicitud);
                return "Se ha agregado con éxito.";
            }
            catch (Exception error)
            {
                return "Ha ocurrido un error. El Error es: " + error;
            }
        }

        public List<Models.Solicitud_Cliente> ObtenerSolicitudesDeClientes(String Empresa)
        {

            AccesoADatos.GestorDeSolicitudesCliente ElGestorDeClientes = new AccesoADatos.GestorDeSolicitudesCliente();
            return ElGestorDeClientes.ObtenerSolicitudesDeClientes(Empresa);
        }
        public int ObtenerUltimaSolicitudInsertada(String correo)
        {
            AccesoADatos.GestorDeSolicitudesCliente Elgestor = new AccesoADatos.GestorDeSolicitudesCliente();
            return Elgestor.ObtenerUltimaSolicitudInsertada(correo);
        }
        public List<Models.Sucursales> ObtenerSucursales(String numContrato)
        {
            try
            {
                AccesoADatos.GestorDeSolicitudesCliente ElGestor= new AccesoADatos.GestorDeSolicitudesCliente();
                return ElGestor.ObtenerSucursales(numContrato);
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public List<Models.Solicitud_Cliente> VerSolicitudesTiquetePorEstado(String Estado,String ClienteEmpresa)
        {

            AccesoADatos.GestorDeSolicitudesCliente ElGestorDeClientes = new AccesoADatos.GestorDeSolicitudesCliente();
            return ElGestorDeClientes.VerSolicitudesTiquetePorEstado(Estado, ClienteEmpresa);
        }

        public String AgregarSolicitudCliente_EDUS(Models.Solicitud_Cliente LaNuevaSolicitud)
        {
            try
            {
                AccesoADatos.GestorDeSolicitudesCliente ElGestor = new AccesoADatos.GestorDeSolicitudesCliente();
                ElGestor.AgregarSolicitudCliente_EDUS(LaNuevaSolicitud);
                return "Se ha agregado con éxito.";
            }
            catch (Exception error)
            {
                return "Ha ocurrido un error. El Error es: " + error;
            }
        }

        public List<Models.Solicitud_Cliente> ObtenerTiquetesEdus(String Empresa)
        {

            AccesoADatos.GestorDeSolicitudesCliente ElGestorDeClientes = new AccesoADatos.GestorDeSolicitudesCliente();
            return ElGestorDeClientes.ObtenerTiquetesEdus(Empresa);
        }
        public List<Models.Solicitud_Cliente> ObtenerTiquetesEstadoEdus(String Empresa,String Estado)
        {

            AccesoADatos.GestorDeSolicitudesCliente ElGestorDeClientes = new AccesoADatos.GestorDeSolicitudesCliente();
            return ElGestorDeClientes.ObtenerTiquetesEstadoEdus(Empresa,Estado);
        }
    }
}
