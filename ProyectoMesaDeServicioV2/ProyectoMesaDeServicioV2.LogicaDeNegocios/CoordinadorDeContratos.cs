using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeContratos
    {

        public Models.Contrato ObtenerContrato(String NumeroDeContrato) {
            try
            {
                AccesoADatos.GestorDeContratos ElGestorDeContratos = new AccesoADatos.GestorDeContratos();
                return ElGestorDeContratos.ObtenerContrato(NumeroDeContrato);
            }
            catch (Exception error)
            {
                return null;
            }
            }

        public Models.Contrato ObtenerContratoDelClienteJDE(int IdCliente)
        {
            try
            {
                AccesoADatos.GestorDeContratos ElGestorDeContratos = new AccesoADatos.GestorDeContratos();
                return ElGestorDeContratos.ObtenerContratoPorCodigoJdeDelCliente(IdCliente);
            }
            catch (Exception error)
            {
                return null;
            }
        }

        public List<Models.Contrato> ObtenerContratosDelCliente(int IdCliente)
        {

            AccesoADatos.GestorDeContratos ElGestorDeContratos = new AccesoADatos.GestorDeContratos();
            return ElGestorDeContratos.ObtenerContratosDelCliente(IdCliente);
        }

        public Models.Contrato Obtener_Contrato(String NumeroDeContrato)
        {
            try
            {
                AccesoADatos.GestorDeContratos ElGestorDeContratos = new AccesoADatos.GestorDeContratos();
                return ElGestorDeContratos.Obtener_Contrato(NumeroDeContrato);
            }
            catch (Exception error)
            {
                return null;
            }
        }

        public List<Models.Contrato> ObtenerTodosLosContratos()
        {

            AccesoADatos.GestorDeContratos ElGestorDeContratos = new AccesoADatos.GestorDeContratos();
            return ElGestorDeContratos.ObtenerTodosLosContratos();
        }
        public String DesactivarContrato(int id)
        {
            try
            {
                AccesoADatos.GestorDeContratos ElGestorDeContratos = new AccesoADatos.GestorDeContratos();
               
               int Estado = 2;
                ElGestorDeContratos.CambioDeEstado(id, Estado);
                return "Se ha eliminado con éxito.";

            }
            catch (Exception error)
            {
                return "Ha ocurrido un error. El Error es: " + error;
            }

        }

        public String ActualizarContrato(Models.Contrato ElContrato)
        {
            try
            {
                AccesoADatos.GestorDeContratos ElGestorDeContratos= new AccesoADatos.GestorDeContratos();
                ElGestorDeContratos.ActualizarContrato(ElContrato);
                return "Se ha actualizado con éxito.";

            }
            catch (Exception error)
            {
                return "Ha ocurrido un error. El Error es: " + error;
            }
        }
        public Models.Contrato ObtenerContratoPorID(int id)
        {

            AccesoADatos.GestorDeContratos ElGestorDeContratos = new AccesoADatos.GestorDeContratos();
            return ElGestorDeContratos.ObtenerContratoPorID(id);
        }
    }
}
