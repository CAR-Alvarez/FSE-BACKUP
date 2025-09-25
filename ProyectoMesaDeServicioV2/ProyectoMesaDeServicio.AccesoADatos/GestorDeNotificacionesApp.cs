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
    public class GestorDeNotificacionesApp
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


        public String AgregarTokenAPI(ProyectoMesaDeServicioV2.Models.NotificacionApp LaNuevaNotificacion)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO NOTIFICACION_APP(TOKEN_DISPOSITIVO,FECHA_HORA, FK_ID_TECNICO) VALUES (?,?,?)";

            OleDbParameter Token = new OleDbParameter("TOKEN_DISPOSITIVO", DbType.String);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_HORA", DbType.DateTime);
            OleDbParameter IdTecnico = new OleDbParameter("FK_ID_TECNICO", DbType.Int32);

            //    Correo.Value = LaNuevaNotificacion.Correo;
            Token.Value = LaNuevaNotificacion.Token;
            FechaRegistro.Value = LaNuevaNotificacion.FechaRegistro;
            IdTecnico.Value = LaNuevaNotificacion.IdTecnico;

            //     cmd.Parameters.Add(Correo);
            cmd.Parameters.Add(Token);
            cmd.Parameters.Add(FechaRegistro);
            cmd.Parameters.Add(IdTecnico);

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

        public Models.NotificacionApp ObtenerTokensPorDispositivo(int IDTecnico)
        {
            Models.NotificacionApp ElTokenBuscado = new Models.NotificacionApp();
            try
            {
                String queryString = "SELECT TOKEN_DISPOSITIVO"+
                                     " FROM NOTIFICACION_APP WHERE FK_ID_TECNICO= '" + IDTecnico + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTokenBuscado.Token = reader[0].ToString();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElTokenBuscado;
        }

        public String ActualizaElTokenExistenteAPI(ProyectoMesaDeServicioV2.Models.NotificacionApp LaNuevaNotificacion)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "UPDATE NOTIFICACION_APP SET TOKEN_DISPOSITIVO=?, FECHA_HORA=? WHERE FK_ID_TECNICO=?";

            OleDbParameter Token = new OleDbParameter("TOKEN_DISPOSITIVO", DbType.String);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_HORA", DbType.DateTime);
            OleDbParameter idTecnico = new OleDbParameter("FK_ID_TECNICO", DbType.Int32);

            //    Correo.Value = LaNuevaNotificacion.Correo;
            Token.Value = LaNuevaNotificacion.Token;
            FechaRegistro.Value = LaNuevaNotificacion.FechaRegistro;
            idTecnico.Value = LaNuevaNotificacion.IdTecnico;

            //     cmd.Parameters.Add(Correo);
            cmd.Parameters.Add(Token);
            cmd.Parameters.Add(FechaRegistro);
            cmd.Parameters.Add(idTecnico);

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

        public Models.NotificacionApp ObtenerTokenExistenteAPI(int IDTecnico)
        {
            Models.NotificacionApp ElTecnicoBuscado = new Models.NotificacionApp();
            try
            {
                String queryString = "SELECT FK_ID_TECNICO" +
                                     " FROM NOTIFICACION_APP WHERE FK_ID_TECNICO= '" + IDTecnico + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTecnicoBuscado.IdTecnico = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElTecnicoBuscado;
        }
    }
}
