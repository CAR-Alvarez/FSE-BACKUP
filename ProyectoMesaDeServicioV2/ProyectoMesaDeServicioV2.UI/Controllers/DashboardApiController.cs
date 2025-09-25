using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class DashboardApiController : ApiController
    {
        // GET: api/DashboardApi
        public Models.ModeloDashboard Get()
        {
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinador = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            DateTime FechaDelMes = LaFuncion.ObtenerFechaDelServidor();
            int TotalTiquetesEnCola =0, TotalTiquetesEnAtencion =0, TotalTiquetesTerminados =0;
            Double PorcentajeEnCola = 0, PorcentajeEnAtencion = 0, PorcentajeTerminado = 0;
            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnCola = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMes(FechaDelMes);
            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencion = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMes(FechaDelMes);
            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminados = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMes(FechaDelMes);

            Models.ModeloDashboard ElModeloDelApi = new Models.ModeloDashboard();

            TotalTiquetesEnCola = LaListaDeTiquetesEnCola.Count;
            TotalTiquetesEnAtencion = LaListaDeTiquetesEnAtencion.Count;
            TotalTiquetesTerminados = LaListaDeTiquetesTerminados.Count;

            int SumaTotalDeTiquetes = LaListaDeTiquetesTerminados.Count + LaListaDeTiquetesEnCola.Count + LaListaDeTiquetesEnAtencion.Count;

             PorcentajeEnCola = ((Double)TotalTiquetesEnCola / (Double)SumaTotalDeTiquetes) * 100;
             PorcentajeEnAtencion = ((Double)TotalTiquetesEnAtencion / (Double)SumaTotalDeTiquetes) * 100;
             PorcentajeTerminado = ((Double)TotalTiquetesTerminados / (Double)SumaTotalDeTiquetes) * 100;

            ///////////////////////////////////////////////////////////////////////
            ///
            if (PorcentajeEnCola.ToString().Equals("NaN"))
            {
                PorcentajeEnCola = 0;
            }
            if (PorcentajeEnAtencion.ToString().Equals("NaN"))
            {
                PorcentajeEnAtencion = 0;
            }
            if (PorcentajeTerminado.ToString().Equals("NaN"))
            {
                PorcentajeTerminado = 0;
            }

            ElModeloDelApi.CantidadDeTiquetesEnAtencion = TotalTiquetesEnAtencion;
            ElModeloDelApi.CantidadDeTiquetesRegistrados = TotalTiquetesEnCola;
            ElModeloDelApi.CantidadDeTiquetesTerminados = TotalTiquetesTerminados;
            ElModeloDelApi.PorcentajeDeTiquetesEnAtencion = PorcentajeEnAtencion;
            ElModeloDelApi.PorcentajeDeTiquetesRegistrados = PorcentajeEnCola;
            ElModeloDelApi.PorcentajeDeTiquetesTerminados = PorcentajeTerminado;

            return ElModeloDelApi;
        }
    }
}
