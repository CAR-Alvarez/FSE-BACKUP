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
    public class GestorDeColas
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
        public ProyectoMesaDeServicioV2.Models.Cola ObtenerCola(int id)
        {
            ProyectoMesaDeServicioV2.Models.Cola LaColaBuscada = new ProyectoMesaDeServicioV2.Models.Cola();
            try
            {
                String queryString = "SELECT ID,NOMBRE,DESCRIPCION,NOMBRE_RESPONSABLE, APELLIDO_RESPONSABLE, CENTRO_DE_COSTOS, ESTADO FROM COLAS WHERE ID='" + id + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Cola LaCola = new ProyectoMesaDeServicioV2.Models.Cola();

                        LaColaBuscada.Id = int.Parse(reader[0].ToString());
                        LaColaBuscada.Nombre = reader[1].ToString().ToUpper();
                        LaColaBuscada.Descripcion = reader[2].ToString().ToUpper();
                        LaColaBuscada.NombreDelResponsable = reader[3].ToString().ToUpper();
                        LaColaBuscada.ApellidoDelResponsable = reader[4].ToString().ToUpper();
                        LaColaBuscada.CentroDeCostos = reader[5].ToString();
                        LaColaBuscada.Estado = int.Parse(reader[6].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaColaBuscada;
        }
        public ProyectoMesaDeServicioV2.Models.Cola ObtenerColaPorNombre(String nombre)
        {
            ProyectoMesaDeServicioV2.Models.Cola LaColaBuscada = new ProyectoMesaDeServicioV2.Models.Cola();
            try
            {
                String queryString = "SELECT ID,NOMBRE,DESCRIPCION,NOMBRE_RESPONSABLE, APELLIDO_RESPONSABLE, CENTRO_DE_COSTOS, ESTADO FROM COLAS WHERE NOMBRE='" + nombre + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Cola LaCola = new ProyectoMesaDeServicioV2.Models.Cola();

                        LaColaBuscada.Id = int.Parse(reader[0].ToString());
                        LaColaBuscada.Nombre = reader[1].ToString().ToUpper();
                        LaColaBuscada.Descripcion = reader[2].ToString().ToUpper();
                        LaColaBuscada.NombreDelResponsable = reader[3].ToString().ToUpper();
                        LaColaBuscada.ApellidoDelResponsable = reader[4].ToString().ToUpper();
                        LaColaBuscada.CentroDeCostos = reader[5].ToString();
                        LaColaBuscada.Estado = int.Parse(reader[6].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaColaBuscada;
        }
        public String ObtenerNombreDeColaPorId(int id)
        {
            ProyectoMesaDeServicioV2.Models.Cola LaColaBuscada = new ProyectoMesaDeServicioV2.Models.Cola();
            try
            {
                String queryString = "SELECT ID,NOMBRE,DESCRIPCION, CENTRO_DE_COSTOS, ESTADO FROM COLAS WHERE ID='" + id + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Cola LaCola = new ProyectoMesaDeServicioV2.Models.Cola();

                        LaColaBuscada.Id = int.Parse(reader[0].ToString());
                        LaColaBuscada.Nombre = reader[1].ToString().ToUpper();
                        LaColaBuscada.Descripcion = reader[2].ToString().ToUpper();
                        LaColaBuscada.CentroDeCostos = reader[3].ToString();
                        LaColaBuscada.Estado = int.Parse(reader[4].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaColaBuscada.Nombre;
        }
        public List<ProyectoMesaDeServicioV2.Models.Cola> ObtenerTodasLasColas()
        {
            List<ProyectoMesaDeServicioV2.Models.Cola> LaListaDeDColas = new List<ProyectoMesaDeServicioV2.Models.Cola>();

            try
            {
                String queryString = "SELECT COLAS.ID,COLAS.NOMBRE AS Nombre ,COLAS.CENTRO_DE_COSTOS AS CentroDeCostos, COLAS.ESTADO FROM COLAS WHERE ESTADO = 1";
                  //  " INNER JOIN USUARIOS ON USUARIOS.ID = COLAS.ID_USUARIO_RESPONSABLE";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Cola LaCola = new ProyectoMesaDeServicioV2.Models.Cola();

                        LaCola.Id = int.Parse(reader[0].ToString());
                        LaCola.Nombre = reader[1].ToString().ToUpper();
                        //LaCola.Descripcion = reader[2].ToString().ToUpper();
                        //LaCola.NombreDelResponsable = reader[3].ToString().ToUpper();
                        //LaCola.ApellidoDelResponsable = reader[4].ToString().ToUpper();
                        LaCola.CentroDeCostos = reader[2].ToString();
                        LaCola.Estado = int.Parse(reader[3].ToString());
                        LaListaDeDColas.Add(LaCola);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeDColas;

        }
        public List<ProyectoMesaDeServicioV2.Models.Cola> ObtenerTodasLasColasPorUsuario(int IdUsuario)
        {
            List<ProyectoMesaDeServicioV2.Models.Cola> LaListaDeDColas = new List<ProyectoMesaDeServicioV2.Models.Cola>();

            try
            {
                String queryString = "SELECT COLAS.ID,COLAS.NOMBRE,COLAS.DESCRIPCION, COLAS.ESTADO FROM COLAS WHERE ESTADO = 1";
                
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Cola LaCola = new ProyectoMesaDeServicioV2.Models.Cola();

                        LaCola.Id = int.Parse(reader[0].ToString());
                        LaCola.Nombre = reader[1].ToString().ToUpper();
                        //LaCola.Descripcion = reader[2].ToString().ToUpper();
                        //LaCola.NombreDelResponsable = reader[3].ToString().ToUpper();
                        //LaCola.ApellidoDelResponsable = reader[4].ToString().ToUpper();
                        LaCola.CentroDeCostos = reader[2].ToString();
                        LaCola.Estado = int.Parse(reader[3].ToString());
                        LaListaDeDColas.Add(LaCola);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeDColas;

        }
        //SE AGREGA ESTE PROCEDIMIENTO PARA OBTENER LOS CENTROS DE COSTOS PARA EL MANTENIMIENTO
        public List<ProyectoMesaDeServicioV2.Models.Cola> ObtenerTodasLasColasMantenimiento()
        {
            List<ProyectoMesaDeServicioV2.Models.Cola> LaListaDeDColas = new List<ProyectoMesaDeServicioV2.Models.Cola>();

            try
            {
                String queryString = "SELECT ID, NOMBRE, DESCRIPCION, CENTRO_DE_COSTOS, ESTADO FROM COLAS";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Cola LaCola = new ProyectoMesaDeServicioV2.Models.Cola();

                        LaCola.Id = int.Parse(reader[0].ToString());
                        LaCola.Nombre = reader[1].ToString().ToUpper();
                        LaCola.Descripcion = reader[2].ToString().ToUpper();
                        LaCola.CentroDeCostos = reader[3].ToString();
                        LaCola.Estado = int.Parse(reader[4].ToString());
                        LaListaDeDColas.Add(LaCola);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeDColas;

        }
        public List<ProyectoMesaDeServicioV2.Models.Cola> ObtenerTodasLasColasPorCentroDeCostos(String CentroDeCostos)
        {
            List<ProyectoMesaDeServicioV2.Models.Cola> LaListaDeDColas = new List<ProyectoMesaDeServicioV2.Models.Cola>();

            try
            {
                String queryString = "SELECT ID FROM COLAS WHERE CENTRO_DE_COSTOS='"+CentroDeCostos+"'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Cola LaCola = new ProyectoMesaDeServicioV2.Models.Cola();

                        LaCola.Id = int.Parse(reader[0].ToString());
                        LaListaDeDColas.Add(LaCola);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeDColas;

        }
        public Models.Cola ObtenerDetalleDeCola(int Id)
        {
            Models.Cola LaColaBuscada = new Models.Cola();

            try
            {
                String queryString = "SELECT ID,NOMBRE,DESCRIPCION,NOMBRE_RESPONSABLE, APELLIDO_RESPONSABLE, CENTRO_DE_COSTOS, ESTADO FROM COLAS WHERE ID ='" + Id + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        LaColaBuscada.Id = int.Parse(reader[0].ToString());
                        LaColaBuscada.Nombre = reader[1].ToString().ToUpper();
                        LaColaBuscada.Descripcion = reader[2].ToString().ToUpper();
                        LaColaBuscada.NombreDelResponsable = reader[3].ToString().ToUpper();
                        LaColaBuscada.ApellidoDelResponsable = reader[4].ToString().ToUpper();
                        LaColaBuscada.CentroDeCostos = reader[5].ToString();
                        LaColaBuscada.Estado = int.Parse(reader[6].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaColaBuscada;

        }
        public void Agregar(ProyectoMesaDeServicioV2.Models.Cola LaNuevaCola)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO COLAS(NOMBRE,DESCRIPCION,NOMBRE_RESPONSABLE, APELLIDO_RESPONSABLE, CENTRO_DE_COSTOS, ESTADO) VALUES (?,?,?,?,?,?)";

            OleDbParameter Nombre = new OleDbParameter("NOMBRE_DEPARTAMENTO", DbType.String);
            OleDbParameter Descripcion = new OleDbParameter("DESCRIPCION", DbType.String);
            OleDbParameter NombreResponsable = new OleDbParameter("NOMBRE_RESPONSABLE", DbType.String);
            OleDbParameter ApellidoResponsable = new OleDbParameter("APELLIDO_RESPONSABLE", DbType.String);
            OleDbParameter CentroDeCostos = new OleDbParameter("NUMERO_DE_AREA", DbType.Int32);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);


            Nombre.Value = LaNuevaCola.Nombre;
            Descripcion.Value = LaNuevaCola.Descripcion;
            NombreResponsable.Value = LaNuevaCola.NombreDelResponsable;
            ApellidoResponsable.Value = LaNuevaCola.ApellidoDelResponsable;
            CentroDeCostos.Value = LaNuevaCola.CentroDeCostos;
            Estado.Value = LaNuevaCola.Estado;

            cmd.Parameters.Add(Nombre);
            cmd.Parameters.Add(Descripcion);
            cmd.Parameters.Add(NombreResponsable);
            cmd.Parameters.Add(ApellidoResponsable);
            cmd.Parameters.Add(CentroDeCostos);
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
        public void EditarCola(ProyectoMesaDeServicioV2.Models.Cola LaCola)
        {
            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();

            cmd.CommandText = "UPDATE COLAS SET NOMBRE=?,DESCRIPCION=?,NOMBRE_RESPONSABLE=?, APELLIDO_RESPONSABLE=?, CENTRO_DE_COSTOS=?, ESTADO=? WHERE ID='" + LaCola.Id + "'";

            OleDbParameter Nombre = new OleDbParameter("NOMBRE_DEPARTAMENTO", DbType.String);
            OleDbParameter Descripcion = new OleDbParameter("DESCRIPCION", DbType.String);
            OleDbParameter NombreResponsable = new OleDbParameter("NOMBRE_RESPONSABLE", DbType.String);
            OleDbParameter ApellidoResponsable = new OleDbParameter("APELLIDO_RESPONSABLE", DbType.String);
            OleDbParameter CentroDeCostos = new OleDbParameter("NUMERO_DE_AREA", DbType.Int32);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);


            Nombre.Value = LaCola.Nombre;
            Descripcion.Value = LaCola.Descripcion;
            NombreResponsable.Value = LaCola.NombreDelResponsable;
            ApellidoResponsable.Value = LaCola.ApellidoDelResponsable;
            CentroDeCostos.Value = LaCola.CentroDeCostos;
            Estado.Value = LaCola.Estado;

            cmd.Parameters.Add(Nombre);
            cmd.Parameters.Add(Descripcion);
            cmd.Parameters.Add(NombreResponsable);
            cmd.Parameters.Add(ApellidoResponsable);
            cmd.Parameters.Add(CentroDeCostos);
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
