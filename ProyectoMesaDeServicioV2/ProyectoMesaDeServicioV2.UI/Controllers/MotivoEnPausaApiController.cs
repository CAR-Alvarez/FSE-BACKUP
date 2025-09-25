using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class MotivoEnPausaApiController : ApiController
    {
        // GET: MotivoEnPausaApi
        public IEnumerable<Models.ModeloEstadosDeAPI> Get()
        {
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = ElCoordinadorDeEstados.ObtenerEstadosMotivoEnPausa();
            List<Models.ModeloEstadosDeAPI> LaListaConElModeloAMostrar = new List<Models.ModeloEstadosDeAPI>();
            foreach (var itemTiquete in LaListaDeEstados)
            {
                  Models.ModeloEstadosDeAPI ElModelo = new Models.ModeloEstadosDeAPI();
                ElModelo.Id = itemTiquete.Id;
                ElModelo.Valor = itemTiquete.Valor;
                ElModelo.Nombre = itemTiquete.Nombre;
                ElModelo.Objeto = itemTiquete.Objeto;
            
                LaListaConElModeloAMostrar.Add(ElModelo);
            }
            return LaListaConElModeloAMostrar;
        }
    }
}