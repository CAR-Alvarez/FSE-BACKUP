using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Web;
using System.Web.Mvc;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class AdjuntosComercialController : Controller
    {
        public static bool showSuccessAlert = true;
        // GET: AdjuntosClientes
        public ActionResult AdjuntosComercial(String USER,String NUMSOLICITUD)
        {

            LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinador = new LogicaDeNegocios.CoordinadoDeSolicitudes();

            int Id_Tiquete = ElCoordinador.ObtenerTiquetexSolicitud(int.Parse(NUMSOLICITUD));

            ViewBag.IdTiquete = Id_Tiquete;
            ViewBag.User = USER;
            ViewBag.NumSolicitud = NUMSOLICITUD;
            Session["IDSOLICITUD"] = NUMSOLICITUD;

            //ViewBag.ThumbSize = ThumbSize;
            return View();
        }
        public ActionResult BusquedaAdjuntosComerical()
        {
            
            return View();
        }
        private const int ThumbSize = 160;
      

        [HttpGet]
        public ActionResult Upload(String USER, String NumSolicitud, IEnumerable<string> names = null)
        {
            //busca la ultima solcitud hecha por el consultor

            LogicaDeNegocios.CoordinadorDeAdjuntos ElCoordinadorDeAdjuntos = new LogicaDeNegocios.CoordinadorDeAdjuntos();
            //busca la ultima solcitud hecha por el consultor
            var folder = GetUploadFolder(NumSolicitud);

            var files = from file in folder.GetFiles()
                        where names == null || names.Contains(file.Name, StringComparer.OrdinalIgnoreCase)
                        select new
                        {
                            deleteType = "POST",
                            name = file.Name,
                            size = file.Length,
                            url = Url.Action("GetFile", "Tiquetes", new { file.Name,NumSolicitud }),
                            thumbnailUrl = Url.Action("GetFile", "Tiquetes", new { file.Name, NumSolicitud, thumbnail = true }),
                            deleteUrl = Url.Action("DeleteFile", "Tiquetes", new { file.Name, NumSolicitud, USER }),
                            user = ElCoordinadorDeAdjuntos.ObtenerAdjuntosPorRuta(folder.FullName + @"\" + file.Name),
                        };

            return Json(new { files }, JsonRequestBehavior.AllowGet);
        }
        private static DirectoryInfo GetUploadFolder(String NumSolicitud)
        {
            //var desktop = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var desktop = System.Configuration.ConfigurationManager.AppSettings["RUTA"];
            var upload = Path.Combine(desktop, System.Configuration.ConfigurationManager.AppSettings["CARPETA"] + NumSolicitud); //PARA PRUEBAS
                                                                                                                                  // var upload = Path.Combine(desktop, @"Adjuntos\"+NumeroTiquete); PARA PRODUCCION
            var di = new DirectoryInfo(upload);

            if (!di.Exists)
                di.Create();

            return di;
        }

        [HttpPost]
        public ActionResult Upload(String Observacion, String USER, String NumSolicitud)
        {
            var files = Request.Files
                .Cast<string>()
                .Select(k => Request.Files[k])
                .ToArray();


            foreach (var file in files)
                SaveFileToDisk(file, NumSolicitud, USER, Observacion);

            var names = files.Select(f => f.FileName);
            ViewBag.showSuccessAlert = showSuccessAlert;

            return Upload(USER, NumSolicitud, names);
           
        }
        private static void SaveFileToDisk(HttpPostedFileBase file, String NumSolicitud, String Usuario,String OBSERVACION)
        {
            LogicaDeNegocios.CoordinadorDeAdjuntosComercial ElCoordinadorDeAdjuntos = new LogicaDeNegocios.CoordinadorDeAdjuntosComercial();
            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();

            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);

            ///////////////////////////Guarda en el Folder//////////////////////
            var folder = GetUploadFolder(NumSolicitud);
                var targetPath = Path.Combine(folder.FullName, file.FileName);
                file.SaveAs(targetPath);

                ///////////////////////////////Guarda en Historico
                ///
                //ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                //ElHistorial.IdIObjeto = Convert.ToInt32(NumSolicitud);
                //ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                //ElHistorial.IdUsuario = ElUsuario.ID;
                //ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Agregar;
                //ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Adjuntos;
                //ElHistorial.ValorActual = "Agrega el Adjunto: " + file.FileName;
                //ElHistorial.ValorAnterior = "Agrega el Adjunto: " + file.FileName;
                //ElCoordinadorDeHistorial.Registrar(ElHistorial);

                ///Guarda en Base de Datos el adjunto 
                ProyectoMesaDeServicioV2.Models.AdjuntosComercial adjuntoObservacion = new ProyectoMesaDeServicioV2.Models.AdjuntosComercial();


                //se realiza la conversion el file en tipo BASE64
                byte[] fileInBytes = new byte[file.ContentLength];
                using (BinaryReader theReader = new BinaryReader(file.InputStream))
                {
                    fileInBytes = theReader.ReadBytes(file.ContentLength);
                }
                string fileAsString = Convert.ToBase64String(fileInBytes);

                string fileExtention = System.IO.Path.GetExtension(file.FileName);

                switch (fileExtention)
                {
                    case ".pdf":
                        fileAsString = "application/pdf," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".jpg":
                        fileAsString = "image/jpeg," + fileAsString;
                        adjuntoObservacion.Tipo = 1; break;
                    case ".png":
                        fileAsString = "image/png," + fileAsString;
                        adjuntoObservacion.Tipo = 1; break;
                    case ".jpeg":
                        fileAsString = "image/jpeg," + fileAsString;
                        adjuntoObservacion.Tipo = 1; break;
                    case ".doc":
                        fileAsString = "application/msword," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".docx":
                        fileAsString = "application/vnd.openxmlformats-officedocument.wordprocessingml.document," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".xls":
                        fileAsString = "application/vnd.ms-excel," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".xlsx":
                        fileAsString = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".csv":
                        fileAsString = "text/csv," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".dotx":
                        fileAsString = "application/vnd.openxmlformats-officedocument.wordprocessingml.template," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".docm":
                        fileAsString = "application/vnd.ms-word.document.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".dotm":
                        fileAsString = "application/vnd.ms-word.template.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".xltx":
                        fileAsString = "application/vnd.openxmlformats-officedocument.spreadsheetml.template," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".xlsm":
                        fileAsString = "application/vnd.ms-excel.sheet.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".xltm":
                        fileAsString = "application/vnd.ms-excel.template.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".xlam":
                        fileAsString = "application/vnd.ms-excel.addin.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".xlsb":
                        fileAsString = "application/vnd.ms-excel.sheet.binary.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".ppt":
                        fileAsString = "application/vnd.ms-powerpoint," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".pptx":
                        fileAsString = "application/vnd.ms-powerpoint," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".potx":
                        fileAsString = "application/vnd.openxmlformats-officedocument.presentationml.template," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".ppsx":
                        fileAsString = "application/vnd.ms-powerpoint.addin.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".ppam":
                        fileAsString = "application/vnd.ms-powerpoint.addin.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".pptm":
                        fileAsString = "application/vnd.ms-powerpoint.presentation.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".potm":
                        fileAsString = "application/vnd.ms-powerpoint.template.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".ppsm":
                        fileAsString = "application/vnd.ms-powerpoint.slideshow.macroEnabled.12," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;
                    case ".mdb":
                        fileAsString = "application/vnd.ms-access," + fileAsString;
                        adjuntoObservacion.Tipo = 2; break;

                }

                adjuntoObservacion.Nombre = file.FileName;
                adjuntoObservacion.Adjunto = fileAsString;


               ElCoordinadorDeAdjuntos.AgregarAdjuntoObservacionComercial(OBSERVACION,adjuntoObservacion.Tipo, adjuntoObservacion.Nombre,fileExtention, adjuntoObservacion.Adjunto,NumSolicitud,ElUsuario.ID);
                showSuccessAlert = true;
           
        }

        [HttpGet]
        public ActionResult BusquedaAdjuntosClientes(String NumSolicitud)
        {
            LogicaDeNegocios.CoordinadorDeAdjuntosComercial ElCoordinador = new LogicaDeNegocios.CoordinadorDeAdjuntosComercial();

            List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial> LaListaDeAdjuntos = ElCoordinador.BuscarAdjuntosComercial(NumSolicitud);


            List< ProyectoMesaDeServicioV2.Models.AdjuntosComercial> LaListaConElModeloAMostrar = new List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial>();



            foreach (var item in LaListaDeAdjuntos)
            {
                ProyectoMesaDeServicioV2.Models.AdjuntosComercial ElModelo = new ProyectoMesaDeServicioV2.Models.AdjuntosComercial();
                ElModelo.Id = item.Id;
                ElModelo.NumSolicitud = item.NumSolicitud;
                ElModelo.Observacion = item.Observacion;
                ElModelo.Nombre = item.Nombre;
                ElModelo.FECHAHORA_ADJUNTO = item.FECHAHORA_ADJUNTO;
              


                LaListaConElModeloAMostrar.Add(ElModelo);
            }

            //return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);
            return View(LaListaConElModeloAMostrar);
        }

        [HttpGet]

        public FileResult GetArchive(int Id)
        {
            LogicaDeNegocios.CoordinadorDeAdjuntosComercial ElCoordinador = new LogicaDeNegocios.CoordinadorDeAdjuntosComercial();

            List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial> LaListaDeObservaciones = ElCoordinador.Obtener_Archivo(Id);

            byte[] myByte = null;

            string nombreArchivo = "";
            string extension = "";
            string NombreCompleto = "";

             foreach (var item in LaListaDeObservaciones)
            {

               Models.ModeloAdjuntosComercial ElObservacionAMostrar = new Models.ModeloAdjuntosComercial();

                ElObservacionAMostrar.Adjunto = item.Adjunto;
                ElObservacionAMostrar.Nombre = item.Nombre;
                ElObservacionAMostrar.Extension = item.Extension;

                string archivo = ElObservacionAMostrar.Adjunto;
                nombreArchivo = ElObservacionAMostrar.Nombre;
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
        public ActionResult ListaAdjuntoObservacionComercial(int Consecutivo = 0)
        {

            LogicaDeNegocios.CoordinadorDeAdjuntosComercial ElCoordinadorDeAdjuntosObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosComercial();

            List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial> LaListaDeObservaciones = ElCoordinadorDeAdjuntosObservacion.ObtenerListaAdjuntosComercial(Consecutivo);




            List<Models.ModeloAdjuntosComercial> AdjuntoObservaciones = new List<Models.ModeloAdjuntosComercial>();


               foreach (var item in LaListaDeObservaciones)
                {
                    Models.ModeloAdjuntosComercial ElObservacionAMostrar = new Models.ModeloAdjuntosComercial();
                    ElObservacionAMostrar.Id = item.Id;
                    ElObservacionAMostrar.Observacion = item.Observacion;
                    ElObservacionAMostrar.Extension = item.Extension;
                    ElObservacionAMostrar.Nombre = item.Nombre;
                    ElObservacionAMostrar.FECHAHORA_ADJUNTO = item.FECHAHORA_ADJUNTO;
                    ElObservacionAMostrar.NumSolicitud = item.NumSolicitud;
                    ElObservacionAMostrar.Adjunto = item.Adjunto;


                    AdjuntoObservaciones.Add(ElObservacionAMostrar);
                }


            return View(AdjuntoObservaciones);

        }

        [HttpGet]
        public ActionResult VistaMesa_ListaAdjuntosObservacionComercial(int Consecutivo = 0)
        {

            LogicaDeNegocios.CoordinadorDeAdjuntosComercial ElCoordinadorDeAdjuntosObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosComercial();

            List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial> LaListaDeObservaciones = ElCoordinadorDeAdjuntosObservacion.ObtenerListaAdjuntosComercial(Consecutivo);




            List<Models.ModeloAdjuntosComercial> AdjuntoObservaciones = new List<Models.ModeloAdjuntosComercial>();


            foreach (var item in LaListaDeObservaciones)
            {
                Models.ModeloAdjuntosComercial ElObservacionAMostrar = new Models.ModeloAdjuntosComercial();
                ElObservacionAMostrar.Id = item.Id;
                ElObservacionAMostrar.Observacion = item.Observacion;
                ElObservacionAMostrar.Extension = item.Extension;
                ElObservacionAMostrar.Nombre = item.Nombre;
                ElObservacionAMostrar.FECHAHORA_ADJUNTO = item.FECHAHORA_ADJUNTO;
                ElObservacionAMostrar.NumSolicitud = item.NumSolicitud;
                ElObservacionAMostrar.Adjunto = item.Adjunto;


                AdjuntoObservaciones.Add(ElObservacionAMostrar);
            }


            return View(AdjuntoObservaciones);

        }
    }
}
