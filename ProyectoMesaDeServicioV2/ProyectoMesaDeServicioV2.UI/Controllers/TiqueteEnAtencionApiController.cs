using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class TiqueteEnAtencionApiController : ApiController
    {

        public Models.ModeloTiqueteAPI Get(int IdTecnico)
        {
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();

            int NumeroTiquete = CoordinadorDeAsignacion.ObtenerTiqueteEnAtencionAPI(IdTecnico);
            ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = CoordinadorDeTiquetes.ObtenerTiqueteApi(NumeroTiquete);
            Models.ModeloTiqueteAPI ElTiqueteAMostrar = new Models.ModeloTiqueteAPI();


            ElTiqueteAMostrar.Id = ElTiquete.Id;
            ElTiqueteAMostrar.NombreDeEmpresa = ElTiquete.NombreDeEmpresa;
            ElTiqueteAMostrar.NombreDelCliente = ElTiquete.NombreDelCliente;
            ElTiqueteAMostrar.ApellidoDelCliente = ElTiquete.ApellidoDelCliente;
            ElTiqueteAMostrar.NumeroDeContrato = ElTiquete.NumeroDeContrato;
            ElTiqueteAMostrar.CorreoElectronico = ElTiquete.CorreoElectronico;
            ElTiqueteAMostrar.TelefonoEmpresa = ElTiquete.TelefonoEmpresa;
            ElTiqueteAMostrar.ExtensionEmpresa = ElTiquete.ExtensionEmpresa;
            ElTiqueteAMostrar.LugarDeAtencion = ElTiquete.LugarDeAtencion;
            ElTiqueteAMostrar.Titulo = ElTiquete.Titulo;
            ElTiqueteAMostrar.Prioridad = CoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(ElTiquete.Prioridad);
            ElTiqueteAMostrar.Detalle = ElTiquete.Detalle;
            ElTiqueteAMostrar.FechaRegistro = ElTiquete.FechaRegistro;
            ElTiqueteAMostrar.TiempoEstimado = ElTiquete.TiempoEstimado;
            ElTiqueteAMostrar.SerieDeEquipo = ElTiquete.SerieDeEquipo;
            ElTiqueteAMostrar.Marca = ElTiquete.Marca;
            ElTiqueteAMostrar.Modelo = ElTiquete.Modelo;
            ElTiqueteAMostrar.DescripcionEquipo = ElTiquete.DescripcionEquipo;
            ElTiqueteAMostrar.NumeroDeCasoExterno = ElTiquete.NumeroDeCaso;
            ElTiqueteAMostrar.CantObservaciones = ElTiquete.CantObservaciones;
            /////////////////////// Historial del Tiquete
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
            ProyectoMesaDeServicioV2.Models.Historial.HistorialDeSesiones ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistorialDeSesiones();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

            ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
            ElHistorial.IdUsuario = ElUsuario.IdUsuario;
            ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.UtilizaApp;
            ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Usuarios;
            ElCoordinadorDeHistorial.RegistrarInicioDeSesion(ElHistorial);
            ///////////////////////////////////////
            return ElTiqueteAMostrar;
        }
        
        [HttpPost]
        [ActionName("postEnProceso")]
        public String Post(int IdTecnico, int IdTiquete)  //String IdTecnico, String IdTiquete
        {
            try
            {
                ProyectoMesaDeServicioV2.Models.TiemposDeTraslado ElTraslado = new ProyectoMesaDeServicioV2.Models.TiemposDeTraslado();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();

                ElTiquete = CoordinadorDeTiquetes.ObtenerTiquete(IdTiquete);
                int EstadoTecnicoTiquete = CoordinadorDeAsignaciones.ObtenerEstadoTecnicoAsignacion(IdTiquete, IdTecnico);

                if (CoordinadorDeAsignaciones.ValidarAsignaciones(IdTecnico) == false)
                {
                 
                    /////////////////////// Historial del Tiquete
                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                    ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorialDos = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                    ProyectoMesaDeServicioV2.Models.Estados LaListaDeEstados = CoordinadorDeAsignaciones.ObtenerEstadoTiquete(IdTecnico, IdTiquete);
                    LogicaDeNegocios.CoordinadorDeRegistroDeTransporte ElCoordinadorDeHoras = new LogicaDeNegocios.CoordinadorDeRegistroDeTransporte();

                    String MotivoPausa = ElCoordinadorDeHistorial.ObtenerMotivoPausa(IdTiquete, ElUsuario.IdUsuario);

                    if (((MotivoPausa == "DIFERIDO" || MotivoPausa == "ESPERA DE CLIENTE") && ElTiquete.TipoDePeticion == "INCIDENTE") ||
                        ((ElTiquete.NombreDeEmpresa == "MULTISERVICIOS FONT S.A" || ElTiquete.NombreDeEmpresa == "GRUPO FYC S.A." || ElTiquete.NombreDeEmpresa == "SERVICIOS TECNOLOGICOS MODERNOS INTEGRADOS / SETEMI S.A.") && EstadoTecnicoTiquete == 12 && MotivoPausa == "ESPERA DE REPUESTOS"))
                    {
                        int HoasAcumuladas = ElCoordinadorDeHistorial.ObtenerCantidadHorasPausado(IdTiquete, ElUsuario.IdUsuario);
                        CoordinadorDeTiquetes.CambiarSLA_AjustePausa(IdTiquete, HoasAcumuladas);
                    }


                    if (LaListaDeEstados.Valor == 11)
                    {
                        ElHistorialDos.IdIObjeto = IdTiquete;
                        ElHistorialDos.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                        ElHistorialDos.IdUsuario = ElUsuario.IdUsuario;
                        ElHistorialDos.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                        ElHistorialDos.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                        ElHistorialDos.ValorActual = "Llego al sitio";
                        ElHistorialDos.ValorAnterior = "Llego al sitio";
                        ElCoordinadorDeHistorial.Registrar(ElHistorialDos);


                        //////////// Registro de traslado///////////
                        String Respuesta = "";
                        ElTraslado.NumeroDeTiquete = IdTiquete;
                        ElTraslado.IdTecnico = ElUsuario.IdUsuario; ;
                        ElTraslado.TipoDeRegistro = "Fin De Traslado";
                        ElTraslado.Descripcion = "Llego al sitio de atención";
                        ElTraslado.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                        Respuesta = ElCoordinadorDeHoras.AgregarTiempo(ElTraslado);

                        Thread.Sleep(500);
                    }

                    ElHistorial.IdIObjeto = IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                    ElHistorial.ValorActual = "Coloco tiquete en atención";
                    ElHistorial.ValorAnterior = "Coloco tiquete en atención";
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);
                    /////////////////////////////////////////////////

                    CoordinadorDeTiquetes.CambiarAEstadoAtenciendo(IdTiquete);
                    CoordinadorDeAsignaciones.CambiarAEstadoAAtendiendo(IdTecnico, IdTiquete);

                    return "Se ha puesto en atención.";
                }
                else {
                    return "Usted tiene una atención sin terminar, terminela antes de poder empezar una nueva!";
                }
            }
            catch (Exception Error) {
                return "Ah ocurrido un error contacte al administrador. El Error es: " + Error;
            }
        }

        [HttpPost]
        [ActionName("postEnProcesoGPS")]
        public String Post(int IdTecnico, int IdTiquete, decimal Latitud, decimal Longitud)  
        {
            try
            {
                ProyectoMesaDeServicioV2.Models.TiemposDeTraslado ElTraslado = new ProyectoMesaDeServicioV2.Models.TiemposDeTraslado();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();

                ElTiquete = CoordinadorDeTiquetes.ObtenerTiquete(IdTiquete);
                int EstadoTecnicoTiquete = CoordinadorDeAsignaciones.ObtenerEstadoTecnicoAsignacion(IdTiquete, IdTecnico);

                if (CoordinadorDeAsignaciones.ValidarAsignaciones(IdTecnico) == false)
                {
                        /////////////////////// Historial del Tiquete
                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                    ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorialDos = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                    ProyectoMesaDeServicioV2.Models.Estados LaListaDeEstados = CoordinadorDeAsignaciones.ObtenerEstadoTiquete(IdTecnico, IdTiquete);
                    LogicaDeNegocios.CoordinadorDeRegistroDeTransporte ElCoordinadorDeHoras = new LogicaDeNegocios.CoordinadorDeRegistroDeTransporte();
                    String MotivoPausa = ElCoordinadorDeHistorial.ObtenerMotivoPausa(IdTiquete, ElUsuario.IdUsuario);

                    if (((MotivoPausa == "DIFERIDO" || MotivoPausa == "ESPERA DE CLIENTE") && ElTiquete.TipoDePeticion == "INCIDENTE") ||
                        ((ElTiquete.NombreDeEmpresa == "MULTISERVICIOS FONT S.A" || ElTiquete.NombreDeEmpresa == "GRUPO FYC S.A." || ElTiquete.NombreDeEmpresa == "SERVICIOS TECNOLOGICOS MODERNOS INTEGRADOS / SETEMI S.A.") && EstadoTecnicoTiquete == 12 && MotivoPausa == "ESPERA DE REPUESTOS"))
                    {
                      int HoasAcumuladas = ElCoordinadorDeHistorial.ObtenerCantidadHorasPausado(IdTiquete, ElUsuario.IdUsuario);
                      CoordinadorDeTiquetes.CambiarSLA_AjustePausa(IdTiquete, HoasAcumuladas);                     
                    }


                    if (LaListaDeEstados.Valor == 11)
                    {
                        ElHistorialDos.IdIObjeto = IdTiquete;
                        ElHistorialDos.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                        ElHistorialDos.IdUsuario = ElUsuario.IdUsuario;
                        ElHistorialDos.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                        ElHistorialDos.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Asignaciones;
                        ElHistorialDos.ValorActual = "Llego al sitio";
                        ElHistorialDos.ValorAnterior = "Llego al sitio";
                        ElHistorialDos.Latitud = Latitud;
                        ElHistorialDos.Longitud = Longitud;
                        ElCoordinadorDeHistorial.RegistrarGPS(ElHistorialDos);


                        //////////// Registro de traslado///////////
                        String Respuesta = "";
                        ElTraslado.NumeroDeTiquete = IdTiquete;
                        ElTraslado.IdTecnico = ElUsuario.IdUsuario; ;
                        ElTraslado.TipoDeRegistro = "Fin De Traslado";
                        ElTraslado.Descripcion = "Llego al sitio de atención";
                        ElTraslado.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                        Respuesta = ElCoordinadorDeHoras.AgregarTiempo(ElTraslado);

                        Thread.Sleep(500);
                    }

                    ElHistorial.IdIObjeto = IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                    ElHistorial.ValorActual = "Coloco tiquete en atención";
                    ElHistorial.ValorAnterior = "Coloco tiquete en atención";
                    ElHistorial.Latitud = Latitud;
                    ElHistorial.Longitud = Longitud;
                    ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);
                    /////////////////////////////////////////////////

                    CoordinadorDeTiquetes.CambiarAEstadoAtenciendo(IdTiquete);
                    CoordinadorDeAsignaciones.CambiarAEstadoAAtendiendo(IdTecnico, IdTiquete);

                    return "Se ha puesto en atención.";
                }
                else
                {
                    return "Usted tiene una atención sin terminar, terminela antes de poder empezar una nueva!";
                }
            }
            catch (Exception Error)
            {
                return "Ah ocurrido un error contacte al administrador. El Error es: " + Error;
            }
        }

    }
}
