using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class Historial_InventariosApiController : ApiController
    {
        [HttpPost]
        public String Post(int IdInventario, int IdTecnico, String Accion, String ValorAnterior, String ValorActual)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos CoordinadorDeInventarios = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            ProyectoMesaDeServicioV2.Models.Tecnico ElUsuario = ElCoordinadorDeTecnicos.ObtenerTecnico(IdTecnico);
            ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelInventario ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelInventario();

            String Respuesta;


            try
            {
                    /////////////  BITACORA DE INVENTARIOS
                    ElHistorial.IdIObjeto = IdInventario;
                    ElHistorial.IdUsuario = ElUsuario.IdUsuario;
                    ElHistorial.Accion = Accion;
                    ElHistorial.ValorAnterior = ValorAnterior;
                    ElHistorial.ValorActual = ValorActual;
                    Respuesta = CoordinadorDeInventarios.RegistrarHistorial(ElHistorial);

                return Respuesta;
            }
            catch (Exception Error)
            {

                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }

        }
    
}
}
