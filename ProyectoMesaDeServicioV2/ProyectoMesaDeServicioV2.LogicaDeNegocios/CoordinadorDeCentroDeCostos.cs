using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
   public class CoordinadorDeCentroDeCostos
    {

        public List<Models.CentroDeCostos> ObtenerCentroDeCostos()
        {
            AccesoADatos.GestorDeCentroDeCostos ElGestor = new AccesoADatos.GestorDeCentroDeCostos();
            return ElGestor.ObtenerCentroDeCostos();
        }

        public String AgregarCentroCosto(Models.CentroDeCostos ElNuevoCC)
        {
            try
            {
                AccesoADatos.GestorDeCentroDeCostos ElGestorDeCC = new AccesoADatos.GestorDeCentroDeCostos();
                ElGestorDeCC.AgregarCentroCostos(ElNuevoCC);
                return "Se ha agregado con éxito.";
            }
            catch (Exception error)
            {
                return "Ha ocurrido un error. El Error es: " + error;
            }
        }

        public Models.CentroDeCostos ObtenerCentroCostoPorID(int ID)
        {
            AccesoADatos.GestorDeCentroDeCostos ElGestor = new AccesoADatos.GestorDeCentroDeCostos();
            return ElGestor.ObtenerCentroCostoPorID(ID);

        }

        public String ActualizarCentroDeCostos(Models.CentroDeCostos ElCentroDeCostos)
        {
            try
            {
                AccesoADatos.GestorDeCentroDeCostos ElGestor = new AccesoADatos.GestorDeCentroDeCostos();
                Models.CentroDeCostos ElCentroCostosBuscado = new Models.CentroDeCostos();

                //ElClienteBuscado = ElGestorDeClientes.ObtenerCliente(ElCliente.Id);
                // ElGestorDeClientes.ActualizarCliente(ElClienteBuscado);

                ElGestor.ActualizarCentroDeCostos(ElCentroDeCostos);
                return "Se ha actualizado con éxito.";

            }
            catch (Exception error)
            {
                return "Ha ocurrido un error. El Error es: " + error;
            }
        }

        public void EliminarCentroDeCostos(int id)
        {
   
                AccesoADatos.GestorDeCentroDeCostos ElGestorDeCC= new AccesoADatos.GestorDeCentroDeCostos();
                Models.CentroDeCostos ElCentroCostosBuscado = new Models.CentroDeCostos();


            ElCentroCostosBuscado = ElGestorDeCC.ObtenerCentroCostoPorID(id);

            ElCentroCostosBuscado.Estado = 2;
            ElGestorDeCC.InactivarCentroCostos(ElCentroCostosBuscado);
             

        }
 


    }
}
