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
   public class GestorDeContactenos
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

        public void Agregar(ProyectoMesaDeServicioV2.Models.Contactenos LaNuevaContactacion)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO CONTACTENOS(EMPRESA,NOMBRE,APELLIDOS,CORREO_ELECTRONICO, TELEFONO, CIUDAD, MENSAJE,FECHA_REGISTRO,ESTADO) VALUES (?,?,?,?,?,?,?,?,?)";

            OleDbParameter Empresa = new OleDbParameter("EMPRESA", DbType.String);
            OleDbParameter Nombre = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter Apellidos = new OleDbParameter("APELLIDOS", DbType.String);
            OleDbParameter CorreoElectronico = new OleDbParameter("CORREO_ELECTRONICO", DbType.String);
            OleDbParameter Tefono = new OleDbParameter("TELEFONO", DbType.String);
            OleDbParameter Ciudad = new OleDbParameter("CIUDAD", DbType.String);
            OleDbParameter Mensaje = new OleDbParameter("MENSAJE", DbType.String);
            OleDbParameter FechaDeRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

            Empresa.Value = LaNuevaContactacion.Empresa;
            Nombre.Value = LaNuevaContactacion.Nombre;
            Apellidos.Value = LaNuevaContactacion.Apellidos;
            CorreoElectronico.Value = LaNuevaContactacion.CorreoElectronico;
            Tefono.Value = LaNuevaContactacion.Telefono;
            Ciudad.Value = LaNuevaContactacion.Ciudad;
            Mensaje.Value = LaNuevaContactacion.Mensaje;
            FechaDeRegistro.Value = LaNuevaContactacion.FechaDeRegistro;
            Estado.Value = LaNuevaContactacion.Estado;

            cmd.Parameters.Add(Empresa);
            cmd.Parameters.Add(Nombre);
            cmd.Parameters.Add(Apellidos);
            cmd.Parameters.Add(CorreoElectronico);
            cmd.Parameters.Add(Tefono);
            cmd.Parameters.Add(Ciudad);
            cmd.Parameters.Add(Mensaje);
            cmd.Parameters.Add(FechaDeRegistro);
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

        public ProyectoMesaDeServicioV2.Models.Contactenos ObtenerContactenos(int Id)
        {
           ProyectoMesaDeServicioV2.Models.Contactenos Contactenos = new ProyectoMesaDeServicioV2.Models.Contactenos();

            try
            {
                String queryString = "SELECT ID,NOMBRE,APELLIDOS,CORREO_ELECTRONICO, TELEFONO, CIUDAD, MENSAJE,FECHA_REGISTRO,ESTADO, EMPRESA FROM CONTACTENOS WHERE ID = '"+Id+"';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Contactenos.Id = int.Parse(reader[0].ToString());
                        Contactenos.Nombre = reader[1].ToString().ToUpper();
                        Contactenos.Apellidos = reader[2].ToString().ToUpper();
                        Contactenos.CorreoElectronico = reader[3].ToString().ToUpper();
                        Contactenos.Telefono = reader[4].ToString().ToUpper();
                        Contactenos.Ciudad = reader[5].ToString().ToUpper();
                        Contactenos.Mensaje = reader[6].ToString().ToUpper();
                        Contactenos.FechaDeRegistro = DateTime.Parse(reader[7].ToString());
                        Contactenos.Estado = int.Parse(reader[8].ToString());
                        Contactenos.Empresa = reader[9].ToString().ToUpper();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Contactenos;

        }
        public List<ProyectoMesaDeServicioV2.Models.Contactenos> ObtenerContactenosEnRegistrado()
        {
            List<ProyectoMesaDeServicioV2.Models.Contactenos> LaListaDeContactenos = new List<ProyectoMesaDeServicioV2.Models.Contactenos>();

            try
            {
                String queryString = "SELECT ID,NOMBRE,APELLIDOS,CORREO_ELECTRONICO, TELEFONO, CIUDAD, MENSAJE,FECHA_REGISTRO,ESTADO, EMPRESA FROM CONTACTENOS WHERE ESTADO = 1;";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Contactenos Contactenos = new ProyectoMesaDeServicioV2.Models.Contactenos();

                        Contactenos.Id = int.Parse(reader[0].ToString());
                        Contactenos.Nombre = reader[1].ToString().ToUpper();
                        Contactenos.Apellidos = reader[2].ToString().ToUpper();
                        Contactenos.CorreoElectronico = reader[3].ToString().ToUpper();
                        Contactenos.Telefono = reader[4].ToString().ToUpper();
                        Contactenos.Ciudad = reader[5].ToString().ToUpper();
                        Contactenos.Mensaje = reader[6].ToString().ToUpper();
                        Contactenos.FechaDeRegistro = DateTime.Parse(reader[7].ToString());
                        Contactenos.Estado = int.Parse(reader[8].ToString());
                        Contactenos.Empresa = reader[9].ToString().ToUpper();
                        LaListaDeContactenos.Add(Contactenos);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeContactenos;

        }

        public List<ProyectoMesaDeServicioV2.Models.Contactenos> ObtenerContactenosEnAtendido(DateTime FechaDelMes)
        {
            List<ProyectoMesaDeServicioV2.Models.Contactenos> LaListaDeContactenos = new List<ProyectoMesaDeServicioV2.Models.Contactenos>();

            try
            {
                String queryString = "SELECT ID,NOMBRE,APELLIDOS,CORREO_ELECTRONICO, TELEFONO, CIUDAD, MENSAJE,FECHA_REGISTRO,ESTADO,EMPRESA FROM CONTACTENOS " +
                    "WHERE MONTH(FECHA_REGISTRO) ='" + FechaDelMes.Month + "' AND YEAR(FECHA_REGISTRO) = '" + FechaDelMes.Year+"' AND ESTADO = 2;";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Contactenos Contactenos = new ProyectoMesaDeServicioV2.Models.Contactenos();

                        Contactenos.Id = int.Parse(reader[0].ToString());
                        Contactenos.Nombre = reader[1].ToString().ToUpper();
                        Contactenos.Apellidos = reader[2].ToString().ToUpper();
                        Contactenos.CorreoElectronico = reader[3].ToString().ToUpper();
                        Contactenos.Telefono = reader[4].ToString().ToUpper();
                        Contactenos.Ciudad = reader[5].ToString().ToUpper();
                        Contactenos.Mensaje = reader[6].ToString().ToUpper();
                        Contactenos.FechaDeRegistro = DateTime.Parse(reader[7].ToString());
                        Contactenos.Estado = int.Parse(reader[8].ToString());
                        Contactenos.Empresa = reader[9].ToString().ToUpper();
                        LaListaDeContactenos.Add(Contactenos);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeContactenos;

        }

        public void ActualizarEstado(Models.Contactenos LaActualizacion)
        {
            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();

            cmd.CommandText = "UPDATE CONTACTENOS SET ESTADO=? WHERE ID='" + LaActualizacion.Id + "'";

            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

            Estado.Value = LaActualizacion.Estado;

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
    }
}
