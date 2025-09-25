using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class RegistroInventarioApiController : ApiController
    {
        [HttpPost]
        public String Post(ProyectoMesaDeServicioV2.Models.InventarioDelEquipo ElInventario, int IdTiquete, int IdTecnico)
        {

            bool Resultado;
            try
            {
                LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeEquipo = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

                ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);

                ElInventario.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElInventario.ID_Usuario = ElUsuario.IdUsuario;
                ElInventario.Confirmado = false;
                Resultado = ElCoordinadorDeEquipo.RegistroDeInventario_Sugerido(ElInventario);

                if (Resultado == true)
                {

                    /////////////////////// Historial del Tiquete
                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                    int NumInventario = ElCoordinadorDeEquipo.NuevoEquipoRegistrado(ElInventario.Modelo, ElInventario.Activo, ElUsuario.IdUsuario);
                    String Tabla = "INVENTARIO_SUGERIDO";
                    String EstadoInventario = ElCoordinadorDeEquipo.EstadoInventario(NumInventario, Tabla);
                    ElHistorial.IdIObjeto = IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Agregar;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Inventarios;
                    ElHistorial.ValorActual = EstadoInventario;
                    ElHistorial.ValorAnterior = "Se agrega equipo a inventario. ID_Inventario: " + NumInventario;
                    ElHistorial.Valor = NumInventario;
                    ElCoordinadorDeHistorial.Registrar(ElHistorial);

                    return "Se registró el inventario de forma exitosa.";

                }
                else
                {
                    return "ERROR.. NO se realizó el registro de inventario.";
                }
            }
            catch (Exception Error)
            {
                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }

        }
        [HttpPost]
        public String Post(ProyectoMesaDeServicioV2.Models.InventarioDelEquipo ElInventario, int IdTiquete, int IdTecnico, decimal Latitud, decimal Longitud)
        {
            bool Resultado;
            try
            {
                LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeEquipo = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
                ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);
                ElInventario.FechaDeRegistro = LaFuncion.ObtenerFechaDelServidor();
                ElInventario.ID_Usuario = ElUsuario.IdUsuario;
                ElInventario.Confirmado = false;
                if (ElInventario.SKU != null)
                {
                    ElInventario.Modelo = ElCoordinadorDeEquipo.ObtenerIDModeloxSKU(ElInventario.SKU);
                }
                Resultado = ElCoordinadorDeEquipo.RegistroDeInventario_SugeridoD(ElInventario);
                if (Resultado == true)
                {

                    /////////////////////// Historial del Tiquete
                    LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                    ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();
                    int NumInventario = ElCoordinadorDeEquipo.NuevoEquipoRegistrado(ElInventario.Modelo, ElInventario.Activo, ElUsuario.IdUsuario);
                    String Tabla = "INVENTARIO_SUGERIDO";
                    String EstadoInventario = ElCoordinadorDeEquipo.EstadoInventario(NumInventario, Tabla);
                    ElHistorial.IdIObjeto = IdTiquete;
                    ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                    ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Agregar;
                    ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Inventarios;
                    ElHistorial.ValorActual = EstadoInventario;
                    ElHistorial.ValorAnterior = "Se agrega equipo a inventario. ID_Inventario: " + NumInventario;
                    ElHistorial.Valor = NumInventario;
                    ElHistorial.Latitud = Latitud;
                    ElHistorial.Longitud = Longitud;
                    ElCoordinadorDeHistorial.RegistrarGPS(ElHistorial);

                    int ISU = NumInventario;

                    /**/
                    ProyectoMesaDeServicioV2.Models.AdjuntoObservacion adjuntoObservacion = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();
                    adjuntoObservacion.IdObservacion = ElInventario.IdObservacion;
                    adjuntoObservacion.Tipo = ElInventario.Tipo;
                    adjuntoObservacion.Nombre = ElInventario.NombreO;
                    adjuntoObservacion.Adjunto = ElInventario.Adjunto;
                    adjuntoObservacion.Tipo_Viatico = ElInventario.Tipo_Viatico;
                    adjuntoObservacion.Consecutivo = ElInventario.Consecutivo;
                    adjuntoObservacion.Voucher = ElInventario.Voucher;
                    adjuntoObservacion.Monto = ElInventario.Monto;



                    if (adjuntoObservacion.Consecutivo == null)
                    {
                        adjuntoObservacion.Consecutivo = "";
                    }

                    LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
                    String Respuesta = "";

                    Respuesta = ElCoordinadorDeObservaciones.AgregarAdjuntoObservacion(adjuntoObservacion.IdObservacion, adjuntoObservacion.Tipo, adjuntoObservacion.Nombre, adjuntoObservacion.Adjunto, adjuntoObservacion.Tipo_Viatico, adjuntoObservacion.Consecutivo, adjuntoObservacion.Voucher, adjuntoObservacion.Monto, ISU);

                    return Respuesta;

                    /**/

                }
                else
                {
                    return "ERROR.. NO se realizó el registro de inventario.";
                }
            }
            catch (Exception Error)
            {
                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }

        }

    }

}
