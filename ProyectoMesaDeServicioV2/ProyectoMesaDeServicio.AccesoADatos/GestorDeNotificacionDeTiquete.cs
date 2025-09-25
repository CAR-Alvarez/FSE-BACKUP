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
   public class GestorDeNotificacionDeTiquete
    {
        static String Cadena = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);
        static String CadenaHistorial = ConfigurationManager.ConnectionStrings["HistorialConection"].ConnectionString;
        public OleDbConnection conexion_historial = new OleDbConnection(CadenaHistorial);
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


        public List<Models.NotificacionTiquete> ObtenerNotificacionesPorTiquete(int id)
        {

            List<Models.NotificacionTiquete> LaListaDeNotificaciones = new List<Models.NotificacionTiquete>();
            try
            {
                //String queryString = "SELECT ID,DETALLES_NOTIFICACION,FECHA_HORA,FK_ID_TIQUETE,NOMBRE_USUARIO,APELLIDO_USUARIO FROM NOTIFICACION_TIQUETE WHERE FK_ID_TIQUETE='" + id + "'";
                String queryString = "SELECT O.ID,O.OBSERVACION,O.FECHA_HORA,O.FK_ID_TIQUETE, T.NOMBRE + ' ' + T.APELLIDOS AS TECNICO FROM OBSERVACIONES O " +
                                     "JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID WHERE O.ESTADO=1 AND FK_ID_TIQUETE = " + id;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.NotificacionTiquete LaNotificacionBuscada = new Models.NotificacionTiquete();
                        LaNotificacionBuscada.Id = int.Parse(reader[0].ToString());
                        LaNotificacionBuscada.Detalle = reader[1].ToString().ToUpper();
                        LaNotificacionBuscada.FechaDeRegistro = DateTime.Parse(reader[2].ToString());
                        LaNotificacionBuscada.IdTiquete = int.Parse(reader[3].ToString());
                        LaNotificacionBuscada.NombreUsuario = reader[4].ToString().ToUpper();
                        LaListaDeNotificaciones.Add(LaNotificacionBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeNotificaciones;
        }

        public List<Models.NotificacionTiquete> ObtenerNotasClientePorTiquete(int id)
        {

            List<Models.NotificacionTiquete> LaListaDeNotificaciones = new List<Models.NotificacionTiquete>();
            try
            {
                String queryString = "SELECT ID,DETALLES_NOTAS,FECHA_HORA,FK_ID_TIQUETE,NOMBRE_USUARIO,APELLIDO_USUARIO FROM NOTAS_CLIENTE WHERE FK_ID_TIQUETE='" + id + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.NotificacionTiquete LaNotificacionBuscada = new Models.NotificacionTiquete();
                        LaNotificacionBuscada.Id = int.Parse(reader[0].ToString());
                        LaNotificacionBuscada.Detalle = reader[1].ToString().ToUpper();
                        LaNotificacionBuscada.FechaDeRegistro = DateTime.Parse(reader[2].ToString());
                        LaNotificacionBuscada.IdTiquete = int.Parse(reader[3].ToString());
                        LaNotificacionBuscada.NombreUsuario = reader[4].ToString().ToUpper();
                        LaNotificacionBuscada.ApellidoUsuario = reader[5].ToString().ToUpper();
                        LaListaDeNotificaciones.Add(LaNotificacionBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeNotificaciones;
        }
        public void Agregar(Models.NotificacionTiquete LaNuevaNotificacion)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO NOTIFICACION_TIQUETE (NOMBRE_USUARIO,APELLIDO_USUARIO,DETALLES_NOTIFICACION,FECHA_HORA,FK_ID_TIQUETE) VALUES (?,?,?,?,?)";

            OleDbParameter NombreUsuario = new OleDbParameter("NOMBRE_USUARIO", DbType.String);
            OleDbParameter ApellidoUsuario = new OleDbParameter("APELLIDO_USUARIO", DbType.String);
            OleDbParameter Detalle = new OleDbParameter("DETALLES_NOTIFICACION", DbType.String);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_HORA", System.Data.DbType.DateTime);
            OleDbParameter IdTiquete = new OleDbParameter("FK_ID_TIQUETE", DbType.Int64);

            NombreUsuario.Value = LaNuevaNotificacion.NombreUsuario;
            ApellidoUsuario.Value = LaNuevaNotificacion.ApellidoUsuario;
            Detalle.Value = LaNuevaNotificacion.Detalle;
            FechaRegistro.Value = LaNuevaNotificacion.FechaDeRegistro;
            IdTiquete.Value = LaNuevaNotificacion.IdTiquete;

            cmd.Parameters.Add(NombreUsuario);
            cmd.Parameters.Add(ApellidoUsuario);
            cmd.Parameters.Add(Detalle);
            cmd.Parameters.Add(FechaRegistro);
            cmd.Parameters.Add(IdTiquete);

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

        public void AgregarNotaCliente(Models.NotificacionTiquete LaNuevaNotificacion)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO NOTAS_CLIENTE (NOMBRE_USUARIO,APELLIDO_USUARIO,DETALLES_NOTAS,FECHA_HORA,FK_ID_TIQUETE) VALUES (?,?,?,?,?)";

            OleDbParameter NombreUsuario = new OleDbParameter("NOMBRE_USUARIO", DbType.String);
            OleDbParameter ApellidoUsuario = new OleDbParameter("APELLIDO_USUARIO", DbType.String);
            OleDbParameter Detalle = new OleDbParameter("DETALLES_NOTAS", DbType.String);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_HORA", System.Data.DbType.DateTime);
            OleDbParameter IdTiquete = new OleDbParameter("FK_ID_TIQUETE", DbType.Int64);

            NombreUsuario.Value = LaNuevaNotificacion.NombreUsuario;
            ApellidoUsuario.Value = LaNuevaNotificacion.ApellidoUsuario;
            Detalle.Value = LaNuevaNotificacion.Detalle;
            FechaRegistro.Value = LaNuevaNotificacion.FechaDeRegistro;
            IdTiquete.Value = LaNuevaNotificacion.IdTiquete;

            cmd.Parameters.Add(NombreUsuario);
            cmd.Parameters.Add(ApellidoUsuario);
            cmd.Parameters.Add(Detalle);
            cmd.Parameters.Add(FechaRegistro);
            cmd.Parameters.Add(IdTiquete);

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


        public int ObtenerTiqueteSinAsignar()
        {

            int Cantidad = 0;
            try
            {
                String queryString = "SELECT COUNT(*) AS CANTIDAD FROM TIQUETE WHERE ESTADO IN(1, 7, 8, 9, 21)"; //AND DATEADD(DAY,8,FECHA_REGISTRO) <= GETDATE()"
;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Cantidad = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Cantidad;
        }

        public List<Models.NotificacionTiquete> VerTodasLasNotificaciones()
        {

            List<Models.NotificacionTiquete> LaListaDeNotificaciones = new List<Models.NotificacionTiquete>();
            try
            {
                //String queryString = "SELECT ID,DETALLES_NOTIFICACION,FECHA_HORA,FK_ID_TIQUETE,NOMBRE_USUARIO,APELLIDO_USUARIO FROM NOTIFICACION_TIQUETE WHERE FK_ID_TIQUETE='" + id + "'";
                String queryString = "SELECT O.ID,O.OBSERVACION,O.FECHA_HORA,O.FK_ID_TIQUETE, T.NOMBRE + ' ' + T.APELLIDOS AS TECNICO FROM OBSERVACIONES O " +
                                     "JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID WHERE O.ESTADO=1 AND CONVERT(VARCHAR(10),O.FECHA_HORA,111) = CONVERT(VARCHAR(10), GETDATE(), 111)";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.NotificacionTiquete LaNotificacionBuscada = new Models.NotificacionTiquete();
                        LaNotificacionBuscada.Id = int.Parse(reader[0].ToString());
                        LaNotificacionBuscada.Detalle = reader[1].ToString().ToUpper();
                        LaNotificacionBuscada.FechaDe_Registro = reader[2].ToString();
                        LaNotificacionBuscada.IdTiquete = int.Parse(reader[3].ToString());
                        LaNotificacionBuscada.NombreUsuario = reader[4].ToString().ToUpper();
                        LaListaDeNotificaciones.Add(LaNotificacionBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeNotificaciones;
        }

        public int ObtenerNotas()
        {

            int Cantidad = 0;
            try
            {
                String queryString = "SELECT COUNT(*) AS CANTIDAD FROM OBSERVACIONES O" +
                    " JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID WHERE O.ESTADO=1 AND CONVERT(VARCHAR(10),O.FECHA_HORA,111) = CONVERT(VARCHAR(10), GETDATE(), 111)"
;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Cantidad = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Cantidad;
        }

      

    }
}
