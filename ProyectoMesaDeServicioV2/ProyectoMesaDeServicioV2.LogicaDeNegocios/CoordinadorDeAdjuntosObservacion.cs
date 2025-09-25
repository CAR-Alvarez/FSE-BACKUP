using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeAdjuntosObservacion
    {
        public List<Models.AdjuntoObservacion> ObtenerAdjuntosTecnico(int idTiquete)
        {
            try
            {
                AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntosObservacion = new AccesoADatos.GestorDeAdjuntosObservacioncs();
                return ElGestorDeAdjuntosObservacion.ObtenerAdjuntosTecnico(idTiquete);
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public List<Models.AdjuntoObservacion> ObtenerObservacionesDelTecnico(int idTecnico,int IdTiquete)
        {

            AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosObservacioncs();
            return ElGestorDeAdjuntoObservaciones.ObtenerObservacionesDelTecnico(idTecnico, IdTiquete);
        }
        public List<Models.AdjuntoObservacion> ObtenerObservaciones_DelTecnico(int idTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosObservacioncs();
            return ElGestorDeAdjuntoObservaciones.ObtenerObservaciones_DelTecnico(idTecnico, IdTiquete);
        }
        public List<Models.AdjuntoObservacion> ObtenerArchivoDeObservacion(int registro)
        {

            AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosObservacioncs();
            return ElGestorDeAdjuntoObservaciones.ObtenerArchivoDeObservacion(registro);
        }

        public List<Models.AdjuntoObservacion> ObtenerObservacionesDelTecnico_Tiquete(int idTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosObservacioncs();
            return ElGestorDeAdjuntoObservaciones.ObtenerObservacionesDelTecnico_Tiquete(idTecnico, IdTiquete);
        }
        /// <summary>
        /// SE COLOCA PARA LAS SOLICITUDES DE CLIENTES
        /// </summary>
        /// <param name="IdTiquete"></param>
        /// <returns></returns>
        public List<Models.AdjuntoObservacion> ObtenerTiqueteAdjuntos(int idTiquete)
        {
            try
            {
                AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntosObservacion = new AccesoADatos.GestorDeAdjuntosObservacioncs();
                return ElGestorDeAdjuntosObservacion.ObtenerTiqueteAdjuntos(idTiquete);
            }
            catch (Exception e)
            {
                return null;
            }
        }
        public List<Models.AdjuntoObservacion> ObtenerObservacionesDelTecnico(int IdTiquete)
        {

            AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosObservacioncs();
            return ElGestorDeAdjuntoObservaciones.ObtenerObservacionesDelTecnico(IdTiquete);
        }
        public List<Models.AdjuntoObservacion> ObtenerObservaciones_DelTecnico(int IdTiquete)
        {

            AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosObservacioncs();
            return ElGestorDeAdjuntoObservaciones.ObtenerObservaciones_DelTecnico( IdTiquete);
        }

        public List<Models.AdjuntoObservacion> ObtenerAdjuntosDelTecnico(int IdObservacion)
        {

            AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosObservacioncs();
            return ElGestorDeAdjuntoObservaciones.ObtenerAdjuntosDelTecnico(IdObservacion);
        }

        public List<Models.AdjuntoObservacion> DetalleEquiposSalientes(int IdTiquete)
        {

            AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosObservacioncs();
            return ElGestorDeAdjuntoObservaciones.DetalleEquiposSaliente(IdTiquete);
        }

        public List<Models.AdjuntoObservacion> DetalleEquiposEntrante(int IdTiquete)
        {

            AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosObservacioncs();
            return ElGestorDeAdjuntoObservaciones.DetalleEquiposEntrante(IdTiquete);
        }

        public Models.ObservacionesDelTecnico ObtenerUltimaObservacion(int IdTiquete)
        {

            AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosObservacioncs();
            return ElGestorDeAdjuntoObservaciones.ObtenerUltimaObservacion(IdTiquete);
        }

        public List<Models.AdjuntoObservacion> ObtenerFirmaDeObservacion(int Tiquete)
        {

            AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosObservacioncs();
            return ElGestorDeAdjuntoObservaciones.ObtenerArchivoDeObservacion(Tiquete);
        }

        public List<Models.AdjuntoObservacion> ObtenerAdjuntosTecnicoSolicitud(int idTiquete)
        {
            try
            {
                AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntosObservacion = new AccesoADatos.GestorDeAdjuntosObservacioncs();
                return ElGestorDeAdjuntosObservacion.ObtenerAdjuntosTecnicoSolicitud(idTiquete);
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public List<Models.AdjuntoObservacion> ObtenerObservacionesDelTecnicoxSolicitud(int idTecnico, int IdSolicitud, int tipoSolicitud)
        {

            AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosObservacioncs();
            return ElGestorDeAdjuntoObservaciones.ObtenerObservacionesDelTecnicoxSolicitud(idTecnico, IdSolicitud, tipoSolicitud);
        }

        public void AgregarTiquete_ObservacionesSolicitud (int IdTiquete, int IdSolicitud, int TipoSolicitud)
        {

            AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosObservacioncs();
            ElGestorDeAdjuntoObservaciones.AgregarTiquete_ObservacionesSolicitud(IdTiquete, IdSolicitud, TipoSolicitud);
        }

        public List<Models.AdjuntoObservacion> ObtenerAdjuntosDelTecnicoxSolicitud(int IdObservacion)
        {

            AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosObservacioncs();
            return ElGestorDeAdjuntoObservaciones.ObtenerAdjuntosDelTecnicoxSolicitud(IdObservacion);
        }
        public List<Models.AdjuntoObservacion> ObtenerAdjuntosDelTiquete(int IdTiquete)
        {

            AccesoADatos.GestorDeAdjuntosObservacioncs ElGestorDeAdjuntoObservaciones = new AccesoADatos.GestorDeAdjuntosObservacioncs();
            return ElGestorDeAdjuntoObservaciones.ObtenerAdjuntosDelTiquete(IdTiquete);
        }
    }
}
