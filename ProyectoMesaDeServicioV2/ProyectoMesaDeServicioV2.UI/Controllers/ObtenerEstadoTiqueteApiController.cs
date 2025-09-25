using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class ObtenerEstadoTiqueteApiController : ApiController
    {
        [HttpGet]
        public Models.ModeloEstadosDeAPI Get(int IdTecnico, int NumeroDeTiquete)
        {
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquete = new LogicaDeNegocios.CoordinadorDeTiquetes();

            //List<Models.ModeloEstadosDeAPI> LaListaDeEstadosAMostrar = new List<Models.ModeloEstadosDeAPI>();
            Models.ModeloEstadosDeAPI LaListaDeEstadosAMostrar = new Models.ModeloEstadosDeAPI();
            ProyectoMesaDeServicioV2.Models.Estados LaListaDeEstados = CoordinadorDeAsignaciones.ObtenerEstadoTiquete(IdTecnico, NumeroDeTiquete);

            LaListaDeEstadosAMostrar.Valor = LaListaDeEstados.Valor;
            LaListaDeEstadosAMostrar.Nombre = LaListaDeEstados.Nombre;

            //foreach (var item in LaListaDeEstados)
            //{
            //    Models.ModeloEstadosDeAPI ElEstado = new Models.ModeloEstadosDeAPI();
            //    ElEstado.Valor = item.Valor;
            //    ElEstado.Nombre = item.Nombre;

            //    LaListaDeEstadosAMostrar.Add(ElEstado);
            //}

            return LaListaDeEstadosAMostrar;
        }

    }
}
