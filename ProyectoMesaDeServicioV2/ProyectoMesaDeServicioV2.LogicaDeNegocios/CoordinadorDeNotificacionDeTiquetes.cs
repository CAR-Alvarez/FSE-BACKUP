using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
   public class CoordinadorDeNotificacionDeTiquetes
    {

        public List<Models.NotificacionTiquete> ObtenerNotificacionesDelTiquete(int IdTiquete) {
            AccesoADatos.GestorDeNotificacionDeTiquete ElGestor = new AccesoADatos.GestorDeNotificacionDeTiquete();
            List<Models.NotificacionTiquete> LaListaDeNotificaciones = ElGestor.ObtenerNotificacionesPorTiquete(IdTiquete);
            List<Models.NotificacionTiquete> LaListaDeNotificacionesOrdenada = new List<Models.NotificacionTiquete>();

            LaListaDeNotificacionesOrdenada = LaListaDeNotificaciones.OrderByDescending(Notificacion => Notificacion.Id).ToList();
            return LaListaDeNotificacionesOrdenada;

        }

        public void AgregarNotificacion(Models.NotificacionTiquete LaNotificacionDelTiquete) {

            AccesoADatos.GestorDeNotificacionDeTiquete ElGestor = new AccesoADatos.GestorDeNotificacionDeTiquete();
            ElGestor.Agregar(LaNotificacionDelTiquete);
        }

        public List<Models.NotificacionTiquete> ObtenerNotasClienteTiquete(int IdTiquete)
        {
            AccesoADatos.GestorDeNotificacionDeTiquete ElGestor = new AccesoADatos.GestorDeNotificacionDeTiquete();
            List<Models.NotificacionTiquete> LaListaDeNotificaciones = ElGestor.ObtenerNotasClientePorTiquete(IdTiquete);
            List<Models.NotificacionTiquete> LaListaDeNotificacionesOrdenada = new List<Models.NotificacionTiquete>();

            LaListaDeNotificacionesOrdenada = LaListaDeNotificaciones.OrderByDescending(Notificacion => Notificacion.Id).ToList();
            return LaListaDeNotificacionesOrdenada;

        }

        public void AgregarNotasCliente(Models.NotificacionTiquete LaNotificacionDelTiquete)
        {

            AccesoADatos.GestorDeNotificacionDeTiquete ElGestor = new AccesoADatos.GestorDeNotificacionDeTiquete();
            ElGestor.AgregarNotaCliente(LaNotificacionDelTiquete);
        }

        public int ObtenerTiqueteSinAsignar()
        {
            AccesoADatos.GestorDeNotificacionDeTiquete ElGestor = new AccesoADatos.GestorDeNotificacionDeTiquete();
            int Cantidad;
            return Cantidad = ElGestor.ObtenerTiqueteSinAsignar();

        }
      
        public List<Models.NotificacionTiquete> VerTodasLasNotificaciones()
        {
            AccesoADatos.GestorDeNotificacionDeTiquete ElGestor = new AccesoADatos.GestorDeNotificacionDeTiquete();
            List<Models.NotificacionTiquete> LaListaDeNotificaciones = ElGestor.VerTodasLasNotificaciones();
            List<Models.NotificacionTiquete> LaListaDeNotificacionesOrdenada = new List<Models.NotificacionTiquete>();

            LaListaDeNotificacionesOrdenada = LaListaDeNotificaciones.OrderByDescending(Notificacion => Notificacion.Id).ToList();
            return LaListaDeNotificacionesOrdenada;

        }

        public int ObtenerNotas()
        {
            AccesoADatos.GestorDeNotificacionDeTiquete ElGestor = new AccesoADatos.GestorDeNotificacionDeTiquete();
            int Cantidad;
            return Cantidad = ElGestor.ObtenerNotas();

        }
    }
}
