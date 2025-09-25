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
   public class GestorDeEstadisticas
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

        public List<Models.Tiquete> ObtenerListaDeTiempoTranscurridoAlRegistro(String FechaDeInicio, String FechaDeFinal)
        {
            List<Models.Tiquete> ListaDeTiquetes = new List<Models.Tiquete>();
            try
            {
                String queryString = "SELECT ID, NOMBRE_EMPRESA, FECHA_REGISTRO, FECHA_INGRESO_A_MESA FROM TIQUETE WHERE " +
                    "FECHA_REGISTRO >= '"+FechaDeInicio+"' and FECHA_REGISTRO < dateadd(day, 1, '"+FechaDeFinal+"') order by ID;";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[2].ToString());
                        ElTiqueteBuscado.FechaDeLlegadaAMesa = DateTime.Parse(reader[3].ToString());
                        ListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeTiquetes;
        }

        public List<Models.Tiquete> ObtenerTiquetesPorCliente(String FechaDeInicio, String FechaFinal) {
            List<Models.Tiquete> ListaDeTiquetes = new List<Models.Tiquete>();
            try
            {
                String queryString = "select TOP 10 NOMBRE_EMPRESA, COUNT(*) FROM TIQUETE WHERE " +
                    "FECHA_REGISTRO >= '"+FechaDeInicio+"' and FECHA_REGISTRO<dateadd(day, 1, '"+FechaFinal+"')"+
                            " group by NOMBRE_EMPRESA ORDER BY 2 DESC; ";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
                        ElTiqueteBuscado.NombreDeEmpresa = reader[0].ToString();
                        ElTiqueteBuscado.Id = int.Parse(reader[1].ToString());
                        ListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeTiquetes;


        }

        public List<Models.Tiquete> ObtenerTiquetesPorTipoDePeticion(String FechaDeInicio, String FechaFinal)
        {
            List<Models.Tiquete> ListaDeTiquetes = new List<Models.Tiquete>();
            try
            {
                String queryString = "select TOP 10 TIPO_PETICION, COUNT(*) FROM TIQUETE WHERE " +
                    "FECHA_REGISTRO >= '" + FechaDeInicio + "' and FECHA_REGISTRO<dateadd(day, 1, '" + FechaFinal + "')" +
                            " group by TIPO_PETICION ORDER BY 2 DESC; ";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
                        ElTiqueteBuscado.NombreDeEmpresa = reader[0].ToString();
                        ElTiqueteBuscado.Id = int.Parse(reader[1].ToString());
                        ListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeTiquetes;
        }

      
        public List<Models.Tiquete> ObtenerTiquetesPorTipoDeServicio(String FechaDeInicio, String FechaFinal)
        {
            List<Models.Tiquete> ListaDeTiquetes = new List<Models.Tiquete>();
            try
            {
                String queryString = "select TOP 10 TIPO_SERVICIO, COUNT(*) FROM TIQUETE WHERE " +
                    "FECHA_REGISTRO >= '" + FechaDeInicio + "' and FECHA_REGISTRO<dateadd(day, 1, '" + FechaFinal + "')" +
                            " group by TIPO_SERVICIO ORDER BY 2 DESC; ";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
                        ElTiqueteBuscado.NombreDeEmpresa = reader[0].ToString();
                        ElTiqueteBuscado.Id = int.Parse(reader[1].ToString());
                        ListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeTiquetes;


        }
    }
}
