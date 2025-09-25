using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class VerEquiposApiController : ApiController
    {
        // GET: api/VerEquiposApi
        [HttpGet]
        public IEnumerable<ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdusVistaApi> GetEquipo(String valor)
        {
            LogicaDeNegocios.CoordinadorDeInventarioEdus CoordinadorDeInventario = new LogicaDeNegocios.CoordinadorDeInventarioEdus();
          
            List<ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdusVistaApi> LaListaDeEquiposAMostrar = new List<ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdusVistaApi>();
            List<ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdusVistaApi> LaListaDeEquipos= CoordinadorDeInventario.ConsultarEquipoSerieAPI(valor);

            if (LaListaDeEquipos.Count == 0)
            {
                ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdusVistaApi ElEquipo = new ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdusVistaApi();
                LaListaDeEquiposAMostrar.Add(ElEquipo);
            }
            else
            {

                foreach (var item in LaListaDeEquipos)
                {
                    ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdusVistaApi ElEquipo = new ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdusVistaApi();
                    //ID, NOMBRE,ACTIVO,SERIE,MODELO,TIPO,MARCA,IPINTERNA1,FAMILIA,EDIFICIO,PISO,SALA,RACK
                    ElEquipo.Id = item.Id;
                    ElEquipo.Nombre = item.Nombre;
                    ElEquipo.Activo = item.Activo;
                    ElEquipo.Serie = item.Serie;
                    ElEquipo.Modelo = item.Modelo;
                    ElEquipo.Tipo = item.Tipo;
                    ElEquipo.Marca = item.Marca;
                    ElEquipo.IPInterna = item.IPInterna;
                    ElEquipo.Familia = item.Familia;
                    ElEquipo.Edificio = item.Edificio;
                    ElEquipo.Piso = item.Piso;
                    ElEquipo.Sala = item.Sala;
                    ElEquipo.Rack = item.Rack;
                    ElEquipo.Estado = "1";
                    ElEquipo.Cuarto = "";

                    LaListaDeEquiposAMostrar.Add(ElEquipo);
                }
            }
            return LaListaDeEquiposAMostrar;
        }

        [HttpGet]
        public ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdusVistaApi VerDetallesDeTiqueteDiferido(int idEquipo)
        {
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeInventarioEdus CoordinadorDeInventario= new LogicaDeNegocios.CoordinadorDeInventarioEdus();
            ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdusVistaApi ElEquipo = CoordinadorDeInventario.ObtenerDetallesDelEquipoAPI(idEquipo);
            ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdusVistaApi ElEquipoAMostrar = new ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdusVistaApi();



            ElEquipoAMostrar.Id = ElEquipo.Id;
            ElEquipoAMostrar.Nombre = ElEquipo.Nombre;
            ElEquipoAMostrar.Tipo = ElEquipo.Tipo;
            ElEquipoAMostrar.Modelo = ElEquipo.Modelo;
            ElEquipoAMostrar.Familia = ElEquipo.Familia;
            ElEquipoAMostrar.Marca = ElEquipo.Marca;
            ElEquipoAMostrar.IPInterna = ElEquipo.IPInterna;
            ElEquipoAMostrar.Activo = ElEquipo.Activo;
            ElEquipoAMostrar.Serie = ElEquipo.Serie;
            ElEquipoAMostrar.Rack = ElEquipo.Rack;
            ElEquipoAMostrar.Cuarto = ElEquipo.Cuarto;
            ElEquipoAMostrar.Estado = ElEquipo.Estado;
               

            return ElEquipoAMostrar;
        }
    }
}
