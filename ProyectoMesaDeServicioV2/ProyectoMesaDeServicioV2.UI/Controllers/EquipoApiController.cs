using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class EquipoApiController : ApiController
    {
        // GET: api/EquipoApi
        public IEnumerable<Models.ModeloEquipoDeTrabajo> Get(int NumeroTiquete)
        {
     
            
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaDeAsignaciones = ElCoordinadorDeAsignaciones.ObtenerListaDeAsignacionesApi(NumeroTiquete);
            List<Models.ModeloEquipoDeTrabajo> LaListaConElModeloAMostrar = new List<Models.ModeloEquipoDeTrabajo>();
            foreach (var itemTiquete in LaListaDeAsignaciones)
            {
                ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = ElCoordinadorDeTecnicos.ObtenerTecnico(itemTiquete.IdTecnico);
                ProyectoMesaDeServicioV2.Models.Estados ElEstado = ElCoordinadorDeAsignaciones.ObtenerEstadoTiquete(itemTiquete.IdTecnico, NumeroTiquete);
                Models.ModeloEquipoDeTrabajo ElModeloDeAsignacion = new Models.ModeloEquipoDeTrabajo();
                ElModeloDeAsignacion.Nombre = ElTecnico.Nombre;
                ElModeloDeAsignacion.Apellido = ElTecnico.Apellidos;
                ElModeloDeAsignacion.Funcion = itemTiquete.PapelEnElEquipo;
                ElModeloDeAsignacion.Estado = ElEstado.Nombre;
                LaListaConElModeloAMostrar.Add(ElModeloDeAsignacion);
            }
           return LaListaConElModeloAMostrar;
        }

       
    }
}
