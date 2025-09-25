using ProyectoMesaDeServicioV2.LogicaDeNegocios;
using ProyectoMesaDeServicioV2.Models;
using ProyectoMesaDeServicioV2.UI.Data;
using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using System.Web.Services;


namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class ReporteriaController : Controller
    {
        Common common = new Common();
        // GET: Reporteria
        public ActionResult Dashboard()
        {
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            DateTime Enero = new DateTime(DateTime.Now.Year, 1, 1);
            DateTime EneroF = new DateTime(DateTime.Now.Year, 1, 31);
            DateTime Febrero = new DateTime(DateTime.Now.Year, 2, 1);
            DateTime FebreroF = new DateTime(DateTime.Now.Year, 2, 28);
            DateTime Marzo = new DateTime(DateTime.Now.Year, 3, 1);
            DateTime MarzoF = new DateTime(DateTime.Now.Year, 3, 31);
            DateTime Abril = new DateTime(DateTime.Now.Year, 4, 1);
            DateTime AbrilF = new DateTime(DateTime.Now.Year, 4, 30);
            DateTime Mayo = new DateTime(DateTime.Now.Year, 5, 1);
            DateTime MayoF = new DateTime(DateTime.Now.Year, 5, 31);
            DateTime Junio = new DateTime(DateTime.Now.Year, 6, 1);
            DateTime JunioF = new DateTime(DateTime.Now.Year, 6, 30);
            DateTime Julio = new DateTime(DateTime.Now.Year, 7, 1);
            DateTime JulioF = new DateTime(DateTime.Now.Year, 7, 31);
            DateTime Agosto = new DateTime(DateTime.Now.Year, 8, 1);
            DateTime AgostoF = new DateTime(DateTime.Now.Year, 8, 31);
            DateTime Septiembre = new DateTime(DateTime.Now.Year, 9, 1);
            DateTime SeptiembreF = new DateTime(DateTime.Now.Year, 9, 30);
            DateTime Octubre = new DateTime(DateTime.Now.Year, 10, 1);
            DateTime OctubreF = new DateTime(DateTime.Now.Year, 10, 31);
            DateTime Noviembre = new DateTime(DateTime.Now.Year, 11, 1);
            DateTime NoviembreF = new DateTime(DateTime.Now.Year, 11, 30);
            DateTime Diciembre = new DateTime(DateTime.Now.Year, 12, 1);
            DateTime DiciembreF = new DateTime(DateTime.Now.Year, 12, 31);

           
            DateTime mesActual = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            DateTime FechaDelMes = LaFuncion.ObtenerFechaDelServidor();
            String MesYAño = String.Format("{0:y}", FechaDelMes);

            ViewBag.MesYAño = MesYAño.ToUpper();
            LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();

            //dia lunes primer dia de esta semana actual

            DateTime FechaActual = DateTime.Now;
            DateTime Fechahoy; DateTime Fechafin;
            try
            {
                Fechahoy = Convert.ToDateTime(mesActual.ToString("dd/MM/yyyy"));
                Fechafin = Convert.ToDateTime(FechaActual.ToString("dd/MM/yyyy"));
            }
            catch
            {
                Fechahoy = Convert.ToDateTime(mesActual.ToString("yyyy/MM/dd"));
                Fechafin = Convert.ToDateTime(FechaActual.ToString("yyyy/MM/dd"));
            }
            List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrar = ElCoordinadorDeReportes.CantidadDeTiquetesPorDuracion(Fechahoy, Fechafin);
            DateTime EneroI; DateTime EneroFi;
            try
            {
                EneroI = Convert.ToDateTime(Enero.ToString("dd/MM/yyyy"));
                EneroFi = Convert.ToDateTime(EneroF.ToString("dd/MM/yyyy"));
            }
            catch
            {
                EneroI = Convert.ToDateTime(Enero.ToString("yyyy/MM/dd"));
                EneroFi = Convert.ToDateTime(EneroF.ToString("yyyy/MM/dd"));
            }
            List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrarENERO = ElCoordinadorDeReportes.CantidadDeTiquetesPorDuracion(EneroI, EneroFi);
            DateTime FebreroI;DateTime FebreroFi;
            try
            {
                FebreroI = Convert.ToDateTime(Febrero.ToString("dd/MM/yyyy"));
                FebreroFi = Convert.ToDateTime(FebreroF.ToString("dd/MM/yyyy"));
            }
            catch
            {
                FebreroI = Convert.ToDateTime(Febrero.ToString("yyyy/MM/dd"));
                FebreroFi = Convert.ToDateTime(FebreroF.ToString("yyyy/MM/dd"));
            }
            List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrarFEBRERO = ElCoordinadorDeReportes.CantidadDeTiquetesPorDuracion(FebreroI, FebreroFi);
            DateTime MarzoI; DateTime MarzoFi;
            try
            {
                MarzoI = Convert.ToDateTime(Marzo.ToString("dd/MM/yyyy"));
                MarzoFi = Convert.ToDateTime(MarzoF.ToString("dd/MM/yyyy"));
            }
            catch
            {
                MarzoI = Convert.ToDateTime(Marzo.ToString("yyyy/MM/dd"));
                MarzoFi = Convert.ToDateTime(MarzoF.ToString("yyyy/MM/dd"));
            }
            List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrarMARZO = ElCoordinadorDeReportes.CantidadDeTiquetesPorDuracion(MarzoI, MarzoFi);
            DateTime AbrilI; DateTime AbrilFi;
            try
            {
                AbrilI = Convert.ToDateTime(Abril.ToString("dd/MM/yyyy"));
                AbrilFi = Convert.ToDateTime(AbrilF.ToString("dd/MM/yyyy"));
            }
            catch
            {
                AbrilI = Convert.ToDateTime(Abril.ToString("yyyy/MM/dd"));
                AbrilFi = Convert.ToDateTime(AbrilF.ToString("yyyy/MM/dd"));
            }
            List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrarABRIL = ElCoordinadorDeReportes.CantidadDeTiquetesPorDuracion(AbrilI, AbrilFi);
            DateTime MayoI; DateTime MayoFi;
            try
            {
                MayoI = Convert.ToDateTime(Mayo.ToString("dd/MM/yyyy"));
                MayoFi = Convert.ToDateTime(MayoF.ToString("dd/MM/yyyy"));
            }
            catch
            {
                MayoI = Convert.ToDateTime(Mayo.ToString("yyyy/MM/dd"));
                MayoFi = Convert.ToDateTime(MayoF.ToString("yyyy/MM/dd"));
            }
            List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrarMAYO = ElCoordinadorDeReportes.CantidadDeTiquetesPorDuracion(MayoI, MayoFi);
            DateTime JunioI;  DateTime JunioFi;
            try
            {
                JunioI = Convert.ToDateTime(Junio.ToString("dd/MM/yyyy"));
                JunioFi = Convert.ToDateTime(JunioF.ToString("dd/MM/yyyy"));
            }
            catch
            {
                JunioI = Convert.ToDateTime(Junio.ToString("yyyy/MM/dd"));
                JunioFi = Convert.ToDateTime(JunioF.ToString("yyyy/MM/dd"));
            }
            List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrarJUNIO = ElCoordinadorDeReportes.CantidadDeTiquetesPorDuracion(JunioI, JunioFi);
            DateTime JulioI; DateTime JulioFi;
            try
            {
                JulioI = Convert.ToDateTime(Julio.ToString("dd/MM/yyyy"));
                JulioFi = Convert.ToDateTime(JulioF.ToString("dd/MM/yyyy"));
            }
            catch
            {
                JulioI = Convert.ToDateTime(Julio.ToString("yyyy/MM/dd"));
                JulioFi = Convert.ToDateTime(JulioF.ToString("yyyy/MM/dd"));
            }
            List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrarJULIO = ElCoordinadorDeReportes.CantidadDeTiquetesPorDuracion(JulioI, JulioFi);
            DateTime AgostoI; DateTime AgostoFi;
            try
            {
                AgostoI = Convert.ToDateTime(Agosto.ToString("dd/MM/yyyy"));
                AgostoFi = Convert.ToDateTime(AgostoF.ToString("dd/MM/yyyy"));
            }
            catch
            {
                AgostoI = Convert.ToDateTime(Agosto.ToString("yyyy/MM/dd"));
                AgostoFi = Convert.ToDateTime(AgostoF.ToString("yyyy/MM/dd"));
            }
            List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrarAGOSTO = ElCoordinadorDeReportes.CantidadDeTiquetesPorDuracion(AgostoI, AgostoFi);
            DateTime SeptiembreI; DateTime SeptiembreFi;
            try
            {
                SeptiembreI = Convert.ToDateTime(Septiembre.ToString("dd/MM/yyyy"));
                SeptiembreFi = Convert.ToDateTime(SeptiembreF.ToString("dd/MM/yyyy"));
            }
            catch
            {
                SeptiembreI = Convert.ToDateTime(Septiembre.ToString("yyyy/MM/dd"));
                SeptiembreFi = Convert.ToDateTime(SeptiembreF.ToString("yyyy/MM/dd"));
            }
            List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrarSEPTIEMBRE = ElCoordinadorDeReportes.CantidadDeTiquetesPorDuracion(SeptiembreI, SeptiembreFi);
            DateTime OctubreI; DateTime OctubreFI;
            try
            {
                OctubreI = Convert.ToDateTime(Octubre.ToString("dd/MM/yyyy"));
                OctubreFI = Convert.ToDateTime(OctubreF.ToString("dd/MM/yyyy"));
            }
            catch
            {
                OctubreI = Convert.ToDateTime(Octubre.ToString("yyyy/MM/dd"));
                OctubreFI = Convert.ToDateTime(OctubreF.ToString("yyyy/MM/dd"));
            }
            List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrarOCTUBRE = ElCoordinadorDeReportes.CantidadDeTiquetesPorDuracion(OctubreI, OctubreFI);
            DateTime NoviembreI; DateTime NoviembreFI;
            try
            {
                NoviembreI = Convert.ToDateTime(Noviembre.ToString("dd/MM/yyyy"));
                NoviembreFI = Convert.ToDateTime(NoviembreF.ToString("dd/MM/yyyy"));
            }
            catch
            {
                NoviembreI = Convert.ToDateTime(Noviembre.ToString("yyyy/MM/dd"));
                NoviembreFI = Convert.ToDateTime(NoviembreF.ToString("yyyy/MM/dd"));
            }
            List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrarNOVIEMBRE = ElCoordinadorDeReportes.CantidadDeTiquetesPorDuracion(NoviembreI, NoviembreFI);
            DateTime DiciembreI; DateTime DiciembreFI;
            try
            {
                DiciembreI = Convert.ToDateTime(Diciembre.ToString("dd/MM/yyyy"));
                DiciembreFI = Convert.ToDateTime(DiciembreF.ToString("dd/MM/yyyy"));
            }
            catch
            {
                DiciembreI = Convert.ToDateTime(Diciembre.ToString("yyyy/MM/dd"));
                DiciembreFI = Convert.ToDateTime(DiciembreF.ToString("yyyy/MM/dd"));
            }
            List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrarDICIEMBRE = ElCoordinadorDeReportes.CantidadDeTiquetesPorDuracion(DiciembreI, DiciembreFI);



            DateTime PrimerDiaLaboral = DateTime.MinValue;
            PrimerDiaLaboral = FechaActual.AddDays(1 - Convert.ToDouble(FechaActual.DayOfWeek));
            DateTime FechaLaboralUno = PrimerDiaLaboral.Date;

            ViewBag.PrimerDiaDeLaSemana = FechaLaboralUno.Year + "-" + FechaLaboralUno.Month + "-" + FechaLaboralUno.Day;
            ViewBag.FechaActual = FechaActual.Year + "-" + FechaActual.Month + "-" + FechaActual.Day;


            ViewBag.Estado = "Abierto";
          

          
          
            int Dura = 0;
            int TotalColaEnero = 0;
            int TotalColaFebrero = 0;
            int TotalColaMarzo = 0;
            int TotalColaAbril = 0;
            int TotalColaMayo = 0;
            int TotalColaJunio = 0;
            int TotalColaJulio = 0;
            int TotalColaAgosto = 0;
            int TotalColaSeptiembre = 0;
            int TotalColaOctubre = 0;
            int TotalColaNoviembre = 0;
            int TotalColaDiciembre = 0;
            foreach (var item in LaListaAMostrar)
            {
                Dura = item.y;
            }
            foreach (var item in LaListaAMostrarENERO)
            {
                TotalColaEnero = item.y;
            }
            foreach (var item in LaListaAMostrarFEBRERO)
            {
                TotalColaFebrero = item.y;
            }
            foreach (var item in LaListaAMostrarMARZO)
            {
                TotalColaMarzo = item.y;
            }
            foreach (var item in LaListaAMostrarABRIL)
            {
                TotalColaAbril = item.y;
            }
            foreach (var item in LaListaAMostrarMAYO)
            {
                TotalColaMayo = item.y;
            }
            foreach (var item in LaListaAMostrarJUNIO)
            {
                TotalColaJunio = item.y;
            }
            foreach (var item in LaListaAMostrarJULIO)
            {
                TotalColaJulio = item.y;
            }
            foreach (var item in LaListaAMostrarAGOSTO)
            {
                TotalColaAgosto = item.y;
            }
            foreach (var item in LaListaAMostrarSEPTIEMBRE)
            {
                TotalColaSeptiembre = item.y;
            }
            foreach (var item in LaListaAMostrarOCTUBRE)
            {
                TotalColaOctubre = item.y;
            }
            foreach (var item in LaListaAMostrarNOVIEMBRE)
            {
                TotalColaNoviembre = item.y;
            }
            foreach (var item in LaListaAMostrarDICIEMBRE)
            {
                TotalColaDiciembre = item.y;
            }
            //foreach (var item in LaListaAMostrar)
            //{
            //    Dura = item.y;
            //}


            ViewBag.Enero = TotalColaEnero;
            ViewBag.Febrero = TotalColaFebrero;
            ViewBag.Marzo = TotalColaMarzo;
            ViewBag.Abril = TotalColaAbril;
            ViewBag.Mayo = TotalColaMayo;
            ViewBag.Junio = TotalColaJunio;
            ViewBag.Julio = TotalColaJulio;
            ViewBag.Agosto = TotalColaAgosto;
            ViewBag.Septiembre = TotalColaSeptiembre;
            ViewBag.Octubre = TotalColaOctubre;
            ViewBag.Noviembre = TotalColaNoviembre;
            ViewBag.Diciembre = TotalColaDiciembre;

            ViewBag.Duracion = Dura;

            return View();

        }
        public ActionResult Index()
        {
            return View();
        }

        [WebMethod]
        public JsonResult ObtenerCantidadDeTiquetesPorAsesor(DateTime FechaInicial, DateTime FechaFinal)
        {
            DateTime FechaActual;
            DateTime FechaActualFin;

            try
            {
                try
                {
                    FechaActual = Convert.ToDateTime(FechaInicial.ToString("dd/MM/yyyy"));
                    FechaActualFin = Convert.ToDateTime(FechaFinal.ToString("dd/MM/yyyy"));
                }
                catch
                {
                    FechaActual = Convert.ToDateTime(FechaInicial.ToString("yyyy/MM/dd"));
                    FechaActualFin = Convert.ToDateTime(FechaFinal.ToString("yyyy/MM/dd"));
                }

                LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();
                List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrar = ElCoordinadorDeReportes.CantidadDeTiquetesPorAsesor(FechaInicial, FechaFinal);

                return Json(LaListaAMostrar, JsonRequestBehavior.AllowGet);

            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
       
   
   
        [HttpGet]
        public ActionResult ViewPDF(int tiquete, String adjunto)
        {

            if (adjunto.IndexOf(',') == -1)
            {
                String pdf = common.PDF(adjunto);
                String[] valores = pdf.Split('|');
                pdf = valores[2];
                var bytes = Convert.FromBase64String(pdf);
                var stream = new MemoryStream(bytes);


                string filename = valores[0];

                filename = common.Extension(filename);
                string filepath = AppDomain.CurrentDomain.BaseDirectory + "/Path/To/File/" + filename;
                var Content = new ByteArrayContent(stream.ToArray());
                byte[] filedata = Content.ReadAsByteArrayAsync().Result;
                string contentType = MimeMapping.GetMimeMapping(filepath);

                var cd = new System.Net.Mime.ContentDisposition
                {
                    FileName = filename,
                    Inline = true,
                };

                Response.AppendHeader("Content-Disposition", cd.ToString());

                return File(filedata, contentType);
            }
            else
            {
                List<String> lista = new List<string>();
                String[] valores = adjunto.Split(',');
                for (int i = 0; i < valores.Length; i++)
                {
                    lista.Add(common.PDF(valores[i]));
                }
                return CreateZip(tiquete.ToString(), lista);
            }
        }
        //[WebMethod]
        public ActionResult CreateZip(String Tiquete, List<String> lista)
        {
            string fileNameZip = Tiquete + "_" + DateTime.Now.ToString("yyyyMMddhhmmss") + ".zip";


            byte[] compressedBytes;
            using (var outStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(outStream, ZipArchiveMode.Create, true))
                {
                    for (int i = 0; i < lista.Count; i++)
                    {

                        String[] valores = lista.ElementAt<String>(i).Split('|');
                        String pdf = valores[2];
                        var bytes = Convert.FromBase64String(pdf);
                        String filename = common.Extension(valores[0]);
                        var fileInArchive = archive.CreateEntry(filename, CompressionLevel.Optimal);
                        using (var entryStream = fileInArchive.Open())
                        using (var fileToCompressStream = new MemoryStream(bytes))
                        {
                            fileToCompressStream.CopyTo(entryStream);
                        }
                    }



                }
                compressedBytes = outStream.ToArray();
            }
            return File(compressedBytes, "application/zip", fileNameZip);
        }
        //public ActionResult ObtenerCantidadDeTiquetesPorDuracion(DateTime FechaInicial, DateTime FechaFinal)
        //{
        //    try
        //    {

        //        LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();
        //       List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrar = ElCoordinadorDeReportes.CantidadDeTiquetesPorDuracion(FechaInicial, FechaFinal);
        //        int durac = LaListaAMostrar.Count();
        //        ViewBag.Duracion = durac;
        //        return View();
        //    }
        //    catch (Exception error)
        //    {
        //        return Json("Ha ocurrido un error. El Error es: " + error);
        //    }
        //}
        [WebMethod]
        public JsonResult ObtenerCantidadDeTiquetesPorDivision(DateTime FechaInicial, DateTime FechaFinal,String Estado)
        {
            try
            {

                LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();
                List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrar = ElCoordinadorDeReportes.CantidadDeTiquetesPorDivision(FechaInicial, FechaFinal,Estado);
                return Json(LaListaAMostrar, JsonRequestBehavior.AllowGet);

            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        [WebMethod]
        public JsonResult ObtenerCantidadDeTiquetesAbiertosYCerrados(DateTime FechaInicial, DateTime FechaFinal)
        {
            try
            {


                LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();
                List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrar = ElCoordinadorDeReportes.CantidadDeTiquetesAbiertosyCerrados(FechaInicial, FechaFinal);

                return Json(LaListaAMostrar, JsonRequestBehavior.AllowGet);

            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        public ActionResult ReporteKilometraje(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {

            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacion = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 1);
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 2);

            if (CondicionDeAutorizacion == true || CondicionDeAutorizacionJefeTecnico == true)
            {
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
               
                DateTime FechaActual = Convert.ToDateTime(DateTime.Now.ToString("dd-MM-yyyy 00:00:00.000"));
                DateTime FechaActualFin = Convert.ToDateTime(DateTime.Now.ToString("dd-MM-yyyy 23:59:59.000"));
                double CostoKm = 143.76;
                List<ProyectoMesaDeServicioV2.Models.Reporteria.Reporte_Kilometraje> LaListaDelReporte = ElCoordinadorDeTiquetes.Consulta_Kilometraje(FechaActual, FechaActualFin, CostoKm);
                List<Models.Reporte_Kilometraje> LaListaConElModeloAMostrar = new List<Reporte_Kilometraje>();

                foreach (var item in LaListaDelReporte)
                {
                      Models.Reporte_Kilometraje ElReporte = new Models.Reporte_Kilometraje();
                        ElReporte.Estructura = item.Estructura;
                        ElReporte.Tecnico = item.Tecnico;
                        ElReporte.OT = item.OT;
                        ElReporte.Cliente = item.Cliente;
                        ElReporte.Objetivo = item.Objetivo;
                        ElReporte.Lugar_Destino = item.Lugar_Destino;
                        ElReporte.Fecha_Hora_Partida = item.Fecha_Hora_Partida.ToString();
                        ElReporte.Tiempo_Duracion_HHMM = item.Tiempo_Duracion_HHMM;
                        ElReporte.Tipo_Transporte = item.Tipo_Transporte;
                        ElReporte.Transporte = item.Transporte;
                        ElReporte.Km_Inicial = item.Km_Inicial;
                        ElReporte.Km_Final = item.Km_Final;
                        ElReporte.Km_Real = item.Km_Real;
                        ElReporte.Monto = item.Monto;

                    LaListaConElModeloAMostrar.Add(ElReporte);
                }


                ViewBag.FechaActual = FechaActual.Year + "-" + FechaActual.Month;
                return View(LaListaConElModeloAMostrar);
            }
            
            else
            {

                return RedirectToAction("NoAutenticado", "Home");

            }

        }

        [HttpGet]
        public PartialViewResult VerReporteKilometraje(DateTime FechaInicio, DateTime FechaFin, double Monto)
        {

           
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
               
                DateTime FechaActual = Convert.ToDateTime(FechaInicio.ToString("dd-MM-yyyy 00:00:00.000"));
                DateTime FechaActualFin = Convert.ToDateTime(FechaFin.ToString("dd-MM-yyyy 23:59:59.000"));
                double CostoKm = Monto;
                List<ProyectoMesaDeServicioV2.Models.Reporteria.Reporte_Kilometraje> LaListaDelReporte = ElCoordinadorDeTiquetes.Consulta_Kilometraje(FechaActual, FechaActualFin, CostoKm);
                List<Models.Reporte_Kilometraje> LaListaConElModeloAMostrar = new List<Reporte_Kilometraje>();

                foreach (var item in LaListaDelReporte)
                {
                    Models.Reporte_Kilometraje ElReporte = new Models.Reporte_Kilometraje();
                    ElReporte.Estructura = item.Estructura;
                    ElReporte.Tecnico = item.Tecnico;
                    ElReporte.OT = item.OT;
                    ElReporte.Cliente = item.Cliente;
                    ElReporte.Objetivo = item.Objetivo;
                    ElReporte.Lugar_Destino = item.Lugar_Destino;
                    ElReporte.Fecha_Hora_Partida = item.Fecha_Hora_Partida.ToString();
                    ElReporte.Tiempo_Duracion_HHMM = item.Tiempo_Duracion_HHMM;
                    ElReporte.Tipo_Transporte = item.Tipo_Transporte;
                    ElReporte.Transporte = item.Transporte;
                    ElReporte.Km_Inicial = item.Km_Inicial;
                    ElReporte.Km_Final = item.Km_Final;
                    ElReporte.Km_Real = item.Km_Real;
                    ElReporte.Monto = item.Monto;

                    LaListaConElModeloAMostrar.Add(ElReporte);
                }


            return PartialView("_VerReporteKilometraje", LaListaConElModeloAMostrar);


        }

        public ActionResult Historial_Tiquete()
        {
          

            
                LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();
               

                
                int Tiquete = -1;
                List<ProyectoMesaDeServicioV2.Models.Reporte_Historial> LaListaDelReporte = ElCoordinadorDeReportes.Consulta_Historial_Tiquete(Tiquete);
                List<Models.Historial_Tiquete> LaListaConElModeloAMostrar = new List<Historial_Tiquete>();


            foreach (var item in LaListaDelReporte)
            {
                Models.Historial_Tiquete ElReporte = new Models.Historial_Tiquete();
                ElReporte.ADJUNTOS = item.ADJUNTOS;
                ElReporte.CANT_ADJUNTOS = item.CANT_ADJUNTOS;
                ElReporte.FECHA_REGISTRO = item.FECHA_REGISTRO;
                ElReporte.NOMBRE = item.NOMBRE;
                ElReporte.CLIENTE = item.CLIENTE;
                ElReporte.TELEFONO = item.TELEFONO;
                ElReporte.CORREO = item.CORREO;
                ElReporte.SERIE = item.SERIE;
                ElReporte.MODELO = item.MODELO;
                ElReporte.VALOR_ACTUAL = item.VALOR_ACTUAL;
                ElReporte.VALOR_ANTERIOR = item.VALOR_ANTERIOR;
                ElReporte.DETALLE = item.DETALLE;
                ElReporte.OBSERVACION = item.OBSERVACION;
                ElReporte.NUMERO = item.NUMERO;


                LaListaConElModeloAMostrar.Add(ElReporte);
            }


            return View(LaListaConElModeloAMostrar);
            

        }

        [HttpGet]
        public PartialViewResult VerHistorialTiquete(int Tiquete)
        {


            LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();

            ViewBag.Tiquete = Tiquete;

            int Tiquete_ = Tiquete;
            List<ProyectoMesaDeServicioV2.Models.Reporte_Historial> LaListaDelReporte = ElCoordinadorDeReportes.Consulta_Historial_Tiquete(Tiquete_);
            List<Models.Historial_Tiquete> LaListaConElModeloAMostrar = new List<Historial_Tiquete>();

            foreach (var item in LaListaDelReporte)
            {
                Models.Historial_Tiquete ElReporte = new Models.Historial_Tiquete();
                ElReporte.ADJUNTOS = item.ADJUNTOS;
                ElReporte.CANT_ADJUNTOS = item.CANT_ADJUNTOS;
                ElReporte.FECHA_REGISTRO = item.FECHA_REGISTRO;
                ElReporte.NOMBRE = item.NOMBRE;
                ElReporte.CLIENTE = item.CLIENTE;
                ElReporte.TELEFONO = item.TELEFONO;
                ElReporte.CORREO = item.CORREO;
               
                ElReporte.MODELO = item.MODELO;
                ElReporte.SERIE = item.SERIE;
                ElReporte.VALOR_ACTUAL = item.VALOR_ACTUAL;
                ElReporte.VALOR_ANTERIOR = item.VALOR_ANTERIOR;
                ElReporte.DETALLE = item.DETALLE;
                ElReporte.OBSERVACION = item.OBSERVACION;
                ElReporte.NUMERO = item.NUMERO;
                ElReporte.Id_Observacion = item.Id_Observacion;



                LaListaConElModeloAMostrar.Add(ElReporte);
            }


            return PartialView("_VerHistorialTiquete", LaListaConElModeloAMostrar);


        }
        [WebMethod]
        public JsonResult VerHistorial(int Tiquete)
        {


            LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();

            ViewBag.Tiquete = Tiquete;

            int Tiquete_ = Tiquete;
            List<ProyectoMesaDeServicioV2.Models.Reporte_Historial> LaListaDelReporte = ElCoordinadorDeReportes.Consulta_Historial_Tiquete(Tiquete_);
            List<Models.Historial_Tiquete> LaListaConElModeloAMostrar = new List<Historial_Tiquete>();

            foreach (var item in LaListaDelReporte)
            {
                Models.Historial_Tiquete ElReporte = new Models.Historial_Tiquete();
                ElReporte.ADJUNTOS = item.ADJUNTOS;
                ElReporte.CANT_ADJUNTOS = item.CANT_ADJUNTOS;
                ElReporte.FECHA_REGISTRO = item.FECHA_REGISTRO;
                ElReporte.NOMBRE = item.NOMBRE;
                ElReporte.CLIENTE = item.CLIENTE;
                ElReporte.TELEFONO = item.TELEFONO;
                ElReporte.CORREO = item.CORREO;

                ElReporte.MODELO = item.MODELO;
                ElReporte.SERIE = item.SERIE;
                ElReporte.VALOR_ACTUAL = item.VALOR_ACTUAL;
                ElReporte.VALOR_ANTERIOR = item.VALOR_ANTERIOR;
                ElReporte.DETALLE = item.DETALLE;
                ElReporte.OBSERVACION = item.OBSERVACION;
                ElReporte.NUMERO = item.NUMERO;
                ElReporte.Id_Observacion = item.Id_Observacion;


                LaListaConElModeloAMostrar.Add(ElReporte);
            }


            return Json(LaListaConElModeloAMostrar);


        }
        public ActionResult ReporteMensual()
       {


            
                LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();
            LogicaDeNegocios.CoordinadorDeEstados coordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();

            DateTime FechaActual = DateTime.Now;
            DateTime FechaActualFin = DateTime.Now; 
            //try
            //{
            //    FechaActual = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy 00:00:00.000"));
            //    FechaActualFin = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy 23:59:59.000"));
            //}
            //catch
            //{
            //    FechaActual = Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd 00:00:00.000"));
            //    FechaActualFin = Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd 23:59:59.000"));
            //}

            List<ProyectoMesaDeServicioV2.Models.Reporte_Mensual> LaListaDelReporte = ElCoordinadorDeReportes.Consulta_Reporte_Mensual(FechaActual, FechaActualFin, "");
            List<Models.Reporte_Mensual> LaListaConElModeloAMostrar = new List<Models.Reporte_Mensual>();
            List<SelectListItem> Opciones = new List<SelectListItem>();
            List<Estados> listaestados = coordinadorDeEstados.ObtenerEstadosFiltroReporteMensual();
            foreach(var item in listaestados)
            {
                SelectListItem nuevoitem = new SelectListItem();
                nuevoitem.Text = item.Nombre;
                nuevoitem.Value = item.Valor.ToString();
                Opciones.Add(nuevoitem);
                
            }


            foreach (var item in LaListaDelReporte)
                {
                    Models.Reporte_Mensual ElReporte = new Models.Reporte_Mensual();
                ElReporte.TIQUETE = item.TIQUETE;
                ElReporte.Fecha_Registro = item.FECHA_REGISTRO;
                ElReporte.DURACION = item.DURACION;
                ElReporte.DIVISION = item.DIVISION;
                ElReporte.ESTADO = item.ESTADO;
                ElReporte.FECHA_CIERRE = item.FECHA_CIERRE;
                ElReporte.CLIENTE = item.CLIENTE;

                LaListaConElModeloAMostrar.Add(ElReporte);
                }
                ViewBag.FiltroEstados = Opciones;

                ViewBag.FechaActual = FechaActual.Year + "-" + FechaActual.Month;
                return View(LaListaConElModeloAMostrar);
            

        }
        [HttpGet]
        public PartialViewResult VerReporteMensual(DateTime FechaInicio, DateTime FechaFin, string Filtro)
        {
            DateTime FechaActual = FechaInicio;
            DateTime FechaActualFin = FechaFin;
            LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();
            LogicaDeNegocios.CoordinadorDeEstados coordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();


            List<ProyectoMesaDeServicioV2.Models.Reporte_Mensual> LaListaDelReporte = ElCoordinadorDeReportes.Consulta_Reporte_Mensual(FechaActual, FechaActualFin, Filtro);
            List<Models.Reporte_Mensual> LaListaConElModeloAMostrar = new List<Models.Reporte_Mensual>();
            List<SelectListItem> Opciones = new List<SelectListItem>();
            List<Estados> listaestados = coordinadorDeEstados.ObtenerTodosEstadosTiquete();
            foreach (var item in listaestados)
            {
                SelectListItem nuevoitem = new SelectListItem();
                nuevoitem.Text = item.Nombre;
                nuevoitem.Value = item.Valor.ToString();
                Opciones.Add(nuevoitem);

            }


            foreach (var item in LaListaDelReporte)
            {
                Models.Reporte_Mensual ElReporte = new Models.Reporte_Mensual();
                ElReporte.TIQUETE = item.TIQUETE;
                ElReporte.Fecha_Registro = item.FECHA_REGISTRO;
                ElReporte.DURACION = item.DURACION;
                ElReporte.DIVISION = item.DIVISION;
                ElReporte.ESTADO = item.ESTADO;
                ElReporte.FECHA_CIERRE = item.FECHA_CIERRE;
                ElReporte.CLIENTE = item.CLIENTE;





                LaListaConElModeloAMostrar.Add(ElReporte);

            }



            return PartialView("_VerReporteMensual", LaListaConElModeloAMostrar);


        }

        public ActionResult ReporteTiquete()
        {

           
                LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();

                int Tiquete = 0;

                List<ProyectoMesaDeServicioV2.Models.Reporte_Tiquete> LaListaDelReporte = ElCoordinadorDeReportes.Consulta_Tiquete(Tiquete);
                List<Models.Reporte_Tiquete> LaListaConElModeloAMostrar = new List<Models.Reporte_Tiquete>();

                foreach (var item in LaListaDelReporte)
                {
                    Models.Reporte_Tiquete ElReporte = new Models.Reporte_Tiquete();
              

                LaListaConElModeloAMostrar.Add(ElReporte);
                }


             
                return View(LaListaConElModeloAMostrar);
          

        }
        [HttpGet]
        public PartialViewResult VerReporteTiquete(int Tiquete)
        {
           
            LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();



            int Tiquete_ = Tiquete;
            List<ProyectoMesaDeServicioV2.Models.Reporte_Tiquete> LaListaDelReporte = ElCoordinadorDeReportes.Consulta_Tiquete(Tiquete_);
            List<Models.Reporte_Tiquete> LaListaConElModeloAMostrar = new List<Models.Reporte_Tiquete>();



            foreach (var item in LaListaDelReporte)
            {
                Models.Reporte_Tiquete ElReporte = new Models.Reporte_Tiquete();
                ElReporte.NOMBRE = item.Nombre;
                ElReporte.AREA = item.Area;
                ElReporte.DURACION = item.Duracion;
                ElReporte.DIVISION = item.Division;
                ElReporte.ESTADO = item.Estado;






                LaListaConElModeloAMostrar.Add(ElReporte);

            }



            return PartialView("_VerReporteTiquete", LaListaConElModeloAMostrar);


        }

        public ActionResult ReporteSeguimiento()
        {



            LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();

         
        

            List<ProyectoMesaDeServicioV2.Models.Reporte_Seguimiento> LaListaDelReporte = ElCoordinadorDeReportes.Consulta_Reporte_Seguimiento();
            List<Models.Reporte_Seguimiento> LaListaConElModeloAMostrar = new List<Models.Reporte_Seguimiento>();

            foreach (var item in LaListaDelReporte)
            {
                Models.Reporte_Seguimiento ElReporte = new Models.Reporte_Seguimiento();
                ElReporte.Tiquete = item.Tiquete;
                ElReporte.Cliente = item.Cliente;
                ElReporte.Fecha_Solicitud = item.Fecha_Solicitud;
                ElReporte.Fecha_Entrega = item.Fecha_Entrega;
                ElReporte.Division = item.Division;
                ElReporte.Responsable = item.Responsable;
                ElReporte.Dias_Faltantes = item.Dias_Faltantes;
                ElReporte.Estado_Cumplimiento = item.Estado_Cumplimiento;

                LaListaConElModeloAMostrar.Add(ElReporte);
            }


        
            return View(LaListaConElModeloAMostrar);


        }

        public ActionResult ReporteGeneralTiquetes()
        {



            LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();




            List<ProyectoMesaDeServicioV2.Models.ReporteGeneralTiquete> LaListaDelReporte = ElCoordinadorDeReportes.Consulta_Reporte_General_Tiquetes();
            List<Models.ReporteGeneralTiquete> LaListaConElModeloAMostrar = new List<Models.ReporteGeneralTiquete>();

            foreach (var item in LaListaDelReporte)
            {
                Models.ReporteGeneralTiquete ElReporte = new Models.ReporteGeneralTiquete();
                ElReporte.Tiquete = item.Tiquete;
                ElReporte.Cliente = item.Cliente;
                ElReporte.Fecha_Registro = item.Fecha_Registro;
                ElReporte.Fecha_Cierre = item.Fecha_Cierre;
                ElReporte.Tecnico_Asignado = item.Tecnico_Asignado;
                ElReporte.Estado = item.Estado;
                ElReporte.Observacion = item.Observacion;
                ElReporte.Unidad_Negocio = item.Unidad_Negocio;

                LaListaConElModeloAMostrar.Add(ElReporte);
            }



            return View(LaListaConElModeloAMostrar);


        }


        public ActionResult ReporteProductividad()
        {



            LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();

            DateTime FechaActual = DateTime.Now;
            DateTime FechaActualFin = DateTime.Now;
            //try
            //{
            //    FechaActual = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy 00:00:00.000"));
            //    FechaActualFin = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy 23:59:59.000"));
            //}
            //catch
            //{
            //    FechaActual = Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd 00:00:00.000"));
            //    FechaActualFin = Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd 23:59:59.000"));
            //}

            List<ProyectoMesaDeServicioV2.Models.Reporte_Productividad> LaListaDelReporte = ElCoordinadorDeReportes.Consulta_Reporte_Productividad(FechaActual, FechaActualFin);
            List<Models.Reporte_Productividad> LaListaConElModeloAMostrar = new List<Models.Reporte_Productividad>();

            foreach (var item in LaListaDelReporte)
            {
                Models.Reporte_Productividad ElReporte = new Models.Reporte_Productividad();
                ElReporte.Usuario = item.Usuario;
                ElReporte.Tiquetes_Procesados = item.Tiquetes_Procesados;
                ElReporte.Duracion_Promedio = item.Duracion_Promedio;
               


                LaListaConElModeloAMostrar.Add(ElReporte);
            }


            ViewBag.FechaActual = FechaActual.Year + "-" + FechaActual.Month;
            return View(LaListaConElModeloAMostrar);


        }

        [HttpGet]
        public PartialViewResult VerReporteProductividad(DateTime FechaInicio, DateTime FechaFin)
        {
            DateTime FechaActual = FechaInicio;
            DateTime FechaActualFin = FechaFin;
            LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();

           

            List<ProyectoMesaDeServicioV2.Models.Reporte_Productividad> LaListaDelReporte = ElCoordinadorDeReportes.Consulta_Reporte_Productividad(FechaActual, FechaActualFin);
            List<Models.Reporte_Productividad> LaListaConElModeloAMostrar = new List<Models.Reporte_Productividad>();

            foreach (var item in LaListaDelReporte)
            {
                Models.Reporte_Productividad ElReporte = new Models.Reporte_Productividad();
                ElReporte.Usuario = item.Usuario;
                ElReporte.Tiquetes_Procesados = item.Tiquetes_Procesados;
                ElReporte.Duracion_Promedio = item.Duracion_Promedio;



                LaListaConElModeloAMostrar.Add(ElReporte);
            }



            return PartialView("_VerReporteProductividad", LaListaConElModeloAMostrar);


        }
        public ActionResult ReporteEncuesta()
        {


            LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();

            DateTime FechaActual = DateTime.Now;
            DateTime FechaActualFin = DateTime.Now;

            List<ProyectoMesaDeServicioV2.Models.Reporte_Encuesta> LaListaDelReporte = ElCoordinadorDeReportes.Consulta_Reporte_Encuesta(FechaActual, FechaActualFin);
            List<Models.Reporte_Encuesta> LaListaConElModeloAMostrar = new List<Models.Reporte_Encuesta>();

            foreach (var item in LaListaDelReporte)
            {
                Models.Reporte_Encuesta ElReporte = new Models.Reporte_Encuesta();

               
                ElReporte.Nombre_Cliente = item.Nombre_Cliente;
                ElReporte.Nombre_Contacto = item.Nombre_Contacto;
                ElReporte.Telefono = item.Telefono;
                ElReporte.Correo = item.Correo;
                ElReporte.Division = item.Division;
                ElReporte.Detalle = item.Detalle;
                ElReporte.Fecha_Cierre = item.Fecha_Cierre;
                ElReporte.Tiquete = item.Tiquete;
                LaListaConElModeloAMostrar.Add(ElReporte);
            }



            return View(LaListaConElModeloAMostrar);


        }

        [HttpGet]
        public PartialViewResult VerReporteEncuesta(DateTime FechaInicio, DateTime FechaFin)
        {


            LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();
            DateTime FechaActual = FechaInicio;
            DateTime FechaActualFin = FechaFin;

            List<ProyectoMesaDeServicioV2.Models.Reporte_Encuesta> LaListaDelReporte = ElCoordinadorDeReportes.Consulta_Reporte_Encuesta(FechaActual, FechaActualFin);
            List<Models.Reporte_Encuesta> LaListaConElModeloAMostrar = new List<Models.Reporte_Encuesta>();

            foreach (var item in LaListaDelReporte)
            {
                Models.Reporte_Encuesta ElReporte = new Models.Reporte_Encuesta();


                ElReporte.Nombre_Cliente = item.Nombre_Cliente;
                ElReporte.Nombre_Contacto = item.Nombre_Contacto;
                ElReporte.Telefono = item.Telefono;
                ElReporte.Correo = item.Correo;
                ElReporte.Division = item.Division;
                ElReporte.Detalle = item.Detalle;
                ElReporte.Fecha_Cierre = item.Fecha_Cierre;
                ElReporte.Tiquete = item.Tiquete;
                LaListaConElModeloAMostrar.Add(ElReporte);

            }




            return PartialView("_VerReporteEncuesta", LaListaConElModeloAMostrar);

        }
        [HttpGet]
        public ActionResult Historial(DateTime FechaInicio, DateTime FechaFin,String Filtro)
        {

            ViewBag.FechaHoy = DateTime.Now; 
            DateTime FechaActual;
            DateTime FechaActualFin;
            if (FechaInicio == Convert.ToDateTime("2021-03-04") && FechaFin == Convert.ToDateTime("2021-03-04"))
            {
                FechaActual = DateTime.Now;
                FechaActualFin = DateTime.Now;
            }
            else
            {
                FechaActual = FechaInicio;
                FechaActualFin  = FechaFin;
            }
            

            LogicaDeNegocios.CoordinardorDeReportes ElCoordinadorDeReportes = new LogicaDeNegocios.CoordinardorDeReportes();

            String nombre = Filtro.Replace('_', ' ');

            int ElUsuario = ElCoordinadorDeReportes.ObtenerUsuario(nombre);

            List<ProyectoMesaDeServicioV2.Models.HistorialTiquetesFSE> LaListaDelReporte = ElCoordinadorDeReportes.Consulta_Historial_Tiquete_FSE(FechaActual, FechaActualFin, ElUsuario);
            List<Models.HistorialTiquetesFSE> LaListaConElModeloAMostrar = new List<Models.HistorialTiquetesFSE>();

            foreach (var item in LaListaDelReporte)
            {
                Models.HistorialTiquetesFSE ElReporte = new Models.HistorialTiquetesFSE();
                ElReporte.Tiquete = item.Tiquete;
                ElReporte.Caso_Externo = item.Caso_Externo;
                ElReporte.Fecha_Registro = item.Fecha_Registro;
                ElReporte.Duracion_Tiquete = item.Duracion_Tiquete;
                ElReporte.Tipo_Peticion = item.Tipo_Peticion;
                ElReporte.Titulo = item.Titulo;
                ElReporte.Detalle = item.Detalle;


                LaListaConElModeloAMostrar.Add(ElReporte);
            }


           
            return View(LaListaConElModeloAMostrar);


        }
        


    }
}