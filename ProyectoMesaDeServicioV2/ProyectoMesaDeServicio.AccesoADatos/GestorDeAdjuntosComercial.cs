using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.AccesoADatos
{
    public class GestorDeAdjuntosComercial
    {
        static String Cadena = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);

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
        public String AgregarAdjuntoComercial(String ObservacionCliente, int Tipo, String Nombre, String Extension, String Adjunto, String NumSolicitud, int IdUsuario)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO [ADJUNTOS_COMERCIAL] (OBSERVACION,TIPO,NOMBRE,EXTENSION,FECHA_HORA,ADJUNTO,NUMERO_SOLICITUD,ID_USUARIO)  OUTPUT Inserted.ID as RETORNO  VALUES(?,?,?,?,GETDATE(),?,?,?)";

            OleDbParameter Observacion = new OleDbParameter("OBSERVACION", DbType.Int32);
            OleDbParameter tipo = new OleDbParameter("TIPO", DbType.Int32);
            OleDbParameter nombre = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter extension = new OleDbParameter("EXTENSION", DbType.String);
            OleDbParameter Archivo = new OleDbParameter("ADJUNTO", DbType.String);
            OleDbParameter Num_Solicitud = new OleDbParameter("NUMERO_SOLICITUD", DbType.String);
            OleDbParameter id_usuario = new OleDbParameter("ID_USUARIO", DbType.Int32);

            if (ObservacionCliente == null)
            {
                ObservacionCliente = "PRUEBA1";
            }

            Observacion.Value = ObservacionCliente;
            tipo.Value = Tipo;
            nombre.Value = Nombre;
            extension.Value = Extension;
            Archivo.Value = Adjunto;
            Num_Solicitud.Value = NumSolicitud;
            id_usuario.Value = IdUsuario;


            cmd.Parameters.Add(Observacion);
            cmd.Parameters.Add(tipo);
            cmd.Parameters.Add(nombre);
            cmd.Parameters.Add(extension);
            cmd.Parameters.Add(Archivo);
            cmd.Parameters.Add(Num_Solicitud);
            cmd.Parameters.Add(id_usuario);

            try
            {
                int Retorno = Convert.ToInt32(cmd.ExecuteScalar());
                if (Retorno > 0)
                {
                    return Retorno.ToString();
                }
                else
                {
                    return "0";
                }
            }
            catch (Exception errorMens)
            {
                return "Ha ocurrido un error. El error es: " + errorMens.Message.ToString();
            }
            finally
            {
                cmd.Connection.Close();
            }
        }
        public List<Models.AdjuntosComercial> BuscarAdjuntosComercial(String NumSolicitud)
        {
            List<Models.AdjuntosComercial> LaListaDeDuevelta = new List<Models.AdjuntosComercial>();
            try
            {


                String queryString = "SELECT [ID],[SIGA],[OBSERVACION],[NOMBRE],[FECHA_HORA] FROM ADJUNTOS_COMERCIAL WHERE NUMERO_SOLICITUD='" + NumSolicitud + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();


                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.AdjuntosComercial ElAdjuntoBuscado = new Models.AdjuntosComercial();
                        ElAdjuntoBuscado.Id = Convert.ToInt32(reader[0].ToString());
                        ElAdjuntoBuscado.NumSolicitud = reader[1].ToString().ToUpper();
                        ElAdjuntoBuscado.Observacion = reader[2].ToString().ToUpper();
                        ElAdjuntoBuscado.Nombre = reader[3].ToString().ToUpper();
                        ElAdjuntoBuscado.FECHAHORA_ADJUNTO = Convert.ToDateTime(reader[4].ToString());


                        LaListaDeDuevelta.Add(ElAdjuntoBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeDuevelta;
        }
        public List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial> Obtener_Archivo(int Id)
        {

            List<Models.AdjuntosComercial> LaListaDeObservaciones = new List<Models.AdjuntosComercial>();
            try
            {
                String queryString = "SELECT  CASE WHEN ADJUNTO LIKE 'image/png%' THEN SUBSTRING(ADJUNTO,11,LEN(ADJUNTO)) " +
                                       " WHEN ADJUNTO LIKE 'image/jpeg%' THEN SUBSTRING(ADJUNTO,12,LEN(ADJUNTO))" +
                                       " WHEN ADJUNTO LIKE 'application/pdf%' THEN SUBSTRING(ADJUNTO,17,LEN(ADJUNTO))" +
                                       " WHEN ADJUNTO LIKE 'audio/mpeg%' THEN SUBSTRING(ADJUNTO,12,LEN(ADJUNTO))" +
                                       " WHEN ADJUNTO LIKE '%application/vnd.openxmlformats-officedocument.wordprocessingml.document,%' THEN SUBSTRING(ADJUNTO,73,LEN(ADJUNTO)) " +
                                       " WHEN ADJUNTO LIKE '%spreadsheetml.sheet%' THEN SUBSTRING(ADJUNTO,20,LEN(ADJUNTO))" +
                                       " WHEN ADJUNTO LIKE '%application/msword%' THEN SUBSTRING(ADJUNTO,19,LEN(ADJUNTO))" +
                                       " WHEN ADJUNTO LIKE '%application/vnd.ms-excel%' THEN SUBSTRING(ADJUNTO,25,LEN(ADJUNTO))" +
                                       " WHEN ADJUNTO LIKE 'text/plain%' THEN SUBSTRING(ADJUNTO,12,LEN(ADJUNTO))" +
                                       " WHEN ADJUNTO LIKE 'image/webp%' THEN SUBSTRING(ADJUNTO,12,LEN(ADJUNTO)) " +
                                       " END AS CORREGIDO, NOMBRE," +
                                       " CASE WHEN ADJUNTO LIKE 'image/png%' THEN '.png'" +
                                       " WHEN ADJUNTO LIKE 'image/jpeg%' THEN '.jpeg'" +
                                       " WHEN ADJUNTO LIKE 'application/pdf%' THEN '.pdf'" +
                                       " WHEN ADJUNTO LIKE 'audio/mpeg%' THEN '.mp3'" +
                                       " WHEN ADJUNTO LIKE '%wordprocessingml.document%' THEN '.docx'" +
                                       " WHEN ADJUNTO LIKE '%spreadsheetml.sheet%' THEN '.xlsx'" +
                                       " WHEN ADJUNTO LIKE '%application/msword%' THEN '.doc'" +
                                       " WHEN ADJUNTO LIKE '%application/vnd.ms-excel%' THEN '.xls' " +
                                       " WHEN ADJUNTO LIKE 'text/plain%' THEN '.txt'" +
                                       " WHEN ADJUNTO LIKE 'image/webp%' THEN '.webp'" +
                                       " END AS EXTENSION" +
                                       " FROM ADJUNTOS_COMERCIAL " +
                                       " WHERE ID = " + Id + "";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.AdjuntosComercial Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntosComercial();

                        Observacion.Adjunto = reader[0].ToString();
                        Observacion.Nombre = reader[1].ToString();
                        Observacion.Extension = reader[2].ToString();

                        LaListaDeObservaciones.Add(Observacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeObservaciones;
        }
        public List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial> ObtenerSolicitudAdjuntos(int consecutivo)
        {
            List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial> LaListaDeConsecutivos = new List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial>();

            try
            {
                String queryString = " SELECT TOP 1 A.NUMERO_SOLICITUD " +
                                     " FROM  ADJUNTOS_COMERCIAL A" +
                                     " WHERE A.NUMERO_SOLICITUD = '" + consecutivo + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.AdjuntosComercial ElAdjunto = new ProyectoMesaDeServicioV2.Models.AdjuntosComercial();

                        ElAdjunto.NumSolicitud= reader[0].ToString();



                        LaListaDeConsecutivos.Add(ElAdjunto);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeConsecutivos;

        }

        public List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial> ObtenerListaAdjuntosComercial(int Cons)
        {

            List<Models.AdjuntosComercial> LaListaDeObservaciones = new List<Models.AdjuntosComercial>();
            try
            {
                String queryString = "SELECT OBSERVACION,TIPO,EXTENSION, AC.NOMBRE, AC.FECHA_HORA,NUMERO_SOLICITUD,ADJUNTO,AC.ID, " +
                                     "U.NOMBRE + ' ' + U.APELLIDOS AS USUARIO FROM ADJUNTOS_COMERCIAL AC " +
                                     " JOIN USUARIOS U ON AC.ID_USUARIO = U.ID WHERE NUMERO_SOLICITUD= " + Cons;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.AdjuntosComercial Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntosComercial();
                        Observacion.Observacion = reader[0].ToString();
                        Observacion.Tipo = Convert.ToInt32(reader[1].ToString());
                        Observacion.Extension = reader[2].ToString().ToUpper();
                        Observacion.Nombre = reader[3].ToString().ToUpper();
                        Observacion.FECHAHORA_ADJUNTO = Convert.ToDateTime(reader[4].ToString());
                        Observacion.NumSolicitud = reader[5].ToString().ToUpper();
                        Observacion.Adjunto = reader[6].ToString();
                        Observacion.Id = Convert.ToInt32(reader[7].ToString());
                        Observacion.NombreUsuario = reader[8].ToString().ToUpper();



                        LaListaDeObservaciones.Add(Observacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeObservaciones;
        }

        public int ObtenerSolicitudxTiquete(int IdTiquete, int TipoSolicitud)
        {
            int NumSolicitud = 0;

            try
            {
                String queryString = "SELECT FK_SOLICITUD FROM SOLICITUDES_GENERAL WHERE FK_NUMERO_TIQUETE = " +  IdTiquete + " AND TIPO_SOLICITUD = " + TipoSolicitud;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {                       
                        NumSolicitud = int.Parse(reader[0].ToString());

                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return NumSolicitud;

        }

        public List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial> ObtenerSolicitudAdjuntosxTiquete(int consecutivo)
        {
            List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial> LaListaDeConsecutivos = new List<ProyectoMesaDeServicioV2.Models.AdjuntosComercial>();

            try
            {
                String queryString = " SELECT TOP 1 O.FK_ID_TIQUETE FROM ADJUNTOS_OBSERVACIONES A JOIN OBSERVACIONES O ON A.FK_ID_OBSERVACION = O.ID " +
                                     "AND O.FK_ID_TIQUETE = (SELECT FK_NUMERO_TIQUETE FROM  SOLICITUDES_GENERAL WHERE FK_SOLICITUD = " + consecutivo + ")";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.AdjuntosComercial ElAdjunto = new ProyectoMesaDeServicioV2.Models.AdjuntosComercial();

                        ElAdjunto.NumSolicitud = reader[0].ToString();



                        LaListaDeConsecutivos.Add(ElAdjunto);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeConsecutivos;

        }
    }
}
