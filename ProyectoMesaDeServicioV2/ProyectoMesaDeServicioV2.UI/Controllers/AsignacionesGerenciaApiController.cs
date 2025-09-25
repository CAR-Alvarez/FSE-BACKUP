using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class AsignacionesGerenciaApiController : ApiController
    {
        // GET: api/AsignacionesGerenciaApi
        public IEnumerable<Models.ModeloTecnicosAsignados> Get()
        {

            LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeTecnicos CoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaDeAsignaciones = CoordinadorDeAsignaciones.ListaDeAsignacionesGerencia();
            List<Models.ModeloTecnicosAsignados> LaListaDeAsignacionesADevolver = new List<Models.ModeloTecnicosAsignados>();

            if (LaListaDeAsignaciones.Count == 0)
            {
                Models.ModeloTecnicosAsignados LaAsignacion = new Models.ModeloTecnicosAsignados();
                LaListaDeAsignacionesADevolver.Add(LaAsignacion);
            }
            else
            {

                foreach (var item in LaListaDeAsignaciones)
                {
                    Models.ModeloTecnicosAsignados LaAsignacion = new Models.ModeloTecnicosAsignados();
                    LaAsignacion.TiqueteAsignado = item.IdTiquete;
                    LaAsignacion.NombreDelTecnico = CoordinadorDeTecnicos.ObtenerNombreDelTecnico(item.IdTecnico);
                    LaListaDeAsignacionesADevolver.Add(LaAsignacion);
                }
            }
            return LaListaDeAsignacionesADevolver;
        }

      
    }
}
