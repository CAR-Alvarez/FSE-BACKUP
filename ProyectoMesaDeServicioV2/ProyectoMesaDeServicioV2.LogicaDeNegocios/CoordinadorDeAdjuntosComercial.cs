using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeAdjuntosComercial
    {
        //BUSQUEDA DE ADJUNTOS PARTE COMERCIAL
        public String AgregarAdjuntoObservacionComercial(String Observacion, int Tipo, String Nombre, String Extension, String Adjunto, String NumSolicitud, int IdUsuario)
        {
            AccesoADatos.GestorDeAdjuntosComercial ElGestor = new AccesoADatos.GestorDeAdjuntosComercial();

            return ElGestor.AgregarAdjuntoComercial(Observacion, Tipo, Nombre, Extension, Adjunto, NumSolicitud, IdUsuario);

        }
        public List<Models.AdjuntosComercial> BuscarAdjuntosComercial(String NumSolicitud)
        {
            AccesoADatos.GestorDeAdjuntosComercial ElGestor = new AccesoADatos.GestorDeAdjuntosComercial();
            return ElGestor.BuscarAdjuntosComercial(NumSolicitud);
        }
        public List<Models.AdjuntosComercial> Obtener_Archivo(int registro)
        {

            AccesoADatos.GestorDeAdjuntosComercial ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosComercial();
            return ElGestorDeAdjuntoObservaciones.Obtener_Archivo(registro);
        }
        public List<Models.AdjuntosComercial> ObtenerSolicitudesAdjuntos(int consecutivo)
        {
            try
            {
                AccesoADatos.GestorDeAdjuntosComercial ElGestor = new AccesoADatos.GestorDeAdjuntosComercial();
                return ElGestor.ObtenerSolicitudAdjuntos(consecutivo);
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public List<Models.AdjuntosComercial> ObtenerListaAdjuntosComercial(int consecutivo)
        {

            AccesoADatos.GestorDeAdjuntosComercial ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosComercial();
            return ElGestorDeAdjuntoObservaciones.ObtenerListaAdjuntosComercial(consecutivo);
        }

        public int ObtenerSolicitudxTiquete(int IdTiquete, int TipoSolicitud)
        {            
            AccesoADatos.GestorDeAdjuntosComercial ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosComercial();
            return ElGestorDeAdjuntoObservaciones.ObtenerSolicitudxTiquete(IdTiquete, TipoSolicitud);
        }

        public List<Models.AdjuntosComercial> ObtenerSolicitudesAdjuntosTiquete(int consecutivo)
        {
            try
            {
                AccesoADatos.GestorDeAdjuntosComercial ElGestor = new AccesoADatos.GestorDeAdjuntosComercial();
                return ElGestor.ObtenerSolicitudAdjuntosxTiquete(consecutivo);
            }
            catch (Exception e)
            {
                return null;
            }
        }

    }
}
