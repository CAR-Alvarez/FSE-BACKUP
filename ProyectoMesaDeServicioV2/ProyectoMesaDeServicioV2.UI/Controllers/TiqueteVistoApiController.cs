using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class TiqueteVistoApiController : ApiController
    {
        public String post(int NumeroTiquete,int IdTecnico)
        {
            try
            { 

            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

            /////////////////////// Historial del Tiquete
            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

            ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

            ElHistorial.IdIObjeto = NumeroTiquete;
            ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
            ElHistorial.IdUsuario = ElUsuario.IdUsuario;
            ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
            ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
            ElHistorial.ValorActual = "El técnico vio la asignación";
            ElHistorial.ValorAnterior = "El técnico vio la asignación";
            ElCoordinadorDeHistorial.Registrar(ElHistorial);
            //////////////////////////////////////////////////

            CoordinadorDeTiquetes.CambiarAEstadoAVista(NumeroTiquete);
            CoordinadorDeAsignaciones.CambiarAEstadoAVisto(IdTecnico, NumeroTiquete);

                return "Se ha puesto en visto.";
            }
            catch (Exception Error)
            {
                return "Ah ocurrido un error contacte al administrador. El Error es: " + Error;
            }
        }
        public String post(int NumeroTiquete, int IdTecnico, decimal Latitud, decimal Longitud)
        {
            try
            {

                LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
                LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

                /////////////////////// Historial del Tiquete
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

                ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                ElHistorial.IdIObjeto = NumeroTiquete;
                ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
                ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
                ElHistorial.ValorActual = "El técnico vio la asignación";
                ElHistorial.ValorAnterior = "El técnico vio la asignación";
                ElHistorial.Latitud = Latitud;
                ElHistorial.Longitud = Longitud;
                ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);
                //////////////////////////////////////////////////

                CoordinadorDeTiquetes.CambiarAEstadoAVista(NumeroTiquete);
                CoordinadorDeAsignaciones.CambiarAEstadoAVisto(IdTecnico, NumeroTiquete);

                return "Se ha puesto en visto.";
            }
            catch (Exception Error)
            {
                return "Ah ocurrido un error contacte al administrador. El Error es: " + Error;
            }
        }

        public Models.ModeloTiqueteAPI Get(int NumeroTiquete, int IdTecnico)
        {
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = CoordinadorDeTiquetes.ObtenerTiqueteApi(NumeroTiquete);
            Models.ModeloTiqueteAPI ElTiqueteAMostrar = new Models.ModeloTiqueteAPI();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

            /////////////////////// Historial del Tiquete
            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

            ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

            ElHistorial.IdIObjeto = NumeroTiquete;
            ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
            ElHistorial.IdUsuario = ElUsuario.IdUsuario;
            ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.ActualizarEstado;
            ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Tiquetes;
            ElHistorial.ValorActual = "El técnico vio la asignación";
            ElHistorial.ValorAnterior = "El técnico vio la asignación";
            ElCoordinadorDeHistorial.Registrar(ElHistorial);
            //////////////////////////////////////////////////

            //if (ElTiquete.Estado == 3)
            //{

            //    ElTiqueteAMostrar.Id = ElTiquete.Id;
            //    ElTiqueteAMostrar.NombreDeEmpresa = ElTiquete.NombreDeEmpresa;
            //    ElTiqueteAMostrar.NombreDelCliente = ElTiquete.NombreDelCliente;
            //    ElTiqueteAMostrar.ApellidoDelCliente = ElTiquete.ApellidoDelCliente;
            //    ElTiqueteAMostrar.NumeroDeContrato = ElTiquete.NumeroDeContrato;
            //    ElTiqueteAMostrar.CorreoElectronico = ElTiquete.CorreoElectronico;
            //    ElTiqueteAMostrar.TelefonoEmpresa = ElTiquete.TelefonoEmpresa;
            //    ElTiqueteAMostrar.ExtensionEmpresa = ElTiquete.ExtensionEmpresa;
            //    ElTiqueteAMostrar.LugarDeAtencion = ElTiquete.LugarDeAtencion;
            //    ElTiqueteAMostrar.Titulo = ElTiquete.Titulo;
            //    ElTiqueteAMostrar.Prioridad = CoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(ElTiquete.Prioridad);
            //    ElTiqueteAMostrar.Detalle = ElTiquete.Detalle;
            //    ElTiqueteAMostrar.FechaRegistro = ElTiquete.FechaRegistro;
            //    ElTiqueteAMostrar.FechaEstimada = ElTiquete.FechaEstimada;
            //    ElTiqueteAMostrar.TiempoEstimado = ElTiquete.TiempoEstimado;
            //    ElTiqueteAMostrar.SerieDeEquipo = ElTiquete.SerieDeEquipo;
            //    ElTiqueteAMostrar.Marca = ElTiquete.Marca;
            //    ElTiqueteAMostrar.Modelo = ElTiquete.Modelo;
            //    ElTiqueteAMostrar.DescripcionEquipo = ElTiquete.DescripcionEquipo;
            //    ElTiqueteAMostrar.EstadoTiquete = ElTiquete.Estado;

            //}
            //else
            //{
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
            ElTiqueteAMostrar.FechaEstimada = ElTiquete.FechaEstimada;
            ElTiqueteAMostrar.TiempoEstimado = ElTiquete.TiempoEstimado;
            ElTiqueteAMostrar.SerieDeEquipo = ElTiquete.SerieDeEquipo;
            ElTiqueteAMostrar.Marca = ElTiquete.Marca;
            ElTiqueteAMostrar.Modelo = ElTiquete.Modelo;
            ElTiqueteAMostrar.DescripcionEquipo = ElTiquete.DescripcionEquipo;
            ElTiqueteAMostrar.EstadoTiquete = ElTiquete.Estado;
            ElTiqueteAMostrar.NumeroDeCasoExterno = ElTiquete.NumeroDeCaso;

            CoordinadorDeTiquetes.CambiarAEstadoAVista(ElTiquete.Id);

            //cambio estado de la asignacion  
            //CoordinadorDeAsignaciones.CambiarAEstadoAVisto(IdTecnico, NumeroTiquete);
            // }

            return ElTiqueteAMostrar;
        }
    }
}
