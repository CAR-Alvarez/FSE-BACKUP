using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class HistorialApiController : ApiController
    {
        [HttpGet]
        public IEnumerable<Models.ModeloHistorialAPI> Get(int NumeroDeTiquete)
        {
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();

            List<Models.ModeloHistorialAPI> LaListaDeEstadosAMostrar = new List<Models.ModeloHistorialAPI>();
            List<ProyectoMesaDeServicioV2.Models.Historial.HistoricoVista> LaListaDelHistorial = CoordinadorDeAsignaciones.ObtenerHistorialDeTiquete(NumeroDeTiquete);


            foreach (var item in LaListaDelHistorial)
            {
                Models.ModeloHistorialAPI ElHistorial = new Models.ModeloHistorialAPI();
                ElHistorial.ID = item.ID;
                ElHistorial.Fecha_Registro = item.FechaRegistro;
                ElHistorial.Usuario = item.NombreDeUsuario;
                ElHistorial.Caso = item.IdObjeto;
                ElHistorial.Estado = item.ValorAnterior;
                ElHistorial.Detalle = item.ValorActual;
                ElHistorial.Valor = item.Valor;

                LaListaDeEstadosAMostrar.Add(ElHistorial);
            }

            return LaListaDeEstadosAMostrar;
        }
    }
}
