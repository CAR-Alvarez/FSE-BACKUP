using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class RegistroDeHorasTransporteApiController : ApiController
    {


        [HttpPost]
        public String Post(ProyectoMesaDeServicioV2.Models.TiemposDeTraslado ElTraslado)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeRegistroDeTransporte ElCoordinadorDeHoras = new LogicaDeNegocios.CoordinadorDeRegistroDeTransporte();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                int EstadoTecnicoTiquete = ElCoordinadorDeAsignacion.ObtenerEstadoTecnicoAsignacion(ElTraslado.NumeroDeTiquete, ElTraslado.IdTecnico);

                ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiquete(ElTraslado.NumeroDeTiquete);
                String Respuesta = "";
                    /////////////////////// Historial del Tiquete
                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();                    
                    ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(ElTraslado.IdTecnico);
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                String MotivoPausa = ElCoordinadorDeHistorial.ObtenerMotivoPausa(ElTraslado.NumeroDeTiquete, ElUsuario.IdUsuario);

                if (((MotivoPausa == "DIFERIDO" || MotivoPausa == "ESPERA DE CLIENTE") && ElTiquete.TipoDePeticion == "INCIDENTE") ||
                                    ((ElTiquete.NombreDeEmpresa == "MULTISERVICIOS FONT S.A" || ElTiquete.NombreDeEmpresa == "GRUPO FYC S.A." || ElTiquete.NombreDeEmpresa == "SERVICIOS TECNOLOGICOS MODERNOS INTEGRADOS / SETEMI S.A.") && EstadoTecnicoTiquete == 12 && MotivoPausa == "ESPERA DE REPUESTOS"))
                {
                    int HoasAcumuladas = ElCoordinadorDeHistorial.ObtenerCantidadHorasPausado(ElTraslado.NumeroDeTiquete, ElUsuario.IdUsuario);
                    ElCoordinadorDeTiquetes.CambiarSLA_AjustePausa(ElTraslado.NumeroDeTiquete, HoasAcumuladas);
                }

                ElHistorial.IdIObjeto = ElTraslado.NumeroDeTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                ElHistorial.ValorActual =   "Coloca en traslado";
                ElHistorial.ValorAnterior = "Coloca en traslado";
                ElCoordinadorDeHistorial.Registrar(ElHistorial);
                //////////////////////////////////////////////////
                ElTraslado.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                Respuesta= ElCoordinadorDeHoras.AgregarTiempo(ElTraslado);

                ElCoordinadorDeTiquetes.CambiaEstadoATraslado(ElTraslado.NumeroDeTiquete);
                ElCoordinadorDeAsignacion.CambiarAEstadoEnTraslado(ElTraslado.IdTecnico, ElTraslado.NumeroDeTiquete);

                
                //cambio de estado en la asignacion
                //ElCoordinadorDeAsignacion.CambiarAEstadoEnTraslado(ElTraslado.IdTecnico, ElTraslado.NumeroDeTiquete);

                return Respuesta;
            }
            catch (Exception Error)
            {
                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }

        }


        [HttpPost]
        public String Post(ProyectoMesaDeServicioV2.Models.TiemposDeTraslado ElTraslado, decimal Latitud, decimal Longitud)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeRegistroDeTransporte ElCoordinadorDeHoras = new LogicaDeNegocios.CoordinadorDeRegistroDeTransporte();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                String Respuesta = "";
                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(ElTraslado.IdTecnico);
                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                int EstadoTecnicoTiquete = ElCoordinadorDeAsignacion.ObtenerEstadoTecnicoAsignacion(ElTraslado.NumeroDeTiquete, ElTraslado.IdTecnico);

                ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiquete(ElTraslado.NumeroDeTiquete);
                String MotivoPausa = ElCoordinadorDeHistorial.ObtenerMotivoPausa(ElTraslado.NumeroDeTiquete, ElUsuario.IdUsuario);

                if (((MotivoPausa == "DIFERIDO" || MotivoPausa == "ESPERA DE CLIENTE") && ElTiquete.TipoDePeticion == "INCIDENTE") ||
                                    ((ElTiquete.NombreDeEmpresa == "MULTISERVICIOS FONT S.A" || ElTiquete.NombreDeEmpresa == "GRUPO FYC S.A." || ElTiquete.NombreDeEmpresa == "SERVICIOS TECNOLOGICOS MODERNOS INTEGRADOS / SETEMI S.A.") && EstadoTecnicoTiquete == 12 && MotivoPausa == "ESPERA DE REPUESTOS"))
                {
                    int HoasAcumuladas = ElCoordinadorDeHistorial.ObtenerCantidadHorasPausado(ElTraslado.NumeroDeTiquete, ElUsuario.IdUsuario);
                    ElCoordinadorDeTiquetes.CambiarSLA_AjustePausa(ElTraslado.NumeroDeTiquete, HoasAcumuladas);
                }
                ElHistorial.IdIObjeto = ElTraslado.NumeroDeTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                ElHistorial.ValorActual = "Coloca en traslado";
                ElHistorial.ValorAnterior = "Coloca en traslado";
                ElHistorial.Latitud = Latitud;
                ElHistorial.Longitud = Longitud;
                ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);
                //////////////////////////////////////////////////
                ElTraslado.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                Respuesta = ElCoordinadorDeHoras.AgregarTiempo(ElTraslado);

                ElCoordinadorDeTiquetes.CambiaEstadoATraslado(ElTraslado.NumeroDeTiquete);
                ElCoordinadorDeAsignacion.CambiarAEstadoEnTraslado(ElTraslado.IdTecnico, ElTraslado.NumeroDeTiquete);
                //cambio de estado en la asignacion
                //ElCoordinadorDeAsignacion.CambiarAEstadoEnTraslado(ElTraslado.IdTecnico, ElTraslado.NumeroDeTiquete);

                return Respuesta;
            }
            catch (Exception Error)
            {
                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }

        }

    }
}
