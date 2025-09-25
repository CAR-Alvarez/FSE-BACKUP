using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Web;

namespace ProyectoMesaDeServicioV2.UI.Models
{
    public class Roles
    {

        public int Id { get; set; }
        public String Nombre { get; set; }
        public String Descripcion { get; set; }
        public int Estado { get; set; }

        public OleDbConnection conexion = new OleDbConnection("Provider=SQLNCLI11;Data Source=tcp:10.254.2.11\\WIN-0JR6VRFBDDF,1433;User ID=PruebaBD;password=123;Initial Catalog=BD_SIGEOS");
        public List<Roles> ObtenerListaDeRoles() {

            List<Roles> LaListaDeRoles = new List<Roles>();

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