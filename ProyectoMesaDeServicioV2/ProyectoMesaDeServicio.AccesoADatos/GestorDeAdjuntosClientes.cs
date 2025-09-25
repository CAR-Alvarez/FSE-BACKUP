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
    public class GestorDeAdjuntosClientes
    {
        static String Cadena = ConfigurationManager.ConnectionStrings["InventariosEquiposConection"].ConnectionString;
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
        public String AgregarAdjunto(String ObservacionCliente, int Tipo, String Nombre, String Extension, String Adjunto, String Siga, int IdUsuario)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO [ADJUNTOS_CLIENTES] (OBSERVACION,TIPO,NOMBRE,EXTENSION,FECHA_HORA,ADJUNTO,SIGA,ID_USUARIO)  OUTPUT Inserted.ID as RETORNO  VALUES(?,?,?,?,GETDATE(),?,?,?)";

            OleDbParameter Observacion = new OleDbParameter("OBSERVACION", DbType.Int32);
            OleDbParameter tipo = new OleDbParameter("TIPO", DbType.Int32);
            OleDbParameter nombre = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter extension = new OleDbParameter("EXTENSION", DbType.String);
            OleDbParameter Archivo = new OleDbParameter("ADJUNTO", DbType.String);
            OleDbParameter siga = new OleDbParameter("SIGA", DbType.String);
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
            siga.Value = Siga;
            id_usuario.Value = IdUsuario;


            cmd.Parameters.Add(Observacion);
            cmd.Parameters.Add(tipo);
            cmd.Parameters.Add(nombre);
            cmd.Parameters.Add(extension);
            cmd.Parameters.Add(Archivo);
            cmd.Parameters.Add(siga);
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
        //
        //BUSQUEDA DE EQUIPOS EN EL INVENTARIO SICOI
        public List<Models.AdjuntosCliente> BuscarAdjuntosCliente(String Siga)
        {
            List<Models.AdjuntosCliente> LaListaDeDuevelta = new List<Models.AdjuntosCliente>();
            try
            {


                String queryString = "SELECT [ID],[SIGA],[OBSERVACION],[NOMBRE],[FECHA_HORA] FROM ADJUNTOS_CLIENTES WHERE SIGA='" + Siga + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();


                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.AdjuntosCliente ElAdjuntoBuscado = new Models.AdjuntosCliente();
                        ElAdjuntoBuscado.Id = Convert.ToInt32(reader[0].ToString());
                        ElAdjuntoBuscado.Siga = reader[1].ToString().ToUpper();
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

        public List<ProyectoMesaDeServicioV2.Models.AdjuntosCliente> ObtenerArchivo(int id)
        {

            List<Models.AdjuntosCliente> LaListaDeObservaciones = new List<Models.AdjuntosCliente>();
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
                                       " FROM ADJUNTOS_CLIENTES  " +
                                       " WHERE ID = " + id + "";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.AdjuntosCliente Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntosCliente();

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
        public List<Models.AdjuntosCliente> BuscarExisteSiga(String Siga)
        {
            List<Models.AdjuntosCliente> LaListaDeDuevelta = new List<Models.AdjuntosCliente>();
            try
            {


                String queryString = "SELECT top 1 [SIGA] FROM ADJUNTOS_CLIENTES WHERE SIGA='" + Siga + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();


                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.AdjuntosCliente ElAdjuntoBuscado = new Models.AdjuntosCliente();

                        ElAdjuntoBuscado.Siga = reader[0].ToString().ToUpper();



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
    }
}
