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
    public class GestorDeAdjuntos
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

        public List<ProyectoMesaDeServicioV2.Models.AdjuntosDelTiquete> ObtenerAdjuntosPorTiquete(int IdTiquete)
        {
            List<Models.AdjuntosDelTiquete> LaListaDeAdjuntos = new List<Models.AdjuntosDelTiquete>();
            try
            {
                String queryString = "SELECT ID,ID_TIQUETE,RUTA,USUARIO,FECHA_DE_REGISTRO,ESTADO FROM ADJUNTOS WHERE ID_TIQUETE='" + IdTiquete + "' AND ESTADO = 1;";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.AdjuntosDelTiquete ElAdjunto = new Models.AdjuntosDelTiquete();

                        ElAdjunto.Id = int.Parse(reader[0].ToString());
                        ElAdjunto.NumeroDeTiquete = int.Parse(reader[1].ToString());
                        ElAdjunto.Ruta = reader[2].ToString();
                        ElAdjunto.Usuario = reader[3].ToString();
                        ElAdjunto.FechaDeResgistro = DateTime.Parse(reader[4].ToString());
                        ElAdjunto.Estado = int.Parse(reader[5].ToString());
                        LaListaDeAdjuntos.Add(ElAdjunto);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            finally
            {
                CerrarBaseDeDatos();
            }

            return LaListaDeAdjuntos;
        }

        public ProyectoMesaDeServicioV2.Models.AdjuntosDelTiquete ObtenerAdjuntosPorRuta(String Ruta)
        {
            ProyectoMesaDeServicioV2.Models.AdjuntosDelTiquete ElAdjunto = new Models.AdjuntosDelTiquete();
            try
            {
                String queryString = "SELECT ID,ID_TIQUETE,RUTA,USUARIO,FECHA_DE_REGISTRO,ESTADO FROM ADJUNTOS WHERE RUTA='" + Ruta + "' AND ESTADO = 1;";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElAdjunto.Id = int.Parse(reader[0].ToString());
                        ElAdjunto.NumeroDeTiquete = int.Parse(reader[1].ToString());
                        ElAdjunto.Ruta = reader[2].ToString();
                        ElAdjunto.Usuario = reader[3].ToString();
                        ElAdjunto.FechaDeResgistro = DateTime.Parse(reader[4].ToString());
                        ElAdjunto.Estado = int.Parse(reader[5].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            finally
            {
                CerrarBaseDeDatos();
            }
            return ElAdjunto;
        }


        public void Agregar(ProyectoMesaDeServicioV2.Models.AdjuntosDelTiquete ElNuevoAdjunto)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO ADJUNTOS(ID_TIQUETE,RUTA,USUARIO,FECHA_DE_REGISTRO,ESTADO) VALUES (?,?,?,?,?)";

            OleDbParameter NumeroDeTiquete = new OleDbParameter("NUMERO_TIQUETE", DbType.Int64);
            OleDbParameter Ruta = new OleDbParameter("RUTA", DbType.String);
            OleDbParameter Usuario = new OleDbParameter("USUARIO", DbType.String);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_DE_REGISTRO", DbType.DateTime);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);

            NumeroDeTiquete.Value = ElNuevoAdjunto.NumeroDeTiquete;
            Ruta.Value = ElNuevoAdjunto.Ruta;
            Usuario.Value = ElNuevoAdjunto.Usuario;
            FechaRegistro.Value = ElNuevoAdjunto.FechaDeResgistro;
            Estado.Value = ElNuevoAdjunto.Estado;

            cmd.Parameters.Add(NumeroDeTiquete);
            cmd.Parameters.Add(Ruta);
            cmd.Parameters.Add(Usuario);
            cmd.Parameters.Add(FechaRegistro);
            cmd.Parameters.Add(Estado);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception errorMens)
            {
                errorMens.Message.ToString();
            }
            finally
            {
                cmd.Connection.Close();
            }
        }

        public void CambiarEstado(Models.AdjuntosDelTiquete ElAdjunto)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE ADJUNTOS SET ESTADO = ?  WHERE ID='" + ElAdjunto.Id + "'";

            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

            Estado.Value = ElAdjunto.Estado;

            cmd.Parameters.Add(Estado);


            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception errorMens)
            {
                errorMens.ToString();
            }
            finally
            {
                cmd.Connection.Close();
            }

        }

        public int ObtenerCantidadAdjuntos(int IdObservacion)
        {
            int TotalAdjuntos = 0 ;
            try
            {
                String queryString = "SELECT COUNT(*) FROM ADJUNTOS_OBSERVACIONES WHERE FK_ID_OBSERVACION = " + IdObservacion;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        TotalAdjuntos = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            finally
            {
                CerrarBaseDeDatos();
            }
            return TotalAdjuntos;
        }

    }
}
