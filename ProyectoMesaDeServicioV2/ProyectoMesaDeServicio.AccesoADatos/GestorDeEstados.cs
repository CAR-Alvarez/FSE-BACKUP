using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.AccesoADatos
{
    public class GestorDeEstados
    {
        static String Cadena = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        static String CadenaSQL = ConfigurationManager.ConnectionStrings["DefaultConnection2"].ConnectionString;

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
        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosPrioridad()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                String queryString = "SELECT ID, VALOR" +
                                     ", NOMBRE" +
                                     ", OBJETO" +
                                     "  FROM ESTADOS WHERE OBJETO = 'PrioridadTiquete';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Valor = int.Parse(reader[1].ToString());
                        Estado.Nombre = reader[2].ToString().ToUpper();
                        Estado.Objeto = reader[3].ToString();
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;

        }

        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosCanal()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                String queryString = "SELECT ID, VALOR" +
                                     ", NOMBRE" +
                                     ", OBJETO" +
                                     "  FROM ESTADOS WHERE OBJETO = 'CanalRecepcionTiquete'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Valor = int.Parse(reader[1].ToString());
                        Estado.Nombre = reader[2].ToString().ToUpper();
                        Estado.Objeto = reader[3].ToString();
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;

        }

        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosTipoDeServicio()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                String queryString = "SELECT ID, VALOR" +
                                     ", NOMBRE" +
                                     ", OBJETO" +
                                     "  FROM ESTADOS WHERE OBJETO = 'TipoServicioTiquete'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Valor = int.Parse(reader[1].ToString());
                        Estado.Nombre = reader[2].ToString().ToUpper();
                        Estado.Objeto = reader[3].ToString();
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;

        }

        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosTipoDePeticion()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                String queryString = "SELECT ID, VALOR" +
                                     ", NOMBRE" +
                                     ", OBJETO" +
                                     "  FROM ESTADOS WHERE OBJETO = 'TipoPeticionTiquete'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Valor = int.Parse(reader[1].ToString());
                        Estado.Nombre = reader[2].ToString().ToUpper();
                        Estado.Objeto = reader[3].ToString();
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;

        }
        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerClientes()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                String queryString = "SELECT ID" +
                                     ", NOMBRE_EMPRESA" +
                                  
                                     "  FROM CLIENTE WHERE ESTADO = 1";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Nombre = reader[1].ToString().ToUpper();
                        
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;

        }
        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosDelTiquete()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                String queryString = "SELECT ID, VALOR" +
                                     ", NOMBRE" +
                                     ", OBJETO" +
                                     "  FROM ESTADOS WHERE OBJETO = 'Tiquete' order by VALOR";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Valor = int.Parse(reader[1].ToString());
                        Estado.Nombre = reader[2].ToString().ToUpper();
                        Estado.Objeto = reader[3].ToString();
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;

        }

        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosFiltroReporteMensual()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                SqlConnection _conn = new SqlConnection(CadenaSQL);
                _conn.Open();

                SqlCommand _cmd = new SqlCommand();
                _cmd.Connection = _conn;
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "PA_ObtenerEstadosFiltroReporteTiquete";
                SqlDataReader DsReader = _cmd.ExecuteReader();

                while (DsReader.Read())
                {
                    Models.Estados estado = new Models.Estados();
                    estado.Valor = Convert.ToInt32(DsReader["VALOR"]);
                    estado.Nombre = Convert.ToString(DsReader["NOMBRE"]);
                    estado.Objeto = Convert.ToString(DsReader["OBJETO"]);
                    estado.Id = Convert.ToInt32(DsReader["ID"]);
                    LaListaDeEstados.Add(estado);
                }
                _conn.Close();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            return LaListaDeEstados;

        }

        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosDeLaAsignacionDelTiquete()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                String queryString = "SELECT ID, VALOR" +
                                     ", NOMBRE" +
                                     ", OBJETO" +
                                     "  FROM ESTADOS WHERE OBJETO = 'AsignacionDeTecnico'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Valor = int.Parse(reader[1].ToString());
                        Estado.Nombre = reader[2].ToString().ToUpper();
                        Estado.Objeto = reader[3].ToString();
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;

        }

        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosCola()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                String queryString = "SELECT ID, VALOR" +
                                     ", NOMBRE" +
                                     ", OBJETO" +
                                     "  FROM ESTADOS WHERE OBJETO = 'Cola';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Valor = int.Parse(reader[1].ToString());
                        Estado.Nombre = reader[2].ToString().ToUpper();
                        Estado.Objeto = reader[3].ToString();
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;

        }
        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosDeLaSolicitud()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                String queryString = "SELECT ID, VALOR" +
                                     ", NOMBRE" +
                                     ", OBJETO" +
                                     "  FROM ESTADOS WHERE OBJETO = 'Solicitud'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Valor = int.Parse(reader[1].ToString());
                        Estado.Nombre = reader[2].ToString().ToUpper();
                        Estado.Objeto = reader[3].ToString();
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;

        }

        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosDelUsuario()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                String queryString = "SELECT ID, VALOR" +
                                     ", NOMBRE" +
                                     ", OBJETO" +
                                     "  FROM ESTADOS WHERE OBJETO = 'Usuario'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Valor = int.Parse(reader[1].ToString());
                        Estado.Nombre = reader[2].ToString().ToUpper();
                        Estado.Objeto = reader[3].ToString();
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;

        }
        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosGenerales()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                String queryString = "SELECT ID, VALOR" +
                                     ", NOMBRE" +
                                     ", OBJETO" +
                                     "  FROM ESTADOS WHERE OBJETO = 'General'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Valor = int.Parse(reader[1].ToString());
                        Estado.Nombre = reader[2].ToString().ToUpper();
                        Estado.Objeto = reader[3].ToString();
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;
    

        }
        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosGeneralesOrdenados(int id, String tabla)
        {

            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();
            try
            {
                String queryString = "SELECT ID, VALOR, NOMBRE, OBJETO FROM ESTADOS WHERE ID  = (SELECT ESTADO FROM  " + tabla + "  WHERE ID = " + id + ") AND OBJETO = 'General' " +
                    "UNION ALL SELECT ID, VALOR, NOMBRE, OBJETO FROM ESTADOS WHERE ID != (SELECT ESTADO FROM "+ tabla + " WHERE ID = " + id + ") AND OBJETO = 'General'";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Valor = int.Parse(reader[1].ToString());
                        Estado.Nombre = reader[2].ToString().ToUpper();
                        Estado.Objeto = reader[3].ToString();
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;

        }
        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosMotivoEnPausa()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                String queryString = "SELECT ID, VALOR, UPPER(NOMBRE) AS NOMBRE, OBJETO FROM ESTADOS WHERE OBJETO = 'RazonDeEnPausa' ORDER BY VALOR ASC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Valor = int.Parse(reader[1].ToString());
                        Estado.Nombre = reader[2].ToString().ToUpper();
                        Estado.Objeto = reader[3].ToString();
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;

        }

        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosMotivoDeCierre()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                String queryString = "SELECT ID, VALOR, NOMBRE, OBJETO FROM ESTADOS WHERE OBJETO = 'MotivoDeCierre' ORDER BY VALOR ASC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Valor = int.Parse(reader[1].ToString());
                        Estado.Nombre = reader[2].ToString().ToUpper();
                        Estado.Objeto = reader[3].ToString();
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;

        }
        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosMotivoDeCierreMesa()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                SqlConnection _conn = new SqlConnection(CadenaSQL);
                _conn.Open();

                SqlCommand _cmd = new SqlCommand();
                _cmd.Connection = _conn;
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "ObtenerEstadosCierreMesa";
                SqlDataReader reader = _cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();
                        
                        Estado.Valor = int.Parse(reader[0].ToString());
                        Estado.Nombre = reader[1].ToString().ToUpper();
                        Estado.Objeto = reader[2].ToString();
                        Estado.Id = int.Parse(reader[3].ToString());                 
                        
                        LaListaDeEstados.Add(Estado);
                    }
                }
                _conn.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;

        }

        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosCasosCCSS()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                String queryString = "SELECT ID, VALOR, NOMBRE, OBJETO FROM ESTADOS WHERE OBJETO = 'CasosCCSS' ORDER BY VALOR ASC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Valor = int.Parse(reader[1].ToString());
                        Estado.Nombre = reader[2].ToString().ToUpper();
                        Estado.Objeto = reader[3].ToString();
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;

        }

        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosTIPOSCCSS()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                String queryString = "SELECT ID, VALOR, NOMBRE, OBJETO FROM ESTADOS WHERE OBJETO = 'TIPOSCCSS' ORDER BY VALOR ASC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Valor = int.Parse(reader[1].ToString());
                        Estado.Nombre = reader[2].ToString().ToUpper();
                        Estado.Objeto = reader[3].ToString();
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;

        }
    }
}
