using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeTecnicoTiquete
    {
        public void ObtenerIdTecnico(Models.TecnicoTiquete LaAsignacion)
        {

            AccesoADatos.GestorDeTecnicoTiquete ElGestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            ElGestorDeAsignaciones.ObtenerIdTecnico(LaAsignacion);
        }

        public void AsignarTecnico(Models.TecnicoTiquete LaAsignacion)
        {

            AccesoADatos.GestorDeTecnicoTiquete ElGestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            LaAsignacion.Estado = 1;
            ElGestorDeAsignaciones.AsignarTecnico(LaAsignacion);
        }

        public Models.TecnicoTiquete ObtenerAsignacion(int IdTecnico, int IdTiquete)
        {
            ProyectoMesaDeServicioV2.AccesoADatos.GestorDeTecnicoTiquete ElGestor = new AccesoADatos.GestorDeTecnicoTiquete();
            return ElGestor.ObtenerAsignacion(IdTecnico, IdTiquete);
        }

        public List<Models.TecnicoTiquete> ObtenerListaDeAsignaciones(int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete ElGestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();

            return ElGestorDeAsignaciones.VerAsignaciones(IdTiquete);
        }
        public List<Models.TecnicoTiquete> ObtenerListaDeAsignacionesApi(int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete ElGestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();

            return ElGestorDeAsignaciones.VerAsignacionesApi(IdTiquete);
        }

        public int ObtenerCantidadDeTecnicosEnAsignacionEdus(int NumeroDeTiquete)
        {
            AccesoADatos.GestorDeTecnicoTiquete ElGestor = new AccesoADatos.GestorDeTecnicoTiquete();
            return ElGestor.ObtenerCantidadDeTecnicosEnUnaAsignacionEdus(NumeroDeTiquete);
        }
        public int ObtenerCantidadDeTecnicosEnAsignacion(int NumeroDeTiquete)
        {
            AccesoADatos.GestorDeTecnicoTiquete ElGestor = new AccesoADatos.GestorDeTecnicoTiquete();
            return ElGestor.ObtenerCantidadDeTecnicosEnUnaAsignacionGeneral(NumeroDeTiquete);
        }
        public Boolean ValidarLiderzagoDeTecnico(int IdTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete ElGestor = new AccesoADatos.GestorDeTecnicoTiquete();
            return ElGestor.ValidarLiderazgoDeTecnico(IdTecnico, IdTiquete);
        }
        public int ObtenerTecnicoLider(int NumeroTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete ElGestor = new AccesoADatos.GestorDeTecnicoTiquete();
            return ElGestor.ObtenerTecnicoLider(NumeroTiquete);
        }
        public int ObtenerTecnicoLiderCerrado(int NumeroTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete ElGestor = new AccesoADatos.GestorDeTecnicoTiquete();
            return ElGestor.ObtenerTecnicoLiderCerrado(NumeroTiquete);
        }
        public void Desasignar(Models.TecnicoTiquete LaAsignacion)
        {

            AccesoADatos.GestorDeTecnicoTiquete ElGestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.Desasignado;
            ElGestorDeAsignaciones.CambioDeEstadoDesasignar(LaAsignacion);
        }
        public void AgregarUsuarioTiquete(int IdTiquete, int IdTecnico)
        {
            AccesoADatos.GestorDeTecnicoTiquete ElGestorDetecnicos = new AccesoADatos.GestorDeTecnicoTiquete();
            ElGestorDetecnicos.AgregarUsuarioATiquete(IdTiquete, IdTecnico);
        }
        public List<Models.TecnicoTiquete> ListaDeAsignaciones(int IdTecnico)
        {
            AccesoADatos.GestorDeTecnicoTiquete ElGestorDetecnicos = new AccesoADatos.GestorDeTecnicoTiquete();
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = ElGestorDetecnicos.ObtenerTiquetesEnEstadoAsignadoAPI(IdTecnico);
            return LaListaDeAsignaciones;
        }
        public List<Models.TecnicoTiquete> ListaDeAsignaciones(int IdTecnico, int IdTiquete)
        {
            AccesoADatos.GestorDeTecnicoTiquete ElGestorDetecnicos = new AccesoADatos.GestorDeTecnicoTiquete();
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = ElGestorDetecnicos.ObtenerTiquetesEnEstadoAsignadoAPI(IdTecnico, IdTiquete);
            return LaListaDeAsignaciones;
        }
        public List<Models.TecnicoTiquete> ListaDeAsignacionesGerencia()
        {
            AccesoADatos.GestorDeTecnicoTiquete ElGestorDetecnicos = new AccesoADatos.GestorDeTecnicoTiquete();
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = ElGestorDetecnicos.ObtenerAsignacionesEnEstadoAsignadoAPI();
            return LaListaDeAsignaciones;
        }
        public List<Models.TecnicoTiquete> ListaDeEnProcesoApi(int IdTecnico)
        {
            AccesoADatos.GestorDeTecnicoTiquete ElGestorDetecnicos = new AccesoADatos.GestorDeTecnicoTiquete();
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = ElGestorDetecnicos.ObtenerTiquetesEnProcesoAPI(IdTecnico);
            return LaListaDeAsignaciones;
        }
        public List<Models.TecnicoTiquete> ListaDeEnPausaApi(int IdTecnico)
        {
            AccesoADatos.GestorDeTecnicoTiquete ElGestorDetecnicos = new AccesoADatos.GestorDeTecnicoTiquete();
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = ElGestorDetecnicos.ObtenerTiquetesEnPausaAPI(IdTecnico);
            return LaListaDeAsignaciones;
        }

        public List<Models.TecnicoTiquete> ListaDeEnTraladoApi(int IdTecnico)
        {
            AccesoADatos.GestorDeTecnicoTiquete ElGestorDetecnicos = new AccesoADatos.GestorDeTecnicoTiquete();
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = ElGestorDetecnicos.ObtenerTiquetesEnTrasladoAPI(IdTecnico);
            return LaListaDeAsignaciones;
        }

        public List<Models.TecnicoTiquete> ObtenerTodosLosTiquetesDiferidosTecnicoApi(int IdTecnico)
        {
            AccesoADatos.GestorDeTecnicoTiquete ElGestorDetecnicos = new AccesoADatos.GestorDeTecnicoTiquete();
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = ElGestorDetecnicos.ObtenerTodosLosTiquetesDiferidosTecnicoApi(IdTecnico);
            return LaListaDeAsignaciones;
        }

        public List<Models.TecnicoTiquete> ObtenerTodosLosTiquetesEsperaPartesApi(int IdTecnico)
        {
            AccesoADatos.GestorDeTecnicoTiquete ElGestorDetecnicos = new AccesoADatos.GestorDeTecnicoTiquete();
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = ElGestorDetecnicos.ObtenerTodosLosTiquetesEsperaPartesApi(IdTecnico);
            return LaListaDeAsignaciones;
        }

        public int ObtenerTiqueteEnAtencionAPI(int IdTecnico)
        {

            AccesoADatos.GestorDeTecnicoTiquete ElGestorDetecnicos = new AccesoADatos.GestorDeTecnicoTiquete();
            return ElGestorDetecnicos.ObtenerTiqueteEnAtencionAPI(IdTecnico);

        }
        public int ObtenerEstadoAsignacionAPI(int IdTiquete, int IdTecnico)
        {

            AccesoADatos.GestorDeTecnicoTiquete ElGestorDetecnicos = new AccesoADatos.GestorDeTecnicoTiquete();
            return ElGestorDetecnicos.ObtenerEstadoAsignacionAPI(IdTecnico, IdTiquete);
        }
        public List<Models.TecnicoTiquete> ObtenerTecnicosPorTiquete(int IdTiquete)
        {
            AccesoADatos.GestorDeTecnicoTiquete ElGestorDetecnicos = new AccesoADatos.GestorDeTecnicoTiquete();
            List<Models.TecnicoTiquete> LaListaDeTecnicos = ElGestorDetecnicos.ObtenerTecnicosPorTiquete(IdTiquete);
            return LaListaDeTecnicos;
        }
        public void CambiarAEstadoAsignado(Models.TecnicoTiquete LaAsignacion)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.Asignada;
            GestorDeAsignaciones.CambiarEstadoAsignacion(LaAsignacion);

        }
        public void ActualizarRolAsignacion(Models.TecnicoTiquete LaAsignacion)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            GestorDeAsignaciones.ActualizarAsignacion(LaAsignacion);

        }
        public void ActualizarAsignacion(Models.TecnicoTiquete LaAsignacion)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.Asignada;
            GestorDeAsignaciones.CambiarEstadoAsignacion(LaAsignacion);
        }
        public void CambiarAEstadoAAsignado(int IdTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            LaAsignacion.IdTecnico = IdTecnico;
            LaAsignacion.IdTiquete = IdTiquete;
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.Asignada;
            GestorDeAsignaciones.CambiarEstadoAPI(LaAsignacion);

        }
        public void CambiarAEstadoAVisto(int IdTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            LaAsignacion.IdTecnico = IdTecnico;
            LaAsignacion.IdTiquete = IdTiquete;
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.Visto;
            GestorDeAsignaciones.CambiarEstadoAPI(LaAsignacion);

        }
        public void CambiarAEstadoAEnProceso(int IdTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            LaAsignacion.IdTecnico = IdTecnico;
            LaAsignacion.IdTiquete = IdTiquete;
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.EnProceso;
            GestorDeAsignaciones.CambiarEstadoAPI(LaAsignacion);

        }
        public void CambiarAEstadoEnTraslado(int IdTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            LaAsignacion.IdTecnico = IdTecnico;
            LaAsignacion.IdTiquete = IdTiquete;
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.EnTraslado;
            GestorDeAsignaciones.CambiarEstadoAPI(LaAsignacion);

        }
        public void CambiarAEstadoEnPausa(int IdTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            LaAsignacion.IdTecnico = IdTecnico;
            LaAsignacion.IdTiquete = IdTiquete;
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.EnPausa;
            GestorDeAsignaciones.CambiarEstadoAPI(LaAsignacion);

        }
        public void CambiarAEstadoAAtendiendo(int IdTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            LaAsignacion.IdTecnico = IdTecnico;
            LaAsignacion.IdTiquete = IdTiquete;
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.Atendiendo;
            GestorDeAsignaciones.CambiarEstadoAPI(LaAsignacion);

        }
        public void CambiarAEstadoTerminada(int IdTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            LaAsignacion.IdTecnico = IdTecnico;
            LaAsignacion.IdTiquete = IdTiquete;
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.Terminada;
            GestorDeAsignaciones.CambiarEstadoAPI(LaAsignacion);
        }
        public List<Models.TecnicoTiquete> AsignacionesSinEstadoTerminada(int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            List<Models.TecnicoTiquete> LaListaOrdenada = new List<Models.TecnicoTiquete>();
            LaAsignacion.IdTiquete = IdTiquete;
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.Terminada;
            List<Models.TecnicoTiquete> LaListaDeTiquetes = GestorDeAsignaciones.ObtenerTiquetesEstadoAPI(LaAsignacion);
            return LaListaDeTiquetes;
        }
        public Models.Estados ObtenerEstadoTiquete(int IdTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            LaAsignacion.IdTiquete = IdTiquete;
            LaAsignacion.IdTecnico = IdTecnico;
            Models.Estados LaListaDeEstados = GestorDeAsignaciones.ObtenerEstadosTiquete(LaAsignacion);
            return LaListaDeEstados;
        }

        public Models.Tecnico ObtenerInfoTecnico(int IdTecnico)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();         
            Models.Tecnico Tecnico = GestorDeAsignaciones.ObtenerInfoTecnico(IdTecnico);
            return Tecnico;
        }
        public List<Models.Estados> ObtenerCantidadEstadoTiquete(int IdTecnico)
        {
            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            LaAsignacion.IdTecnico = IdTecnico;
            List<Models.Estados> LaListaDeEstados = GestorDeAsignaciones.ObtenerCantidadEstadosTiquete(LaAsignacion);
            return LaListaDeEstados;
        }
        public List<Models.Estados> ObtenerCantidadEstadoTiqueteFSE(int IdTecnico)
        {
            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            LaAsignacion.IdTecnico = IdTecnico;
            List<Models.Estados> LaListaDeEstados = GestorDeAsignaciones.ObtenerCantidadEstadosTiqueteFSE(LaAsignacion);
            return LaListaDeEstados;
        }
        public void CambiarAEstadoEscalado(int IdTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            LaAsignacion.IdTecnico = IdTecnico;
            LaAsignacion.IdTiquete = IdTiquete;
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.Escalado;
            GestorDeAsignaciones.CambiarEstadoAPI(LaAsignacion);

        }
        public Boolean ValidarAsignaciones(int IdTecnico)
        {
            try
            {
                AccesoADatos.GestorDeTecnicoTiquete ElGestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
                return ElGestorDeAsignaciones.ValidarTiqueteEnAsignacion(IdTecnico);
            }
            catch (Exception error)
            {
                return true;
            }
        }
        public void CambiarAEstadoReprogramarVisita(int IdTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            LaAsignacion.IdTecnico = IdTecnico;
            LaAsignacion.IdTiquete = IdTiquete;
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.ReprogramarAtencion;
            GestorDeAsignaciones.CambiarEstadoAPI(LaAsignacion);

        }
        public void CambiarAsignaciónAEstadoReprogramarEsperaDePartes(int IdTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            LaAsignacion.IdTecnico = IdTecnico;
            LaAsignacion.IdTiquete = IdTiquete;
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.Escalado;
            GestorDeAsignaciones.CambiarEstadoAPI(LaAsignacion);

        }
        public void CambiarAsignacionAReasignado(int IdTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            LaAsignacion.IdTecnico = IdTecnico;
            LaAsignacion.IdTiquete = IdTiquete;
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.Asignada;
            GestorDeAsignaciones.CambiarEstadoAPI(LaAsignacion);

        }
        public void CambiarAsignacionADiferido(int IdTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            LaAsignacion.IdTecnico = IdTecnico;
            LaAsignacion.IdTiquete = IdTiquete;
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.Diferido;
            GestorDeAsignaciones.CambiarEstadoAPI(LaAsignacion);

        }
        public void CambiarAsignacionPorCancelacionDelTiquete(int IdTecnico, int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            LaAsignacion.IdTecnico = IdTecnico;
            LaAsignacion.IdTiquete = IdTiquete;
            LaAsignacion.Estado = (int)EstadoDeLaAsignacion.Cancelado;
            GestorDeAsignaciones.CambiarEstadoAPI(LaAsignacion);

        }

        // ///////////// ASIGNACIONES WEB
        // /////////////////////////////////////////////////////////////////
        public List<Models.Tiquete> ListaDeAsignacionesWeb(int IdUsuario)
        {
            AccesoADatos.GestorDeTecnicoTiquete ElGestor = new AccesoADatos.GestorDeTecnicoTiquete();
            return ElGestor.ListaDeAsignacionesWeb(IdUsuario);
        }
        public List<Models.Tiquete> ListaDeAsignacionesWebTerminadas(int IdUsuario, String FechaInicio, String FechaFinal)
        {
            AccesoADatos.GestorDeTecnicoTiquete ElGestor = new AccesoADatos.GestorDeTecnicoTiquete();
            return ElGestor.ListaDeAsignacionesWebTerminadas(IdUsuario, FechaInicio, FechaFinal);
        }

        public List<Models.Historial.HistoricoVista> ObtenerHistorialDeTiquete(int NumeroTiquete)
        {
            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            List<Models.Historial.HistoricoVista> ElHistorial = GestorDeAsignaciones.ObtenerHistorialDeTiquete(NumeroTiquete);
            return ElHistorial;
        }

        public List<Models.TecnicoTiquete> AsignacionesTieneEstadoTerminada(int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            List<Models.TecnicoTiquete> LaListaDeTiquetes = GestorDeAsignaciones.ObtenerTieneTerminadoTiquete(IdTiquete);
            return LaListaDeTiquetes;
        }
        public Boolean ObtenerCondicionTecnico(int IdTiquete, int IdTecnico)
        {


            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            Boolean Condicion = GestorDeAsignaciones.ObtenerCondicionTecnico(IdTiquete, IdTecnico);
            return Condicion;

        }

        public void DesasignarTiquete(int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            GestorDeAsignaciones.DesasignarTiquete(IdTiquete);
        }

        public void ObtenerIdUsuario(Models.TecnicoTiquete LaAsignacion)
        {

            AccesoADatos.GestorDeTecnicoTiquete ElGestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            ElGestorDeAsignaciones.ObtenerIdUsuario(LaAsignacion);
        }

        public String Obtener_Tecnico(int NumeroTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete ElGestor = new AccesoADatos.GestorDeTecnicoTiquete();
            return ElGestor.Obtener_Tecnico(NumeroTiquete);
        }
        public Models.TecnicoTiquete ObtenerTecnicoTiquete(int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete GestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();
            return GestorDeAsignaciones.ObtenerTecnicoTiquete(IdTiquete);
        }
        public List<Models.TecnicoTiquete> ObtenerListaDeAsignaciones_Terminadas(int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete ElGestorDeAsignaciones = new AccesoADatos.GestorDeTecnicoTiquete();

            return ElGestorDeAsignaciones.VerAsignaciones_Terminadas(IdTiquete);
        }
        public int ObtenerEstadoTecnicoAsignacion(int IdTiquete, int IdTecnico)
        {

            AccesoADatos.GestorDeTecnicoTiquete ElGestorDetecnicos = new AccesoADatos.GestorDeTecnicoTiquete();
            return ElGestorDetecnicos.ObtenerEstadoTecnicoAsignacion(IdTiquete, IdTecnico);
        }
        public String ObtenerEstadosDeAsignacion(int IdTiquete)
        {

            AccesoADatos.GestorDeTecnicoTiquete ElGestorDetecnicos = new AccesoADatos.GestorDeTecnicoTiquete();
            return ElGestorDetecnicos.ObtenerEstadosDeAsignacion(IdTiquete);
        }
    }
}
