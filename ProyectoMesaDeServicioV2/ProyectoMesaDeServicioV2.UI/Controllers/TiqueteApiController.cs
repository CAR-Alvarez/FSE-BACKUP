
using ProyectoMesaDeServicioV2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class TiqueteApiController : ApiController
    {

        // GET: api/TiqueteApi/5
        public Models.ModeloTiqueteAPI Get(int NumeroTiquete)
        {
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = CoordinadorDeTiquetes.ObtenerTiqueteApi(NumeroTiquete);
            Models.ModeloTiqueteAPI ElTiqueteAMostrar = new Models.ModeloTiqueteAPI();
            ECPDSTiqueteDesc ECPDS = CoordinadorDeTiquetes.ObtenerECPDS(ElTiquete.Id);

            //******************************
            ElTiqueteAMostrar.Equipo = ECPDS.Equipo;
            ElTiqueteAMostrar.Categoria = ECPDS.Categoria;
            ElTiqueteAMostrar.Problema = ECPDS.Problema;
            ElTiqueteAMostrar.Diagnostico = ECPDS.Diagnostico;
            ElTiqueteAMostrar.Solucion = ECPDS.Solucion;
            //******************************

            ElTiqueteAMostrar.Id = ElTiquete.Id;
            ElTiqueteAMostrar.NombreDeEmpresa = ElTiquete.NombreDeEmpresa;
            ElTiqueteAMostrar.NombreDelCliente = ElTiquete.NombreDelCliente;
            ElTiqueteAMostrar.ApellidoDelCliente = ElTiquete.ApellidoDelCliente;
            ElTiqueteAMostrar.NumeroDeContrato = ElTiquete.NumeroDeContrato;
            ElTiqueteAMostrar.CorreoElectronico = ElTiquete.CorreoElectronico;
            ElTiqueteAMostrar.TelefonoEmpresa = ElTiquete.TelefonoEmpresa;
            ElTiqueteAMostrar.ExtensionEmpresa = ElTiquete.ExtensionEmpresa;
            ElTiqueteAMostrar.TipoPeticion = ElTiquete.TipoDePeticion;
            ElTiqueteAMostrar.Linea_Conectividad = ElTiquete.Linea_Conectividad;

            if (ElTiqueteAMostrar.NombreDeEmpresa == "GRUPO FYC S.A."  || ElTiqueteAMostrar.NombreDeEmpresa == "SERVICIOS TECNOLOGICOS MODERNOS INTEGRADOS / SETEMI S.A." || ElTiqueteAMostrar.NombreDeEmpresa == "MULTISERVICIOS FONT S.A")
            {
                ElTiqueteAMostrar.LugarDeAtencion = ElTiquete.LugarDeAtencion + " - LC:" + ElTiquete.Linea_Conectividad;
            }
            else
            {
                ElTiqueteAMostrar.LugarDeAtencion = ElTiquete.LugarDeAtencion;
            }
            
            ElTiqueteAMostrar.Titulo = ElTiquete.Titulo;
            ElTiqueteAMostrar.Prioridad = CoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(ElTiquete.Prioridad);
            ElTiqueteAMostrar.Detalle = ElTiquete.Detalle;
            ElTiqueteAMostrar.FechaRegistro = ElTiquete.FechaRegistro;
            ElTiqueteAMostrar.TiempoEstimado = ElTiquete.TiempoEstimado;
            ElTiqueteAMostrar.FechaEstimada = ElTiquete.FechaEstimada;
            ElTiqueteAMostrar.SerieDeEquipo = ElTiquete.SerieDeEquipo;
            ElTiqueteAMostrar.Marca = ElTiquete.Marca;
            ElTiqueteAMostrar.Modelo = ElTiquete.Modelo;
            ElTiqueteAMostrar.DescripcionEquipo = ElTiquete.DescripcionEquipo;
            ElTiqueteAMostrar.NumeroDeCasoExterno = ElTiquete.NumeroDeCaso;
            ElTiqueteAMostrar.EstadoTiquete = ElTiquete.Estado;
            ElTiqueteAMostrar.CantObservaciones = ElTiquete.CantObservaciones;
            return ElTiqueteAMostrar;
        }
  
    }
}
