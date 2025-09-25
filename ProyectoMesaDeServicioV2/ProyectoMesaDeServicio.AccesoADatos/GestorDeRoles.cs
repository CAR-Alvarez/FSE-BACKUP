using ProyectoMesaDeServicioV2.Models;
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
    public class GestorDeRoles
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
        public List<ProyectoMesaDeServicioV2.Models.Roles> ObtenerListaDeRoles()
        {

            List<ProyectoMesaDeServicioV2.Models.Roles> LaListaDeRoles = new List<ProyectoMesaDeServicioV2.Models.Roles>();

            try
            {
                String queryString = "SELECT ID,NOMBRE" +
                                     ",DESCRIPCION" +
                                     ",ESTADO" +
                                     " FROM ROLES";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Roles ElRol = new Roles();
                        ElRol.Id = int.Parse(reader[0].ToString());
                        ElRol.Nombre = reader[1].ToString();
                        ElRol.Descripcion = reader[2].ToString();
                        ElRol.Estado = int.Parse(reader[3].ToString());
                        LaListaDeRoles.Add(ElRol);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeRoles;
        }
    }
}
