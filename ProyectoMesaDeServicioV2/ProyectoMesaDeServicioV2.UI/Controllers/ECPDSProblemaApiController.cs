using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class ECPDSProblemaApiController : ApiController
    {
        // GET: ECPDSApi
        public IEnumerable<ECPDS> Get(int idEquipo, int idCategoria)
        {
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            IEnumerable<System.Web.Mvc.SelectListItem> Categorias = ElCoordinadorDeTiquetes.ECPDS_ObtenerProblemas(idEquipo, idCategoria);
            List<ECPDS> LaListaConElModeloAMostrar = new List<ECPDS>();
            foreach (var itemTiquete in Categorias)
            {
                ECPDS ElModelo = new ECPDS();
                ElModelo.Id = Int32.Parse(itemTiquete.Value);
                ElModelo.Nombre = itemTiquete.Text;

                LaListaConElModeloAMostrar.Add(ElModelo);
            }
            return LaListaConElModeloAMostrar;
        }
    }
}