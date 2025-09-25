using System;
using System.Collections.Generic;

using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Web;
using System.Web.Mvc;


namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class AdjuntoObservacionController : Controller
    {
        // GET: AdjuntoObservacion
        //public ActionResult Index()
        //{
        //    return View();
        //}

        // GET: AdjuntoObservacion/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AdjuntoObservacion/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AdjuntoObservacion/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: AdjuntoObservacion/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AdjuntoObservacion/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: AdjuntoObservacion/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AdjuntoObservacion/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }


        private const int Thumb_Size = 160;
        public ActionResult BuscarTecnicoObservaciones(int Id)
        {
            ViewBag.IdTiquete = Id;
            ViewBag.ThumbSize = Thumb_Size;

            // traigo a los técnicos asociados a este id del tiquete
            LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntoObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();
            var miLista = ElCoordinadorDeAdjuntoObservacion.ObtenerAdjuntosTecnico(Id);
            SelectList miListaDeTecnicos = new SelectList(miLista, "idTecnico", "NombreTecnico");
            ViewBag.miListaDeTecnicos = miListaDeTecnicos;

            return View();
        }

        //[HttpPost]
        [HttpGet]
        public ActionResult AdjuntoObservacion(int IdTecnico, int IdTiquete)
        {

            LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntosObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();

            List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeObservaciones = ElCoordinadorDeAdjuntosObservacion.ObtenerObservacionesDelTecnico(IdTecnico, IdTiquete);

            //List<ProyectoMesagetDeServicioV2.Models.AdjuntoObservacion> LaListaDe_Observaciones = ElCoordinadorDeAdjuntosObservacion.ObtenerObservaciones_DelTecnico(IdTecnico, IdTiquete);


            List<Models.ModeloAdjuntoObservaciones> AdjuntoObservaciones = new List<Models.ModeloAdjuntoObservaciones>();


            //if (LaListaDe_Observaciones.Count > 0 && LaListaDeObservaciones.Count > 0)
            //if (LaListaDeObservaciones.Count > 0)
            //{
                //foreach (var item in LaListaDe_Observaciones)
                //{
                //    Models.ModeloAdjuntoObservaciones ElObservacionAMostrar = new Models.ModeloAdjuntoObservaciones();
                //    ElObservacionAMostrar.idTiquete = item.idTiquete;
                //    ElObservacionAMostrar.NombreTecnico = item.NombreTecnico;
                //    ElObservacionAMostrar.Observacion = item.Observacion;
                //    ElObservacionAMostrar.Adjuntos = item.Adjunto;
                //    ElObservacionAMostrar.FECHAHORA_ADJUNTO = item.FECHAHORA_ADJUNTO;
                //    ElObservacionAMostrar.Id = item.Id;
                //    ElObservacionAMostrar.DetalleCierre = item.DetalleCierre;


                //    AdjuntoObservaciones.Add(ElObservacionAMostrar);
                //}

                foreach (var item in LaListaDeObservaciones)
                {
                    Models.ModeloAdjuntoObservaciones ElObservacionAMostrar = new Models.ModeloAdjuntoObservaciones();
                    ElObservacionAMostrar.idTiquete = item.idTiquete;
                    ElObservacionAMostrar.NombreTecnico = item.NombreTecnico;
                    ElObservacionAMostrar.Observacion = item.Observacion;
                    ElObservacionAMostrar.Adjuntos = item.Adjunto;
                    ElObservacionAMostrar.FECHAHORA_ADJUNTO = item.FECHAHORA_ADJUNTO;
                    ElObservacionAMostrar.Id = item.Id;
                    ElObservacionAMostrar.DetalleCierre = item.DetalleCierre;

                AdjuntoObservaciones.Add(ElObservacionAMostrar);
                }

            //}


            //if (LaListaDeObservaciones.Count == 0 && LaListaDe_Observaciones.Count > 0)
            //{
            //    foreach (var item in LaListaDe_Observaciones)
            //    {
            //        Models.ModeloAdjuntoObservaciones ElObservacionAMostrar = new Models.ModeloAdjuntoObservaciones();
            //        ElObservacionAMostrar.idTiquete = item.idTiquete;
            //        ElObservacionAMostrar.NombreTecnico = item.NombreTecnico;
            //        ElObservacionAMostrar.Observacion = item.Observacion;
            //        ElObservacionAMostrar.Adjuntos = item.Adjunto;
            //        ElObservacionAMostrar.FECHAHORA_ADJUNTO = item.FECHAHORA_ADJUNTO;
            //        ElObservacionAMostrar.Id = item.Id;
            //        ElObservacionAMostrar.DetalleCierre = item.DetalleCierre;


            //        AdjuntoObservaciones.Add(ElObservacionAMostrar);
            //    }
            //}
            //else if (LaListaDeObservaciones.Count > 0 && LaListaDe_Observaciones.Count == 0)
            //{
            //    foreach (var item in LaListaDeObservaciones)
            //    {
            //        Models.ModeloAdjuntoObservaciones ElObservacionAMostrar = new Models.ModeloAdjuntoObservaciones();
            //        ElObservacionAMostrar.idTiquete = item.idTiquete;
            //        ElObservacionAMostrar.NombreTecnico = item.NombreTecnico;
            //        ElObservacionAMostrar.Observacion = item.Observacion;
            //        ElObservacionAMostrar.Adjuntos = item.Adjunto;
            //        ElObservacionAMostrar.FECHAHORA_ADJUNTO = item.FECHAHORA_ADJUNTO;
            //        ElObservacionAMostrar.Id = item.Id;
            //        ElObservacionAMostrar.DetalleCierre = item.DetalleCierre;


            //        AdjuntoObservaciones.Add(ElObservacionAMostrar);
            //    }
            //}



            return View(AdjuntoObservaciones);

        }


        [HttpGet]

        public FileResult GetArchive(int id)
        {
            LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes();
            LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntosObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();

            List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeObservaciones = ElCoordinadorDeAdjuntosObservacion.ObtenerArchivoDeObservacion(id);

            byte[] myByte = null;

            string nombreArchivo = "";
            string extension = "";
            string NombreCompleto = "";
            foreach (var item in LaListaDeObservaciones)
            {
                Models.ModeloAdjuntoObservaciones ElObservacionAMostrar = new Models.ModeloAdjuntoObservaciones();

                ElObservacionAMostrar.Adjuntos = item.Adjunto;
                ElObservacionAMostrar.Nombre_Archivo = item.Nombre;
                ElObservacionAMostrar.Extension = item.Extension;

                string archivo = ElObservacionAMostrar.Adjuntos;
                nombreArchivo = ElObservacionAMostrar.Nombre_Archivo;
                extension = ElObservacionAMostrar.Extension;


                //si el archivo tiene extensión se la quita
                int fileExtPos = nombreArchivo.LastIndexOf(".");
                if (fileExtPos >= 0)
                    nombreArchivo = nombreArchivo.Substring(0, fileExtPos);

                NombreCompleto = nombreArchivo + extension;
                myByte = Convert.FromBase64String(archivo);


            }


            return File(myByte, MediaTypeNames.Application.Octet, NombreCompleto);

        }

        [HttpGet]
        public ActionResult AdjuntoObservacionClientes(int IdTiquete, int TipoSolicitud)
        {


            LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntosObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();
            LogicaDeNegocios.CoordinadorDeAdjuntosComercial ElCoordinadorDeAdjuntos = new LogicaDeNegocios.CoordinadorDeAdjuntosComercial();

            int NumSolicitud = 0;

            NumSolicitud = ElCoordinadorDeAdjuntos.ObtenerSolicitudxTiquete(IdTiquete, TipoSolicitud);
            List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial> LaListaDeAdjuntosxSolicitud = ElCoordinadorDeAdjuntos.ObtenerListaAdjuntosComercial(NumSolicitud);
            List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeObservaciones = ElCoordinadorDeAdjuntosObservacion.ObtenerObservacionesDelTecnico(IdTiquete);
            List<Models.ModeloAdjuntoObservaciones> AdjuntoObservaciones = new List<Models.ModeloAdjuntoObservaciones>();

            foreach (var item in LaListaDeAdjuntosxSolicitud)
            {
                Models.ModeloAdjuntoObservaciones ElAdjuntoAMostrar = new Models.ModeloAdjuntoObservaciones();
                ElAdjuntoAMostrar.idTiquete = IdTiquete;
                ElAdjuntoAMostrar.NombreTecnico = item.NombreUsuario;
                ElAdjuntoAMostrar.Observacion = item.Observacion;
                ElAdjuntoAMostrar.Adjuntos = item.Adjunto;
                ElAdjuntoAMostrar.FECHAHORA_ADJUNTO = item.FECHAHORA_ADJUNTO;
                ElAdjuntoAMostrar.Id = item.Id;

                AdjuntoObservaciones.Add(ElAdjuntoAMostrar);
            }

            foreach (var item in LaListaDeObservaciones)
            {
                Models.ModeloAdjuntoObservaciones ElObservacionAMostrar = new Models.ModeloAdjuntoObservaciones();
                ElObservacionAMostrar.idTiquete = item.idTiquete;
                ElObservacionAMostrar.NombreTecnico = item.NombreTecnico;
                ElObservacionAMostrar.Observacion = item.Observacion;
                ElObservacionAMostrar.Adjuntos = item.Adjunto;
                ElObservacionAMostrar.FECHAHORA_ADJUNTO = item.FECHAHORA_ADJUNTO;
                ElObservacionAMostrar.Id = item.Id;
                ElObservacionAMostrar.DetalleCierre = item.DetalleCierre;

                AdjuntoObservaciones.Add(ElObservacionAMostrar);
            }

            return View(AdjuntoObservaciones);


        }

        public JsonResult BusquedaDeAdjuntos(int Observacion_ID)
        {
            LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntosObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();


            List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeAdjuntos = ElCoordinadorDeAdjuntosObservacion.ObtenerAdjuntosDelTecnico(Observacion_ID);


            List<Models.ModeloAdjuntoObservaciones> LaListaConElModeloAMostrar = new List<Models.ModeloAdjuntoObservaciones>();



            foreach (var item in LaListaDeAdjuntos)
            {
                Models.ModeloAdjuntoObservaciones ElObservacionAMostrar = new Models.ModeloAdjuntoObservaciones();
                ElObservacionAMostrar.idTiquete = item.idTiquete;
                ElObservacionAMostrar.NombreTecnico = item.NombreTecnico;
                ElObservacionAMostrar.Observacion = item.Observacion;
                ElObservacionAMostrar.Adjuntos = item.Adjunto;
                ElObservacionAMostrar.FECHAHORA_ADJUNTO = item.FECHAHORA_ADJUNTO;
                ElObservacionAMostrar.Id = item.Id;



                LaListaConElModeloAMostrar.Add(ElObservacionAMostrar);
            }

            return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);

        }
        public FileResult GetArchive_Firma(int Tiquete)
        {
            LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes();
            LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntosObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();

            List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeObservaciones = ElCoordinadorDeAdjuntosObservacion.ObtenerArchivoDeObservacion(Tiquete);

            byte[] myByte = null;

            string nombreArchivo = "";
            string extension = "";
            string NombreCompleto = "";
            foreach (var item in LaListaDeObservaciones)
            {
                Models.ModeloAdjuntoObservaciones ElObservacionAMostrar = new Models.ModeloAdjuntoObservaciones();

                ElObservacionAMostrar.Adjuntos = item.Adjunto;
                ElObservacionAMostrar.Nombre_Archivo = item.Nombre;
                ElObservacionAMostrar.Extension = item.Extension;

                string archivo = ElObservacionAMostrar.Adjuntos;
                nombreArchivo = ElObservacionAMostrar.Nombre_Archivo;
                extension = ElObservacionAMostrar.Extension;


                //si el archivo tiene extensión se la quita
                int fileExtPos = nombreArchivo.LastIndexOf(".");
                if (fileExtPos >= 0)
                    nombreArchivo = nombreArchivo.Substring(0, fileExtPos);

                NombreCompleto = nombreArchivo + extension;
                myByte = Convert.FromBase64String(archivo);


            }


            return File(myByte, MediaTypeNames.Application.Octet, NombreCompleto);

        }
        public ActionResult AdjuntoObservacionSolicitud(int IdTecnico, int IdSolicitud, int tipoSolicitud)
        {

            LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntosObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();

            List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeObservaciones = ElCoordinadorDeAdjuntosObservacion.ObtenerObservacionesDelTecnicoxSolicitud(IdTecnico, IdSolicitud, tipoSolicitud);

            List<Models.ModeloAdjuntoObservaciones> AdjuntoObservaciones = new List<Models.ModeloAdjuntoObservaciones>();


            foreach (var item in LaListaDeObservaciones)
            {
                Models.ModeloAdjuntoObservaciones ElObservacionAMostrar = new Models.ModeloAdjuntoObservaciones();
                ElObservacionAMostrar.idSolicitud = item.idTiquete;
                ElObservacionAMostrar.NombreTecnico = item.NombreTecnico;
                ElObservacionAMostrar.Observacion = item.Observacion;
                ElObservacionAMostrar.Adjuntos = item.Adjunto;
                ElObservacionAMostrar.FECHAHORA_ADJUNTO = item.FECHAHORA_ADJUNTO;
                ElObservacionAMostrar.Id = item.Id;
                ElObservacionAMostrar.DetalleCierre = item.DetalleCierre;

                AdjuntoObservaciones.Add(ElObservacionAMostrar);
            }

            ViewBag.TipoConsulta = "Solicitud";


            return View(AdjuntoObservaciones);

        }

        public JsonResult BusquedaDeAdjuntosSolicitud(int Observacion_ID)
        {
            LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntosObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();


            List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeAdjuntos = ElCoordinadorDeAdjuntosObservacion.ObtenerAdjuntosDelTecnicoxSolicitud(Observacion_ID);


            List<Models.ModeloAdjuntoObservaciones> LaListaConElModeloAMostrar = new List<Models.ModeloAdjuntoObservaciones>();



            foreach (var item in LaListaDeAdjuntos)
            {
                Models.ModeloAdjuntoObservaciones ElObservacionAMostrar = new Models.ModeloAdjuntoObservaciones();
                ElObservacionAMostrar.idSolicitud = item.idTiquete;
                ElObservacionAMostrar.NombreTecnico = item.NombreTecnico;
                ElObservacionAMostrar.Observacion = item.Observacion;
                ElObservacionAMostrar.Adjuntos = item.Adjunto;
                ElObservacionAMostrar.FECHAHORA_ADJUNTO = item.FECHAHORA_ADJUNTO;
                ElObservacionAMostrar.Id = item.Id;



                LaListaConElModeloAMostrar.Add(ElObservacionAMostrar);
            }

            return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);

        }

    }
}
