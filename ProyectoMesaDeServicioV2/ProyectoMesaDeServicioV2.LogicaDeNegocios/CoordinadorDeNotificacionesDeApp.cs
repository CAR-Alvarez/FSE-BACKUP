using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;


namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeNotificacionesDeApp
    {
        public String RegistroDeTokensApi(Models.NotificacionApp ElNuevoToken)
        {
            AccesoADatos.GestorDeNotificacionesApp ElGestorDeNotificaciones = new AccesoADatos.GestorDeNotificacionesApp();
            return ElGestorDeNotificaciones.AgregarTokenAPI(ElNuevoToken);
        }

        public String ObtenerTokenPorTecnico(int idTecnico)
        {
            AccesoADatos.GestorDeNotificacionesApp ElGestorDeNotificaciones = new AccesoADatos.GestorDeNotificacionesApp();
            Models.NotificacionApp LaNotificacionDelApp = new Models.NotificacionApp();
            LaNotificacionDelApp = ElGestorDeNotificaciones.ObtenerTokensPorDispositivo(idTecnico);
            return LaNotificacionDelApp.Token;

        }


        public String SendNotificationFromFirebaseCloud(string token)
        {

          //  string serverKeyOld = "AAAA273dAlM:APA91bFag7fAXmDBH5Gk43Iqd4HDw1y0EtOmiGyqURr_Xr64TNrx7pS-_tuDrHq3qMUpFUrB1cpI-2cJ6U5I7g1iDl3nFKd23Ngv9Mc26-Vy9_jBzDlsHGWCZVmlvXj64lcX6eQcUIzV";

            string serverKeyNew = "AAAA5OBO090:APA91bGMJM5OinbUSokfn9lyDRa8jrF2IX9nVQkCuQWT01EF_Kn5Hi42N-pXjiDG6IgGI_E2IeyOvZpf7QCuZtelPZ_z1Pbh-j4z0I7xYFe9O_OPiucMlUwcG_VdvXP9zYSNnuwhbLBa";

            try
            {
                var result = "-1";
                var webAddr = "https://fcm.googleapis.com/fcm/send";

                //   var regID = "phoneRegID";

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(webAddr);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Headers.Add("Authorization:key=" + serverKeyNew);
                httpWebRequest.Method = "POST";

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json = "{\"to\": \"" + token + "\",\"notification\": {\"title\": \"Tienes una nueva asignación\",\"body\": \"Ya puedes verla!\"},\"priority\":10}";
                    //registration_ids, array of strings -  to, single recipient
                    streamWriter.Write(json);
                    streamWriter.Flush();
                }

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();
                }

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return "err";
            }

        }

        public String ActualizaElTokenExistenteApi(Models.NotificacionApp ElNuevoToken)
        {
            AccesoADatos.GestorDeNotificacionesApp ElGestorDeNotificaciones = new AccesoADatos.GestorDeNotificacionesApp();
            return ElGestorDeNotificaciones.ActualizaElTokenExistenteAPI(ElNuevoToken);
        }

        public int ObtenerTokenExistenteApi(int idTecnico)
        {
            AccesoADatos.GestorDeNotificacionesApp ElGestorDeNotificaciones = new AccesoADatos.GestorDeNotificacionesApp();
            Models.NotificacionApp LaNotificacionDelApp = new Models.NotificacionApp();
            LaNotificacionDelApp = ElGestorDeNotificaciones.ObtenerTokenExistenteAPI(idTecnico);
            return LaNotificacionDelApp.IdTecnico;
        }
    }
}
