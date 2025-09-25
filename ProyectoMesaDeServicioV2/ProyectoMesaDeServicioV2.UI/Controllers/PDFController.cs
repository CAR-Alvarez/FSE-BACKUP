using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Web;
using System.Web.Mvc;
using System.Web.Services;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class PDFController : Controller
    {
        /*
                [WebMethod]
                public JsonResult JSONCORREO(String Email) {
                    ///////////EMAIL
                    ///
                    LogicaDeNegocios.CoordinadorDeCorreos ElCoordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                    ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                    ElEmail.Asunto = "Prueba Error";
                    ElEmail.Contenido = "Vamo a ver";
                    ElEmail.EmailAEnviar = Email;

                    String Respuesta = ElCoordinadorDeCorreos.EnviarCorreo(ElEmail);
                    return Json(Respuesta, JsonRequestBehavior.AllowGet);
                    /////////////EMAIL
                }*/
        // GET: PDF
        [HttpGet]
        public FileResult Pdf(int IdTiquete, String Email)
        {

            LogicaDeNegocios.CoordinadorDeCorreos ElCoordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeTecnicos CoordinadorDelTecnico = new LogicaDeNegocios.CoordinadorDeTecnicos();
            LogicaDeNegocios.CoordinadorDeObservaciones CoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
            LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntos = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();

            ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
            ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
            ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacion = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
            ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = new ProyectoMesaDeServicioV2.Models.Tecnico();
            List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> LasObservaciones = new List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico>();

            List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ListaDeAdjuntos = new List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion>();
            ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiquete(IdTiquete);
            int IdTecnico = 0;
            IdTecnico = CoordinadorDeAsignacion.ObtenerTecnicoLider(IdTiquete);
            ElTecnico = CoordinadorDelTecnico.ObtenerTecnico(IdTecnico);
            LaAsignacion = CoordinadorDeAsignacion.ObtenerAsignacion(IdTecnico, IdTiquete);

            LasObservaciones = CoordinadorDeObservaciones.ObtenerObservacionesPorTiquete_Ultima_Observacion(IdTiquete);


            String NombreDocumento = "BoletaTiquete-" + DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Year + "-" + ElTiquete.Id + ".pdf";
            Document doc = new Document(PageSize.LETTER);
            try
            {
                // Indicamos donde vamos a guardar el documento
                //PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(@"D:\PruebaPDF\" + NombreDocumento, FileMode.Create));
                //PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(@"C:\Users\Administrador\Documents\DocumentoPDFTiquete\" + NombreDocumento, FileMode.Create));
                PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(System.Configuration.ConfigurationManager.AppSettings["PDF_RUTA"] + NombreDocumento, FileMode.Create));
                // Le colocamos el título y el autor
                // **Nota: Esto no será visible en el documento
                doc.AddTitle("BOLETA DE TRABAJO");
                doc.AddCreator("CORPORACIÓN FONT");
                doc.Open();
                iTextSharp.text.Font _standardFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                iTextSharp.text.Font _standardFontBold = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
                iTextSharp.text.Font _standardFontBoldDos = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
                iTextSharp.text.Font _standardFontTitulo = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
                // Escribimos el encabezamiento en el documento

                String VacioMas = " ";
                Paragraph txtVacioMas = new Paragraph(VacioMas, _standardFont);
                txtVacioMas.Alignment = Element.ALIGN_LEFT;

                Paragraph Titulo = new Paragraph("INFORME DE TRABAJO DEL TÉCNICO", _standardFontTitulo);
                Titulo.Alignment = Element.ALIGN_LEFT;
                doc.Add(Titulo);

                String NumeroTiquete = "N° TIQUETE: " + ElTiquete.Id + "   CONTRATO: " + ElTiquete.NumeroDeContrato;
                Paragraph NumeroTiqueteTitulo = new Paragraph(NumeroTiquete, _standardFontTitulo);
                NumeroTiqueteTitulo.Alignment = Element.ALIGN_LEFT;
                doc.Add(NumeroTiqueteTitulo);

                String CasoExterno = "Ref. Externa: " + ElTiquete.NumeroDeCaso;
                Paragraph NumeroCasoExterno = new Paragraph(CasoExterno);
                NumeroCasoExterno.Alignment = Element.ALIGN_LEFT;
                doc.Add(NumeroCasoExterno);
                doc.Add(Chunk.NEWLINE);

                // Creamos la imagen y le ajustamos el tamaño
                //iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(@"C:\inetpub\wwwroot\Prueba\Imagenes\Carousel\1280.png");
                //iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(@"C:\Users\daniel.valle\Source\Repos\Proyecto Corporación Font\ProyectoMesaDeServicioV2\ProyectoMesaDeServicioV2.UI\Imagenes\Carousel\1280.png");
                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(System.Configuration.ConfigurationManager.AppSettings["PDF_IMAGEN"]);

                imagen.BorderWidth = 0;
                imagen.Alignment = Element.ALIGN_RIGHT;
                float percentage = 0.0f;
                percentage = 80 / imagen.Width;
                imagen.ScalePercent(percentage * 100);

                // Cambia el tamaño de la imagen
                imagen.ScaleToFit(100, 100);
                // Se indica que la imagen debe almacenarse como fondo
                imagen.Alignment = iTextSharp.text.Image.UNDERLYING;
                // Coloca la imagen en una posición absoluta
                imagen.SetAbsolutePosition(470, 720);
                // Imprime la imagen como fondo de página
                doc.Add(imagen);

                ///////////////////// col       
                String Servicio = "SERVICIO: " + ElTiquete.TipoDePeticion;
                Paragraph clServicio = new Paragraph(Servicio, _standardFontBold);
                clServicio.Alignment = Element.ALIGN_LEFT;
                doc.Add(clServicio);

                //////////////////col Fecha Asignacion
                String Fecha = ElTiquete.FechaRegistro.Day + "/" + ElTiquete.FechaRegistro.Month + "/" + ElTiquete.FechaRegistro.Year;
                String FechaSS = "FECHA CREACIÓN:  " + Fecha + " TIEMPO ESTIMADO: " + ElTiquete.TiempoEstimado + " HORAS";
                Paragraph clFechaAsignacion = new Paragraph(FechaSS, _standardFont);
                clFechaAsignacion.Alignment = Element.ALIGN_LEFT;
                doc.Add(clFechaAsignacion);

                //////////////////col Tecnico Asignacion
                String Tecnico = "TÉCNICO LÍDER: " + ElTecnico.Nombre + " " + ElTecnico.Apellidos;
                Paragraph clTecnico = new Paragraph(Tecnico, _standardFont);
                clTecnico.Alignment = Element.ALIGN_LEFT;
                doc.Add(clTecnico);

                ///////////////////// col       
                String Cliente = "CLIENTE: " + ElTiquete.NombreDeEmpresa.Trim();
                Paragraph clCliente = new Paragraph(Cliente, _standardFont);
                clCliente.Alignment = Element.ALIGN_LEFT;
                doc.Add(clCliente);


                ///////////////////// col       
                String Solicitante = "SOLICITANTE: " + ElTiquete.NombreDelCliente + " " + ElTiquete.ApellidoDelCliente + " TEL: " + ElTiquete.TelefonoEmpresa + " EMAIL: " + ElTiquete.CorreoElectronico;
                Paragraph clSolicitante = new Paragraph(Solicitante, _standardFont);
                clSolicitante.Alignment = Element.ALIGN_LEFT;
                doc.Add(clSolicitante);



                ///////////////////// col       
                String Direccion = "DIRECCIÓN: " + ElTiquete.LugarDeAtencion;
                Paragraph textDireccion = new Paragraph(Direccion, _standardFont);
                textDireccion.Alignment = Element.ALIGN_LEFT;
                doc.Add(textDireccion);
                doc.Add(txtVacioMas);

                String Detalle = "DETALLE: " + ElTiquete.Detalle;
                Paragraph txtDetalle = new Paragraph(Detalle, _standardFont);
                txtDetalle.Alignment = Element.ALIGN_LEFT;
                doc.Add(txtDetalle);
                doc.Add(Chunk.NEWLINE);

                ////Titulo Actividades a Realizar
                ///


                doc.Add(txtVacioMas);
                String TituloDetalle = "DETALLE DEL EQUIPO";
                Paragraph textTitulo = new Paragraph(TituloDetalle, _standardFontBold);
                textTitulo.Alignment = Element.ALIGN_CENTER;
                doc.Add(textTitulo);
                doc.Add(txtVacioMas);

                ////tabla detalle
                PdfPTable tblDetalleDelEquipo = new PdfPTable(5);
                tblDetalleDelEquipo.WidthPercentage = 100;

                // Configuramos el título de las columnas de la tabla

                //col Descripcion
                String descripcion = "DESCRIPCIÓN";
                PdfPCell cldescripcion = new PdfPCell(new Phrase(descripcion, _standardFont));
                cldescripcion.BorderWidth = 0;
                cldescripcion.BorderWidthBottom = 0.75f;

                //col articulo Serie
                String Serie = "SERIE";
                PdfPCell clSerie = new PdfPCell(new Phrase(Serie, _standardFont));
                clSerie.BorderWidth = 0;
                clSerie.BorderWidthBottom = 0.75f;

                //col articulo Serie
                String ActivoTitulo = "ACTIVO";
                PdfPCell clActivoTitulo = new PdfPCell(new Phrase(ActivoTitulo, _standardFont));
                clActivoTitulo.BorderWidth = 0;
                clActivoTitulo.BorderWidthBottom = 0.75f;

                //col articulo inventario
                String modelo = "MODELO";
                PdfPCell clModelo = new PdfPCell(new Phrase(modelo, _standardFont));
                clModelo.BorderWidth = 0;
                clModelo.BorderWidthBottom = 0.75f;

                //col articulo inventario
                String marca = "MARCA";
                PdfPCell clMarca = new PdfPCell(new Phrase(marca, _standardFont));
                clMarca.BorderWidth = 0;
                clMarca.BorderWidthBottom = 0.75f;

                //col Descripcion
                String descripcionValue = ElTiquete.DescripcionEquipo;
                PdfPCell cldescripcionValue = new PdfPCell(new Phrase(descripcionValue, _standardFont));
                cldescripcionValue.BorderWidth = 0;


                //col articulo Serie
                String SerieValue = ElTiquete.SerieDeEquipo;
                PdfPCell clSerieValue = new PdfPCell(new Phrase(SerieValue, _standardFont));
                clSerieValue.BorderWidth = 0;

                //col articulo Serie
                String ActivoValue = ElTiquete.NumeroDeActivo;
                PdfPCell clActivoValue = new PdfPCell(new Phrase(ActivoValue, _standardFont));
                clActivoValue.BorderWidth = 0;


                //col articulo inventario
                String modeloValue = ElTiquete.Modelo;
                PdfPCell clModeloValue = new PdfPCell(new Phrase(modeloValue, _standardFont));
                clModeloValue.BorderWidth = 0;


                //col articulo inventario
                String marcaValue = ElTiquete.Marca;
                PdfPCell clMarcaValue = new PdfPCell(new Phrase(marcaValue, _standardFont));
                clMarcaValue.BorderWidth = 0;


                tblDetalleDelEquipo.AddCell(cldescripcion);
                tblDetalleDelEquipo.AddCell(clSerie);
                tblDetalleDelEquipo.AddCell(clActivoTitulo);
                tblDetalleDelEquipo.AddCell(clModelo);
                tblDetalleDelEquipo.AddCell(clMarca);
                tblDetalleDelEquipo.AddCell(cldescripcionValue);
                tblDetalleDelEquipo.AddCell(clSerieValue);
                tblDetalleDelEquipo.AddCell(clActivoValue);
                tblDetalleDelEquipo.AddCell(clModeloValue);
                tblDetalleDelEquipo.AddCell(clMarcaValue);

                doc.Add(tblDetalleDelEquipo);

                ////Titulo Contacto
                ///
                doc.Add(Chunk.NEWLINE);


                String TituloActividades = "ACTIVIDADES REALIZADAS";
                Paragraph txtActividadess = new Paragraph(TituloActividades, _standardFontBold);
                txtActividadess.Alignment = Element.ALIGN_CENTER;
                doc.Add(txtActividadess);
                doc.Add(Chunk.NEWLINE);

                if (LasObservaciones.Count > 0)
                {
                    String NombreTecnico = "";



                    foreach (var item in LasObservaciones)
                    {

                        ProyectoMesaDeServicioV2.Models.Tecnico ElTecnicoObservacion = CoordinadorDelTecnico.ObtenerTecnico(item.IdTecnico);
                        String FechaReg = item.FechaDeRegistro.ToString("dd-MM-yyy");
                        if (NombreTecnico == ElTecnicoObservacion.Nombre + " " + ElTecnicoObservacion.Apellidos)
                        {
                            //String Fechas = "FECHA: " + item.FechaDeRegistro; // +   "       HORA INICIO:            HORA FINAL: ------------------------------   ";
                            //Paragraph clFechas = new Paragraph(Fechas, _standardFont);
                            //clFechas.Alignment = Element.ALIGN_LEFT;
                            //doc.Add(clFechas);
                            //doc.Add(Chunk.NEWLINE);

                            //String Lineas = item.FechaDeRegistro + " - " + item.Observacion;
                            String Lineas = FechaReg + " - " + item.Observacion;
                            Paragraph txtLineas = new Paragraph(Lineas, _standardFont);
                            txtLineas.Alignment = Element.ALIGN_LEFT;
                            doc.Add(txtLineas);
                            doc.Add(Chunk.NEWLINE);
                        }
                        else
                        {
                            // String NombreDelTecnico = "TÉCNICO: " + ElTecnicoObservacion.Nombre + " " + ElTecnicoObservacion.Apellidos;
                            String NombreDelTecnico = "TÉCNICO: " + item.TECNICO;
                            Paragraph clNombreDelTecnico = new Paragraph(NombreDelTecnico, _standardFont);
                            clNombreDelTecnico.Alignment = Element.ALIGN_LEFT;
                            doc.Add(clNombreDelTecnico);
                            doc.Add(Chunk.NEWLINE);

                            //String Fechas = "FECHA: " + item.FechaDeRegistro; // +   "       HORA INICIO:            HORA FINAL: ------------------------------   ";
                            //Paragraph clFechas = new Paragraph(Fechas, _standardFont);
                            //clFechas.Alignment = Element.ALIGN_LEFT;
                            //doc.Add(clFechas);
                            //doc.Add(Chunk.NEWLINE);


                            //String Lineas = item.FechaDeRegistro + " - "  + item.Observacion;
                            String Lineas = FechaReg + " - " + item.Observacion;
                            Paragraph txtLineas = new Paragraph(Lineas, _standardFont);
                            txtLineas.Alignment = Element.ALIGN_LEFT;
                            doc.Add(txtLineas);
                            doc.Add(Chunk.NEWLINE);
                            NombreTecnico = ElTecnicoObservacion.Nombre + " " + ElTecnicoObservacion.Apellidos;
                        }

                    }
                }
                else
                {

                    //////////////////col Tecnico Asignacion
                    String Fechas = "FECHA: ------------------------------        HORA INICIO: ------------------------------           HORA FINAL: ------------------------------   ";
                    Paragraph clFechas = new Paragraph(Fechas, _standardFont);
                    clFechas.Alignment = Element.ALIGN_LEFT;
                    doc.Add(clFechas);
                    doc.Add(Chunk.NEWLINE);
                    String Lineas = "-----------------------------------------------------------------------------" +
                        "-----------------------------------------------------------------------------------------------------------------------------";
                    Paragraph txtLineas = new Paragraph(Lineas, _standardFont);
                    txtLineas.Alignment = Element.ALIGN_LEFT;
                    doc.Add(txtLineas);
                    doc.Add(Chunk.NEWLINE);

                    doc.Add(txtLineas);
                    doc.Add(Chunk.NEWLINE);

                    doc.Add(txtLineas);
                    doc.Add(Chunk.NEWLINE);

                    doc.Add(txtLineas);
                    doc.Add(Chunk.NEWLINE);

                    doc.Add(txtLineas);
                    doc.Add(Chunk.NEWLINE);
                }



                String TituloKilometraje = "DATOS DE EQUIPOS REEMPLAZADOS";
                Paragraph txtKilometraje = new Paragraph(TituloKilometraje, _standardFontBold);
                txtKilometraje.Alignment = Element.ALIGN_CENTER;
                doc.Add(txtKilometraje);

                ///////////////////// col       
                String EspacioVacioTab = " ";
                Paragraph clEspacioVacioTab = new Paragraph(EspacioVacioTab, _standardFont);
                clEspacioVacioTab.Alignment = Element.ALIGN_LEFT;
                doc.Add(clEspacioVacioTab);
                ////tabla detalle
                PdfPTable tblSalientes = new PdfPTable(4);
                tblSalientes.WidthPercentage = 100;

                String DescripcionTecnico = "TÉCNICO";
                PdfPCell clDescripcionTecnico = new PdfPCell(new Phrase(DescripcionTecnico, _standardFont));

                // Configuramos el título de las columnas de la tabla
                //col articulo inventario
                String DescripcionSaliente = "DESCRIPCIÓN SALIENTE";
                PdfPCell clDescripcion = new PdfPCell(new Phrase(DescripcionSaliente, _standardFont));


                //col Descripcion
                String NumeroDeSerie = "NÚMERO DE SERIE";
                PdfPCell clNumeroDeSerie = new PdfPCell(new Phrase(NumeroDeSerie, _standardFont));

                //col Descripcion
                String Activo = "ACTIVO";
                PdfPCell clActivo = new PdfPCell(new Phrase(Activo, _standardFont));

                //col articulo Serie
                String EspacioVacio = " ";
                PdfPCell clEspacioVacio = new PdfPCell(new Phrase(EspacioVacio, _standardFont));

                tblSalientes.AddCell(clDescripcionTecnico);
                tblSalientes.AddCell(clDescripcion);
                tblSalientes.AddCell(clNumeroDeSerie);
                tblSalientes.AddCell(clActivo);

                ListaDeAdjuntos = ElCoordinadorDeAdjuntos.DetalleEquiposSalientes(IdTiquete);
                String Adjunto = "";
                byte[] myByte = null;

                if (ListaDeAdjuntos.Count > 0)
                {

                    foreach (var item in ListaDeAdjuntos)
                    {
                        Adjunto = item.Adjunto;

                        myByte = Convert.FromBase64String(Adjunto);

                        String base64Decoded = System.Text.ASCIIEncoding.ASCII.GetString(myByte);
                        String[] Stringarray = base64Decoded.Split(' ');
                        List<String> LaLista = Stringarray.ToList();
                        String SerieDesc = "";
                        String ActivoDesc = "";
                        String EquipoDesc = "";
                        int Line = 0;

                        string cadenaLimpia1;
                        foreach (String linea in LaLista)
                        {
                            Line = linea.Count();
                            if (linea.Contains("\nSerie:"))
                            {
                                //if (Line==14)
                                //{
                                cadenaLimpia1 = linea;
                                ActivoDesc = cadenaLimpia1.Replace("\nSerie:", string.Empty);
                                //}
                            }
                            else if (linea.Contains("\nNombre:"))
                            {
                                cadenaLimpia1 = linea;
                                SerieDesc = cadenaLimpia1.Replace("\nNombre:", string.Empty);
                            }
                            else if (linea.Contains("\nIP:"))
                            {
                                cadenaLimpia1 = linea;
                                EquipoDesc = cadenaLimpia1.Replace("\nIP:", string.Empty);
                            }
                        }

                        Paragraph txtNombreTecnico = new Paragraph(item.NombreTecnico, _standardFont);
                        Paragraph txtEquipoDesc = new Paragraph(EquipoDesc, _standardFont);
                        Paragraph txtSerieDesc = new Paragraph(SerieDesc, _standardFont);
                        Paragraph txtActivoDesc = new Paragraph(ActivoDesc, _standardFont);
                        tblSalientes.AddCell(txtNombreTecnico);
                        tblSalientes.AddCell(txtEquipoDesc);
                        tblSalientes.AddCell(txtSerieDesc);
                        tblSalientes.AddCell(txtActivoDesc);


                    }
                }

                else
                {

                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);

                }

                doc.Add(tblSalientes);
                doc.Add(clEspacioVacioTab);
                ////tabla detalle
                ///

                ///////////////////// TABLA ENTRANTES

                PdfPTable tblEntradas = new PdfPTable(4);
                tblEntradas.WidthPercentage = 100;


                // Configuramos el título de las columnas de la tabla
                //col articulo inventario
                String DescripcionEntrante = "DESCRIPCIÓN ENTRANTE";
                PdfPCell clDescripcionEntrante = new PdfPCell(new Phrase(DescripcionEntrante, _standardFont));


                //col Descripcion
                String NumeroDeSerieEntrante = "NÚMERO DE SERIE";
                PdfPCell clNumeroDeSerieEntrante = new PdfPCell(new Phrase(NumeroDeSerieEntrante, _standardFont));

                //col Descripcion
                String NumeroActivoEntrante = "ACTIVO";
                PdfPCell clNumeroActivo = new PdfPCell(new Phrase(NumeroActivoEntrante, _standardFont));

                ListaDeAdjuntos = ElCoordinadorDeAdjuntos.DetalleEquiposEntrante(IdTiquete);

                tblEntradas.AddCell(clDescripcionTecnico);
                tblEntradas.AddCell(clDescripcionEntrante);
                tblEntradas.AddCell(clNumeroDeSerieEntrante);
                tblEntradas.AddCell(clNumeroActivo);


                if (ListaDeAdjuntos.Count > 0)
                {

                    foreach (var item in ListaDeAdjuntos)
                    {
                        Adjunto = item.Adjunto;

                        myByte = Convert.FromBase64String(Adjunto);

                        String base64Decoded = System.Text.ASCIIEncoding.ASCII.GetString(myByte);
                        String[] Stringarray = base64Decoded.Split(' ');
                        List<String> LaLista = Stringarray.ToList();
                        String SerieDesc = "";
                        String ActivoDesc = "";
                        String EquipoDesc = "";
                        int Line = 0;

                        string cadenaLimpia1;
                        foreach (String linea in LaLista)
                        {
                            Line = linea.Count();
                            if (linea.Contains("\nSerie:"))
                            {
                                //if (Line==14)
                                //{
                                cadenaLimpia1 = linea;
                                ActivoDesc = cadenaLimpia1.Replace("\nSerie:", string.Empty);
                                //}
                            }
                            else if (linea.Contains("\nNombre:"))
                            {
                                cadenaLimpia1 = linea;
                                SerieDesc = cadenaLimpia1.Replace("\nNombre:", string.Empty);
                            }
                            else if (linea.Contains("\nIP:"))
                            {
                                cadenaLimpia1 = linea;
                                EquipoDesc = cadenaLimpia1.Replace("\nIP:", string.Empty);
                            }
                        }

                        Paragraph txtNombreTecnico = new Paragraph(item.NombreTecnico, _standardFont);
                        Paragraph txtEquipoDesc = new Paragraph(EquipoDesc, _standardFont);
                        Paragraph txtSerieDesc = new Paragraph(SerieDesc, _standardFont);
                        Paragraph txtActivoDesc = new Paragraph(ActivoDesc, _standardFont);
                        tblEntradas.AddCell(txtNombreTecnico);
                        tblEntradas.AddCell(txtEquipoDesc);
                        tblEntradas.AddCell(txtSerieDesc);
                        tblEntradas.AddCell(txtActivoDesc);


                    }
                }

                else
                {

                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);

                }
                doc.Add(tblEntradas);

                doc.Add(Chunk.NEWLINE);

                String Parrafo = "RECIBO CONFORME Y EN BUEN ESTADO DE FUNCIONAMIENTO EL TRABAJO REALIZADO Y ME COMPROMETO A PAGAR SU COSTO TOTAL";
                Paragraph txtParrafo = new Paragraph(Parrafo, _standardFontBoldDos);
                txtParrafo.Alignment = Element.ALIGN_LEFT;
                doc.Add(txtParrafo);
                doc.Add(Chunk.NEWLINE);

                // Tabla
                PdfPTable tblFinalDos = new PdfPTable(2);
                tblFinalDos.WidthPercentage = 100;

                //////////////////col Fecha Asignacion
                String Entregado = "ACEPTACIÓN DEL CLIENTE";
                PdfPCell clEntregado = new PdfPCell(new Phrase(Entregado, _standardFontBold));
                clEntregado.BorderWidth = 0;

                //////////////////col NumeroTiquete
                String CuadroDosVacio = "FIRMA DEL TÉCNICO";
                PdfPCell clDosVacio = new PdfPCell(new Phrase(CuadroDosVacio, _standardFontBold));
                clDosVacio.BorderWidth = 0;

                tblFinalDos.AddCell(clEntregado);
                tblFinalDos.AddCell(clDosVacio);

                doc.Add(tblFinalDos);
                doc.Add(Chunk.NEWLINE);

                PdfPTable tblFinalTres = new PdfPTable(2);
                tblFinalTres.WidthPercentage = 100;

                //////////////////col Fecha Asignacion
                String CuadroLineas = "NOMBRE:   ------------------------------------------------------";
                PdfPCell clLineasNombre = new PdfPCell(new Phrase(CuadroLineas, _standardFont));
                clLineasNombre.BorderWidth = 0;

                //////////////////col Fecha Asignacion
                String CuadroLineasFirma = "FIRMA:  ";
                PdfPCell clLineasFirma = new PdfPCell(new Phrase(CuadroLineasFirma, _standardFont));
                clLineasFirma.BorderWidth = 0;

                //////////////////col Fecha Asignacion
                String CuadroLineasCedula = "CÉDULA:    ------------------------------------------------------";
                PdfPCell clLineasCedula = new PdfPCell(new Phrase(CuadroLineasCedula, _standardFont));
                clLineasCedula.BorderWidth = 0;

                //////////////////col Fecha Asignacion
                String CuadroLineasFecha = "FECHA:      ------------------------------------------------------";
                PdfPCell clLineasFecha = new PdfPCell(new Phrase(CuadroLineasFecha, _standardFont));
                clLineasFecha.BorderWidth = 0;

                //////////////////col Fecha Asignacion
                String CuadroVacio = " ";
                PdfPCell clLineasVacio = new PdfPCell(new Phrase(CuadroVacio, _standardFont));
                clLineasVacio.BorderWidth = 0;

                tblFinalTres.AddCell(clLineasNombre);
                tblFinalTres.AddCell(clLineasNombre);
                tblFinalTres.AddCell(clLineasCedula);
                tblFinalTres.AddCell(clLineasCedula);
                tblFinalTres.AddCell(clLineasFecha);
                tblFinalTres.AddCell(clLineasFirma);
                tblFinalTres.AddCell(clLineasFirma);
                tblFinalTres.AddCell(clLineasVacio);


                doc.Add(tblFinalTres);
                doc.Add(Chunk.NEWLINE);

                doc.Close();
                writer.Close();

                ///////////EMAIL
                ///
                String RutaDeAdjunto = System.Configuration.ConfigurationManager.AppSettings["PDF_RUTA"] + NombreDocumento;
                //String RutaDeAdjunto = @"D:\PruebaPDF\" + NombreDocumento;
                //String RutaDeAdjunto = @"C:\Users\Administrador\Documents\DocumentoPDFTiquete\" + NombreDocumento;
                ElEmail.Asunto = "Boleta de informe de trabajo para el tiquete <" + IdTiquete + ">";
                ElEmail.Contenido = "Se adjunta boleta de informe de trabajo para la atención del tiquete número " + IdTiquete + ". Favor realizar la atención del mismo " +
                    "durante el tiempo estimado, cualquier consulta comunicarse con los compañeros de la MESA DE SERVICIO o con la JEFATURA TÉCNICA." +
                    " Este correo se autogenera por el sistema, favor no responder al mismo.";
                ElEmail.EmailAEnviar = Email;

                String Respuesta = ElCoordinadorDeCorreos.EnviarCorreoConAdjunto(ElEmail, RutaDeAdjunto);

                /////////////EMAIL

                //var ruta = Server.MapPath(@"D:\PruebaPDF\Prueba.pdf");
                byte[] fileBytes = System.IO.File.ReadAllBytes(System.Configuration.ConfigurationManager.AppSettings["PDF_RUTA"] + NombreDocumento);
                //byte[] fileBytes = System.IO.File.ReadAllBytes(@"D:\PruebaPDF\"+NombreDocumento);
                //byte[] fileBytes = System.IO.File.ReadAllBytes(@"C:\Users\Administrador\Documents\DocumentoPDFTiquete\" + NombreDocumento);
                string fileName = NombreDocumento;

                return File(fileBytes, "application/pdf", fileName);
            }
            catch
            {
                RedirectToAction("Error", "Home");
                byte[] fileBytes = System.IO.File.ReadAllBytes(System.Configuration.ConfigurationManager.AppSettings["PDF_RUTA"] + NombreDocumento);
                string fileName = NombreDocumento;
                return File(fileBytes, "application/pdf", fileName);
            }


        }

        [HttpGet]
        public String Pdf_Edus(int IdTiquete, String Email)
        {
            try
            {
                LogicaDeNegocios.CoordinadorDeCorreos ElCoordinadorDeCorreos = new LogicaDeNegocios.CoordinadorDeCorreos();
                LogicaDeNegocios.CoordinadorDeTecnicoTiquete CoordinadorDeAsignacion = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.CoordinadorDeTecnicos CoordinadorDelTecnico = new LogicaDeNegocios.CoordinadorDeTecnicos();
                LogicaDeNegocios.CoordinadorDeObservaciones CoordinadorDeObservaciones = new LogicaDeNegocios.CoordinadorDeObservaciones();
                LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntos = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();
                LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
                LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

                ProyectoMesaDeServicioV2.Models.Email ElEmail = new ProyectoMesaDeServicioV2.Models.Email();
                ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete = new ProyectoMesaDeServicioV2.Models.Tiquete();
                ProyectoMesaDeServicioV2.Models.TecnicoTiquete LaAsignacion = new ProyectoMesaDeServicioV2.Models.TecnicoTiquete();
                ProyectoMesaDeServicioV2.Models.Tecnico ElTecnico = new ProyectoMesaDeServicioV2.Models.Tecnico();
                List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> LasObservaciones = new List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico>();
                List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ListaDeAdjuntos = new List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion>();
                ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();

                ElTiquete = ElCoordinadorDeTiquetes.ObtenerTiquete(IdTiquete);
                int IdTecnico = 0;
                IdTecnico = CoordinadorDeAsignacion.ObtenerTecnicoLider(IdTiquete);
                ElTecnico = CoordinadorDelTecnico.ObtenerTecnico(IdTecnico);
                LaAsignacion = CoordinadorDeAsignacion.ObtenerAsignacion(IdTecnico, IdTiquete);
                LasObservaciones = CoordinadorDeObservaciones.ObtenerObservacionesPorTiquete(IdTiquete);
                String NombreDocumento = "BoletaTiquete-" + DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Year + "-" + ElTiquete.Id + ".pdf";
                Document doc = new Document(PageSize.LETTER);
                // Indicamos donde vamos a guardar el documento
                //PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(@"D:\PruebaPDF\" + NombreDocumento, FileMode.Create));
                //PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(@"C:\Users\Administrador\Documents\DocumentoPDFTiquete\" + NombreDocumento, FileMode.Create));
                PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(System.Configuration.ConfigurationManager.AppSettings["PDF_RUTA"] + NombreDocumento, FileMode.Create));
                // Le colocamos el título y el autor
                // **Nota: Esto no será visible en el documento
                doc.AddTitle("BOLETA DE TRABAJO");
                doc.AddCreator("CORPORACIÓN FONT");
                doc.Open();
                iTextSharp.text.Font _standardFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                iTextSharp.text.Font _standardFontBold = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
                iTextSharp.text.Font _standardFontBoldDos = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
                iTextSharp.text.Font _standardFontTitulo = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
                // Escribimos el encabezamiento en el documento

                String VacioMas = " ";
                Paragraph txtVacioMas = new Paragraph(VacioMas, _standardFont);
                txtVacioMas.Alignment = Element.ALIGN_LEFT;

                Paragraph Titulo = new Paragraph("FORMULARIO DE TRABAJO MANTENIMIENTO", _standardFontTitulo);
                Titulo.Alignment = Element.ALIGN_LEFT;
                doc.Add(Titulo);

                String NumeroTiquete = "N° TIQUETE: " + ElTiquete.Id + "   CONTRATO: " + ElTiquete.NumeroDeContrato;
                Paragraph NumeroTiqueteTitulo = new Paragraph(NumeroTiquete, _standardFontTitulo);
                NumeroTiqueteTitulo.Alignment = Element.ALIGN_LEFT;
                doc.Add(NumeroTiqueteTitulo);

                String CasoExterno = "SIGA: " + ElTiquete.NumeroDeCaso;
                Paragraph NumeroCasoExterno = new Paragraph(CasoExterno);
                NumeroCasoExterno.Alignment = Element.ALIGN_LEFT;
                doc.Add(NumeroCasoExterno);
                doc.Add(Chunk.NEWLINE);

                String LD = "LÍNEA DE CONECTIVIDAD: " + ElTiquete.Linea_Conectividad;
                Paragraph clLD = new Paragraph(LD);
                clLD.Alignment = Element.ALIGN_LEFT;
                doc.Add(clLD);
                doc.Add(Chunk.NEWLINE);

                // Creamos la imagen y le ajustamos el tamaño
                //iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(@"C:\inetpub\wwwroot\Prueba\Imagenes\Carousel\1280.png");
                //iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(@"C:\Users\daniel.valle\Source\Repos\Proyecto Corporación Font\ProyectoMesaDeServicioV2\ProyectoMesaDeServicioV2.UI\Imagenes\Carousel\1280.png");
                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(System.Configuration.ConfigurationManager.AppSettings["PDF_IMAGEN"]);

                imagen.BorderWidth = 0;
                imagen.Alignment = Element.ALIGN_RIGHT;
                float percentage = 0.0f;
                percentage = 80 / imagen.Width;
                imagen.ScalePercent(percentage * 100);

                // Cambia el tamaño de la imagen
                imagen.ScaleToFit(100, 100);
                // Se indica que la imagen debe almacenarse como fondo
                imagen.Alignment = iTextSharp.text.Image.UNDERLYING;
                // Coloca la imagen en una posición absoluta
                imagen.SetAbsolutePosition(470, 720);
                // Imprime la imagen como fondo de página
                doc.Add(imagen);

                ///////////////////// col       
                String Servicio = "SERVICIO: " + ElTiquete.TipoDePeticion;
                Paragraph clServicio = new Paragraph(Servicio, _standardFontBold);
                clServicio.Alignment = Element.ALIGN_LEFT;
                doc.Add(clServicio);

                //////////////////col Fecha Asignacion
                String Fecha = ElTiquete.FechaRegistro.Day + "/" + ElTiquete.FechaRegistro.Month + "/" + ElTiquete.FechaRegistro.Year;
                String FechaSS = "FECHA CREACIÓN:  " + Fecha + " TIEMPO ESTIMADO: " + ElTiquete.TiempoEstimado + " HORAS";
                Paragraph clFechaAsignacion = new Paragraph(FechaSS, _standardFont);
                clFechaAsignacion.Alignment = Element.ALIGN_LEFT;
                doc.Add(clFechaAsignacion);

                //////////////////col HOra Inicio
                //String HoraIni = ElTiquete.FechaRegistro.Day + "/" + ElTiquete.FechaRegistro.Month + "/" + ElTiquete.FechaRegistro.Year;
                //String HoraII = "HORA INICIO:  " + HoraIni;
                //Paragraph clHoraIni= new Paragraph(FechaSS, _standardFont);
                //clHoraIni.Alignment = Element.ALIGN_LEFT;
                //doc.Add(clHoraIni);

                //////////////////col Hora Fin
                //String HoraFin = ElTiquete.FechaRegistro.Day + "/" + ElTiquete.FechaRegistro.Month + "/" + ElTiquete.FechaRegistro.Year;
                //String HoraFF = "HORA INICIO:  " + HoraFin;
                //Paragraph clHoraFin = new Paragraph(HoraFF, _standardFont);
                //clHoraFin.Alignment = Element.ALIGN_LEFT;
                //doc.Add(clHoraFin);

                ////////////////////col Tecnico Asignacion
                String Tecnico = "TÉCNICO LÍDER: " + ElTecnico.Nombre + " " + ElTecnico.Apellidos;
                Paragraph clTecnico = new Paragraph(Tecnico, _standardFont);
                clTecnico.Alignment = Element.ALIGN_LEFT;
                doc.Add(clTecnico);

                ///////////////////// col    
                if (ElTiquete.NombreDeEmpresa.Trim() == "MULTISERVICIOS FONT S.A")
                {
                    ElTiquete.NombreDeEmpresa = "EDUS Hospitales";
                }
                else if (ElTiquete.NombreDeEmpresa.Trim() == "GRUPO FYC S.A.")
                {
                    ElTiquete.NombreDeEmpresa = "EDUS Ebais";
                }
                else if (ElTiquete.NombreDeEmpresa.Trim() == "SERVICIOS TECNOLOGICOS MODERNOS INTEGRADOS / SETEMI S.A.")
                {
                    ElTiquete.NombreDeEmpresa = "EDUS Ebais";
                }
                String Cliente = "CLIENTE: " + ElTiquete.NombreDeEmpresa.Trim();
                Paragraph clCliente = new Paragraph(Cliente, _standardFont);
                clCliente.Alignment = Element.ALIGN_LEFT;
                doc.Add(clCliente);


                ///////////////////// col       
                String Solicitante = "CONTACTO: " + ElTiquete.NombreDelCliente + " " + ElTiquete.ApellidoDelCliente;
                Paragraph clSolicitante = new Paragraph(Solicitante, _standardFont);
                clSolicitante.Alignment = Element.ALIGN_LEFT;
                doc.Add(clSolicitante);
                ///////////////////// col    
                String Telefono = "TELÉFONO CONTACTO: " + ElTiquete.TelefonoEmpresa;
                Paragraph clTelefono = new Paragraph(Telefono, _standardFont);
                clTelefono.Alignment = Element.ALIGN_LEFT;
                doc.Add(clTelefono);

                ///////////////////// col    
                String EmailCont = "EMAIL CONTACTO: " + ElTiquete.CorreoElectronico;
                Paragraph clEmail = new Paragraph(EmailCont, _standardFont);
                clTelefono.Alignment = Element.ALIGN_LEFT;
                doc.Add(clEmail);

                ///////////////////// col       
                String Direccion = "EBAIS/HOSPITAL: " + ElTiquete.LugarDeAtencion;
                Paragraph textDireccion = new Paragraph(Direccion, _standardFont);
                textDireccion.Alignment = Element.ALIGN_LEFT;
                doc.Add(textDireccion);
                doc.Add(txtVacioMas);

                String Detalle = "DETALLE DEL CASO: " + ElTiquete.Detalle;
                Paragraph txtDetalle = new Paragraph(Detalle, _standardFont);
                txtDetalle.Alignment = Element.ALIGN_LEFT;
                doc.Add(txtDetalle);
                doc.Add(Chunk.NEWLINE);

                ////Titulo Actividades a Realizar
                ///


                doc.Add(txtVacioMas);
                String TituloDetalle = "DETALLE DEL EQUIPO ATENDIDO";
                Paragraph textTitulo = new Paragraph(TituloDetalle, _standardFontBold);
                textTitulo.Alignment = Element.ALIGN_CENTER;
                doc.Add(textTitulo);
                doc.Add(txtVacioMas);

                ////tabla detalle
                PdfPTable tblDetalleDelEquipo = new PdfPTable(5);
                tblDetalleDelEquipo.WidthPercentage = 100;

                // Configuramos el título de las columnas de la tabla

                //col Descripcion
                String descripcion = "DESCRIPCIÓN";
                PdfPCell cldescripcion = new PdfPCell(new Phrase(descripcion, _standardFont));
                cldescripcion.BorderWidth = 0;
                cldescripcion.BorderWidthBottom = 0.75f;

                //col articulo Serie
                String Serie = "SERIE";
                PdfPCell clSerie = new PdfPCell(new Phrase(Serie, _standardFont));
                clSerie.BorderWidth = 0;
                clSerie.BorderWidthBottom = 0.75f;

                //col articulo Serie
                String ActivoTitulo = "ACTIVO";
                PdfPCell clActivoTitulo = new PdfPCell(new Phrase(ActivoTitulo, _standardFont));
                clActivoTitulo.BorderWidth = 0;
                clActivoTitulo.BorderWidthBottom = 0.75f;

                //col articulo inventario
                String modelo = "MODELO";
                PdfPCell clModelo = new PdfPCell(new Phrase(modelo, _standardFont));
                clModelo.BorderWidth = 0;
                clModelo.BorderWidthBottom = 0.75f;

                //col articulo inventario
                String marca = "MARCA";
                PdfPCell clMarca = new PdfPCell(new Phrase(marca, _standardFont));
                clMarca.BorderWidth = 0;
                clMarca.BorderWidthBottom = 0.75f;

                //col Descripcion
                String descripcionValue = ElTiquete.DescripcionEquipo;
                PdfPCell cldescripcionValue = new PdfPCell(new Phrase(descripcionValue, _standardFont));
                cldescripcionValue.BorderWidth = 0;


                //col articulo Serie
                String SerieValue = ElTiquete.SerieDeEquipo;
                PdfPCell clSerieValue = new PdfPCell(new Phrase(SerieValue, _standardFont));
                clSerieValue.BorderWidth = 0;

                //col articulo Serie
                String ActivoValue = ElTiquete.NumeroDeActivo;
                PdfPCell clActivoValue = new PdfPCell(new Phrase(ActivoValue, _standardFont));
                clActivoValue.BorderWidth = 0;


                //col articulo inventario
                String modeloValue = ElTiquete.Modelo;
                PdfPCell clModeloValue = new PdfPCell(new Phrase(modeloValue, _standardFont));
                clModeloValue.BorderWidth = 0;


                //col articulo inventario
                String marcaValue = ElTiquete.Marca;
                PdfPCell clMarcaValue = new PdfPCell(new Phrase(marcaValue, _standardFont));
                clMarcaValue.BorderWidth = 0;


                tblDetalleDelEquipo.AddCell(cldescripcion);
                tblDetalleDelEquipo.AddCell(clSerie);
                tblDetalleDelEquipo.AddCell(clActivoTitulo);
                tblDetalleDelEquipo.AddCell(clModelo);
                tblDetalleDelEquipo.AddCell(clMarca);
                tblDetalleDelEquipo.AddCell(cldescripcionValue);
                tblDetalleDelEquipo.AddCell(clSerieValue);
                tblDetalleDelEquipo.AddCell(clActivoValue);
                tblDetalleDelEquipo.AddCell(clModeloValue);
                tblDetalleDelEquipo.AddCell(clMarcaValue);

                doc.Add(tblDetalleDelEquipo);

                ////Titulo Contacto
                ///
                doc.Add(Chunk.NEWLINE);


                String TituloActividades = "ACTIVIDADES REALIZADAS";
                Paragraph txtActividadess = new Paragraph(TituloActividades, _standardFontBold);
                txtActividadess.Alignment = Element.ALIGN_CENTER;
                doc.Add(txtActividadess);
                doc.Add(Chunk.NEWLINE);

                if (LasObservaciones.Count > 0)
                {
                    String NombreTecnico = "";



                    foreach (var item in LasObservaciones)
                    {

                        ProyectoMesaDeServicioV2.Models.Tecnico ElTecnicoObservacion = CoordinadorDelTecnico.ObtenerTecnico(item.IdTecnico);

                        if (NombreTecnico == ElTecnicoObservacion.Nombre + " " + ElTecnicoObservacion.Apellidos)
                        {
                            //String Fechas = "FECHA: " + item.FechaDeRegistro; // +   "       HORA INICIO:            HORA FINAL: ------------------------------   ";
                            //Paragraph clFechas = new Paragraph(Fechas, _standardFont);
                            //clFechas.Alignment = Element.ALIGN_LEFT;
                            //doc.Add(clFechas);
                            //doc.Add(Chunk.NEWLINE);

                            String Lineas = item.FechaDeRegistro + " - " + item.Observacion;
                            Paragraph txtLineas = new Paragraph(Lineas, _standardFont);
                            txtLineas.Alignment = Element.ALIGN_LEFT;
                            doc.Add(txtLineas);
                            doc.Add(Chunk.NEWLINE);
                        }
                        else
                        {
                            String NombreDelTecnico = "TÉCNICO: " + ElTecnicoObservacion.Nombre + " " + ElTecnicoObservacion.Apellidos;
                            Paragraph clNombreDelTecnico = new Paragraph(NombreDelTecnico, _standardFont);
                            clNombreDelTecnico.Alignment = Element.ALIGN_LEFT;
                            doc.Add(clNombreDelTecnico);
                            doc.Add(Chunk.NEWLINE);

                            //String Fechas = "FECHA: " + item.FechaDeRegistro; // +   "       HORA INICIO:            HORA FINAL: ------------------------------   ";
                            //Paragraph clFechas = new Paragraph(Fechas, _standardFont);
                            //clFechas.Alignment = Element.ALIGN_LEFT;
                            //doc.Add(clFechas);
                            //doc.Add(Chunk.NEWLINE);


                            String Lineas = item.FechaDeRegistro + " - " + item.Observacion;
                            Paragraph txtLineas = new Paragraph(Lineas, _standardFont);
                            txtLineas.Alignment = Element.ALIGN_LEFT;
                            doc.Add(txtLineas);
                            doc.Add(Chunk.NEWLINE);
                            NombreTecnico = ElTecnicoObservacion.Nombre + " " + ElTecnicoObservacion.Apellidos;
                        }

                    }
                }
                else
                {

                    //////////////////col Tecnico Asignacion
                    String Fechas = "FECHA: ------------------------------        HORA INICIO: ------------------------------           HORA FINAL: ------------------------------   ";
                    Paragraph clFechas = new Paragraph(Fechas, _standardFont);
                    clFechas.Alignment = Element.ALIGN_LEFT;
                    doc.Add(clFechas);
                    doc.Add(Chunk.NEWLINE);
                    String Lineas = "-----------------------------------------------------------------------------" +
                        "-----------------------------------------------------------------------------------------------------------------------------";
                    Paragraph txtLineas = new Paragraph(Lineas, _standardFont);
                    txtLineas.Alignment = Element.ALIGN_LEFT;
                    doc.Add(txtLineas);
                    doc.Add(Chunk.NEWLINE);

                    doc.Add(txtLineas);
                    doc.Add(Chunk.NEWLINE);

                    doc.Add(txtLineas);
                    doc.Add(Chunk.NEWLINE);

                    doc.Add(txtLineas);
                    doc.Add(Chunk.NEWLINE);

                    doc.Add(txtLineas);
                    doc.Add(Chunk.NEWLINE);
                }



                String TituloKilometraje = "DATOS DE EQUIPOS REEMPLAZADOS";
                Paragraph txtKilometraje = new Paragraph(TituloKilometraje, _standardFontBold);
                txtKilometraje.Alignment = Element.ALIGN_CENTER;
                doc.Add(txtKilometraje);

                ///////////////////// col       
                String EspacioVacioTab = " ";
                Paragraph clEspacioVacioTab = new Paragraph(EspacioVacioTab, _standardFont);
                clEspacioVacioTab.Alignment = Element.ALIGN_LEFT;
                doc.Add(clEspacioVacioTab);
                ////tabla detalle
                PdfPTable tblSalientes = new PdfPTable(4);
                tblSalientes.WidthPercentage = 100;

                String DescripcionTecnico = "TÉCNICO";
                PdfPCell clDescripcionTecnico = new PdfPCell(new Phrase(DescripcionTecnico, _standardFont));

                // Configuramos el título de las columnas de la tabla
                //col articulo inventario
                String DescripcionSaliente = "DESCRIPCIÓN SALIENTE";
                PdfPCell clDescripcion = new PdfPCell(new Phrase(DescripcionSaliente, _standardFont));


                //col Descripcion
                String NumeroDeSerie = "NÚMERO DE SERIE";
                PdfPCell clNumeroDeSerie = new PdfPCell(new Phrase(NumeroDeSerie, _standardFont));

                //col Descripcion
                String Activo = "ACTIVO";
                PdfPCell clActivo = new PdfPCell(new Phrase(Activo, _standardFont));

                //col articulo Serie
                String EspacioVacio = " ";
                PdfPCell clEspacioVacio = new PdfPCell(new Phrase(EspacioVacio, _standardFont));

                tblSalientes.AddCell(clDescripcionTecnico);
                tblSalientes.AddCell(clDescripcion);
                tblSalientes.AddCell(clNumeroDeSerie);
                tblSalientes.AddCell(clActivo);

                ListaDeAdjuntos = ElCoordinadorDeAdjuntos.DetalleEquiposSalientes(IdTiquete);
                String Adjunto = "";
                byte[] myByte = null;

                if (ListaDeAdjuntos.Count > 0)
                {

                    foreach (var item in ListaDeAdjuntos)
                    {
                        Adjunto = item.Adjunto;

                        myByte = Convert.FromBase64String(Adjunto);

                        String base64Decoded = System.Text.ASCIIEncoding.ASCII.GetString(myByte);
                        String[] Stringarray = base64Decoded.Split(' ');
                        List<String> LaLista = Stringarray.ToList();
                        String SerieDesc = "";
                        String ActivoDesc = "";
                        String EquipoDesc = "";
                        int Line = 0;

                        string cadenaLimpia1;
                        foreach (String linea in LaLista)
                        {
                            Line = linea.Count();
                            if (linea.Contains("\nSerie:"))
                            {
                                //if (Line==14)
                                //{
                                cadenaLimpia1 = linea;
                                ActivoDesc = cadenaLimpia1.Replace("\nSerie:", string.Empty);
                                //}
                            }
                            else if (linea.Contains("\nNombre:"))
                            {
                                cadenaLimpia1 = linea;
                                SerieDesc = cadenaLimpia1.Replace("\nNombre:", string.Empty);
                            }
                            else if (linea.Contains("\nIP:"))
                            {
                                cadenaLimpia1 = linea;
                                EquipoDesc = cadenaLimpia1.Replace("\nIP:", string.Empty);
                            }
                        }

                        Paragraph txtNombreTecnico = new Paragraph(item.NombreTecnico, _standardFont);
                        Paragraph txtEquipoDesc = new Paragraph(EquipoDesc, _standardFont);
                        Paragraph txtSerieDesc = new Paragraph(SerieDesc, _standardFont);
                        Paragraph txtActivoDesc = new Paragraph(ActivoDesc, _standardFont);
                        tblSalientes.AddCell(txtNombreTecnico);
                        tblSalientes.AddCell(txtEquipoDesc);
                        tblSalientes.AddCell(txtSerieDesc);
                        tblSalientes.AddCell(txtActivoDesc);


                    }
                }

                else
                {

                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);
                    tblSalientes.AddCell(clEspacioVacio);

                }

                doc.Add(tblSalientes);
                doc.Add(clEspacioVacioTab);
                ////tabla detalle
                ///

                ///////////////////// TABLA ENTRANTES

                PdfPTable tblEntradas = new PdfPTable(4);
                tblEntradas.WidthPercentage = 100;


                // Configuramos el título de las columnas de la tabla
                //col articulo inventario
                String DescripcionEntrante = "DESCRIPCIÓN ENTRANTE";
                PdfPCell clDescripcionEntrante = new PdfPCell(new Phrase(DescripcionEntrante, _standardFont));


                //col Descripcion
                String NumeroDeSerieEntrante = "NÚMERO DE SERIE";
                PdfPCell clNumeroDeSerieEntrante = new PdfPCell(new Phrase(NumeroDeSerieEntrante, _standardFont));

                //col Descripcion
                String NumeroActivoEntrante = "ACTIVO";
                PdfPCell clNumeroActivo = new PdfPCell(new Phrase(NumeroActivoEntrante, _standardFont));

                ListaDeAdjuntos = ElCoordinadorDeAdjuntos.DetalleEquiposEntrante(IdTiquete);

                tblEntradas.AddCell(clDescripcionTecnico);
                tblEntradas.AddCell(clDescripcionEntrante);
                tblEntradas.AddCell(clNumeroDeSerieEntrante);
                tblEntradas.AddCell(clNumeroActivo);


                if (ListaDeAdjuntos.Count > 0)
                {

                    foreach (var item in ListaDeAdjuntos)
                    {
                        Adjunto = item.Adjunto;

                        myByte = Convert.FromBase64String(Adjunto);

                        String base64Decoded = System.Text.ASCIIEncoding.ASCII.GetString(myByte);
                        String[] Stringarray = base64Decoded.Split(' ');
                        List<String> LaLista = Stringarray.ToList();
                        String SerieDesc = "";
                        String ActivoDesc = "";
                        String EquipoDesc = "";
                        int Line = 0;

                        string cadenaLimpia1;
                        foreach (String linea in LaLista)
                        {
                            Line = linea.Count();
                            if (linea.Contains("\nSerie:"))
                            {
                                //if (Line==14)
                                //{
                                cadenaLimpia1 = linea;
                                ActivoDesc = cadenaLimpia1.Replace("\nSerie:", string.Empty);
                                //}
                            }
                            else if (linea.Contains("\nNombre:"))
                            {
                                cadenaLimpia1 = linea;
                                SerieDesc = cadenaLimpia1.Replace("\nNombre:", string.Empty);
                            }
                            else if (linea.Contains("\nIP:"))
                            {
                                cadenaLimpia1 = linea;
                                EquipoDesc = cadenaLimpia1.Replace("\nIP:", string.Empty);
                            }
                        }

                        Paragraph txtNombreTecnico = new Paragraph(item.NombreTecnico, _standardFont);
                        Paragraph txtEquipoDesc = new Paragraph(EquipoDesc, _standardFont);
                        Paragraph txtSerieDesc = new Paragraph(SerieDesc, _standardFont);
                        Paragraph txtActivoDesc = new Paragraph(ActivoDesc, _standardFont);
                        tblEntradas.AddCell(txtNombreTecnico);
                        tblEntradas.AddCell(txtEquipoDesc);
                        tblEntradas.AddCell(txtSerieDesc);
                        tblEntradas.AddCell(txtActivoDesc);


                    }
                }

                else
                {

                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);
                    tblEntradas.AddCell(clEspacioVacio);

                }
                doc.Add(tblEntradas);

                doc.Add(Chunk.NEWLINE);

                String Parrafo = "RECIBO CONFORME Y EN BUEN ESTADO DE FUNCIONAMIENTO EL TRABAJO REALIZADO.";
                Paragraph txtParrafo = new Paragraph(Parrafo, _standardFontBoldDos);
                txtParrafo.Alignment = Element.ALIGN_LEFT;
                doc.Add(txtParrafo);
                doc.Add(Chunk.NEWLINE);

                // Tabla
                PdfPTable tblFinalDos = new PdfPTable(2);
                tblFinalDos.WidthPercentage = 100;

                //////////////////col Fecha Asignacion
                String Entregado = "ACEPTACIÓN DEL CLIENTE";
                PdfPCell clEntregado = new PdfPCell(new Phrase(Entregado, _standardFontBold));
                clEntregado.BorderWidth = 0;

                //////////////////col NumeroTiquete
                String CuadroDosVacio = "FIRMA DEL TÉCNICO";
                PdfPCell clDosVacio = new PdfPCell(new Phrase(CuadroDosVacio, _standardFontBold));
                clDosVacio.BorderWidth = 0;

                tblFinalDos.AddCell(clEntregado);
                tblFinalDos.AddCell(clDosVacio);

                doc.Add(tblFinalDos);
                doc.Add(Chunk.NEWLINE);

                PdfPTable tblFinalTres = new PdfPTable(2);
                tblFinalTres.WidthPercentage = 100;

                //////////////////col Fecha Asignacion
                String CuadroLineasNomCli = "NOMBRE:   -------" + ElTiquete.NombreDelCliente + " " + ElTiquete.ApellidoDelCliente + "---------------------------------";
                PdfPCell clLineasNomCli = new PdfPCell(new Phrase(CuadroLineasNomCli, _standardFont));
                clLineasNomCli.BorderWidth = 0;

                String CuadroLineas = "NOMBRE:   ------------" + ElTecnico.Nombre + " " + ElTecnico.Apellidos + "-------------------------------------";
                PdfPCell clLineasNombre = new PdfPCell(new Phrase(CuadroLineas, _standardFont));
                clLineasNombre.BorderWidth = 0;

                //////////////////col Fecha Asignacion
                String CuadroLineasFirma = "FIRMA:  ";
                PdfPCell clLineasFirma = new PdfPCell(new Phrase(CuadroLineasFirma, _standardFont));
                clLineasFirma.BorderWidth = 0;

                //////////////////col Fecha Asignacion
                String CuadroLineasCedula = "CÉDULA:    ------------------------------------------------------";
                PdfPCell clLineasCedula = new PdfPCell(new Phrase(CuadroLineasCedula, _standardFont));
                clLineasCedula.BorderWidth = 0;

                //////////////////col Fecha Asignacion
                DateTime FechaHoy = LaFuncion.ObtenerFechaDelServidor();
                String CuadroLineasFecha = "FECHA:      ------" + FechaHoy + "-------------------";
                PdfPCell clLineasFecha = new PdfPCell(new Phrase(CuadroLineasFecha, _standardFont));
                clLineasFecha.BorderWidth = 0;

                //////////////////col Fecha Asignacion
                String CuadroVacio = " ";
                PdfPCell clLineasVacio = new PdfPCell(new Phrase(CuadroVacio, _standardFont));
                clLineasVacio.BorderWidth = 0;

                tblFinalTres.AddCell(clLineasNomCli);
                tblFinalTres.AddCell(clLineasNombre);
                tblFinalTres.AddCell(clLineasCedula);
                tblFinalTres.AddCell(clLineasCedula);
                tblFinalTres.AddCell(clLineasFecha);
                tblFinalTres.AddCell(clLineasFirma);
                tblFinalTres.AddCell(clLineasFirma);
                tblFinalTres.AddCell(clLineasVacio);


                doc.Add(tblFinalTres);
                doc.Add(Chunk.NEWLINE);

                doc.Close();
                writer.Close();

                ///////////EMAIL
                ///

                LaObservacion = ElCoordinadorObservacion.ObtenerUltimaObservacion(ElTiquete.Id);
                //String RutaDeAdjunto = System.Configuration.ConfigurationManager.AppSettings["PDF_RUTA"] + NombreDocumento;
                String RutaDeImagen = System.Configuration.ConfigurationManager.AppSettings["FIRMA_MESA"];
                //String RutaDeAdjunto = @"D:\PruebaPDF\" + NombreDocumento;
                //String RutaDeAdjunto = @"C:\Users\Administrador\Documents\DocumentoPDFTiquete\" + NombreDocumento;
                ElEmail.Asunto = "Solicitud de atención - Reporte " + ElTiquete.NumeroDeCaso + " -- Tiquete " + ElTiquete.Id + "";
                ElEmail.Contenido = "Estimado cliente, " +
                    "Informamos que el tiquete número " + ElTiquete.Id + ", fue considerado respondido y solucionado por el técnico " + LaObservacion.TECNICO + " con las siguientes acciones:" +
                    "<br/>" +
                    "<br/>" +
                     "<br/>" +
                    "" + LaObservacion.Observacion + "" +
                    "<br/>" +
                     "<br/>" +
                      "<br/>" +
                    "<br/> En caso de persistir el incidente o duda, puede entrar nuevamente en contacto con nosotros utilizando los datos a continuación:" +
                    "<br/> Teléfono: 2296-9925 opción 2" +
                    "<br/> Correo: servicio@font-tecnologia.com" +
                    "<br/><br/>" +
                    "¡Gracias por comunicarse con nosotros!";
                // "<br/> <img src="+ruta+" />";

                ElEmail.EmailAEnviar = Email;

                String Respuesta = ElCoordinadorDeCorreos.EnviarCorreoConAdjunto_Edus(ElEmail, ElTiquete.Id, RutaDeImagen);

                /////////////EMAIL

                //var ruta = Server.MapPath(@"D:\PruebaPDF\Prueba.pdf");
                //byte[] fileBytes = System.IO.File.ReadAllBytes(System.Configuration.ConfigurationManager.AppSettings["PDF_RUTA"] + NombreDocumento);
                //byte[] fileBytes = System.IO.File.ReadAllBytes(@"D:\PruebaPDF\"+NombreDocumento);
                //byte[] fileBytes = System.IO.File.ReadAllBytes(@"C:\Users\Administrador\Documents\DocumentoPDFTiquete\" + NombreDocumento);
                //string fileName = NombreDocumento;

                //return File(fileBytes, "application/pdf", fileName);

                //if(Respuesta != "Exito")
                //{
                //    Respuesta = ElCoordinadorDeCorreos.EnviarCorreoConAdjunto_EdusPort2(ElEmail, ElTiquete.Id, RutaDeImagen);
                //}
                
                return Respuesta;
                


            }
            catch (Exception e)
            {
                return e.Message.ToString();
            }

        }

    }
}
