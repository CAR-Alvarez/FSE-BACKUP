using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;


namespace ProyectoMesaDeServicioV2.UI.Models
{
    public class CustomAuthorizeAttribute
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
        private List<Models.Roles> ListaDeRoles(String CorreoElectronico)
        {

            List<Models.Roles> LaListaDeRolesDelUsuario = new List<Roles>();
            try
            {
                String queryString = "EXECUTE CONSULTAR_ROL_POR_CORREO ?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                var Usuario = new OleDbParameter("@CORREO_ELECTRONICO", OleDbType.VarChar) { Value = CorreoElectronico };
                ConexionABaseDeDatos.Parameters.Add(Usuario);


                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Roles ElRol = new Roles();
                        ElRol.Id = int.Parse(reader[0].ToString());
                        LaListaDeRolesDelUsuario.Add(ElRol);
                        }
                    }
  
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeRolesDelUsuario;

        }

        public Boolean EstaAutorizado(String CorreoElectronico, int ValorDeRol) {
            Boolean Condicion = false;

            List<Models.Roles> LalistaDeRolesDelUsuario = this.ListaDeRoles(CorreoElectronico);

            foreach (var item in LalistaDeRolesDelUsuario)
            {
                if (ValorDeRol == item.Id)
                {
                    return Condicion = true;   
                }
            }
            return Condicion;
        }
    }
}