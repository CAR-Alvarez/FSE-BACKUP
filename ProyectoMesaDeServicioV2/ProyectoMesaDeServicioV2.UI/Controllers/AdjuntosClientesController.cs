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
    public class AdjuntosClientesController : Controller
    {
        public static bool showSuccessAlert = true;
        // GET: AdjuntosClientes
        public ActionResult AdjuntosClientes(String USER,String SIGA)
        {
            ViewBag.User = USER;
            ViewBag.Siga = SIGA;
            //ViewBag.ThumbSize = ThumbSize;
            return View();
        }
        public ActionResult BusquedaAdjuntosCliente()
        {
            
            return View();
        }
        private const int ThumbSize = 160;
      

        [HttpGet]
        public ActionResult Upload(String USER, String SIGA, IEnumerable<string> names = null)
        {
            LogicaDeNegocios.CoordinadorDeAdjuntos ElCoordinadorDeAdjuntos = new LogicaDeNegocios.CoordinadorDeAdjuntos();
            var folder = GetUploadFolder(SIGA);

            var files = from file in folder.GetFiles()
                        where names == null || names.Contains(file.Name, StringComparer.OrdinalIgnoreCase)
                        select new
                        {
                            deleteType = "POST",
                            name = file.Name,
                            size = file.Length,
                            url = Url.Action("GetFile", "Tiquetes", new { file.Name,SIGA }),
                            thumbnailUrl = Url.Action("GetFile", "Tiquetes", new { file.Name, SIGA, thumbnail = true }),
                            deleteUrl = Url.Action("DeleteFile", "Tiquetes", new { file.Name, SIGA, USER }),
                            user = ElCoordinadorDeAdjuntos.ObtenerAdjuntosPorRuta(folder.FullName + @"\" + file.Name),
                        };

            return Json(new { files }, JsonRequestBehavior.AllowGet);
        }
        private static DirectoryInfo GetUploadFolder(String SIGA)
        {
            //var desktop = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var desktop = System.Configuration.ConfigurationManager.AppSettings["RUTA"];
            var upload = Path.Combine(desktop, System.Configuration.ConfigurationManager.AppSettings["CARPETA"] + SIGA); //PARA PRUEBAS
                                                                                                                                  // var upload = Path.Combine(desktop, @"Adjuntos\"+NumeroTiquete); PARA PRODUCCION
            var di = new DirectoryInfo(upload);

            if (!di.Exists)
                di.Create();

            return di;
        }

        [HttpPost]
        public ActionResult Upload(String Observacion, String USER, String SIGA)
        {
            var files = Request.Files
                .Cast<string>()
                .Select(k => Request.Files[k])
                .ToArray();


            foreach (var file in files)
                SaveFileToDisk(file, SIGA, USER, Observacion);

            var names = files.Select(f => f.FileName);
            ViewBag.showSuccessAlert = showSuccessAlert;

            return Upload(USER, SIGA, names);
           
        }
        private static void SaveFileToDisk(HttpPostedFileBase file, String SIGA, String Usuario,String OBSERVACION)
        {
            LogicaDeNegocios.CoordinadorDeAdjuntosClientes ElCoordinadorDeAdjuntos = new LogicaDeNegocios.CoordinadorDeAdjuntosClientes();
            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();

            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);

            ///////////////////////////Guarda en el Folder//////////////////////
            var folder = GetUploadFolder(SIGA);
                var targetPath = Path.Combine(folder.FullName, file.FileName);
                file.SaveAs(targetPath);

                ///////////////////////////////Guarda en Historico
                ///
                //ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete();

                //ElHistorial.IdIObjeto = Convert.ToInt32(SIGA);
                //ElHistorial.FechaRegistro = LaFuncion.ObtenerFechaDelServidor();
                //ElHistorial.IdUsuario = ElUsuario.ID;
                //ElHistorial.IdAccion = (int)ProyectoMesaDeServicioV2.Models.Historial.Acciones.Agregar;
                //ElHistorial.IdTabla = (int)ProyectoMesaDeServicioV2.Models.Historial.Tablas.Adjuntos;
                //ElHistorial.ValorActual = "Agrega el Adjunto: " + file.FileName;
                //ElHistorial.ValorAnterior = "Agrega el Adjunto: " + file.FileName;
                //ElCoordinadorDeHistorial.Registrar(ElHistorial);

                ///Guarda en Base de Datos el adjunto 
                ProyectoMesaDeServicioV2.Models.AdjuntosCliente adjuntoObservacion = new ProyectoMesaDeServicioV2.Models.AdjuntosCliente();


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


               ElCoordinadorDeAdjuntos.AgregarAdjuntoObservacion(OBSERVACION,adjuntoObservacion.Tipo, adjuntoObservacion.Nombre,fileExtention, adjuntoObservacion.Adjunto,SIGA,ElUsuario.ID);
                showSuccessAlert = true;
           
        }

        [HttpGet]
        public ActionResult BusquedaAdjuntosClientes(String SIGA)
        {
            LogicaDeNegocios.CoordinadorDeAdjuntosClientes ElCoordinador = new LogicaDeNegocios.CoordinadorDeAdjuntosClientes();

            List<ProyectoMesaDeServicioV2.Models.AdjuntosCliente> LaListaDeAdjuntos = ElCoordinador.BuscarAdjuntosCliente(SIGA);


            List< ProyectoMesaDeServicioV2.Models.AdjuntosCliente > LaListaConElModeloAMostrar = new List<ProyectoMesaDeServicioV2.Models.AdjuntosCliente>();



            foreach (var item in LaListaDeAdjuntos)
            {
                ProyectoMesaDeServicioV2.Models.AdjuntosCliente ElModelo = new ProyectoMesaDeServicioV2.Models.AdjuntosCliente();
                ElModelo.Id = item.Id;
                ElModelo.Siga = item.Siga;
                ElModelo.Observacion = item.Observacion;
                ElModelo.Nombre = item.Nombre;
                ElModelo.FECHAHORA_ADJUNTO = item.FECHAHORA_ADJUNTO;
              


                LaListaConElModeloAMostrar.Add(ElModelo);
            }

            //return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);
            return View(LaListaConElModeloAMostrar);
        }

        [HttpGet]

        public FileResult GetArchive(int id)
        {
            LogicaDeNegocios.CoordinadorDeAdjuntosClientes ElCoordinador = new LogicaDeNegocios.CoordinadorDeAdjuntosClientes();

            List<ProyectoMesaDeServicioV2.Models.AdjuntosCliente> LaListaDeObservaciones = ElCoordinador.ObtenerArchivo(id);

            byte[] myByte = null;

            string nombreArchivo = "";
            string extension = "";
            string NombreCompleto = "";

             foreach (var item in LaListaDeObservaciones)
            {

               Models.ModeloAdjuntosCliente ElObservacionAMostrar = new Models.ModeloAdjuntosCliente();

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
    }
}
