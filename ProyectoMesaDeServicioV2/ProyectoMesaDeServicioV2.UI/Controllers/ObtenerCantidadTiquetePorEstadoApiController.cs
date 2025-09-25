using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class ObtenerCantidadTiquetePorEstadoApiController : ApiController
    {
        [HttpGet]
        public IEnumerable<Models.ModeloEstadosDeAPI> Get(int IdTecnico)
        {
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquete = new LogicaDeNegocios.CoordinadorDeTiquetes();


            List<Models.ModeloEstadosDeAPI> LaListaDeEstadosAMostrar = new List<Models.ModeloEstadosDeAPI>();
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = CoordinadorDeAsignaciones.ObtenerCantidadEstadoTiquete(IdTecnico);


            foreach (var item in LaListaDeEstados)
            {
                Models.ModeloEstadosDeAPI ElEstado = new Models.ModeloEstadosDeAPI();
                ElEstado.Valor = item.Valor;
                ElEstado.Nombre = item.Nombre;
                ElEstado.Cantidad = item.Cantidad;
                ElEstado.Cumple_SLA = item.Cumple_SLA;
                ElEstado.No_Cumple_SLA = item.No_Cumple_SLA;

                LaListaDeEstadosAMostrar.Add(ElEstado);
            }

            return LaListaDeEstadosAMostrar;
        }

    }
}
