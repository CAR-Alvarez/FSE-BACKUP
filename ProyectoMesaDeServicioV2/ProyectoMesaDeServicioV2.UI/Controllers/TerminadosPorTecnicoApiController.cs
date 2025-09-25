using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class TerminadosPorTecnicoApiController : ApiController
    {
        [HttpGet]
        public IEnumerable<Models.ModeloDeListaDeTerminados> ObtenerTerminados(int IdTecnico)
        {
            LogicaDeNegocios.CoordinadorDeInformesDeTecnico CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeInformesDeTecnico();
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquete = new LogicaDeNegocios.CoordinadorDeTiquetes();

            List<Models.ModeloDeListaDeTerminados> LaListaDeTerminadosAMostrar = new List<Models.ModeloDeListaDeTerminados>();
            List<ProyectoMesaDeServicioV2.Models.Models_TiquetesTerminados.TiquetesTerminados> LaListaDeTerminados = CoordinadorDeAsignaciones.ListaDeTerminadosApi(IdTecnico);



            foreach (var item in LaListaDeTerminados)
            {
                Models.ModeloDeListaDeTerminados LaAsignacion = new Models.ModeloDeListaDeTerminados();
                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();

                ElTiquete = CoordinadorDeTiquete.ObtenerTiquete(item.Id);
                LaAsignacion.IdTiquete = item.Id;
                LaAsignacion.FechaDeRegistro = item.FechaHora_Informe;
                LaAsignacion.LugarDeAtencion= ElTiquete.LugarDeAtencion;
                LaAsignacion.Estado = CoordinadorDeEstados.ObtenerEstadosTiquete(item.Estado);

                LaListaDeTerminadosAMostrar.Add(LaAsignacion);
            }

            return LaListaDeTerminadosAMostrar;
        }

        [HttpGet]
        public Models.ModeloDeListaDeTerminados VerDetallesDeAtencionRealizada(int NumeroTiquete)
        {
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeInformesDeTecnico CoordinadorDeInforme = new LogicaDeNegocios.CoordinadorDeInformesDeTecnico();
            ProyectoMesaDeServicioV2.Models.Models_TiquetesTerminados.TiquetesTerminados ElInforme = CoordinadorDeInforme.ObtenerTiqueteTerminadoApi(NumeroTiquete);
            Models.ModeloDeListaDeTerminados ElTiqueteAMostrar = new Models.ModeloDeListaDeTerminados();
           
            ElTiqueteAMostrar.Id = ElInforme.Id;
            ElTiqueteAMostrar.NombreDelCliente = ElInforme.NombreDelCliente;
            ElTiqueteAMostrar.ApellidoDelCliente = ElInforme.ApellidoDelCliente;
            ElTiqueteAMostrar.NumeroDeContrato = ElInforme.NumeroDeContrato;
            ElTiqueteAMostrar.CorreoElectronico = ElInforme.CorreoElectronico;
            ElTiqueteAMostrar.TelefonoEmpresa = ElInforme.TelefonoEmpresa;
            ElTiqueteAMostrar.ExtensionEmpresa = ElInforme.ExtensionEmpresa;
            ElTiqueteAMostrar.LugarDeAtencion = ElInforme.LugarDeAtencion;
            ElTiqueteAMostrar.Titulo = ElInforme.Titulo;
            ElTiqueteAMostrar.TipoDePeticion = ElInforme.TipoDePeticion;
            ElTiqueteAMostrar.TipoDeServicio = ElInforme.TipoDeServicio;
            ElTiqueteAMostrar.FechaRegistro = ElInforme.FechaRegistro;
            ElTiqueteAMostrar.FechaCierre = ElInforme.FechaCierre;
            ElTiqueteAMostrar.Marca = ElInforme.Marca;
            ElTiqueteAMostrar.Modelo = ElInforme.Modelo;
            ElTiqueteAMostrar.DescripcionEquipo = ElInforme.DescripcionEquipo;
            ElTiqueteAMostrar.ObservacionDelTecnico = ElInforme.ObservacionDelTecnico;
            ElTiqueteAMostrar.TipoDeRegistro = ElInforme.TipoDeRegistro;
            ElTiqueteAMostrar.SerieEntrante = ElInforme.SerieEntrante;
            ElTiqueteAMostrar.SerieSaliente = ElInforme.SerieSaliente;
            ElTiqueteAMostrar.NumeroDeActivo = ElInforme.NumeroDeActivo;


            return ElTiqueteAMostrar;
        }
    }
}
