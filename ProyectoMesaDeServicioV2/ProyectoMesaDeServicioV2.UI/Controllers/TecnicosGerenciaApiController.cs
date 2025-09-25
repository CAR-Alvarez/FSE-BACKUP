using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class TecnicosGerenciaApiController : ApiController
    {
        // GET: api/TecnicosGerenciaApi
        public IEnumerable<Models.ModeloListaDeTecnicos> Get()
        {

            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeNegocios = new LogicaDeNegocios.CoordinadorDeTecnicos();
            List<ProyectoMesaDeServicioV2.Models.Tecnico> LaListaDeTecnicos = ElCoordinadorDeNegocios.ObtenerTodosLosTecnicos();
            List<Models.ModeloListaDeTecnicos> LaListaDeTecnicosAMostrar = new List<Models.ModeloListaDeTecnicos>();

            foreach (var item in LaListaDeTecnicos)
            {
                Models.ModeloListaDeTecnicos ElModeloDeTecnicos = new Models.ModeloListaDeTecnicos();
                ElModeloDeTecnicos.NombreDelTecnico = item.Nombre + " " + item.Apellidos;
                LaListaDeTecnicosAMostrar.Add(ElModeloDeTecnicos);
            }
            return LaListaDeTecnicosAMostrar;
            }

       
    }
}
