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
    public class GestorDeServicios
    {

        static String Cadena = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);

        public List<Models.Servicio> ObtenerServicioPorDepartamento(int id)
        {

            List<Models.Servicio> LaListaDeServicios = new List<Models.Servicio>();
            try
            {
                String queryString = "SELECT ID,NOMBRE,DESCRIPCION,ESTADO,FK_ID_COLA FROM SERVICIO WHERE FK_ID_COLA='" + id + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Servicio ElServicioBuscado = new Models.Servicio();
                        ElServicioBuscado.Id = int.Parse(reader[0].ToString());
                        ElServicioBuscado.Nombre = reader[1].ToString().ToUpper();
                        ElServicioBuscado.Descripcion = reader[2].ToString().ToUpper();
                        ElServicioBuscado.Estado = int.Parse(reader[3].ToString());
                        ElServicioBuscado.IdCola = int.Parse(reader[4].ToString());
                        LaListaDeServicios.Add(ElServicioBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeServicios;
        }
        public List<Models.Servicio> ObtenerTodosLosServicios()
        {
            List<Models.Servicio> LaListaDeServicios = new List<Models.Servicio>();

            try
            {
                String queryString = "SELECT ID,NOMBRE,DESCRIPCION,ESTADO,FK_ID_COLA FROM SERVICIO WHERE ESTADO = 1";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Servicio ElServicio = new Models.Servicio();

                        ElServicio.Id = int.Parse(reader[0].ToString());
                        ElServicio.Nombre = reader[1].ToString().ToUpper();
                        ElServicio.Descripcion = reader[2].ToString().ToUpper();
                        ElServicio.Estado = int.Parse(reader[3].ToString());
                        ElServicio.IdCola = int.Parse(reader[4].ToString());
                        LaListaDeServicios.Add(ElServicio);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeServicios;

        }
        public List<Models.Servicio> ObtenerServiciosPorId(int id)
        {
            List<Models.Servicio> LaListaDeServicios = new List<Models.Servicio>();

            try
            {
                String queryString = "SELECT ID,NOMBRE,DESCRIPCION,ESTADO,FK_ID_COLA FROM SERVICIO WHERE ID='" + id + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Servicio ElServicio = new Models.Servicio();

                        ElServicio.Id = int.Parse(reader[0].ToString());
                        ElServicio.Nombre = reader[1].ToString().ToUpper();
                        ElServicio.Descripcion = reader[2].ToString().ToUpper();
                        ElServicio.Estado = int.Parse(reader[3].ToString());
                        ElServicio.IdCola = int.Parse(reader[4].ToString());
                        LaListaDeServicios.Add(ElServicio);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeServicios;

        }
        public void AgregarServicio(Models.Servicio ElNuevoServicio)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO SERVICIO (NOMBRE,DESCRIPCION,ESTADO,FK_ID_COLA) VALUES (?,?,?,?)";

            OleDbParameter Nombre = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter Descripcion = new OleDbParameter("DESCRIPCION", DbType.String);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);
            OleDbParameter IdCola = new OleDbParameter("FK_ID_COLA", DbType.Int32);

            Nombre.Value = ElNuevoServicio.Nombre;
            Descripcion.Value = ElNuevoServicio.Descripcion;
            Estado.Value = ElNuevoServicio.Estado;
            IdCola.Value = ElNuevoServicio.IdCola;

            cmd.Parameters.Add(Nombre);
            cmd.Parameters.Add(Descripcion);
            cmd.Parameters.Add(Estado);
            cmd.Parameters.Add(IdCola);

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
