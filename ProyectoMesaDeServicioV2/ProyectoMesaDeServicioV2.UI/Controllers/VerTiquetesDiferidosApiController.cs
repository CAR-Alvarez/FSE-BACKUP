using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class VerTiquetesDiferidosApiController : ApiController
    {
        // GET: api/VerTiquetesDiferidosApi
        [HttpGet]
        public IEnumerable<Models.ModeloAsignacionDeAPI> GetListaDeDiferidos(int IdTecnico)
        {
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeTiquetes CoordinadorDeTiquete = new LogicaDeNegocios.CoordinadorDeTiquetes();

            List<Models.ModeloAsignacionDeAPI> LaListaDeAsignacionesAMostrar = new List<Models.ModeloAsignacionDeAPI>();
            List<ProyectoMesaDeServicioV2.Models.TecnicoTiquete> LaListaDeAsignaciones = CoordinadorDeAsignaciones.ObtenerTodosLosTiquetesDiferidosTecnicoApi(IdTecnico);

            if (LaListaDeAsignaciones.Count == 0)
            {
                Models.ModeloAsignacionDeAPI LaAsignacion = new Models.ModeloAsignacionDeAPI();
                LaListaDeAsignacionesAMostrar.Add(LaAsignacion);
            }
            else
            {

                foreach (var item in LaListaDeAsignaciones)
                {
                    Models.ModeloAsignacionDeAPI LaAsignacion = new Models.ModeloAsignacionDeAPI();
                    ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();

                    ElTiquete = CoordinadorDeTiquete.ObtenerTiquete(item.IdTiquete);
                    LaAsignacion.NumeroDeTiquete = item.IdTiquete;
                    LaAsignacion.Prioridad = CoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(ElTiquete.Prioridad);
                    LaAsignacion.nombreCliente = ElTiquete.NombreDeEmpresa;
                    LaAsignacion.Estado = CoordinadorDeEstados.ObtenerEstadosTiquete(ElTiquete.Estado);
                    LaAsignacion.FechaRegistroTiquete = ElTiquete.FechaRegistro;

                    LaListaDeAsignacionesAMostrar.Add(LaAsignacion);
                }
            }
            return LaListaDeAsignacionesAMostrar;
        }

        [HttpGet]
        public Models.ModeloDeListaDeTerminados VerDetallesDeTiqueteDiferido(int NumeroTiquete, int IdTecnico)
        {
            LogicaDeNegocios.CoordinadorDeEstados CoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeInformesDeTecnico CoordinadorDeInforme = new LogicaDeNegocios.CoordinadorDeInformesDeTecnico();
            ProyectoMesaDeServicioV2.Models.Models_TiquetesTerminados.TiquetesTerminados ElInforme = CoordinadorDeInforme.ObtenerDetallesTiqueteDiferidoAPI(NumeroTiquete, IdTecnico);
            Models.ModeloDeListaDeTerminados ElTiqueteAMostrar = new Models.ModeloDeListaDeTerminados();


            if(ElInforme.ObservacionDelTecnico != null)
            {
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
                ElTiqueteAMostrar.fechaInforme = ElInforme.FechaHora_Informe;
                ElTiqueteAMostrar.Estado = CoordinadorDeEstados.ObtenerEstadosTiquete(ElInforme.Estado);
                ElTiqueteAMostrar.ObservacionDelTecnico = ElInforme.ObservacionDelTecnico;
                ElTiqueteAMostrar.Marca = ElInforme.Marca;
                ElTiqueteAMostrar.Modelo = ElInforme.Modelo;
                ElTiqueteAMostrar.NumeroDeActivo = ElInforme.NumeroDeActivo;
                ElTiqueteAMostrar.DescripcionEquipo = ElInforme.DescripcionEquipo;
                ElTiqueteAMostrar.SerieDeEquipo = ElInforme.SerieDeEquipo;
                ElTiqueteAMostrar.Detalle = ElInforme.DetalleInforme;

            }
            else if (ElInforme.ObservacionDelTecnico == null)
            {
                ProyectoMesaDeServicioV2.Models.Models_TiquetesTerminados.TiquetesTerminados ElInformeEnMesa = CoordinadorDeInforme.ObtenerDetallesTiqueteDiferidoMesaAPI(NumeroTiquete, IdTecnico);

                ElTiqueteAMostrar.Id = ElInformeEnMesa.Id;
                ElTiqueteAMostrar.NombreDelCliente = ElInformeEnMesa.NombreDelCliente;
                ElTiqueteAMostrar.ApellidoDelCliente = ElInformeEnMesa.ApellidoDelCliente;
                ElTiqueteAMostrar.NumeroDeContrato = ElInformeEnMesa.NumeroDeContrato;
                ElTiqueteAMostrar.CorreoElectronico = ElInformeEnMesa.CorreoElectronico;
                ElTiqueteAMostrar.TelefonoEmpresa = ElInformeEnMesa.TelefonoEmpresa;
                ElTiqueteAMostrar.ExtensionEmpresa = ElInformeEnMesa.ExtensionEmpresa;
                ElTiqueteAMostrar.LugarDeAtencion = ElInformeEnMesa.LugarDeAtencion;
                ElTiqueteAMostrar.Titulo = ElInformeEnMesa.Titulo;
                ElTiqueteAMostrar.TipoDePeticion = ElInformeEnMesa.TipoDePeticion;
                ElTiqueteAMostrar.TipoDeServicio = ElInformeEnMesa.TipoDeServicio;
                ElTiqueteAMostrar.FechaRegistro = ElInformeEnMesa.FechaRegistro;
                ElTiqueteAMostrar.Estado = CoordinadorDeEstados.ObtenerEstadosTiquete(ElInformeEnMesa.Estado);
                ElTiqueteAMostrar.Marca = ElInformeEnMesa.Marca;
                ElTiqueteAMostrar.Modelo = ElInformeEnMesa.Modelo;
                ElTiqueteAMostrar.NumeroDeActivo = ElInformeEnMesa.NumeroDeActivo;
                ElTiqueteAMostrar.DescripcionEquipo = ElInformeEnMesa.DescripcionEquipo;
                ElTiqueteAMostrar.ObservacionDelTecnico = "";
                ElTiqueteAMostrar.SerieDeEquipo = ElInformeEnMesa.SerieDeEquipo;
            }

            return ElTiqueteAMostrar;
        }
    }
}
