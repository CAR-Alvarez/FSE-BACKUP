using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeClientes
    {
        public Models.Cliente ObtenerCliente(int id)
        {
            ProyectoMesaDeServicioV2.AccesoADatos.GestorDeClientes ElGestorDeClientes = new AccesoADatos.GestorDeClientes();
            return ElGestorDeClientes.ObtenerCliente(id);
        }
        public Models.Cliente ObtenerClientePorCodigoJDE(String codigoJDE)
        {
            ProyectoMesaDeServicioV2.AccesoADatos.GestorDeClientes ElGestorDeClientes = new AccesoADatos.GestorDeClientes();
            return ElGestorDeClientes.ObtenerClientePorCodigoJDE(codigoJDE);
        }
        public List<Models.Cliente> ObtenerTodosLosClientes()
        {

            AccesoADatos.GestorDeClientes ElGestorDeClientes = new AccesoADatos.GestorDeClientes();
            return ElGestorDeClientes.ObtenerTodosLosClientes();
        }

        public List<Models.Contactos> ObtenerContactosDeCliente(int id)
        {

            AccesoADatos.GestorDeClientes ElGestorDeClientes = new AccesoADatos.GestorDeClientes();
            return ElGestorDeClientes.ObtenerTodosLosContactos(id);
        }

        public List<Models.TelefonosDeClientes> ObtenerTelefonos(int id)
        {

            AccesoADatos.GestorDeClientes ElGestorDeClientes = new AccesoADatos.GestorDeClientes();
            return ElGestorDeClientes.ObtenerTodosLosTelefonosDeContactos(id);
        }

        public String AgregarCliente(Models.Cliente ElNuevoCliente)
        {
            try
            {
                AccesoADatos.GestorDeClientes ElGestorDeClientes = new AccesoADatos.GestorDeClientes();
                ElGestorDeClientes.AgregarCliente(ElNuevoCliente);
                return "Se ha agregado con éxito.";
            }
            catch (Exception error)
            {
                return "Ha ocurrido un error. El Error es: " + error;
            }
        }

        public String ActualizarCliente(Models.Cliente ElCliente)
        {
            try
            {
                AccesoADatos.GestorDeClientes ElGestorDeClientes = new AccesoADatos.GestorDeClientes();
                Models.Cliente ElClienteBuscado = new Models.Cliente();

                //ElClienteBuscado = ElGestorDeClientes.ObtenerCliente(ElCliente.Id);
                // ElGestorDeClientes.ActualizarCliente(ElClienteBuscado);

                ElGestorDeClientes.ActualizarCliente(ElCliente);
                return "Se ha actualizado con éxito.";

            }
            catch (Exception error)
            {
                return "Ha ocurrido un error. El Error es: " + error;
            }
        }

        public String EliminarCliente(string id)
        {
            try
            {
                AccesoADatos.GestorDeClientes ElGestorDeClientes = new AccesoADatos.GestorDeClientes();
                Models.Cliente ElClienteBuscado = new Models.Cliente();


                ElClienteBuscado = ElGestorDeClientes.ObtenerClientePorCodigoJDE(id);

                ElClienteBuscado.Estado = 2;
                ElGestorDeClientes.CambioDeEstado(ElClienteBuscado);
                return "Se ha eliminado con éxito.";

            }
            catch (Exception error)
            {
                return "Ha ocurrido un error. El Error es: " + error;
            }

        }
        //

        public String ObtenerCodigoJDE(String NombreDeEmpresa)
        {
            AccesoADatos.GestorDeClientes ElGestor = new AccesoADatos.GestorDeClientes();
            String Palabra = NombreDeEmpresa.Trim();
            return ElGestor.ObtenerCodigoJDE(Palabra);

        }

        public List<ProyectoMesaDeServicioV2.Models.Cliente> ObtenerClientesPorPatron(String Patron)
        {
            AccesoADatos.GestorDeClientes ElGestor = new AccesoADatos.GestorDeClientes();
            return ElGestor.ObtenerClientesPorPatron(Patron);
        }

        public ProyectoMesaDeServicioV2.Models.Cliente ObtenerClientesPorNombre(String Patron)
        {
            AccesoADatos.GestorDeClientes ElGestor = new AccesoADatos.GestorDeClientes();
            String Palabra = Patron.Trim();
            return ElGestor.ObtenerClientesPorNombre(Palabra);
        }

        public List<Models.Contrato> ObtenerContratosPorCliente(int Usuario)
        {
            AccesoADatos.GestorDeClientes ElGestor = new AccesoADatos.GestorDeClientes();
            return ElGestor.ObtenerContratosporUsuarios(Usuario);
        }
        public List<Models.Contrato> ObtenerContratosPor_Cliente(int Rol)
        {
            AccesoADatos.GestorDeClientes ElGestor = new AccesoADatos.GestorDeClientes();
            return ElGestor.ObtenerContratospor_Contrato(Rol);
        }

        public double ObtenerSlaPorPrioridad(String Prioridad, String Cliente)
        {
            AccesoADatos.GestorDeClientes ElGestor = new AccesoADatos.GestorDeClientes();
            return ElGestor.ObtenerSlaPorPrioridad(Prioridad, Cliente);
        }
    }
}
