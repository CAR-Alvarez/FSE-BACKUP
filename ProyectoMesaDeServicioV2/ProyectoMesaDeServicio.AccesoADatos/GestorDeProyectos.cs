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
    public class GestorDeProyectos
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

        public List<Models.Proyecto> ObtenerTodosLosProyectos()
        {
            List<Models.Proyecto> LaListaDeProyectos = new List<Models.Proyecto>();

            try
            {
                String queryString = "SELECT ID,NOMBRE,DESCIPCION,RESPONSABLE,NUMERO,FECHA_REGISTRO,FECHA_MODIFICACION"+
      ",FECHA_FINALIZACION,ESTADO FROM PROYECTO";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Proyecto Proyecto = new Models.Proyecto();

                        Proyecto.Id = int.Parse(reader[0].ToString());
                        Proyecto.Nombre = reader[1].ToString().ToUpper();
                        Proyecto.Descripcion = reader[2].ToString().ToUpper();
                        Proyecto.Responsable = reader[3].ToString().ToUpper();
                        Proyecto.Numero = reader[4].ToString().ToUpper();
                        Proyecto.FechaDeRegistro = DateTime.Parse(reader[5].ToString());
                        Proyecto.FechaDeModificacion = DateTime.Parse(reader[6].ToString());
                        Proyecto.FechaDeFinalizacion = DateTime.Parse(reader[7].ToString());
                        Proyecto.Estado = int.Parse(reader[8].ToString());
                        LaListaDeProyectos.Add(Proyecto);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeProyectos;

        }

        public String ObtenerNombreDelProyecto(int IdProyecto) {

            Models.Proyecto Proyecto = new Models.Proyecto();

            try
            {
                String queryString = "SELECT ID,NOMBRE,DESCIPCION,RESPONSABLE,NUMERO,FECHA_REGISTRO,FECHA_MODIFICACION" +
      ",FECHA_FINALIZACION,ESTADO FROM PROYECTO WHERE ID='"+IdProyecto+"'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {


                        Proyecto.Id = int.Parse(reader[0].ToString());
                        Proyecto.Nombre = reader[1].ToString().ToUpper();
                        Proyecto.Descripcion = reader[2].ToString().ToUpper();
                        Proyecto.Responsable = reader[3].ToString().ToUpper();
                        Proyecto.Numero = reader[4].ToString().ToUpper();
                        Proyecto.FechaDeRegistro = DateTime.Parse(reader[5].ToString());
                        Proyecto.FechaDeModificacion = DateTime.Parse(reader[6].ToString());
                        Proyecto.FechaDeFinalizacion = DateTime.Parse(reader[7].ToString());
                        Proyecto.Estado = int.Parse(reader[8].ToString());
     
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Proyecto.Nombre;

        }
    }
}
