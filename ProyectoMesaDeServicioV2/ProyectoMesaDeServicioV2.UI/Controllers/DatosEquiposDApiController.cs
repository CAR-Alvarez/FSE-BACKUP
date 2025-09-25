using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class DatosEquiposDApiController : ApiController
    {
        public IEnumerable<ProyectoMesaDeServicioV2.Models.TiposEdificios> Get(int id_Proyecto)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeEquipos = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
            List<ProyectoMesaDeServicioV2.Models.TiposEdificios> LosTipos = ElCoordinadorDeEquipos.ObtenerEdificios(id_Proyecto);
            List<ProyectoMesaDeServicioV2.Models.TiposEdificios> ListaAMostrar = new List<ProyectoMesaDeServicioV2.Models.TiposEdificios>();
            foreach (var item in LosTipos)
            {
                ProyectoMesaDeServicioV2.Models.TiposEdificios Tipos = new ProyectoMesaDeServicioV2.Models.TiposEdificios();
                Tipos.ID_Tipo = item.ID_Tipo;
                Tipos.NombreEdificio = item.NombreEdificio;
                ListaAMostrar.Add(Tipos);
            }

            return ListaAMostrar;
        }

        public IEnumerable<ProyectoMesaDeServicioV2.Models.TiposPisos> Get(int id_Proyecto,int id_Edificio)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeEquipos = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
            List<ProyectoMesaDeServicioV2.Models.TiposPisos> LosTipos = ElCoordinadorDeEquipos.ObtenerPisos(id_Edificio);
            List<ProyectoMesaDeServicioV2.Models.TiposPisos> ListaAMostrar = new List<ProyectoMesaDeServicioV2.Models.TiposPisos>();
            foreach (var item in LosTipos)
            {
                ProyectoMesaDeServicioV2.Models.TiposPisos Tipos = new ProyectoMesaDeServicioV2.Models.TiposPisos();
                Tipos.ID_Tipo = item.ID_Tipo;
                Tipos.NombrePisos = item.NombrePisos;
                ListaAMostrar.Add(Tipos);
            }

            return ListaAMostrar;
        }
        public IEnumerable<ProyectoMesaDeServicioV2.Models.TiposProyectos> Get()
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeEquipos = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
            List<ProyectoMesaDeServicioV2.Models.TiposProyectos> LosTipos = ElCoordinadorDeEquipos.ObtenerProyectos();
            List<ProyectoMesaDeServicioV2.Models.TiposProyectos> ListaAMostrar = new List<ProyectoMesaDeServicioV2.Models.TiposProyectos>();
            foreach (var item in LosTipos)
            {
                ProyectoMesaDeServicioV2.Models.TiposProyectos Tipos = new ProyectoMesaDeServicioV2.Models.TiposProyectos();
                Tipos.ID_Tipo = item.ID_Tipo;
                Tipos.NombreProyecto = item.NombreProyecto;
                ListaAMostrar.Add(Tipos);
            }

            return ListaAMostrar;
        }
    }
}
