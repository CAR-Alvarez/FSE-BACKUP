using ProyectoMesaDeServicioV2.Models;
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
    public class GestorDeTecnicoTiquete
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
        public String AgregarUsuarioATiquete(int IdTiquete, int IdTecnico)
        {
            String retorno = "";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO TECNICO_TIQUETE ([PAPEL_EN_EQUIPO],[FECHA_HORA],[FK_ID_TECNICO],[FK_ID_TIQUETE],[PRIORIDAD_TIQUETE],[ESTADO],[FK_NUMERO_SUB_TIQUETE],[FK_ID_USUARIO])SELECT TOP 1 [PAPEL_EN_EQUIPO],GETDATE()AS[FECHA_HORA]," + IdTecnico + "," + IdTiquete + ",[PRIORIDAD_TIQUETE],1,[FK_NUMERO_SUB_TIQUETE],[FK_ID_USUARIO] FROM [TECNICO_TIQUETE] WHERE FK_ID_TIQUETE=22341;INSERT INTO AGENDA_TECNICO([ID_TECNICO],[NUMERO_TIQUETE],[FECHA_INICIO],[FECHA_FINAL],[ESTADO]) SELECT TOP 1 " + IdTecnico + "," + IdTiquete + ",GETDATE()AS[FECHA_INICIO],DATEADD(WEEK,1,FECHA_INICIO)[FECHA_FINAL],1 AS[ESTADO] FROM [AGENDA_TECNICO] WHERE NUMERO_TIQUETE=" + IdTiquete;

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
        //Metodo que va a obtener el ID del tecnico según el usuario
        public void ObtenerIdTecnico(Models.TecnicoTiquete LaAsignacion)
        {
            try
            {

                String queryString = "SELECT ISNULL(ID,0) AS ID_TECNICO FROM TECNICO WHERE FK_ID_USUARIO = " + LaAsignacion.IdUsuario;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        LaAsignacion.IdTecnico = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

        }
        public void AsignarTecnico(Models.TecnicoTiquete LaAsignacion)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO TECNICO_TIQUETE (PAPEL_EN_EQUIPO,FECHA_HORA,FK_ID_TECNICO,FK_ID_TIQUETE,PRIORIDAD_TIQUETE,ESTADO,FK_NUMERO_SUB_TIQUETE,FK_ID_USUARIO) VALUES(?,?,?,?,?,?,?,?)";

            OleDbParameter Papel = new OleDbParameter("PAPEL_EN_EQUIPO", DbType.String);
            OleDbParameter FechaDeRegistro = new OleDbParameter("FECHA_HORA", DbType.DateTime);
            OleDbParameter IdTecnico = new OleDbParameter("FK_ID_TECNICO", DbType.Int32);
            OleDbParameter IdTiquete = new OleDbParameter("FK_ID_TIQUETE", DbType.Int32);
            OleDbParameter PrioridadDelTiquete = new OleDbParameter("PRIORIDAD_TIQUETE", DbType.Int32);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);
            OleDbParameter SubTiquete = new OleDbParameter("FK_NUMERO_SUB_TIQUETE", DbType.Int32);
            OleDbParameter IdUsuario = new OleDbParameter("FK_ID_USUARIO", DbType.Int32);


            Papel.Value = LaAsignacion.PapelEnElEquipo;
            FechaDeRegistro.Value = LaAsignacion.FechaDeRegistro;
            IdTecnico.Value = LaAsignacion.IdTecnico;
            IdTiquete.Value = LaAsignacion.IdTiquete;
            PrioridadDelTiquete.Value = LaAsignacion.PrioridadDelTiquete;
            Estado.Value = LaAsignacion.Estado;
            SubTiquete.Value = LaAsignacion.IdSubTiquete;
            IdUsuario.Value = LaAsignacion.IdUsuario;

            cmd.Parameters.Add(Papel);
            cmd.Parameters.Add(FechaDeRegistro);
            cmd.Parameters.Add(IdTecnico);
            cmd.Parameters.Add(IdTiquete);
            cmd.Parameters.Add(PrioridadDelTiquete);
            cmd.Parameters.Add(Estado);
            cmd.Parameters.Add(SubTiquete);
            cmd.Parameters.Add(IdUsuario);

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
        public int ObtenerCantidadDeTecnicosEnUnaAsignacionGeneral(int NumeroDeTiquete)
        {
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = new List<Models.TecnicoTiquete>();
            try
            {

                String queryString = "SELECT ID" +
                                     " FROM TECNICO_TIQUETE WHERE FK_ID_TIQUETE ='" + NumeroDeTiquete + "' AND ESTADO NOT IN (4,5,6,9)";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
                        LaAsignacion.Id = int.Parse(reader[0].ToString());
                        LaListaDeAsignaciones.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAsignaciones.Count;

        }

        public int ObtenerCantidadDeTecnicosEnUnaAsignacionEdus(int NumeroDeTiquete)
        {
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = new List<Models.TecnicoTiquete>();
            try
            {

                String queryString = "SELECT ID" +
                                     " FROM TECNICO_TIQUETE WHERE FK_ID_TIQUETE ='" + NumeroDeTiquete + "' AND ESTADO NOT IN (4,5,9)";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
                        LaAsignacion.Id = int.Parse(reader[0].ToString());
                        LaListaDeAsignaciones.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAsignaciones.Count;

        }
        public Boolean ValidarLiderazgoDeTecnico(int IdTecnico, int IdTiquete)
        {
            Boolean Condicion = false;
            try
            {

                String queryString = "SELECT ID FROM TECNICO_TIQUETE WHERE FK_ID_TIQUETE ='" + IdTiquete + "' AND FK_ID_TECNICO ='" + IdTecnico + "'" +
                    " AND (PAPEL_EN_EQUIPO = 'Lider' OR ((SELECT COUNT(*) FROM TECNICO_TIQUETE WHERE FK_ID_TIQUETE ='" + IdTiquete + "' AND ESTADO = 6 AND PAPEL_EN_EQUIPO = 'Lider') > 0))";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Condicion = true;
                    }
                    else
                    {
                        Condicion = false;
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }


            return Condicion;
        }
        public int ObtenerTecnicoLider(int IdTiquete)
        {
            int IdTecnicoBuscado = 0;
            try
            {

                String queryString = "SELECT FK_ID_TECNICO FROM TECNICO_TIQUETE WHERE FK_ID_TIQUETE ='" + IdTiquete + "' AND PAPEL_EN_EQUIPO='Lider'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    IdTecnicoBuscado = int.Parse(reader[0].ToString());

                }
                conexion.Close();

            }
            catch (Exception e)
            {
                e.Message.ToString();
            }


            return IdTecnicoBuscado;
        }
        public int ObtenerTecnicoLiderCerrado(int IdTiquete)
        {
            int IdTecnicoBuscado = 0;
            try
            {

                String queryString = "SELECT FK_ID_TECNICO FROM TECNICO_TIQUETE WHERE FK_ID_TIQUETE ='" + IdTiquete + "' AND PAPEL_EN_EQUIPO='Lider' AND ESTADO ='6'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    IdTecnicoBuscado = int.Parse(reader[0].ToString());

                }
                conexion.Close();

            }
            catch (Exception e)
            {
                e.Message.ToString();
            }


            return IdTecnicoBuscado;
        }
        public List<Models.TecnicoTiquete> VerAsignaciones(int IdTiquete)
        {
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = new List<Models.TecnicoTiquete>();
            try
            {

                String queryString = "SELECT ID, PAPEL_EN_EQUIPO, FECHA_HORA, FK_ID_TECNICO" +
                                     ", FK_ID_TIQUETE, ESTADO FROM TECNICO_TIQUETE WHERE FK_ID_TIQUETE ='" + IdTiquete + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
                        LaAsignacion.Id = int.Parse(reader[0].ToString());
                        LaAsignacion.PapelEnElEquipo = reader[1].ToString().ToUpper();
                        LaAsignacion.FechaDeRegistro = DateTime.Parse(reader[2].ToString());
                        LaAsignacion.IdTecnico = int.Parse(reader[3].ToString());
                        LaAsignacion.IdTiquete = int.Parse(reader[4].ToString());
                        LaAsignacion.Estado = int.Parse(reader[5].ToString());
                        LaListaDeAsignaciones.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAsignaciones;

        }
        public List<Models.TecnicoTiquete> VerAsignacionesApi(int IdTiquete)
        {
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = new List<Models.TecnicoTiquete>();
            try
            {

                String queryString = "SELECT ID, PAPEL_EN_EQUIPO, FECHA_HORA, FK_ID_TECNICO" +
                                     ", FK_ID_TIQUETE, ESTADO FROM TECNICO_TIQUETE WHERE FK_ID_TIQUETE ='" + IdTiquete + "' ";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
                        LaAsignacion.Id = int.Parse(reader[0].ToString());
                        LaAsignacion.PapelEnElEquipo = reader[1].ToString().ToUpper();
                        LaAsignacion.FechaDeRegistro = DateTime.Parse(reader[2].ToString());
                        LaAsignacion.IdTecnico = int.Parse(reader[3].ToString());
                        LaAsignacion.IdTiquete = int.Parse(reader[4].ToString());
                        LaAsignacion.Estado = int.Parse(reader[5].ToString());
                        LaListaDeAsignaciones.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAsignaciones;

        }
        public void CambioDeEstado(Models.TecnicoTiquete LaAsignacion)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE TECNICO_TIQUETE SET ESTADO = ? WHERE FK_ID_TIQUETE='" + LaAsignacion.IdTiquete + "'";

            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.String);

            Estado.Value = LaAsignacion.Estado;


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
        public void CambioDeEstadoDesasignar(Models.TecnicoTiquete LaAsignacion)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE TECNICO_TIQUETE SET ESTADO = ? WHERE ID='" + LaAsignacion.Id + "'";

            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.String);

            Estado.Value = LaAsignacion.Estado;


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
        public List<Models.TecnicoTiquete> ObtenerTiquetesEnEstadoAsignadoAPI(int IdTecnico)
        {
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = new List<Models.TecnicoTiquete>();
            try
            {

                String queryString = "SELECT FK_ID_TIQUETE, PRIORIDAD_TIQUETE FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO =" + IdTecnico + " AND (ESTADO = '1' OR ESTADO = '10')ORDER BY FK_ID_TIQUETE DESC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
                        LaAsignacion.IdTiquete = int.Parse(reader[0].ToString());
                        LaAsignacion.PrioridadDelTiquete = int.Parse(reader[1].ToString());
                        LaListaDeAsignaciones.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAsignaciones;

        }
        public List<Models.TecnicoTiquete> ObtenerTiquetesEnEstadoAsignadoAPI(int IdTecnico, int IdTiquete)
        {
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = new List<Models.TecnicoTiquete>();
            try
            {

                String queryString = "SELECT FK_ID_TIQUETE, PRIORIDAD_TIQUETE FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO =" + IdTecnico + " AND FK_ID_TIQUETE =" + IdTiquete + " ORDER BY FK_ID_TIQUETE DESC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
                        LaAsignacion.IdTiquete = int.Parse(reader[0].ToString());
                        LaAsignacion.PrioridadDelTiquete = int.Parse(reader[1].ToString());
                        LaListaDeAsignaciones.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAsignaciones;

        }
        public List<Models.TecnicoTiquete> ObtenerAsignacionesEnEstadoAsignadoAPI()
        {
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = new List<Models.TecnicoTiquete>();
            try
            {

                String queryString = "SELECT FK_ID_TIQUETE, FK_ID_TECNICO FROM TECNICO_TIQUETE WHERE (ESTADO = '1' OR ESTADO = '2' OR ESTADO = '3');";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
                        LaAsignacion.IdTiquete = int.Parse(reader[0].ToString());
                        LaAsignacion.IdTecnico = int.Parse(reader[1].ToString());
                        LaListaDeAsignaciones.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAsignaciones;

        }
        public Models.TecnicoTiquete ObtenerAsignacion(int IdTecnico, int IdTiquete)
        {
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            try
            {

                String queryString = "SELECT ID,FECHA_HORA, ESTADO, PRIORIDAD_TIQUETE FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO ='" + IdTecnico + "' AND FK_ID_TIQUETE='" + IdTiquete + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {


                        LaAsignacion.Id = int.Parse(reader[0].ToString());
                        LaAsignacion.FechaDeRegistro = DateTime.Parse(reader[1].ToString());
                        LaAsignacion.Estado = int.Parse(reader[2].ToString());
                        LaAsignacion.PrioridadDelTiquete = int.Parse(reader[3].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaAsignacion;

        }
        public List<Models.TecnicoTiquete> ObtenerTiquetesEnProcesoAPI(int IdTecnico)
        {
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = new List<Models.TecnicoTiquete>();
            try
            {

                String queryString = "SELECT FK_ID_TIQUETE, PRIORIDAD_TIQUETE FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO =" + IdTecnico + " AND ESTADO = '2' ORDER BY FK_ID_TIQUETE DESC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
                        LaAsignacion.IdTiquete = int.Parse(reader[0].ToString());
                        LaAsignacion.PrioridadDelTiquete = int.Parse(reader[1].ToString());

                        LaListaDeAsignaciones.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAsignaciones;

        }

        public List<Models.TecnicoTiquete> ObtenerTiquetesEnPausaAPI(int IdTecnico)
        {
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = new List<Models.TecnicoTiquete>();
            try
            {

                String queryString = "SELECT FK_ID_TIQUETE, PRIORIDAD_TIQUETE FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO =" + IdTecnico + " AND ESTADO = '12' ORDER BY FK_ID_TIQUETE DESC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
                        LaAsignacion.IdTiquete = int.Parse(reader[0].ToString());
                        LaAsignacion.PrioridadDelTiquete = int.Parse(reader[1].ToString());

                        LaListaDeAsignaciones.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAsignaciones;

        }

        public List<Models.TecnicoTiquete> ObtenerTiquetesEnTrasladoAPI(int IdTecnico)
        {
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = new List<Models.TecnicoTiquete>();
            try
            {

                String queryString = "SELECT FK_ID_TIQUETE, PRIORIDAD_TIQUETE FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO =" + IdTecnico + " AND ESTADO = '11' ORDER BY FK_ID_TIQUETE DESC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
                        LaAsignacion.IdTiquete = int.Parse(reader[0].ToString());
                        LaAsignacion.PrioridadDelTiquete = int.Parse(reader[1].ToString());

                        LaListaDeAsignaciones.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAsignaciones;

        }
        public void CambiarEstadoAPI(Models.TecnicoTiquete LaAsignacion)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE TECNICO_TIQUETE SET ESTADO = ?  WHERE FK_ID_TIQUETE='" + LaAsignacion.IdTiquete + "' AND FK_ID_TECNICO='" + LaAsignacion.IdTecnico + "'";
            //  cmd.CommandText = "UPDATE TECNICO_TIQUETE SET ESTADO = ?  WHERE FK_ID_TIQUETE='" + LaAsignacion.IdTiquete + "'";

            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

            Estado.Value = LaAsignacion.Estado;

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

        public List<Models.TecnicoTiquete> ObtenerTiquetesEstadoAPI(Models.TecnicoTiquete LaAsignacion)
        {
            List<Models.TecnicoTiquete> LaListaDeTiquetes = new List<Models.TecnicoTiquete>();

            try
            {
                //String queryString = "SELECT ID FROM TECNICO_TIQUETE WHERE ESTADO NOT IN (4,5,6,9) AND FK_ID_TIQUETE='" + LaAsignacion.IdTiquete + "'";
                //conexion.Open();
                //OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                //OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                //while (reader.Read())
                //{
                //    if (reader[0] != null)
                //    {
                //        Models.TecnicoTiquete ElTiqueteBuscado = new Models.TecnicoTiquete();

                //        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                //        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                //    }
                //}
                //conexion.Close();
                SqlConnection _conn = new SqlConnection(CadenaSQL);
                _conn.Open();

                SqlCommand _cmd = new SqlCommand();
                _cmd.Connection = _conn;
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "PA_ObtenerAsignacionesPendientes";
                _cmd.Parameters.AddWithValue("@IdTiquete", LaAsignacion.IdTiquete);
                SqlDataReader DsReader = _cmd.ExecuteReader();

                while (DsReader.Read())
                {
                    Models.TecnicoTiquete ElTiqueteBuscado = new Models.TecnicoTiquete();

                          ElTiqueteBuscado.Id = int.Parse(DsReader[0].ToString());
                          LaListaDeTiquetes.Add(ElTiqueteBuscado);
                }
                _conn.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }

        public Models.Tecnico ObtenerInfoTecnico(int IdTecnico)
        {
            Models.Tecnico Tecnico = new Models.Tecnico();

            try
            {
                //String queryString = "SELECT ID FROM TECNICO_TIQUETE WHERE ESTADO NOT IN (4,5,6,9) AND FK_ID_TIQUETE='" + LaAsignacion.IdTiquete + "'";
                //conexion.Open();
                //OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                //OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                //while (reader.Read())
                //{
                //    if (reader[0] != null)
                //    {
                //        Models.TecnicoTiquete ElTiqueteBuscado = new Models.TecnicoTiquete();

                //        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                //        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                //    }
                //}
                //conexion.Close();
                SqlConnection _conn = new SqlConnection(CadenaSQL);
                _conn.Open();

                SqlCommand _cmd = new SqlCommand();
                _cmd.Connection = _conn;
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "PA_ObtenerInformacionTecnico";
                _cmd.Parameters.AddWithValue("@IdTecnico", IdTecnico);
                SqlDataReader DsReader = _cmd.ExecuteReader();

                while (DsReader.Read())
                {

                    Tecnico.Nombre = DsReader[0].ToString();
                    Tecnico.Apellidos = DsReader[1].ToString();
                    Tecnico.Cedula = DsReader[2].ToString();
                }
                _conn.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Tecnico;

        }

        public Models.Estados ObtenerEstadosTiquete(Models.TecnicoTiquete LaAsignacion)
        {
            //Models.Estados LaListaDeEstados = new List<Models.Estados>();

            Models.Estados ElEstado = new Models.Estados();
            try
            {
                String queryString = "SELECT t.ESTADO, e.NOMBRE FROM TECNICO_TIQUETE t JOIN ESTADOS e ON  t.ESTADO = e.VALOR WHERE FK_ID_TIQUETE= '" +
                    LaAsignacion.IdTiquete + "' AND FK_ID_TECNICO = " + LaAsignacion.IdTecnico + " AND e.OBJETO = 'AsignacionDeTecnico'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ElEstado.Valor = int.Parse(reader[0].ToString());
                        ElEstado.Nombre = reader[1].ToString();
                        //LaListaDeEstados.Add(ElEstado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return ElEstado;

        }
        public List<Models.Estados> ObtenerCantidadEstadosTiquete(Models.TecnicoTiquete LaAsignacion)
        {
            List<Models.Estados> LaListaDeEstados = new List<Models.Estados>();


            //try
            //{
                /*  String queryString = "SELECT VALOR,NOMBRE,(SELECT COUNT(*) FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO = " + LaAsignacion.IdTecnico +
                      "AND Estado=A.VALOR)AS CANTIDAD FROM ESTADOS A WHERE OBJETO = 'AsignacionDeTecnico' ORDER BY VALOR;";*/

                //    String queryString = "SELECT VALOR, NOMBRE, " +
                //                          "(SELECT COUNT(*) FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO = " + LaAsignacion.IdTecnico + " AND Estado = A.VALOR)AS CANTIDAD, " +
                //                          "(SELECT COUNT(*)AS CUMPLE_SLA FROM " +
                //                          "(SELECT FECHA_REGISTRO, FECHA_ESTIMADA, TIEMPO_ESTIMADO, CASE WHEN FECHA_ESTIMADA >= GETDATE() THEN 1 ELSE 0 END AS CUMPLE_SLA " +
                //                          "FROM TIQUETE WHERE ID IN(SELECT DISTINCT(FK_ID_TIQUETE) " +
                //                          "FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO = " + LaAsignacion.IdTecnico + " AND Estado = A.VALOR)) TABLA WHERE CUMPLE_SLA = 1) AS CUMPLE_SLA, " +
                //                          "(SELECT COUNT(*)AS CUMPLE_SLA FROM " +
                //                          "(SELECT FECHA_REGISTRO, FECHA_ESTIMADA, TIEMPO_ESTIMADO, CASE WHEN FECHA_ESTIMADA >= GETDATE() THEN 1 ELSE 0 END AS CUMPLE_SLA " +
                //                          "FROM TIQUETE WHERE ID IN(SELECT DISTINCT(FK_ID_TIQUETE) " +
                //                          "FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO = " + LaAsignacion.IdTecnico + " AND Estado = A.VALOR))TABLA WHERE CUMPLE_SLA = 0) AS NO_CUMPLE_SLA " +
                //                          "FROM ESTADOS A WHERE OBJETO = 'AsignacionDeTecnico' ORDER BY VALOR";

                //    conexion.Open();
                //    OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                //    OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                //    while (reader.Read())
                //    {
                //        if (reader[0] != null)
                //        {
                //            Models.Estados ElEstado = new Models.Estados();
                //            ElEstado.Valor = int.Parse(reader[0].ToString());
                //            ElEstado.Nombre = reader[1].ToString();
                //            ElEstado.Cantidad = int.Parse(reader[2].ToString());
                //            ElEstado.Cumple_SLA = int.Parse(reader[3].ToString());
                //            ElEstado.No_Cumple_SLA = int.Parse(reader[4].ToString());
                //            LaListaDeEstados.Add(ElEstado);
                //        }
                //    }
                //    conexion.Close();
                //}
                //catch (Exception e)
                //{
                //    e.Message.ToString();
                //}


                try
                {
                    SqlConnection _conn = new SqlConnection(CadenaSQL);
                    _conn.Open();

                    SqlCommand _cmd = new SqlCommand();
                    _cmd.Connection = _conn;
                    _cmd.CommandType = CommandType.StoredProcedure;
                    _cmd.CommandText = "PA_ObtenerDetalleEstadoTiquete";
                    _cmd.Parameters.AddWithValue("@IdTecnico", LaAsignacion.IdTecnico);
                    SqlDataReader DsReader = _cmd.ExecuteReader();

                    while (DsReader.Read())
                    {
                        Models.Estados ElEstado = new Models.Estados();
                        ElEstado.Valor = int.Parse(DsReader[0].ToString());
                        ElEstado.Nombre = DsReader[1].ToString();
                        ElEstado.Cantidad = int.Parse(DsReader[2].ToString());
                        ElEstado.Cumple_SLA = int.Parse(DsReader[3].ToString());
                        ElEstado.No_Cumple_SLA = int.Parse(DsReader[4].ToString());
                        LaListaDeEstados.Add(ElEstado);
                    }
                    _conn.Close();
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(ex.Message);
                }
                return LaListaDeEstados;

        }
        public List<Models.Estados> ObtenerCantidadEstadosTiqueteFSE(Models.TecnicoTiquete LaAsignacion)
        {
            List<Models.Estados> LaListaDeEstados = new List<Models.Estados>();


            try
            {
                /*  String queryString = "SELECT VALOR,NOMBRE,(SELECT COUNT(*) FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO = " + LaAsignacion.IdTecnico +
                      "AND Estado=A.VALOR)AS CANTIDAD FROM ESTADOS A WHERE OBJETO = 'AsignacionDeTecnico' ORDER BY VALOR;";*/

                String queryString = "SELECT VALOR, NOMBRE,";
                queryString += "(SELECT COUNT(*) FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO = " + LaAsignacion.IdTecnico + " AND Estado = A.VALOR)AS CANTIDAD,";
                queryString += "(SELECT COUNT(*)AS CUMPLE_SLA FROM";
                queryString += "  (SELECT FECHA_REGISTRO, FECHA_LIMITE, TIEMPO_ESTIMADO,";
                queryString += "  CASE WHEN FECHA_LIMITE >= GETDATE() THEN";
                queryString += "  1";
                queryString += "  ELSE";
                queryString += "  0 END";
                queryString += "  AS CUMPLE_SLA";
                queryString += "  FROM TIQUETE";
                queryString += " WHERE ID IN(SELECT DISTINCT(FK_ID_TIQUETE) FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO = " + LaAsignacion.IdTecnico + " AND Estado = A.VALOR))TABLA WHERE CUMPLE_SLA = 1)AS CUMPLE_SLA,";
                queryString += "      (SELECT COUNT(*)AS CUMPLE_SLA FROM";
                queryString += "      (SELECT FECHA_REGISTRO, FECHA_LIMITE, TIEMPO_ESTIMADO,";
                queryString += "      CASE WHEN FECHA_LIMITE >= GETDATE() THEN";
                queryString += "      1";
                queryString += "     ELSE";
                queryString += "    0 END";
                queryString += "    AS CUMPLE_SLA";
                queryString += "    FROM TIQUETE";
                queryString += "    WHERE ID IN(SELECT DISTINCT(FK_ID_TIQUETE) FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO = " + LaAsignacion.IdTecnico + " AND Estado = A.VALOR))TABLA WHERE CUMPLE_SLA = 0)AS NO_CUMPLE_SLA";
                queryString += "    FROM ESTADOS A WHERE OBJETO = 'AsignacionDeTecnico' ORDER BY VALOR";


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Estados ElEstado = new Models.Estados();
                        ElEstado.Valor = int.Parse(reader[0].ToString());
                        ElEstado.Nombre = reader[1].ToString();
                        ElEstado.Cantidad = int.Parse(reader[2].ToString());
                        ElEstado.Cumple_SLA = int.Parse(reader[3].ToString());
                        ElEstado.No_Cumple_SLA = int.Parse(reader[4].ToString());
                        LaListaDeEstados.Add(ElEstado);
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
        public void CambiarEstadoAsignacion(Models.TecnicoTiquete LaAsignacion)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE TECNICO_TIQUETE SET PRIORIDAD_TIQUETE =?, FECHA_HORA=?, ESTADO = ?  WHERE ID='" + LaAsignacion.Id + "'";

            OleDbParameter Prioridad = new OleDbParameter("PRIORIDAD_TIQUETE", DbType.Int64);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_HORA", DbType.DateTime);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);


            Prioridad.Value = LaAsignacion.PrioridadDelTiquete;
            FechaRegistro.Value = LaAsignacion.FechaDeRegistro;
            Estado.Value = LaAsignacion.Estado;


            cmd.Parameters.Add(Prioridad);
            cmd.Parameters.Add(FechaRegistro);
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
        public void ActualizarAsignacion(Models.TecnicoTiquete LaAsignacion)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE TECNICO_TIQUETE SET PAPEL_EN_EQUIPO= ?, PRIORIDAD_TIQUETE =?, FECHA_HORA=?, ESTADO = ?  WHERE ID='" + LaAsignacion.Id + "'";

            OleDbParameter PapelEnElEquipo = new OleDbParameter("PAPEL_EN_EQUIPO", DbType.String);
            OleDbParameter Prioridad = new OleDbParameter("PRIORIDAD_TIQUETE", DbType.Int64);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_HORA", DbType.DateTime);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);

            PapelEnElEquipo.Value = LaAsignacion.PapelEnElEquipo;
            Prioridad.Value = LaAsignacion.PrioridadDelTiquete;
            FechaRegistro.Value = LaAsignacion.FechaDeRegistro;
            Estado.Value = LaAsignacion.Estado;

            cmd.Parameters.Add(PapelEnElEquipo);
            cmd.Parameters.Add(Prioridad);
            cmd.Parameters.Add(FechaRegistro);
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
        public int ObtenerTiqueteEnAtencionAPI(int IdTecnico)
        {
            Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
            int IdTiquete = 0;
            try
            {

                String queryString = "SELECT FK_ID_TIQUETE, PRIORIDAD_TIQUETE FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO ='" + IdTecnico + "' AND ESTADO = '3';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {


                        IdTiquete = int.Parse(reader[0].ToString());
                        LaAsignacion.PrioridadDelTiquete = int.Parse(reader[1].ToString());

                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return IdTiquete;

        }
        public int ObtenerEstadoAsignacionAPI(int IdTiquete, int IdTecnico)
        {
            int estado = 0;
            try
            {

                String queryString = "EXECUTE OBTENER_ASIGNACION_CANCELADA ?,?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                var idTiquete = new OleDbParameter("@FK_ID_TIQUETE", OleDbType.Integer) { Value = IdTiquete };
                var idTecnico = new OleDbParameter("@FK_ID_TECNICO", OleDbType.Integer) { Value = IdTecnico };

                ConexionABaseDeDatos.Parameters.Add(idTecnico);
                ConexionABaseDeDatos.Parameters.Add(idTiquete);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    estado = int.Parse(reader[0].ToString());

                }
                conexion.Close();

            }
            catch (Exception e)
            {
                e.Message.ToString();
            }


            return estado;
        }
        public Boolean ValidarTiqueteEnAsignacion(int IdTecnico)
        {
            Boolean Condicion = false;
            try
            {
                String queryString = "SELECT FK_ID_TIQUETE, PRIORIDAD_TIQUETE FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO ='" + IdTecnico + "' AND ESTADO = '3';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Condicion = true;
                    }
                    else
                    {
                        Condicion = false;
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Condicion;
        }

        public List<Models.TecnicoTiquete> ObtenerTodosLosTiquetesDiferidosTecnicoApi(int IdTecnico)
        {
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = new List<Models.TecnicoTiquete>();
            try
            {

                String queryString = "SELECT TECNICO_TIQUETE.FK_ID_TIQUETE, TECNICO_TIQUETE.PRIORIDAD_TIQUETE" +
                                                     "   FROM TIQUETE INNER JOIN TECNICO_TIQUETE" +
                                                     "   ON TIQUETE.ID = TECNICO_TIQUETE.FK_ID_TIQUETE" +
                                                     "   INNER JOIN TECNICO" +
                                                     "   ON TECNICO_TIQUETE.FK_ID_TECNICO = TECNICO.ID" +
                                                     "   INNER JOIN ESTADOS" +
                                                     "   ON TIQUETE.ESTADO = ESTADOS.VALOR" +
                                                     "   WHERE (TIQUETE.ESTADO = 22)" +
                                                     "   AND (TECNICO_TIQUETE.FK_ID_TECNICO ='" + IdTecnico + "')";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
                        LaAsignacion.IdTiquete = int.Parse(reader[0].ToString());
                        LaAsignacion.PrioridadDelTiquete = int.Parse(reader[1].ToString());
                        LaListaDeAsignaciones.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAsignaciones;

        }

        public List<Models.TecnicoTiquete> ObtenerTodosLosTiquetesEsperaPartesApi(int IdTecnico)
        {
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = new List<Models.TecnicoTiquete>();
            try
            {

                String queryString = "SELECT DISTINCT(TECNICO_TIQUETE.FK_ID_TIQUETE), TECNICO_TIQUETE.PRIORIDAD_TIQUETE" +
                                                     "   FROM TIQUETE INNER JOIN TECNICO_TIQUETE" +
                                                     "   ON TIQUETE.ID = TECNICO_TIQUETE.FK_ID_TIQUETE" +
                                                     "   INNER JOIN TECNICO" +
                                                     "   ON TECNICO_TIQUETE.FK_ID_TECNICO = TECNICO.ID" +
                                                     "   INNER JOIN ESTADOS" +
                                                     "   ON TIQUETE.ESTADO = ESTADOS.VALOR" +
                                                     "   WHERE (TIQUETE.ESTADO = 7)" +
                                                     "   AND (TECNICO_TIQUETE.FK_ID_TECNICO ='" + IdTecnico + "')";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
                        LaAsignacion.IdTiquete = int.Parse(reader[0].ToString());
                        LaAsignacion.PrioridadDelTiquete = int.Parse(reader[1].ToString());
                        LaListaDeAsignaciones.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAsignaciones;

        }

        public List<Models.TecnicoTiquete> ObtenerTecnicosPorTiquete(int IdTiquete)
        {
            List<Models.TecnicoTiquete> LaListaDeTecnicos = new List<Models.TecnicoTiquete>();
            try
            {

                String queryString = "SELECT FK_ID_TECNICO " +
                                     "   FROM TECNICO_TIQUETE " +
                                     "   WHERE FK_ID_TIQUETE = '" + IdTiquete + "'";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
                        LaAsignacion.IdTecnico = int.Parse(reader[0].ToString());
                        LaListaDeTecnicos.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeTecnicos;
        }

        ////////ASIGNACIONES WEB
        ////////////////////////////////////////////////////////////////////////////////////////
        public List<Models.Tiquete> ListaDeAsignacionesWeb(int IdUsuario)
        {
            List<Models.Tiquete> LaListaDeAsignaciones = new List<Models.Tiquete>();
            try
            {

                String queryString = "SELECT TECNICO_TIQUETE.ID,TIQUETE.ID,SUB_TIQUETES.CONSECUTIVO, TIQUETE.NOMBRE_EMPRESA," +
                "SUB_TIQUETES.DETALLE,SUB_TIQUETES.FECHA_REGISTRO, SUB_TIQUETES.FECHA_LIMITE FROM TECNICO_TIQUETE " +
                "INNER JOIN TIQUETE ON TIQUETE.ID = TECNICO_TIQUETE.FK_ID_TIQUETE " +
                "INNER JOIN SUB_TIQUETES ON TECNICO_TIQUETE.FK_ID_TIQUETE = SUB_TIQUETES.ID_TIQUETE " +
                "AND TECNICO_TIQUETE.FK_NUMERO_SUB_TIQUETE = SUB_TIQUETES.CONSECUTIVO " +
                "WHERE TECNICO_TIQUETE.FK_ID_USUARIO = '" + IdUsuario + "' AND TECNICO_TIQUETE.ESTADO = 1;";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.Tiquete LaAsignacion = new Models.Tiquete();
                        LaAsignacion.Id = int.Parse(reader[0].ToString());
                        LaAsignacion.Consecutivo = int.Parse(reader[1].ToString());
                        //Para no crear un objeto solamente por una variable, el estado representa el consecutivo del subtiquete
                        LaAsignacion.Estado = int.Parse(reader[2].ToString());
                        LaAsignacion.NombreDeEmpresa = reader[3].ToString();
                        LaAsignacion.Detalle = reader[4].ToString();
                        LaAsignacion.FechaRegistro = DateTime.Parse(reader[5].ToString());
                        LaAsignacion.FechaEstimada = DateTime.Parse(reader[6].ToString());
                        LaListaDeAsignaciones.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeAsignaciones;
        }


        public List<Models.Tiquete> ListaDeAsignacionesWebTerminadas(int IdUsuario, String FechaInicio, String FechaFinal)
        {
            List<Models.Tiquete> LaListaDeAsignaciones = new List<Models.Tiquete>();
            try
            {

                String queryString = "SELECT TECNICO_TIQUETE.ID,TIQUETE.ID,SUB_TIQUETES.CONSECUTIVO, TIQUETE.NOMBRE_EMPRESA," +
                "SUB_TIQUETES.DETALLE,SUB_TIQUETES.FECHA_REGISTRO, SUB_TIQUETES.FECHA_TERMINADO, SUB_TIQUETES.DETALLE_TERMINADO FROM TECNICO_TIQUETE " +
                "INNER JOIN TIQUETE ON TIQUETE.ID = TECNICO_TIQUETE.FK_ID_TIQUETE " +
                "INNER JOIN SUB_TIQUETES ON TECNICO_TIQUETE.FK_ID_TIQUETE = SUB_TIQUETES.ID_TIQUETE " +
                "AND TECNICO_TIQUETE.FK_NUMERO_SUB_TIQUETE = SUB_TIQUETES.CONSECUTIVO " +
                "WHERE TECNICO_TIQUETE.FK_ID_USUARIO = '" + IdUsuario + "' AND TECNICO_TIQUETE.ESTADO = 6" +
                " AND SUB_TIQUETES.FECHA_REGISTRO >= '" + FechaInicio + "' and SUB_TIQUETES.FECHA_REGISTRO < dateadd(day, 1, '" + FechaFinal + "');";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.Tiquete LaAsignacion = new Models.Tiquete();
                        LaAsignacion.Id = int.Parse(reader[0].ToString());
                        LaAsignacion.Consecutivo = int.Parse(reader[1].ToString());
                        //Para no crear un objeto solamente por una variable, el estado representa el consecutivo del subtiquete
                        LaAsignacion.Estado = int.Parse(reader[2].ToString());
                        LaAsignacion.NombreDeEmpresa = reader[3].ToString();
                        LaAsignacion.Detalle = reader[4].ToString();
                        LaAsignacion.FechaRegistro = DateTime.Parse(reader[5].ToString());
                        LaAsignacion.FechaCierre = DateTime.Parse(reader[6].ToString());
                        LaAsignacion.DetalleCierre = reader[7].ToString();
                        LaListaDeAsignaciones.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeAsignaciones;
        }

        public List<Models.Historial.HistoricoVista> ObtenerHistorialDeTiquete(int NumeroTiquete)
        {
            List<Models.Historial.HistoricoVista> LaListaDelHistorial = new List<Models.Historial.HistoricoVista>();

            try
            {
                String queryString = "SELECT * FROM V_TIQUETE_HISTORICO WHERE CASO = " + NumeroTiquete + " ORDER BY FECHA_REGISTRO ASC;";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.Historial.HistoricoVista ElHistorial = new Models.Historial.HistoricoVista();
                        ElHistorial.ID = int.Parse(reader[0].ToString());
                        ElHistorial.FechaRegistro = DateTime.Parse(reader[1].ToString());
                        ElHistorial.NombreDeUsuario = reader[2].ToString();
                        ElHistorial.IdObjeto = int.Parse(reader[3].ToString());
                        ElHistorial.ValorAnterior = reader[4].ToString();
                        ElHistorial.ValorActual = reader[5].ToString();
                        ElHistorial.Valor = double.Parse(reader[6].ToString());
                        LaListaDelHistorial.Add(ElHistorial);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDelHistorial;

        }

        public List<Models.TecnicoTiquete> ObtenerTieneTerminadoTiquete(int IdTiquete)
        {
            List<Models.TecnicoTiquete> LaListaDeTiquetes = new List<Models.TecnicoTiquete>();

            try
            {
                String queryString = "SELECT ID FROM TECNICO_TIQUETE WHERE ESTADO IN (6) AND FK_ID_TIQUETE= " + IdTiquete;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.TecnicoTiquete ElTiqueteBuscado = new Models.TecnicoTiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }

        public Boolean ObtenerCondicionTecnico(int IdTiquete, int IdTecnico)
        {
            Boolean Condicion = false;
            int estado = 0;
            try
            {

                String queryString = "SELECT ESTADO FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO = " + IdTecnico + " AND FK_ID_TIQUETE= " + IdTiquete;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        estado = int.Parse(reader[0].ToString());
                        if (estado == 3 || estado == 4 || estado == 5 || estado == 6 || estado == 9 || estado == 11)
                        {
                            Condicion = false;
                        }
                        else
                        {
                            Condicion = true;
                        }
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Condicion;

        }

        public void DesasignarTiquete(int IdTiquete)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE TECNICO_TIQUETE SET ESTADO = 5 WHERE FK_ID_TIQUETE= " + IdTiquete + " AND ESTADO NOT IN (6,9)";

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

        public void ObtenerIdUsuario(Models.TecnicoTiquete LaAsignacion)
        {
            try
            {

                String queryString = "SELECT ISNULL(FK_ID_USUARIO,0) AS ID_USUARIO FROM TECNICO WHERE ID = " + LaAsignacion.IdTecnico;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        LaAsignacion.IdUsuario = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

        }

        public String Obtener_Tecnico(int IdTiquete)
        {

            Models.Tecnico Tecnico = new Models.Tecnico();
            try
            {

                String queryString = "select STUFF(" +
                                       " (SELECT CAST(',' AS varchar(MAX)) + T.NOMBRE + ' ' + T.APELLIDOS" +
                                       " FROM TECNICO_TIQUETE TT" +
                                       " JOIN TECNICO T ON TT.FK_ID_TECNICO = T.ID" +
                                       "  WHERE FK_ID_TIQUETE = '" + IdTiquete + "'" +
                                       " ORDER BY T.NOMBRE, T.APELLIDOS" +
                                       " FOR XML PATH('')" +
                                       " ), 1, 1, '') as CadenaCodigos";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {


                        Tecnico.Nombre = reader[0].ToString();

                    }


                }
                conexion.Close();

            }
            catch (Exception e)
            {
                e.Message.ToString();
            }


            return Tecnico.Nombre;
        }


        public Models.TecnicoTiquete ObtenerTecnicoTiquete(int IdTiquete)
        {
            Models.TecnicoTiquete LaListaDeAsignaciones = new Models.TecnicoTiquete();
            try
            {

                String queryString = "select FK_ID_TECNICO from TECNICO_TIQUETE where FK_ID_TIQUETE=" + IdTiquete + "";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
                        LaAsignacion.IdTecnico = int.Parse(reader[0].ToString());


                        LaListaDeAsignaciones = LaAsignacion;
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAsignaciones;

        }
        public List<Models.TecnicoTiquete> VerAsignaciones_Terminadas(int IdTiquete)
        {
            List<Models.TecnicoTiquete> LaListaDeAsignaciones = new List<Models.TecnicoTiquete>();
            try
            {

                String queryString = "SELECT ID,FK_ID_TECNICO,FK_ID_TIQUETE,ESTADO FROM TECNICO_TIQUETE WHERE" +
                                    " FK_ID_TIQUETE = " + IdTiquete + " AND ESTADO NOT IN(4,5,6,9)";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.TecnicoTiquete LaAsignacion = new Models.TecnicoTiquete();
                        LaAsignacion.Id = int.Parse(reader[0].ToString());
                        LaAsignacion.IdTecnico = int.Parse(reader[1].ToString());
                        LaAsignacion.IdTiquete = int.Parse(reader[2].ToString());
                        LaAsignacion.Estado = int.Parse(reader[3].ToString());
                        LaListaDeAsignaciones.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAsignaciones;

        }

        public int ObtenerEstadoTecnicoAsignacion(int IdTiquete, int IdTecnico)
        {
            int Estado = 0;
            try
            {

                String queryString = "SELECT ESTADO FROM TECNICO_TIQUETE WHERE FK_ID_TIQUETE = " + IdTiquete + " AND FK_ID_TECNICO = " + IdTecnico;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Estado = int.Parse(reader[0].ToString());

                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Estado;

        }

        public String ObtenerEstadosDeAsignacion(int IdTiquete)
        {
            String Estados = "";
            try
            {

                String queryString = "SELECT STUFF((SELECT CAST(',' AS varchar(MAX)) + E.NOMBRE FROM TECNICO_TIQUETE TT " +
                                     "JOIN TECNICO T ON TT.FK_ID_TECNICO = T.ID JOIN ESTADOS E ON TT.ESTADO = E.VALOR AND E.OBJETO = 'AsignacionDeTecnico' " +
                                     "WHERE FK_ID_TIQUETE = " + IdTiquete + " ORDER BY T.NOMBRE, T.APELLIDOS FOR XML PATH('')), 1, 1, '') as CadenaEstados";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Estados = reader[0].ToString();

                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Estados;

        }
    }
}
