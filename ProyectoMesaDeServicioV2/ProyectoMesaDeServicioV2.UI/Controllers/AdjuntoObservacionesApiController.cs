using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class AdjuntoObservacionesApiController : ApiController
    {
        [HttpPost]
        public String Post(ProyectoMesaDeServicioV2.Models.AdjuntoObservacion adjuntoObservacion)
        {


            if (adjuntoObservacion.Consecutivo == null)
            {
                adjuntoObservacion.Consecutivo = "";
            }
            try
            {
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
                String Respuesta = "";
                //temporal mientras se hace en app
                //adjuntoObservacion.Id_Inventario = 0;
                int ISU = 0;
                try
                {
                    if (adjuntoObservacion.ISU != null && adjuntoObservacion.ISU.Length > 0)
                    {
                        ISU = Int32.Parse(adjuntoObservacion.ISU);
                    }
                }
                catch (Exception ex)
                {

                }

                Respuesta = ElCoordinadorDeObservaciones.AgregarAdjuntoObservacion(adjuntoObservacion.IdObservacion, adjuntoObservacion.Tipo, adjuntoObservacion.Nombre, adjuntoObservacion.Adjunto, adjuntoObservacion.Tipo_Viatico, adjuntoObservacion.Consecutivo, adjuntoObservacion.Voucher, adjuntoObservacion.Monto, ISU);
                //Respuesta = ElCoordinadorDeObservaciones.AgregarAdjuntoObservacion(adjuntoObservacion.IdObservacion, adjuntoObservacion.Tipo, adjuntoObservacion.Nombre, adjuntoObservacion.Adjunto, adjuntoObservacion.Tipo_Viatico, adjuntoObservacion.Consecutivo, adjuntoObservacion.Voucher, adjuntoObservacion.Monto);

                return Respuesta;
            }
            catch (Exception Error)
            {
                return "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + Error;
            }

        }

        [HttpGet]
        public IEnumerable<Models.ModeloAdjuntoObservacion> Get(int IdObservacion)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinador = new LogicaDeNegocios.CoordinadorDeObservaciones();
                List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeAdjuntos = new List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion>();
                LaListaDeAdjuntos = ElCoordinador.ObtenerAdjuntoObservaciones(IdObservacion);
                List<Models.ModeloAdjuntoObservacion> LaListaAMostrar = new List<Models.ModeloAdjuntoObservacion>();

                foreach (var item in LaListaDeAdjuntos)
                {
                    Models.ModeloAdjuntoObservacion ElAdjunto = new Models.ModeloAdjuntoObservacion();
                    ElAdjunto.Id = item.Id;
                    ElAdjunto.IdObservacion = item.IdObservacion;
                    ElAdjunto.Tipo = item.Tipo;
                    ElAdjunto.Nombre = item.Nombre;
                    ElAdjunto.Adjunto = "";//item.Adjunto;
                    ElAdjunto.Tipo_Viatico = item.Tipo_Viatico;
                    ElAdjunto.Consecutivo = item.Consecutivo;
                    ElAdjunto.Monto = item.Monto;
                    LaListaAMostrar.Add(ElAdjunto);
                }


                return LaListaAMostrar;
            }
            catch (Exception Error)
            {

                return null;
            }
        }
        [HttpGet]
        public IEnumerable<Models.ModeloAdjuntoObservacion> Get(int IdObservacion, int IdAdjunto)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinador = new LogicaDeNegocios.CoordinadorDeObservaciones();
                List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeAdjuntos = new List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion>();
                LaListaDeAdjuntos = ElCoordinador.ObtenerAdjuntoObservaciones(IdObservacion, IdAdjunto);
                List<Models.ModeloAdjuntoObservacion> LaListaAMostrar = new List<Models.ModeloAdjuntoObservacion>();

                foreach (var item in LaListaDeAdjuntos)
                {
                    Models.ModeloAdjuntoObservacion ElAdjunto = new Models.ModeloAdjuntoObservacion();
                    ElAdjunto.Id = item.Id;
                    ElAdjunto.IdObservacion = item.IdObservacion;
                    ElAdjunto.Tipo = item.Tipo;
                    ElAdjunto.Nombre = item.Nombre;
                    ElAdjunto.Adjunto = item.Adjunto;
                    LaListaAMostrar.Add(ElAdjunto);
                }


                return LaListaAMostrar;
            }
            catch (Exception Error)
            {

                return null;
            }
        }
        [HttpPost]
        public String Post(int IdObservacion, int IdAdjunto)
        {
            String Retorno = "0";
            try
            {
                LogicaDeNegocios.CoordinadorDeObservaciones ElCoordinador = new LogicaDeNegocios.CoordinadorDeObservaciones();
                Retorno = ElCoordinador.EliminarAdjuntoObservaciones(IdObservacion, IdAdjunto).ToString();
            }
            catch (Exception Error)
            {
            }
            return Retorno;
        }




    }
}
