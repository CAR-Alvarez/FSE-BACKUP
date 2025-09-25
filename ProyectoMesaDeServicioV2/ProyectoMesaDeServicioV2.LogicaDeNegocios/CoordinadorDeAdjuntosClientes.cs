using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeAdjuntosClientes
    {
        public String AgregarAdjuntoObservacion(String Observacion,int Tipo, String Nombre,String Extension, String Adjunto,String Siga,int IdUsuario)
        {
            AccesoADatos.GestorDeAdjuntosClientes ElGestor = new AccesoADatos.GestorDeAdjuntosClientes();

            return ElGestor.AgregarAdjunto(Observacion, Tipo, Nombre,Extension, Adjunto,Siga,IdUsuario);

        }
     
        //METODOS BUSCADOR DE ADJUNTOS
        public List<Models.AdjuntosCliente> BuscarAdjuntosCliente(String Siga)
        {
            AccesoADatos.GestorDeAdjuntosClientes ElGestor = new AccesoADatos.GestorDeAdjuntosClientes();
            return ElGestor.BuscarAdjuntosCliente(Siga);
        }
     
        public List<Models.AdjuntosCliente> ObtenerArchivo(int registro)
        {

            AccesoADatos.GestorDeAdjuntosClientes ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosClientes();
            return ElGestorDeAdjuntoObservaciones.ObtenerArchivo(registro);
        }
      
        public List<Models.AdjuntosCliente> BuscarExisteSiga(String Siga)
        {
            AccesoADatos.GestorDeAdjuntosClientes ElGestor = new AccesoADatos.GestorDeAdjuntosClientes();
            return ElGestor.BuscarExisteSiga(Siga);
        }
    }
}
