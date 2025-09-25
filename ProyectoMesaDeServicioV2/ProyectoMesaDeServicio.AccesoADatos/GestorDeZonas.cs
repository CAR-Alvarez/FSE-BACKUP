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
   public class GestorDeZonas
    {
        static String Cadena = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        static String CadenaInventario = ConfigurationManager.ConnectionStrings["InventariosEquiposConection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);
        public OleDbConnection conexion_inventario = new OleDbConnection(CadenaInventario);
        public IDbConnection Datos_conexion_Inventario = new OleDbConnection(CadenaInventario);
        public List<Models.Zonas.LugarDeAtencion> ObtenerLugarDeAtencionSegunEdificio(int TipoDeEdificio) 
        {
            List<Models.Zonas.LugarDeAtencion> LaListaDeLugares = new List<Models.Zonas.LugarDeAtencion>();
            String dbName = Datos_conexion_Inventario.Database;

            try
            {

                String queryString = "";

                if ( TipoDeEdificio == 1)
                {
                    queryString = "SELECT ID, UPPER(NOMBRE) + ' - ' + CONVERT(VARCHAR,LINEA_CONECTIVIDAD) FROM " + dbName + ".DBO.EDIFICIOS WHERE ID_PROYECTO = 10 AND ESTADO = 1;";
                }
                else 
                {
                    //queryString = "SELECT ID, LUGAR + ' - ' + CONVERT(VARCHAR,LINEA_CONECTIVIDAD) FROM LUGAR_DE_ATENCION WHERE TIPO_DE_EDIFICIO = '" + TipoDeEdificio + "';";
                    queryString = "SELECT ID, UPPER(NOMBRE) + ' - ' + CONVERT(VARCHAR,LINEA_CONECTIVIDAD) FROM " + dbName + ".DBO.EDIFICIOS WHERE ID_PROYECTO = 11 AND ESTADO = 1;";
                }
                
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Zonas.LugarDeAtencion LugarDeAtencion = new Models.Zonas.LugarDeAtencion();
                        LugarDeAtencion.Id = int.Parse(reader[0].ToString());
                        LugarDeAtencion.SitioDeAtencion = reader[1].ToString().ToUpper();
                        LaListaDeLugares.Add(LugarDeAtencion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeLugares;
        }
        public List<Models.Zonas.LugarDeAtencion> ObtenerZonaPorLugarDeAtencion(int IdLugarDeAtencion)
        {
            List<Models.Zonas.LugarDeAtencion> LaListaDeLugares = new List<Models.Zonas.LugarDeAtencion>();

            try
            {
                String queryString = "SELECT ID FROM ZONAS WHERE ID_LUGAR_DE_ATENCION = '" + IdLugarDeAtencion + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Zonas.LugarDeAtencion LugarDeAtencion = new Models.Zonas.LugarDeAtencion();
                        LugarDeAtencion.Id = int.Parse(reader[0].ToString());
                        LugarDeAtencion.SitioDeAtencion = reader[1].ToString().ToUpper();

                        LaListaDeLugares.Add(LugarDeAtencion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeLugares;
        }
        public String ObtenerNombreDeUbicacionPorId(int IdLugarDeAtencion) 
        {
            Models.Zonas.LugarDeAtencion LugarDeAtencion = new Models.Zonas.LugarDeAtencion();
            String dbName = Datos_conexion_Inventario.Database;

            try
            {
                //String queryString = "SELECT ID, LUGAR, LINEA_CONECTIVIDAD FROM LUGAR_DE_ATENCION WHERE ID = '" + IdLugarDeAtencion + "';";
                String queryString = "SELECT ID, UPPER(NOMBRE),  LINEA_CONECTIVIDAD FROM " + dbName + ".DBO.EDIFICIOS WHERE ID = " + IdLugarDeAtencion + ";";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        
                        LugarDeAtencion.Id = int.Parse(reader[0].ToString());
                        LugarDeAtencion.SitioDeAtencion = reader[1].ToString().ToUpper();
                        LugarDeAtencion.Linea_Conectividad = int.Parse(reader[2].ToString().ToUpper());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LugarDeAtencion.SitioDeAtencion;
        }

        public int ObtenerLinea_ConectividadPorId(int IdLugarDeAtencion)
        {
            Models.Zonas.LugarDeAtencion LugarDeAtencion = new Models.Zonas.LugarDeAtencion();
            String dbName = Datos_conexion_Inventario.Database;

            try
            {
                //String queryString = "SELECT ID, LUGAR, LINEA_CONECTIVIDAD FROM LUGAR_DE_ATENCION WHERE ID = '" + IdLugarDeAtencion + "';";
                String queryString = "SELECT ID, UPPER(NOMBRE),  LINEA_CONECTIVIDAD FROM " + dbName + ".DBO.EDIFICIOS WHERE ID = " + IdLugarDeAtencion + ";";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        LugarDeAtencion.Id = int.Parse(reader[0].ToString());
                        LugarDeAtencion.SitioDeAtencion = reader[1].ToString().ToUpper();
                        LugarDeAtencion.Linea_Conectividad = int.Parse(reader[2].ToString().ToUpper());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LugarDeAtencion.Linea_Conectividad;
        }

        public String ObtenerLugarPorLineaConectividad(int Linea_Conectividad)
        {
            Models.Zonas.LugarDeAtencion LugarDeAtencion = new Models.Zonas.LugarDeAtencion();
            try
            {
                String queryString = "SELECT ID, LUGAR, LINEA_CONECTIVIDAD FROM LUGAR_DE_ATENCION WHERE LINEA_CONECTIVIDAD = " + Linea_Conectividad;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        LugarDeAtencion.Id = int.Parse(reader[0].ToString());
                        LugarDeAtencion.SitioDeAtencion = reader[1].ToString().ToUpper();
                        LugarDeAtencion.Linea_Conectividad = int.Parse(reader[2].ToString().ToUpper());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LugarDeAtencion.SitioDeAtencion;
        }

        public List<Models.Zonas.LugarDeAtencion> ObtenerSucursalesFSE()
        {
            List<Models.Zonas.LugarDeAtencion> LaListaDeLugares = new List<Models.Zonas.LugarDeAtencion>();
            try
            {
                String queryString = "SELECT ID, SURCURSAL AS VALOR FROM SUCURSALES WHERE FK_ID_CLIENTE = 0";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Zonas.LugarDeAtencion LugarDeAtencion = new Models.Zonas.LugarDeAtencion();
                        LugarDeAtencion.Id = int.Parse(reader[0].ToString());
                        LugarDeAtencion.SitioDeAtencion = reader[1].ToString().ToUpper();
                        LaListaDeLugares.Add(LugarDeAtencion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeLugares;
        }
    }
}
