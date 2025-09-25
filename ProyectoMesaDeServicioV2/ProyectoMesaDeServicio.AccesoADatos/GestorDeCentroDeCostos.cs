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
    public class GestorDeCentroDeCostos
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

        public List<ProyectoMesaDeServicioV2.Models.CentroDeCostos> ObtenerCentroDeCostos()
        {
            List<ProyectoMesaDeServicioV2.Models.CentroDeCostos> LaListaDeCC = new List<ProyectoMesaDeServicioV2.Models.CentroDeCostos>();

            try
            {
                String queryString = "SELECT ID,NOMBRE,CENTRO_DE_COSTOS,ESTADO FROM COLAS WHERE ESTADO = 1;";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.CentroDeCostos CentroCostos = new ProyectoMesaDeServicioV2.Models.CentroDeCostos();

                        CentroCostos.ID = int.Parse(reader[0].ToString());
                        CentroCostos.Nombre = reader[1].ToString().ToUpper();
                        CentroCostos.CentroCostos = reader[2].ToString().ToUpper();
                        CentroCostos.Estado = int.Parse(reader[3].ToString());

                        LaListaDeCC.Add(CentroCostos);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeCC;
        }

        public String AgregarCentroCostos(ProyectoMesaDeServicioV2.Models.CentroDeCostos ElNuevoCC)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO[dbo].[COLAS] " +
                              " ([NOMBRE]" +
                              " ,[CENTRO_DE_COSTOS]" +
                              " ,[ESTADO])" +
                            " VALUES(?,?,?)";

            OleDbParameter Nombre = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter Centro_Costos = new OleDbParameter("CENTRO_DE_COSTOS", DbType.String);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);


            Nombre.Value = ElNuevoCC.Nombre;
            Centro_Costos.Value = ElNuevoCC.CentroCostos;
            Estado.Value = ElNuevoCC.Estado;

            cmd.Parameters.Add(Nombre);
            cmd.Parameters.Add(Centro_Costos);
            cmd.Parameters.Add(Estado);

            try
            {
                cmd.ExecuteNonQuery();
                return "Se ha agregado con éxito.";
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

        public Models.CentroDeCostos ObtenerCentroCostoPorID(int ID)
        {

            Models.CentroDeCostos CentroCostos = new Models.CentroDeCostos();
            try
            {
                String queryString = "SELECT ID,NOMBRE,CENTRO_DE_COSTOS,ESTADO FROM COLAS WHERE ID= "+ID+";";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                       
                        CentroCostos.ID = int.Parse(reader[0].ToString());
                        CentroCostos.Nombre = reader[1].ToString().ToUpper();
                        CentroCostos.CentroCostos = reader[2].ToString().ToUpper();
                        CentroCostos.Estado = int.Parse(reader[3].ToString());

                       
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return CentroCostos;
        }

        public String ActualizarCentroDeCostos(Models.CentroDeCostos ElCentroCostos)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE COLAS SET NOMBRE = ?" +
                              "  ,CENTRO_DE_COSTOS = ?" +
                              "  ,ESTADO = ?" +
                              "  WHERE ID='" + ElCentroCostos.ID + "'";

            OleDbParameter Nombre = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter CentroCostos = new OleDbParameter("CENTRO_DE_COSTOS", DbType.String);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.String);



            Nombre.Value = ElCentroCostos.Nombre;
            CentroCostos.Value = ElCentroCostos.CentroCostos;
            Estado.Value = ElCentroCostos.Estado;

            cmd.Parameters.Add(Nombre);
            cmd.Parameters.Add(CentroCostos);
            cmd.Parameters.Add(Estado);

            try
            {
                cmd.ExecuteNonQuery();
                return "Se ha actualizado con éxito.";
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

        public String InactivarCentroCostos(ProyectoMesaDeServicioV2.Models.CentroDeCostos ElCentroCostos)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE COLAS SET ESTADO = ? WHERE ID='" + ElCentroCostos.ID + "'";

            OleDbParameter Estado= new OleDbParameter("ESTADO", DbType.Int32);

            Estado.Value = ElCentroCostos.Estado;


            cmd.Parameters.Add(Estado);

            try
            {
                cmd.ExecuteNonQuery();
                return "Se ha actualizado con éxito.";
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

    }
}
