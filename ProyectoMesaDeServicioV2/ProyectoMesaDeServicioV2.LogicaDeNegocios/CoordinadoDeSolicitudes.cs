using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadoDeSolicitudes
    {
        /////////////////////////////////////////////////////////PORTAL WEB
        public Models.Solicitud ObtenerSolicitud(int id)
        {
            ProyectoMesaDeServicioV2.AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            return ElGestorDeSolicitudes.ObtenerSolicitud(id);
        }
        public Models.Solicitud_Preventa ObtenerPreventaPorValores(String titulo, int idUsuario, String Detalle)
        {
            ProyectoMesaDeServicioV2.AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            return ElGestorDeSolicitudes.ObtenerPreventaPorValores(titulo, idUsuario, Detalle);
        }
        public List<Models.SolicitudGeneral> ObtenerTodasLasSolicitudesPortal()
        {
            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            List<Models.SolicitudGeneral> LaListaDeSolicitudes = ElGestorDeSolicitudes.ObtenerTodosLasSolicitudesPortal();
            return LaListaDeSolicitudes;
        }
        public List<Models.Solicitud> ObtenerTodasLasSolicitudesDelCliente(int IdUsuario)
        {

            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            List<Models.Solicitud> LaListaOrdenada = new List<Models.Solicitud>();
            List<Models.Solicitud> LaListaDeSolicitudes = ElGestorDeSolicitudes.ObtenerTodosLasSolicitudesDelCliente(IdUsuario);
            LaListaOrdenada = LaListaDeSolicitudes.OrderBy(Solicitud => Solicitud.FechaRegistro).ToList();

            return LaListaOrdenada;
        }
        public List<Models.Solicitud> ObtenerSolicitudesEnProceso(int IdUsuario)
        {

            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            List<Models.Solicitud> LaListaOrdenada = new List<Models.Solicitud>();
            List<Models.Solicitud> LaListaDeSolicitudes = ElGestorDeSolicitudes.ObtenerTodosLasSolicitudesDelClienteEnProceso(IdUsuario);
            LaListaOrdenada = LaListaDeSolicitudes.OrderBy(Solicitud => Solicitud.FechaRegistro).ToList();

            return LaListaOrdenada;
        }
        public List<Models.Solicitud_Preventa> ObtenerSolicitudesEnProcesoClienteInterno(int IdUsuario)
        {

            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            List<Models.Solicitud_Preventa> LaListaOrdenada = new List<Models.Solicitud_Preventa>();
            List<Models.Solicitud_Preventa> LaListaDeSolicitudes = ElGestorDeSolicitudes.ObtenerLasSolicitudesEnProcesoDelClienteInterno(IdUsuario);
            LaListaOrdenada = LaListaDeSolicitudes.OrderBy(Solicitud => Solicitud.FechaRegistro).ToList();

            return LaListaOrdenada;
        }
        public List<Models.Solicitud> ObtenerSolicitudesTerminadas(int IdUsuario)
        {

            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            List<Models.Solicitud> LaListaOrdenada = new List<Models.Solicitud>();
            List<Models.Solicitud> LaListaDeSolicitudes = ElGestorDeSolicitudes.ObtenerTodosLasSolicitudesDelClienteTerminadas(IdUsuario);
            LaListaOrdenada = LaListaDeSolicitudes.OrderBy(Solicitud => Solicitud.FechaRegistro).ToList();

            return LaListaOrdenada;
        }
        public Models.Solicitud ObtenerDetalleDeSolicitud(int id, int numeroSolicitud, int tipoSolicitud)
        {

            Models.Solicitud LaSolicitud = new Models.Solicitud();
            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();

            LaSolicitud = ElGestorDeSolicitudes.ObtenerSolicitudExterna(id, numeroSolicitud, tipoSolicitud);

            return LaSolicitud;
        }
        public Models.Solicitud_Preventa ObtenerDetalleDeSolicitudPreventa(int id, int numeroSolicitud, int tipoSolicitud)
        {

            Models.Solicitud_Preventa LaSolicitud = new Models.Solicitud_Preventa();
            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();

            LaSolicitud = ElGestorDeSolicitudes.ObtenerSolicitudPreventa(id, numeroSolicitud, tipoSolicitud);

            return LaSolicitud;
        }
        public void AgregarSolicitud(Models.Solicitud LaNuevaSolicitud)
        {

            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            LaNuevaSolicitud.Estado = (int)EstadoDeSolicitud.Registrado;
            ElGestorDeSolicitudes.AgregarSolicitudPortal(LaNuevaSolicitud);

        }
        public void AgregarSolicitudGeneral(Models.SolicitudGeneral LaNuevaSolicitudGeneral)
        {

            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            LaNuevaSolicitudGeneral.TipoSolicitud = (int)EstadoDeSolicitud.Solicitud_Interna;
            ElGestorDeSolicitudes.AgregarSolicitudGeneral(LaNuevaSolicitudGeneral);

        }
        public List<Models.ServiciosPreventa> ObtenerTipoDeServiciosPreventa()
        {
            try
            {
                AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
                return ElGestorDeSolicitudes.ObtenerTiposDeServicioPreventa();
            }
            catch (Exception error)
            {
                return null;
            }
        }
        ////////////////////////////// SOLICITUDES PREVENTA
        ///
        public bool AgregarSolicitudPreventa(Models.Solicitud_Preventa LaNuevaSolicitud)
        {

            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            LaNuevaSolicitud.Estado = (int)EstadoDeSolicitud.Registrado;
            return ElGestorDeSolicitudes.AgregarSolicitudPreventas(LaNuevaSolicitud);

        }
        public void AgregarSolicitudHorasExtras(Models.Solicitud_Preventa LaNuevaSolicitud)
        {

            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            LaNuevaSolicitud.Estado = (int)EstadoDeSolicitud.Registrado;
            ElGestorDeSolicitudes.AgregarSolicitudHorasExtras(LaNuevaSolicitud);

        }
        public String AgregarTipoDeServicioDeSolicitud(List<Models.TipoDeServicioSolicitud> LaListaDeServicios)
        {
            AccesoADatos.GestorDeSolicitudes ElGestor = new AccesoADatos.GestorDeSolicitudes();
            return ElGestor.AgregarTipoDeServicioDeSolicitud(LaListaDeServicios);
        }
        public String AgregarTipoColaAsociadaALaSolicitud(List<Models.ColasAsociadasASolicitud> LaListaDeColas)
        {
            AccesoADatos.GestorDeSolicitudes ElGestor = new AccesoADatos.GestorDeSolicitudes();
            return ElGestor.AgregarTipoColaAsociadaALaSolicitud(LaListaDeColas);
        }
        public Models.Solicitud_Preventa ObtenerDetallesSolicitudPreventa(int id)
        {
            ProyectoMesaDeServicioV2.AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            return ElGestorDeSolicitudes.ObtenerSolicitudPreventa(id);
        }
        public List<Models.ColasAsociadasASolicitud> ObtenerColaPorSolicitud(int NumeroSolicitud)
        {
            ProyectoMesaDeServicioV2.AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            return ElGestorDeSolicitudes.ObtenerColaPorSolicitud(NumeroSolicitud);

        }
        public List<Models.Solicitud_Preventa> ObtenerTodasLasSolicitudesDelClienteInterno(int IdUsuario)
        {
            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            List<Models.Solicitud_Preventa> LaListaDeSolicitudes = ElGestorDeSolicitudes.ObtenerSolicitudesRegistradasPorConsultor(IdUsuario, 1);
            return LaListaDeSolicitudes;
        }
        public List<Models.TipoDeServicioSolicitud> ObtenerServicioPorSolicitud(int NumeroSolicitud)
        {
            ProyectoMesaDeServicioV2.AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            return ElGestorDeSolicitudes.ObtenerServicioPorSolicitud(NumeroSolicitud);
        }
        public List<Models.Solicitud_Preventa> ObtenerSolicitudesRegistradas()
        {
            ProyectoMesaDeServicioV2.AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            return ElGestorDeSolicitudes.ObtenerSolicitudesRegistradas();

        }
        public List<Models.Solicitud_Preventa> ObtenerSolicitudesEnProceso()
        {
            ProyectoMesaDeServicioV2.AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            return ElGestorDeSolicitudes.ObtenerSolicitudesEnProceso();
        }
        public List<Models.Solicitud_Preventa> ObtenerTodasSolicitudesTerminadas(String FechaInicio, String FechaFinal)
        {
            ProyectoMesaDeServicioV2.AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            return ElGestorDeSolicitudes.ObtenerTodasSolicitudesTerminadas(FechaInicio, FechaFinal);
        }
        public List<Models.Solicitud_Preventa> ObtenerTodasSolicitudesTerminadasPorConsultor(int IdConsultor, String FechaInicio, String FechaFinal)
        {
            ProyectoMesaDeServicioV2.AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            return ElGestorDeSolicitudes.ObtenerTodasSolicitudesTerminadasPorConsultor(IdConsultor, FechaInicio, FechaFinal);
        }
        public void CambiarAEstadoEnProceso(int IdSolicitud, int NumeroDeTiquete, int tipoSolicitud)
        {

            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();

            if (tipoSolicitud == 5)
            {
                Models.Solicitud_Preventa LaSolicitud = new Models.Solicitud_Preventa();
                LaSolicitud.Estado = (int)EstadoDeSolicitud.EnProceso;
                LaSolicitud.NumeroDeTiquete = NumeroDeTiquete;
                LaSolicitud.Id = IdSolicitud;
                ElGestorDeSolicitudes.CambiarEstadoSolicitudComercial(LaSolicitud);
                ElGestorDeSolicitudes.AgregarNumeroDeTiqueteSolicitudDeComercial(LaSolicitud);

                Models.SolicitudGeneral LaSolicitudGeneral = new Models.SolicitudGeneral();
                LaSolicitudGeneral.Estado = (int)EstadoDeSolicitud.EnProceso;
                LaSolicitudGeneral.TipoSolicitud = tipoSolicitud;
                LaSolicitudGeneral.NumeroDeSolicitud = IdSolicitud;
                ElGestorDeSolicitudes.CambiarEstadoProcesoLaSolicitudGeneral(LaSolicitudGeneral);

            }
            else if (tipoSolicitud == 6)
            {
                Models.Solicitud LaSolicitud = new Models.Solicitud();
                LaSolicitud.Estado = (int)EstadoDeSolicitud.EnProceso;
                LaSolicitud.NumeroDeTiquete = NumeroDeTiquete;
                LaSolicitud.Id = IdSolicitud;
                ElGestorDeSolicitudes.CambiarEstadoSolicitudExterna(LaSolicitud);
                ElGestorDeSolicitudes.AgregarNumeroDeTiqueteSolicitudExterna(LaSolicitud);
                //ElGestorDeSolicitudes.CambiarEstadoYAgregarNumeroDeTiqueteExterno(LaSolicitud);

                Models.SolicitudGeneral LaSolicitudGeneral = new Models.SolicitudGeneral();
                LaSolicitudGeneral.Estado = (int)EstadoDeSolicitud.EnProceso;
                LaSolicitudGeneral.TipoSolicitud = tipoSolicitud;
                LaSolicitudGeneral.NumeroDeSolicitud = IdSolicitud;
                ElGestorDeSolicitudes.CambiarEstadoProcesoLaSolicitudGeneral(LaSolicitudGeneral);
            }


        }
        public List<Models.Solicitud_Preventa> ObtenerTodasLasSolicitudesEnProcesoPorConsultor(int IdUsuario)
        {
            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            List<Models.Solicitud_Preventa> LaListaDeSolicitudes = ElGestorDeSolicitudes.ObtenerSolicitudesEnProceso(IdUsuario);
            return LaListaDeSolicitudes;
        }
        public List<Models.SubTiquetes.AsignacionDelSubtiquete> ObtenerListaDeSubTiquetesPorTiquete(int Tiquete)
        {
            AccesoADatos.GestorDeSubTiquetes ElGestor = new AccesoADatos.GestorDeSubTiquetes();
            return ElGestor.ObtenerListaDeSubTiquetesPorTiquete(Tiquete);

        }
        public String ActualizarEstadoATerminada(int NumeroDeTiquete)
        {
            AccesoADatos.GestorDeSolicitudes Elgestor = new AccesoADatos.GestorDeSolicitudes();
            int EstadoNuevo = 3;
            return Elgestor.ActualizarEstado(NumeroDeTiquete, EstadoNuevo);
        }
        public int ObtenerusuarioDeLaSolicitud(int NumeroDeSolicitud)
        {
            AccesoADatos.GestorDeSolicitudes Elgestor = new AccesoADatos.GestorDeSolicitudes();
            return Elgestor.ObtenerusuarioDeLaSolicitud(NumeroDeSolicitud);
        }
        public int ObtenerIdUsuarioSolicitudPorTiquete(int NumeroDeTiquete)
        {
            AccesoADatos.GestorDeSolicitudes Elgestor = new AccesoADatos.GestorDeSolicitudes();
            return Elgestor.ObtenerIdUsuarioSolicitudPorTiquete(NumeroDeTiquete);
        }

        public void AgregarSolicitudGeneralExterna(Models.SolicitudGeneral LaNuevaSolicitudGeneral)
        {

            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            LaNuevaSolicitudGeneral.TipoSolicitud = (int)EstadoDeSolicitud.Solicitud_Externa;
            ElGestorDeSolicitudes.AgregarSolicitudGeneral(LaNuevaSolicitudGeneral);

        }

        public List<Models.SolicitudGeneral> ObtenerTodosLasSolicitudesClientes()
        {

            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            List<Models.SolicitudGeneral> LaListaDeSolicitudes = ElGestorDeSolicitudes.ObtenerTodosLasSolicitudesClientes();
            return LaListaDeSolicitudes;
        }
        public Models.Solicitud_Cliente ObtenerDetalleDeSolicitudExterna(int id, int numeroSolicitud, int tipoSolicitud)
        {

            Models.Solicitud_Cliente LaSolicitud = new Models.Solicitud_Cliente();
            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();

            LaSolicitud = ElGestorDeSolicitudes.Obtener_Solicitud_Externa(id, numeroSolicitud, tipoSolicitud);

            return LaSolicitud;
        }
        public void CambiarAEstadoCerrado(int IdSolicitud,int tipoSolicitud)
        {

            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();

             if (tipoSolicitud == 6)
            {
                
                Models.SolicitudGeneral LaSolicitudGeneral = new Models.SolicitudGeneral();
                LaSolicitudGeneral.Estado = (int)EstadoDeSolicitud.Terminado;
                LaSolicitudGeneral.TipoSolicitud = tipoSolicitud;
                LaSolicitudGeneral.NumeroDeSolicitud = IdSolicitud;
                ElGestorDeSolicitudes.CambiarEstadoProcesoLaSolicitudGeneral(LaSolicitudGeneral);
            }


        }
        public Models.Usuarios ObtenerConsultorDeLaSolicitud(int IdUsuarioConsultor)
        {
            AccesoADatos.GestorDeSolicitudes Elgestor = new AccesoADatos.GestorDeSolicitudes();
            Models.Usuarios ElConsultor = Elgestor.ObtenerConsultorDeLaSolicitud(IdUsuarioConsultor);
            return ElConsultor;
        }
        public List<Models.Solicitud_Preventa> BuscarNumSolicitud(int Usuario)
        {
            AccesoADatos.GestorDeSolicitudes ElGestor = new AccesoADatos.GestorDeSolicitudes();
            return ElGestor.BuscarNumSolicitud(Usuario);
        }

        public bool Agregar_Datos_Solicitud_Equipo(Models.Solicitud_Preventa LaSolicitud, int Id_Solicitud)
        {
            
            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();

            return ElGestorDeSolicitudes.Agregar_Datos_Solicitud_Equipo(LaSolicitud, Id_Solicitud);
          
        }

        public int ObtenerLineaConectividadDeSolicitud(int id)
        {
            ProyectoMesaDeServicioV2.AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            return ElGestorDeSolicitudes.ObtenerLineaConectividadDeSolicitud(id);
        }

        public List<Models.Inventario.Equipos_Solicitados> ObtenerEquiposSolicitados(int id_solicitud)
        {
            ProyectoMesaDeServicioV2.AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            return ElGestorDeSolicitudes.ObtenerEquiposSolicitados(id_solicitud);
        }

        public void AgregarSolicitarEquipo(int Id_Solicitud, String Modelo, String NumeroParte, DateTime Fecha, int Cantidad)
        {

            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            ElGestorDeSolicitudes.AgregarSolicitarEquipo(Id_Solicitud, Modelo, NumeroParte, Fecha, Cantidad);
            
        }
        public int ObtenerTiquetexSolicitud(int Id_Solicitud)
        {

            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            return ElGestorDeSolicitudes.ObtenerTiquetexSolicitud(Id_Solicitud);

        }

        public List<Models.Solicitud_Preventa> ObtenerTodasLasSolicitudesEnProcesoSinConsultor()
        {
            AccesoADatos.GestorDeSolicitudes ElGestorDeSolicitudes = new AccesoADatos.GestorDeSolicitudes();
            List<Models.Solicitud_Preventa> LaListaDeSolicitudes = ElGestorDeSolicitudes.ObtenerSolicitudesEnProcesoSinConsultor();
            return LaListaDeSolicitudes;
        }


    }
}
