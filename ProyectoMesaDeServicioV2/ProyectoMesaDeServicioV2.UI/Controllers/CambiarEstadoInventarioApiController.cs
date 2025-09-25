using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class CambiarEstadoInventarioApiController : ApiController
    {
        [HttpPost]
        public String Post(int IdInventario, int IdTecnico, int Estado)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos CoordinadorDeInventarios = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);
            ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelInventario ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelInventario();

            String Respuesta = "";
            bool Resultado;


            try
            {
                String Tabla = "INVENTARIO";
                String EstadoAnterior = CoordinadorDeInventarios.EstadoInventario(IdInventario, Tabla);
                Resultado = CoordinadorDeInventarios.CambiarEstado(IdInventario, Estado);

                if (Resultado == true)
                {
                    /////////////  BITACORA DE INVENTARIOS
                    ElHistorial.IdIObjeto = IdInventario;
                    //ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                    ElHistorial.Accion = "ACTUALIZAR ESTADO";
                    ElHistorial.ValorAnterior = EstadoAnterior;
                    ElHistorial.ValorActual = CoordinadorDeInventarios.EstadoInventario(IdInventario, Tabla);
                    CoordinadorDeInventarios.RegistrarHistorial(ElHistorial);
                    Respuesta = "Se cambió el estado del inventario de forma exitosa!";
                }
                else
                {
                    Respuesta = "ERROR.. NO se realizó el cambio de estado del inventario.";
                }

                return Respuesta;
            }
            catch (Exception Error)
            {

                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }

        }
        [HttpPost]
        public String Post(int IdInventario, int IdTecnico, int Estado, decimal Latitud, decimal Longitud)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos CoordinadorDeInventarios = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);
            ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelInventario ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelInventario();

            String Respuesta = "";
            bool Resultado;


            try
            {
                String Tabla = "INVENTARIO";
                String EstadoAnterior = CoordinadorDeInventarios.EstadoInventario(IdInventario, Tabla);
                Resultado = CoordinadorDeInventarios.CambiarEstado(IdInventario, Estado);

                if (Resultado == true)
                {
                    /////////////  BITACORA DE INVENTARIOS
                    ElHistorial.IdIObjeto = IdInventario;
                    //ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                    ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                    ElHistorial.Accion = "ACTUALIZAR ESTADO";
                    ElHistorial.ValorAnterior = EstadoAnterior;
                    ElHistorial.ValorActual = CoordinadorDeInventarios.EstadoInventario(IdInventario, Tabla);
                    ElHistorial.Latitud = Latitud;
                    ElHistorial.Longitud = Longitud;
                    CoordinadorDeInventarios.RegistrarHistorial(ElHistorial);
                    Respuesta = "Se cambió el estado del inventario de forma exitosa!";
                }
                else
                {
                    Respuesta = "ERROR.. NO se realizó el cambio de estado del inventario.";
                }

                return Respuesta;
            }
            catch (Exception Error)
            {

                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }

        }
    }
}
