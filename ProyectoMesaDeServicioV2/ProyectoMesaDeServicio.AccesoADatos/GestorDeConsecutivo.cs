using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.AccesoADatos
{
    public class GestorDeConsecutivo
    {
        static String Cadena = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);

        public int ObtenerConsecutivo()
        {
            int Consecutivo = 0;
            try
            {

                String queryString = "EXECUTE CONSULTAR_CONSECUTIVO_PREVENTA";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);
                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Consecutivo = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Consecutivo;
        }
        public void DevolverConsecutivoPreventa()
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE CONSECUTIVO SET CONSECUTIVO = (SELECT MAX(NUMERO_SOLICITUD) AS CONSECUTIVO FROM SOLICITUDES_PREVENTA) WHERE (NOMBRE_TABLA = 'SOLICITUDES' AND ESTADO =1)";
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
    }
}
