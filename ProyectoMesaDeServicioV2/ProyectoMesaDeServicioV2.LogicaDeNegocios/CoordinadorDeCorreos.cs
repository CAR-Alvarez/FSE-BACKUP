using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;


namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeCorreos
    {
        public String EnviarCorreo(Models.Email ElEmail)
        {

            try
            {
                MailMessage mail = new MailMessage();

                mail.To.Add(new MailAddress(ElEmail.EmailAEnviar));
                mail.From = new MailAddress("helpdesk.software@font.co.cr");
                mail.Subject = ElEmail.Asunto;
                mail.IsBodyHtml = true;
                mail.Body = ElEmail.Contenido;

                SmtpClient clienteSmtp = new SmtpClient();

                clienteSmtp.Host = "smtp.office365.com";
                clienteSmtp.Port = 587;
                clienteSmtp.UseDefaultCredentials = false;
                clienteSmtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                clienteSmtp.Credentials = new System.Net.NetworkCredential("helpdesk.software@font.co.cr", "Font-2020*");
                clienteSmtp.EnableSsl = true;

                clienteSmtp.Send(mail);
                return "Se ha enviado el correo con éxito.";
            }
            catch (Exception error)
            {
                return "Ha ocurrido un error: " + error;
            }
        }

        public String EnviarCorreoDeMesa(Models.Email ElEmail, String RutaFirma)
        {
            try
            {
                MailMessage mail = new MailMessage();

                mail.To.Add(new MailAddress(ElEmail.EmailAEnviar));
                mail.From = new MailAddress("servicio@font.co.cr");
                mail.Subject = ElEmail.Asunto;
                mail.IsBodyHtml = true;
                mail.Body = ElEmail.Contenido;
                                
                var htmlView = AlternateView.CreateAlternateViewFromString(
                       "" + ElEmail.Contenido + "<img src=cid:companylogo>",
                       null, "text/html");

                LinkedResource ruta = new LinkedResource(RutaFirma);

                ruta.ContentId = "companylogo";

                htmlView.LinkedResources.Add(ruta);

                mail.AlternateViews.Add(htmlView);



                SmtpClient clienteSmtp = new SmtpClient();

                clienteSmtp.Host = "smtp.office365.com";
                clienteSmtp.Port = 587;
                clienteSmtp.UseDefaultCredentials = false;
                clienteSmtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                clienteSmtp.Credentials = new System.Net.NetworkCredential("servicio@font.co.cr", "MesNoc2020$");
                clienteSmtp.EnableSsl = true;

                clienteSmtp.Send(mail);
                return "Se ha enviado el correo con éxito.";
            }
            catch (Exception error)
            {
                return "Ha ocurrido un error: " + error;
            }
        }

        public String EnviarCorreoConAdjunto(Models.Email ElEmail, String RutaAdjunta)
        {

            try
            {
                MailMessage mail = new MailMessage();

                mail.To.Add(new MailAddress(ElEmail.EmailAEnviar));
                mail.From = new MailAddress("helpdesk.software@font.co.cr");
                mail.Subject = ElEmail.Asunto;
                mail.IsBodyHtml = true;
                mail.Body = ElEmail.Contenido;
                Attachment attachment = new Attachment(RutaAdjunta);
                mail.Attachments.Add(attachment);


                SmtpClient clienteSmtp = new SmtpClient();

                clienteSmtp.Host = "smtp.office365.com";
                clienteSmtp.Port = 587;
                clienteSmtp.UseDefaultCredentials = false;
                clienteSmtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                clienteSmtp.Credentials = new System.Net.NetworkCredential("helpdesk.software@font.co.cr", "Font-2020*");
                clienteSmtp.EnableSsl = true;

                clienteSmtp.Send(mail);
                attachment.Dispose();
                return "Se ha enviado el correo con éxito.";
            }
            catch (Exception error)
            {
                return "Ha ocurrido un error: " + error;
            }
        }

        public String EnviarCorreoConAdjunto_Edus(Models.Email ElEmail, int IdTiquete, String RutaFirma)
        {
            try
            {

                MailMessage mail = new MailMessage();

                mail.To.Add(new MailAddress(ElEmail.EmailAEnviar));
                //  mail.From = new MailAddress("helpdesk.software@font.co.cr");
                mail.From = new MailAddress("servicio@font.co.cr");
                mail.Subject = ElEmail.Asunto;
                mail.IsBodyHtml = true;


                var htmlView = AlternateView.CreateAlternateViewFromString(
                           "" + ElEmail.Contenido + "<img src=cid:companylogo>",
                           null, "text/html");

                LinkedResource ruta = new LinkedResource(RutaFirma);

                ruta.ContentId = "companylogo";

                htmlView.LinkedResources.Add(ruta);

                mail.AlternateViews.Add(htmlView);


                //---------------------
                LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntosObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();

                List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeObservaciones = ElCoordinadorDeAdjuntosObservacion.ObtenerAdjuntosDelTiquete(IdTiquete);

                List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> AdjuntoObservaciones = new List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion>();

                string FileName = "";
                byte[] myByte = null;
                string NombreCompleto = "";
                foreach (var item in LaListaDeObservaciones)
                {
                    ProyectoMesaDeServicioV2.Models.AdjuntoObservacion ElObservacionAMostrar = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();

                    string archivo = item.Adjunto;
                    FileName = item.Nombre;
                    ElObservacionAMostrar.Extension = item.Extension;

                    int fileExtPos = FileName.LastIndexOf(".");
                    if (fileExtPos >= 0)
                        FileName = FileName.Substring(0, fileExtPos);

                    NombreCompleto = FileName + ElObservacionAMostrar.Extension;
                    myByte = Convert.FromBase64String(archivo);

                    MemoryStream pdf = new MemoryStream(myByte);

                    Attachment attachment = new Attachment(pdf, NombreCompleto);
                    mail.Attachments.Add(attachment);
                }

                SmtpClient clienteSmtp = new SmtpClient();

                clienteSmtp.Host = "smtp.office365.com";
                clienteSmtp.Port = 587;
                clienteSmtp.UseDefaultCredentials = false;
                clienteSmtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                clienteSmtp.Credentials = new System.Net.NetworkCredential("servicio@font.co.cr", "MesNoc2020$");
                clienteSmtp.EnableSsl = true;

                clienteSmtp.Send(mail);

                return "Exito";


            }
            catch (Exception e)
            {
                return e.Message.ToString();
            }
        }
        public String EnviarCorreoConAdjunto_EdusPort2(Models.Email ElEmail, int IdTiquete, String RutaFirma)
        {
            try
            {

                MailMessage mail = new MailMessage();

                mail.To.Add(new MailAddress(ElEmail.EmailAEnviar));
                //  mail.From = new MailAddress("helpdesk.software@font.co.cr");
                mail.From = new MailAddress("servicio@font.co.cr");
                mail.Subject = ElEmail.Asunto;
                mail.IsBodyHtml = true;


                var htmlView = AlternateView.CreateAlternateViewFromString(
                           "" + ElEmail.Contenido + "<img src=cid:companylogo>",
                           null, "text/html");

                LinkedResource ruta = new LinkedResource(RutaFirma);

                ruta.ContentId = "companylogo";

                htmlView.LinkedResources.Add(ruta);

                mail.AlternateViews.Add(htmlView);


                //---------------------
                LogicaDeNegocios.CoordinadorDeAdjuntosObservacion ElCoordinadorDeAdjuntosObservacion = new LogicaDeNegocios.CoordinadorDeAdjuntosObservacion();

                List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeObservaciones = ElCoordinadorDeAdjuntosObservacion.ObtenerAdjuntosDelTiquete(IdTiquete);

                List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> AdjuntoObservaciones = new List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion>();

                string FileName = "";
                byte[] myByte = null;
                string NombreCompleto = "";
                foreach (var item in LaListaDeObservaciones)
                {
                    ProyectoMesaDeServicioV2.Models.AdjuntoObservacion ElObservacionAMostrar = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();

                    string archivo = item.Adjunto;
                    FileName = item.Nombre;
                    ElObservacionAMostrar.Extension = item.Extension;

                    int fileExtPos = FileName.LastIndexOf(".");
                    if (fileExtPos >= 0)
                        FileName = FileName.Substring(0, fileExtPos);

                    NombreCompleto = FileName + ElObservacionAMostrar.Extension;
                    myByte = Convert.FromBase64String(archivo);

                    MemoryStream pdf = new MemoryStream(myByte);

                    Attachment attachment = new Attachment(pdf, NombreCompleto);
                    mail.Attachments.Add(attachment);
                }

                SmtpClient clienteSmtp = new SmtpClient();

                clienteSmtp.Host = "smtp.office365.com";
                clienteSmtp.Port = 25;
                clienteSmtp.UseDefaultCredentials = false;
                clienteSmtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                clienteSmtp.Credentials = new System.Net.NetworkCredential("servicio@font.co.cr", "MesNoc2020$");
                clienteSmtp.EnableSsl = true;

                clienteSmtp.Send(mail);

                return "Exito";


            }
            catch (Exception e)
            {
                return e.Message.ToString();
            }
        }
    }
}
