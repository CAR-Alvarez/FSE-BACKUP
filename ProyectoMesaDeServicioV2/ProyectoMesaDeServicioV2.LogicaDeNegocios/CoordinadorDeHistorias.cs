using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeHistorias
    {

        public List<Models.Historial.HistoricoVista> ObtenerHistorialDeTiquete(int NumeroTiquete)
        {
            List<Models.Historial.HistoricoVista> ElHistorialDelTiquete = new List<Models.Historial.HistoricoVista>();
            try
            {
                AccesoADatos.GestorDeHistoriales ElGestor = new AccesoADatos.GestorDeHistoriales();
                List<Models.Historial.HistoricoVista> ElHistorial = ElGestor.ObtenerHistorialDeTiquete(NumeroTiquete);
                ElHistorialDelTiquete = ElHistorial.OrderByDescending(History => History.FechaRegistro).ToList();
                return ElHistorialDelTiquete;
            }
            catch (Exception e)
            {
                return null;
            }
        }
        public List<Models.Historial.HistoricoVista> ObtenerHistorialDeTiqueteFSE(int NumeroTiquete)
        {
            List<Models.Historial.HistoricoVista> ElHistorialDelTiquete = new List<Models.Historial.HistoricoVista>();
            try
            {
                AccesoADatos.GestorDeHistoriales ElGestor = new AccesoADatos.GestorDeHistoriales();
                List<Models.Historial.HistoricoVista> ElHistorial = ElGestor.ObtenerHistorialDeTiquete(NumeroTiquete);
                ElHistorialDelTiquete = ElHistorial.OrderByDescending(History => History.FechaModificada).ToList();
                return ElHistorialDelTiquete;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public Models.HistorialDeTiquete ObtenerHistorialTerminado(int NumeroTiquete) {

            try
            {
                AccesoADatos.GestorDeHistoriales ElGestor = new AccesoADatos.GestorDeHistoriales();
                return ElGestor.ObtenerHistorialDeTiqueteTerminado(NumeroTiquete);
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public void Agregar(Models.HistorialDeTiquete LaNuevaHistoria)
        {
            try
            {
                AccesoADatos.GestorDeHistoriales ElGestor = new AccesoADatos.GestorDeHistoriales();
                LaNuevaHistoria.Estado = 1;
                ElGestor.AgregarHistorialDeTiquete(LaNuevaHistoria);
            }
            catch (Exception error)
            {
                String ElError = error.Message.ToString();

            }
        }
        public String Registrar(Models.Historial.HistoricoDelTiquete ElNuevoHistorico)
        {
            AccesoADatos.GestorDeHistoriales ElGestor = new AccesoADatos.GestorDeHistoriales();
            return ElGestor.Registrar(ElNuevoHistorico);
        }
        public String RegistrarGPS(Models.Historial.HistoricoDelTiquete ElNuevoHistorico)
        {
            AccesoADatos.GestorDeHistoriales ElGestor = new AccesoADatos.GestorDeHistoriales();
            return ElGestor.RegistrarGPS(ElNuevoHistorico);
        }
        /// ////// Registrar Inicios de sesion
        public String RegistrarInicioDeSesion(Models.Historial.HistorialDeSesiones ElNuevoHistorico)
        {
            AccesoADatos.GestorDeHistoriales ElGestor = new AccesoADatos.GestorDeHistoriales();
            return ElGestor.RegistrarInicioDeSesion(ElNuevoHistorico);
        }

        public List<Models.Historial.HistoricoVistaInventarios> ObtenerHistorialDeInventarios(int IdUsuario)
        {
            try
            {
                AccesoADatos.GestorDeHistoriales ElGestor = new AccesoADatos.GestorDeHistoriales();
                List<Models.Historial.HistoricoVistaInventarios> ElHistorial = ElGestor.ObtenerHistorialDeInventarios(IdUsuario);
                return ElHistorial;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public List<Models.Historial.HistoricoVistaInventarios> DescargarExcelHistorialInventario(DateTime FechaAComparar,int idUsuario)
        {

            AccesoADatos.GestorDeHistoriales ElGestor= new AccesoADatos.GestorDeHistoriales();

            return ElGestor.DescargarExcelHistorialInventario(FechaAComparar,idUsuario);
        }

        public String ObtenerUltimoUsuario(int IdTiquete)
        {
            AccesoADatos.GestorDeHistoriales ElGestor = new AccesoADatos.GestorDeHistoriales();

            return ElGestor.ObtenerUltimoUsuario(IdTiquete);
        }

        public String ObtenerMotivoPausa(int IdTiquete, int IdUsuario)
        {
            AccesoADatos.GestorDeHistoriales ElGestor = new AccesoADatos.GestorDeHistoriales();

            return ElGestor.ObtenerMotivoPausa(IdTiquete, IdUsuario);
        }
        public int ObtenerCantidadHorasPausado(int IdTiquete, int IdUsuario)
        {
            AccesoADatos.GestorDeHistoriales ElGestor = new AccesoADatos.GestorDeHistoriales();

            return ElGestor.ObtenerCantidadHorasPausado(IdTiquete, IdUsuario);
        }
    }
}
