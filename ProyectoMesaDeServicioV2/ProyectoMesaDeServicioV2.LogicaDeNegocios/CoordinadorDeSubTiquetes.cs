using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeSubTiquetes
    {
        public List<Models.SubTiquetes.ServiciosParaSubTiquetes> ObtenerColasPorCentroDeCostos(int NumeroDeSolicitud)
        {
                AccesoADatos.GestorDeSubTiquetes elGestor = new AccesoADatos.GestorDeSubTiquetes();
                return elGestor.ObtenerServiciosSolicitados(NumeroDeSolicitud);
        }
        public String Registrar_SubTiquete(List<Models.SubTiquetes.SubTiquete> LaListaDeSubTiquetes) 
        {
            AccesoADatos.GestorDeSubTiquetes elGestor = new AccesoADatos.GestorDeSubTiquetes();
            return elGestor.Registrar_SubTiquete(LaListaDeSubTiquetes);
        }
        public String Concluir_Asignacion(int Asignacion, int Tiquete, int consecutivo, DateTime FechaDeCierre,String DetalleDeCierre)
        {
            int EstadoDeSubTiquete = (int)ProyectoMesaDeServicioV2.Models.SubTiquetes.EstadoDelSubTiquete.Terminada;
            int EstadoDeAsignacion = (int)EstadoDeLaAsignacion.Terminada;
            AccesoADatos.GestorDeSubTiquetes ElGestor = new AccesoADatos.GestorDeSubTiquetes();
            return ElGestor.Concluir_Asignacion(Asignacion,Tiquete,consecutivo,FechaDeCierre, EstadoDeAsignacion,
            EstadoDeSubTiquete, DetalleDeCierre);
        }
        public int ObtenerCantidadDeSubTiquetesEnEstadoEnProceso(int IdTiquete) 
        {
            AccesoADatos.GestorDeSubTiquetes elGestor = new AccesoADatos.GestorDeSubTiquetes();
            return elGestor.ObtenerCantidadDeSubTiquetesEnEstadoEnProceso(IdTiquete);
        }
        public String ObtenerDetalleConcluidoSubTiquete(int Consecutivo, int IdTiquete) 
        {
            AccesoADatos.GestorDeSubTiquetes ElGestor = new AccesoADatos.GestorDeSubTiquetes();
            return ElGestor.ObtenerDetalleConcluidoSubTiquete(Consecutivo,IdTiquete);
        }
    }
}
