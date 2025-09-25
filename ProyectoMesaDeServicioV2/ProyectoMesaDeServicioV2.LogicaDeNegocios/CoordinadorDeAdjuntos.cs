using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
   public class CoordinadorDeAdjuntos
    {
        public List<Models.AdjuntosDelTiquete> ObtenerAdjuntos(int IdTiquete)
        {
            AccesoADatos.GestorDeAdjuntos ElGestor = new AccesoADatos.GestorDeAdjuntos();
            return ElGestor.ObtenerAdjuntosPorTiquete(IdTiquete);
        }
        public Models.AdjuntosDelTiquete ObtenerAdjuntosPorRuta(String Ruta)
        {
            AccesoADatos.GestorDeAdjuntos ElGestor = new AccesoADatos.GestorDeAdjuntos();
            return ElGestor.ObtenerAdjuntosPorRuta(Ruta);
        }

        public void Agregar(Models.AdjuntosDelTiquete ElNuevoAdjunto)
        {
            try
            {
                AccesoADatos.GestorDeAdjuntos ElGestor = new AccesoADatos.GestorDeAdjuntos();
                ElNuevoAdjunto.Estado =1;
                ElGestor.Agregar(ElNuevoAdjunto);
            }
            catch (Exception error)
            {
                String ElError = error.Message.ToString();

            }
        }

        public void CambiarAEstadoEliminada(Models.AdjuntosDelTiquete ElAdjunto)
        {
            AccesoADatos.GestorDeAdjuntos ElGestor = new AccesoADatos.GestorDeAdjuntos();

            ElAdjunto.Estado = 2;
            ElGestor.CambiarEstado(ElAdjunto);

        }

        public int ObtenerCantidadAdjuntos(int IdObservacion)
        {
            AccesoADatos.GestorDeAdjuntos ElGestor = new AccesoADatos.GestorDeAdjuntos();
            int TotalAdjuntos = ElGestor.ObtenerCantidadAdjuntos(IdObservacion);
            return TotalAdjuntos;
        }
    }
}
