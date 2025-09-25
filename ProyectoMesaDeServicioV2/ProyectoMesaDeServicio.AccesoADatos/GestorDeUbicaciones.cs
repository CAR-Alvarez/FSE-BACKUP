using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoMesaDeServicioV2.LogicaDeNegocios;

namespace ProyectoMesaDeServicioV2.AccesoADatos
{
    public class GestorDeUbicaciones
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

        public String AgregarUbicacionAPI(List<ProyectoMesaDeServicioV2.Models.Ubicacion> LasNuevasUbicaciones)
        {
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            try
            {
 
                foreach (var item in LasNuevasUbicaciones)
                {
                    cmd.CommandText = "INSERT INTO UBICACIONES(ID_ANDROID,LATITUD,LONGITUD,ID_TIQUETE,ID_TECNICO,FECHA_REGISTRO) VALUES ('"+item.IdAndroid+"','"+item.Latitud+"','"+item.Longitud+"','"+item.IdTiquete
                        +"','"+item.IdTecnico+"','"+item.FechaRegistro+"');";
                    cmd.ExecuteNonQuery();
                }
                return "Se ha registrado con éxito!";
            }
            catch (Exception Error) {
                return "Ha ocurrido un error. El error es: " + Error.Message.ToString();
            }
            finally {
                cmd.Connection.Close();
            }
           
        }

        public Models.Ubicacion ObtenerUbicacionPorDispositivo(string idDispositivo)
        {
            Models.Ubicacion LaUbicacionBuscada = new Models.Ubicacion();
            try
            {
                String queryString = "SELECT LATITUD" +
                                     " , LONGITUD" +
                                 " FROM UBICACIONES" +
                                 " WHERE ID = (SELECT MAX(ID) from UBICACIONES WHERE ID_DISPOSITIVO = '" + idDispositivo + "')";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        LaUbicacionBuscada.Latitud = reader[0].ToString();
                        LaUbicacionBuscada.Longitud = reader[1].ToString();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaUbicacionBuscada;
        }
        public List<Models.Ubicacion> ObtenerUbicacionPorTiquete(int NumeroDeTiquete)
        {
            List<Models.Ubicacion> LasUbicaciones = new List<Models.Ubicacion>();
            try
            {
                String queryString = "SELECT LATITUD" +
                                     " ,LONGITUD, ID_TECNICO" +
                                 " FROM UBICACIONES" +
                                 " WHERE ID_TIQUETE = '" + NumeroDeTiquete + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.Ubicacion LaUbicacionBuscada = new Models.Ubicacion();
                        LaUbicacionBuscada.Latitud = reader[0].ToString();
                        LaUbicacionBuscada.Longitud = reader[1].ToString();
                        LaUbicacionBuscada.IdTecnico = int.Parse(reader[2].ToString());
                        LasUbicaciones.Add(LaUbicacionBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LasUbicaciones;
        }
        public List<Models.Ubicacion> ObtenerListaDeUbicacionPorDispositivo(string idDispositivo)
        {
            List<Models.Ubicacion> LaListaDeUbicaciones = new List<Models.Ubicacion>();
            try
            {
                String queryString = "select LATITUD,LONGITUD" +
                                       " from UBICACIONES" +
                                       " where ID_DISPOSITIVO='" + idDispositivo + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Ubicacion LaUbicacion = new Models.Ubicacion();

                        LaUbicacion.Latitud = reader[0].ToString();
                        LaUbicacion.Longitud = reader[1].ToString();

                        LaListaDeUbicaciones.Add(LaUbicacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeUbicaciones;
        }

        public List<Models.Ubicacion> ObtenerListaDeDispositivos()
        {
            List<Models.Ubicacion> LaListaDeDisposiciones = new List<Models.Ubicacion>();
            try
            {
                String queryString = " SELECT distinct ID_DISPOSITIVO " +
                                    " FROM UBICACIONES";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Ubicacion ElDispositivo = new Models.Ubicacion();

                        ElDispositivo.IdDispositivo = reader[0].ToString();

                        LaListaDeDisposiciones.Add(ElDispositivo);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeDisposiciones;
        }
    }
}
