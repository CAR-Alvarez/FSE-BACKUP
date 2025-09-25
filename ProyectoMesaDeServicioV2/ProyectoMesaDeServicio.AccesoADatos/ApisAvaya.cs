using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ProyectoMesaDeServicioV2.AccesoADatos
{
   public class ApisAvaya
    {
        static String Cadena = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        static String CadenaHistorial = ConfigurationManager.ConnectionStrings["HistorialConection"].ConnectionString;
        static String CadenaInventario = ConfigurationManager.ConnectionStrings["InventariosEquiposConection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);
        public OleDbConnection conexion_historial = new OleDbConnection(CadenaHistorial);
        public OleDbConnection conexion_inventario = new OleDbConnection(CadenaInventario);
        public IDbConnection Datos_conexion_historial = new OleDbConnection(CadenaHistorial);
        public IDbConnection Datos_conexion_Inventario = new OleDbConnection(CadenaInventario);
        public OleDbConnection AbrirBaseDeDatos()
        {
            try
            {
                conexion = new OleDbConnection(Cadena);
                conexion.Open();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message.ToString());
            }
            return conexion;
        }
        public void CerrarBaseDeDatos()
        {
            try
            {
                if (conexion.State == ConnectionState.Open)
                {
                    conexion.Close();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message.ToString());
            }
            conexion = null;
        }

        public String Crear_Spaces()
        {
            String Resultado = "";

            ////string Params = string.Format("client_id={0}&redirect_uri={1}&scope={2}&response_type={3}&access_type={4}&grant_type={5}&state={6}",
            ////   "f71eaa58b7a95002e5d1", "http://portal.font.co.cr:8081", "email%20profile%20spaces", "code", "offline", "authorization_code", "0");

            //HttpClient.DefaultRequestHeaders.Add("Accept", "application/x-www-form-urlencoded");

            var topic = new Dictionary<string, string> {
                                                                 { "id" , "5417b4b21997a6606060d69f9cbc7ecd18ac5327" },
                                                                 { "title", "authorization_code"},
                                                                 { "description" , "f71eaa58b7a95002e5d1" },
                                                                 { "type"  , "http://portal.font.co.cr:8081"}
                                                                };
            var invitees = new Dictionary<string, string> {
                                                                 { "inviteeType" , "5417b4b21997a6606060d69f9cbc7ecd18ac5327" },
                                                                 { "invitee", "authorization_code"},
                                                                 { "role" , "f71eaa58b7a95002e5d1" }
                                                                };

            var invitees2 = new Dictionary<string, string> {
                                                                 { "inviteeType" , "5417b4b21997a6606060d69f9cbc7ecd18ac5327" },
                                                                 { "invitee", "authorization_code"},
                                                                 { "role" , "f71eaa58b7a95002e5d1" }
                                                                };



            HttpWebRequest Wrequest = (HttpWebRequest)HttpWebRequest.Create("https://loganstagingapis.esna.com/api/spaces/invite");
            Wrequest.ContentType = "application/x-www-form-urlencoded";
            Wrequest.Method = "POST";

            //byte[] bytes = Encoding.ASCII.GetBytes(topic);
            //Wrequest.ContentLength = bytes.Length;


            HttpWebResponse response = (HttpWebResponse)Wrequest.GetResponse();



            return Resultado;
        }

        public String AgregarToken(Models.Token ElNuevoToken)
        {
            String retorno = "";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO AVAYA_TOKEN (ACCESS_TOKEN, FECHA_REGISTRO, REFRESH_TOKEN, ID_TOKEN) VALUES (?,GETDATE(),?,?)";

            OleDbParameter TOKEN = new OleDbParameter("TOKEN", DbType.String);
            OleDbParameter REFRESH_TOKEN = new OleDbParameter("REFRESH_TOKEN", DbType.String);
            OleDbParameter ID_TOKEN = new OleDbParameter("ID_TOKEN", DbType.String);

            TOKEN.Value = ElNuevoToken.access_token;
            REFRESH_TOKEN.Value = ElNuevoToken.refresh_token;
            ID_TOKEN.Value = ElNuevoToken.id_token;

            cmd.Parameters.Add(TOKEN);
            cmd.Parameters.Add(REFRESH_TOKEN);
            cmd.Parameters.Add(ID_TOKEN);

            try
            {
                cmd.ExecuteNonQuery();
                retorno = "Exito";
            }
            catch (Exception errorMens)
            {
                retorno = "El error es: " + errorMens.Message.ToString();
                retorno = "Error";
            }
            finally
            {
                cmd.Connection.Close();

            }
            return retorno;
        }

        public Models.Token ObtenerToken()
        {
            Models.Token ElToken = new Models.Token();
            
            try
            {
                String queryString = "SELECT ACCESS_TOKEN, REFRESH_TOKEN, ID_TOKEN, CASE WHEN DATEDIFF(HOUR,FECHA_REGISTRO, GETDATE()) >= 1 THEN 1 ELSE 0 END AS VENCIDO FROM AVAYA_TOKEN";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElToken.access_token = reader[0].ToString();
                        ElToken.refresh_token = reader[1].ToString();
                        ElToken.id_token = reader[2].ToString();
                        ElToken.vencido = int.Parse(reader[3].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElToken;
        }

        public async Task<Models.Token> GetAccessTokens()
        {
            try
            {
                //String CodeID = GetCodeAvaya();

                Models.Token NewTokens = new Models.Token();

                HttpClient HttpClient = new HttpClient();

                HttpClient.DefaultRequestHeaders.Add("Accept", "application/x-www-form-urlencoded");

                var parameters = new Dictionary<string, string> {
                                                                 { "client_secret" , "5417b4b21997a6606060d69f9cbc7ecd18ac5327" },
                                                                 { "grant_type", "authorization_code"},
                                                                 { "client_id" , "f71eaa58b7a95002e5d1" },
                                                                 { "redirect_uri"  , "http://portal.font.co.cr:8081"},
                                                                 { "code"  , "0bcd7c8b15a73c4105d02394e14ba6b3d317740b"}
                                                                };

                FormUrlEncodedContent content = new FormUrlEncodedContent(parameters);

                HttpResponseMessage response = HttpClient.PostAsync("https://onesnastaging.esna.com/oauth2/access_token", content).Result;

                string NewResponse = await response.Content.ReadAsStringAsync();

                NewTokens = JsonConvert.DeserializeObject<Models.Token>(NewResponse);

                //if (response.StatusCode != HttpStatusCode.OK)
                //{
                //    NewTokens.StatusCode = response.StatusCode.ToString();
                //}

                //if (response.StatusCode == HttpStatusCode.OK)
                //{
                //    //NewTokens = JsonConvert.DeserializeObject<Tokens>(NewResponse);
                //    //NewTokens.StatusCode = response.StatusCode.ToString();
                //    NewTokens.Expire_access_token = DateTime.UtcNow.AddSeconds(NewTokens.expires_in);
                //    NewTokens.Expire_refresh_token = DateTime.UtcNow.AddSeconds(NewTokens.refresh_expires_in);
                //}

                return NewTokens;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<Models.Token> GetUpdateTokens(String Refresh_Token)
        {
            try
            {
                //String CodeID = GetCodeAvaya();

                Models.Token NewTokens = new Models.Token();

                HttpClient HttpClient = new HttpClient();

                HttpClient.DefaultRequestHeaders.Add("Accept", "application/x-www-form-urlencoded");

                var parameters = new Dictionary<string, string> {
                                                                 { "client_secret" , "5417b4b21997a6606060d69f9cbc7ecd18ac5327" },
                                                                 { "grant_type", "refresh_token"},
                                                                 { "client_id" , "f71eaa58b7a95002e5d1" },
                                                                 { "redirect_uri"  , "http://portal.font.co.cr:8081"},
                                                                 { "refresh_token"  , Refresh_Token}
                                                                };

                FormUrlEncodedContent content = new FormUrlEncodedContent(parameters);

                HttpResponseMessage response = HttpClient.PostAsync("https://onesnastaging.esna.com/oauth2/access_token", content).Result;

                string NewResponse = await response.Content.ReadAsStringAsync();

                NewTokens = JsonConvert.DeserializeObject<Models.Token>(NewResponse);
                
                return NewTokens;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public String ActualizarToken(Models.Token ElNuevoToken)
        {
            String retorno = "";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "UPDATE AVAYA_TOKEN SET ACCESS_TOKEN = ?, REFRESH_TOKEN = ?, ID_TOKEN = ?, FECHA_REGISTRO = GETDATE())";

            OleDbParameter TOKEN = new OleDbParameter("TOKEN", DbType.String);
            OleDbParameter REFRESH_TOKEN = new OleDbParameter("REFRESH_TOKEN", DbType.String);
            OleDbParameter ID_TOKEN = new OleDbParameter("ID_TOKEN", DbType.String);

            TOKEN.Value = ElNuevoToken.access_token;
            REFRESH_TOKEN.Value = ElNuevoToken.refresh_token;
            ID_TOKEN.Value = ElNuevoToken.id_token;

            cmd.Parameters.Add(TOKEN);
            cmd.Parameters.Add(REFRESH_TOKEN);
            cmd.Parameters.Add(ID_TOKEN);

            try
            {
                cmd.ExecuteNonQuery();
                retorno = "Exito";
            }
            catch (Exception errorMens)
            {
                retorno = "El error es: " + errorMens.Message.ToString();
                retorno = "Error";
            }
            finally
            {
                cmd.Connection.Close();

            }
            return retorno;
        }
        //public string GetCodeAvaya()
        //{
        //    String CodeID = String.Empty;



        //    string Params = string.Format("client_id={0}&redirect_uri={1}&scope={2}&response_type={3}&access_type={4}&grant_type={5}&state={6}",
        //        "f71eaa58b7a95002e5d1", "http://portal.font.co.cr:8081", "email%20profile%20spaces", "code", "offline", "authorization_code", "0");

        //    HttpWebRequest Wrequest = (HttpWebRequest)HttpWebRequest.Create("https://onesnastaging.esna.com/oauth2/authorize?");
        //    Wrequest.ContentType = "application/x-www-form-urlencoded";
        //    Wrequest.Method = "POST";

        //    byte[] bytes = Encoding.ASCII.GetBytes(Params);
        //    Wrequest.ContentLength = bytes.Length;

        //    using (Stream os = Wrequest.GetRequestStream())
        //    {
        //        os.Write(bytes, 0, bytes.Length);
        //    }

        //    HttpWebResponse response = (HttpWebResponse)Wrequest.GetResponse();

        //    if (response.StatusCode == HttpStatusCode.OK)
        //    {
        //        CodeID = HttpUtility.ParseQueryString(response.ResponseUri.Query).Get("code");
        //    }

        //    return CodeID;

        //}


        public async Task<Models.RespuestaSpace> PostInviteSpaces(String Token)
        {            
            try
            {
                //String CodeID = GetCodeAvaya();

                Models.RespuestaSpace NewResponse = new Models.RespuestaSpace();
                Models.Spaces DatosSpaces = Obtener_Space();

                HttpClient http = new HttpClient();
                http.DefaultRequestHeaders.Add("Accept", "application/json");
                http.DefaultRequestHeaders.Add("authorization", ("bearer " + Token));

                String JsonObject = JsonConvert.SerializeObject(DatosSpaces);

                StringContent bodySpace = new StringContent(JsonObject.ToString());

                

                HttpResponseMessage response = http.PostAsync(("https://loganstagingapis.esna.com/api/spaces/invite" ), bodySpace).Result;

                String ResultadoApi = await response.Content.ReadAsStringAsync();


                NewResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<Models.RespuestaSpace>(ResultadoApi);

                return NewResponse;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public Models.Spaces Obtener_Space()
        {
            Models.Spaces NuevoSpace = new Models.Spaces();

            Models.topic DatosTopic = new Models.topic
            {
                id = null,
                title = "Hola Spaces",
                description = "Prueba de Spaces",
                type = "group"
            };

            List<Models.invitees> DatosInvitees = new List<Models.invitees>
            {
                new Models.invitees
                {
                    inviteeType = "email",
                    invitee = "juancarlos.mora@btis.co.cr",
                    role = "member"
                },
                new Models.invitees
                {
                    inviteeType = "email",
                    invitee = "lauren.sanabria@font-tecnologia.com",
                    role = "member"
                }
            };

            NuevoSpace.topic = DatosTopic;
            NuevoSpace.invitees = DatosInvitees;
            NuevoSpace.startDateTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:sszzz");
            NuevoSpace.endDateTime = DateTime.Now.AddMonths(1).ToString("yyyy-MM-ddTHH:mm:sszzz");
            NuevoSpace.informChannel = "server";

            return NuevoSpace;
        }

    }
}
