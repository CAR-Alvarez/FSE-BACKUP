using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class DatosEquiposApiController : ApiController
    {

        public IEnumerable<ProyectoMesaDeServicioV2.Models.MarcasEquipos> Get(bool marca)
        {
            List<ProyectoMesaDeServicioV2.Models.MarcasEquipos> ListaAMostrar = new List<ProyectoMesaDeServicioV2.Models.MarcasEquipos>();
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeEquipos = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
            List<ProyectoMesaDeServicioV2.Models.MarcasEquipos> LasMarcas = ElCoordinadorDeEquipos.ObtenerMarcas();

            foreach (var item in LasMarcas)
            {
                ProyectoMesaDeServicioV2.Models.MarcasEquipos Marcas = new ProyectoMesaDeServicioV2.Models.MarcasEquipos();
                Marcas.ID_Marca = item.ID_Marca;
                Marcas.NombreMarca = item.NombreMarca;
                ListaAMostrar.Add(Marcas);
            }

            return ListaAMostrar;

        }
        public IEnumerable<ProyectoMesaDeServicioV2.Models.MarcasEquipos> Get(bool marca,int Tipo,int valor)
        {
            List<ProyectoMesaDeServicioV2.Models.MarcasEquipos> ListaAMostrar = new List<ProyectoMesaDeServicioV2.Models.MarcasEquipos>();
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeEquipos = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
            List<ProyectoMesaDeServicioV2.Models.MarcasEquipos> LasMarcas = ElCoordinadorDeEquipos.ObtenerMarcasF(Tipo);

            foreach (var item in LasMarcas)
            {
                ProyectoMesaDeServicioV2.Models.MarcasEquipos Marcas = new ProyectoMesaDeServicioV2.Models.MarcasEquipos();
                Marcas.ID_Marca = item.ID_Marca;
                Marcas.NombreMarca = item.NombreMarca;
                ListaAMostrar.Add(Marcas);
            }

            return ListaAMostrar;

        }
        public IEnumerable<ProyectoMesaDeServicioV2.Models.TiposEquipos> Get()
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeEquipos = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
            List<ProyectoMesaDeServicioV2.Models.TiposEquipos> LosTipos = ElCoordinadorDeEquipos.ObtenerTipos();
            List<ProyectoMesaDeServicioV2.Models.TiposEquipos> ListaAMostrar = new List<ProyectoMesaDeServicioV2.Models.TiposEquipos>();
            foreach (var item in LosTipos)
            {
                ProyectoMesaDeServicioV2.Models.TiposEquipos Tipos = new ProyectoMesaDeServicioV2.Models.TiposEquipos();
                Tipos.ID_Tipo = item.ID_Tipo;
                Tipos.NombreTipo = item.NombreTipo;
                ListaAMostrar.Add(Tipos);
            }

            return ListaAMostrar;
        }
        //public IEnumerable<ProyectoMesaDeServicioV2.Models.TiposEdificios> Get(int IDProyecto)
        //{
        //    LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeEquipos = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
        //    List<ProyectoMesaDeServicioV2.Models.TiposEquipos> LosTipos = ElCoordinadorDeEquipos.ObtenerTipos();
        //    List<ProyectoMesaDeServicioV2.Models.TiposEquipos> ListaAMostrar = new List<ProyectoMesaDeServicioV2.Models.TiposEquipos>();
        //    foreach (var item in LosTipos)
        //    {
        //        ProyectoMesaDeServicioV2.Models.TiposEquipos Tipos = new ProyectoMesaDeServicioV2.Models.TiposEquipos();
        //        Tipos.ID_Tipo = item.ID_Tipo;
        //        Tipos.NombreTipo = item.NombreTipo;
        //        ListaAMostrar.Add(Tipos);
        //    }

        //    return ListaAMostrar;
        //}
        public IEnumerable<ProyectoMesaDeServicioV2.Models.FamiliasEquipos> Get(int Marca, int Tipo)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeEquipos = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
            List<ProyectoMesaDeServicioV2.Models.FamiliasEquipos> LasFamilias = ElCoordinadorDeEquipos.ObtenerFamilias(Marca, Tipo);
            // List <ProyectoMesaDeServicioV2.Models.ModelosEquipos> LosModelos = new List<ProyectoMesaDeServicioV2.Models.ModelosEquipos>();
            List<ProyectoMesaDeServicioV2.Models.FamiliasEquipos> ListaAMostrar = new List<ProyectoMesaDeServicioV2.Models.FamiliasEquipos>();
            foreach (var item in LasFamilias)
            {
                ProyectoMesaDeServicioV2.Models.FamiliasEquipos Familias = new ProyectoMesaDeServicioV2.Models.FamiliasEquipos();
                Familias.ID_Familia = item.ID_Familia;
                Familias.NombreFamilia = item.NombreFamilia;
                ListaAMostrar.Add(Familias);
            }

            return ListaAMostrar;
        }

        public IEnumerable<ProyectoMesaDeServicioV2.Models.ModelosEquipos> Get(int Familia)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEquipos ElCoordinadorDeEquipos = new LogicaDeNegocios.CoordinadorDeInventarioEquipos();
            List<ProyectoMesaDeServicioV2.Models.ModelosEquipos> LosModelos = ElCoordinadorDeEquipos.ObtenerModelos(Familia);
            List<ProyectoMesaDeServicioV2.Models.ModelosEquipos> ListaAMostrar = new List<ProyectoMesaDeServicioV2.Models.ModelosEquipos>();
            foreach (var item in LosModelos)
            {
                ProyectoMesaDeServicioV2.Models.ModelosEquipos Familias = new ProyectoMesaDeServicioV2.Models.ModelosEquipos();
                Familias.ID_Modelo = item.ID_Modelo;
                Familias.NombreModelo = item.NombreModelo;
                ListaAMostrar.Add(Familias);
            }

            return ListaAMostrar;
        }

    }
}
