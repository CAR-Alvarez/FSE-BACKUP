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
    public class GestorDeTecnicos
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

        public Models.Tecnico ObtenerTecnico(int id)
        {
            Models.Tecnico ElTecnicoBuscado = new Models.Tecnico();
            try
            {
                String queryString = "SELECT ID,CEDULA,NOMBRE,APELLIDOS,TELEFONO,CORREO_ELECTRONICO,NOMBRE_DEPARTAMENTO,ESTADO,NUMERO_EMPLEADO,FK_ID_USUARIO FROM TECNICO WHERE ID='" + id + "' ";
               
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ElTecnicoBuscado.ID = int.Parse(reader[0].ToString());
                        ElTecnicoBuscado.Cedula = reader[1].ToString().ToUpper();
                        ElTecnicoBuscado.Nombre = reader[2].ToString().ToUpper();
                        ElTecnicoBuscado.Apellidos = reader[3].ToString().ToUpper();
                        ElTecnicoBuscado.Telefono = reader[4].ToString().ToUpper();
                        ElTecnicoBuscado.CorreoElectronico = reader[5].ToString().ToUpper();                        
                        ElTecnicoBuscado.NombreDelDepartamento = reader[6].ToString().ToUpper();
                        ElTecnicoBuscado.Estado = int.Parse(reader[7].ToString());
                        ElTecnicoBuscado.NumeroDeEmpleado = reader[8].ToString().ToUpper();
                        ElTecnicoBuscado.IdUsuario = int.Parse(reader[9].ToString());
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

        public List<Models.Tecnico> ObtenerTodosLosTecnicos()
        {
            List<Models.Tecnico> LaListaDeTecnicos = new List<Models.Tecnico>();

            try
            {
                String queryString = "SELECT ID,FK_ID_USUARIO,CEDULA,NOMBRE,APELLIDOS,TELEFONO,CORREO_ELECTRONICO,NOMBRE_DEPARTAMENTO,ESTADO,NUMERO_EMPLEADO FROM TECNICO WHERE ESTADO = 1";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tecnico Tecnico = new Models.Tecnico();

                        Tecnico.ID = int.Parse(reader[0].ToString());
                        Tecnico.IdUsuario = int.Parse(reader[1].ToString());
                        Tecnico.Cedula = reader[2].ToString().ToUpper();
                        Tecnico.Nombre = reader[3].ToString().ToUpper();
                        Tecnico.Apellidos = reader[4].ToString().ToUpper();
                        Tecnico.Telefono = reader[5].ToString().ToUpper();
                        Tecnico.CorreoElectronico = reader[6].ToString().ToUpper();
                        Tecnico.NombreDelDepartamento = reader[7].ToString().ToUpper();
                        Tecnico.Estado = int.Parse(reader[8].ToString());
                        Tecnico.NumeroDeEmpleado = reader[9].ToString().ToUpper();
                        LaListaDeTecnicos.Add(Tecnico);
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

        public int ObtenerIdTecnicoConIdUsuario(int IdUsuario)
        {
            Models.Tecnico Tecnico = new Models.Tecnico();

            try
            {
                String queryString = "SELECT ID, ESTADO FROM TECNICO WHERE FK_ID_USUARIO='" + IdUsuario + "';";
                conexion.Open();


                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {


                        Tecnico.ID = int.Parse(reader[0].ToString());
                        Tecnico.Estado = int.Parse(reader[1].ToString());


                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Tecnico.ID;

        }

        public void AgregarTecnico(Models.Tecnico ElNuevoTecnico)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
       
            cmd.CommandText = "INSERT INTO TECNICO(FK_ID_USUARIO,NUMERO_EMPLEADO,CEDULA,NOMBRE,APELLIDOS,TELEFONO,CORREO_ELECTRONICO,NOMBRE_DEPARTAMENTO,ESTADO) VALUES (?,?,?,?,?,?,?,?,?)";
           
            OleDbParameter IdUsuario = new OleDbParameter("FK_ID_USUARIO", DbType.Int64);
            OleDbParameter NumeroDeEmpleado = new OleDbParameter("NUMERO_EMPLEADO", DbType.String);
            OleDbParameter Cedula = new OleDbParameter("CEDULA", DbType.String);
            OleDbParameter Nombre = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter Apellidos = new OleDbParameter("APELLIDOS", DbType.String);
            OleDbParameter Telefono = new OleDbParameter("TELEFONO", DbType.String);
            OleDbParameter CorreoElectronico = new OleDbParameter("CORREO_ELECTRONICO", DbType.String);
            OleDbParameter NombreDelDepartamento = new OleDbParameter("NOMBRE_DEPARTAMENTO", DbType.String);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);


            IdUsuario.Value = ElNuevoTecnico.IdUsuario;
            NumeroDeEmpleado.Value = ElNuevoTecnico.NumeroDeEmpleado;
            Cedula.Value = ElNuevoTecnico.Cedula;
            Nombre.Value = ElNuevoTecnico.Nombre;
            Apellidos.Value = ElNuevoTecnico.Apellidos;
            Telefono.Value = ElNuevoTecnico.Telefono;
            CorreoElectronico.Value = ElNuevoTecnico.CorreoElectronico;
            NombreDelDepartamento.Value = ElNuevoTecnico.NombreDelDepartamento;
            Estado.Value = ElNuevoTecnico.Estado;
            

            cmd.Parameters.Add(IdUsuario);
            cmd.Parameters.Add(NumeroDeEmpleado);
            cmd.Parameters.Add(Cedula);
            cmd.Parameters.Add(Nombre);
            cmd.Parameters.Add(Apellidos);
            cmd.Parameters.Add(Telefono);
            cmd.Parameters.Add(CorreoElectronico);
            cmd.Parameters.Add(NombreDelDepartamento);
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
        public void AgregarRolTecnico(Models.Tecnico ElNuevoTecnico)
        {

            conexion.Open();
            OleDbCommand cmd2 = conexion.CreateCommand();
            cmd2.CommandText = "INSERT INTO ROLES_USUARIOS(ID_ROL,ID_USUARIO,FECHA_REGISTRO,ESTADO) VALUES(12," + ElNuevoTecnico.IdUsuario + ",GETDATE(),1)";

            
            try
            {
      
                cmd2.ExecuteNonQuery();
            }
            catch (Exception errorMens)
            {
                errorMens.Message.ToString();
            }
            finally
            {
                cmd2.Connection.Close();
            }
        }



        public void ActualizarTecnico(Models.Tecnico ElTecnico)
        {


            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE TECNICO SET CEDULA=?,NOMBRE=?,APELLIDOS=?,CORREO_ELECTRONICO=?, NOMBRE_DEPARTAMENTO = ?,ESTADO = ? WHERE ID='" + ElTecnico.ID + "'";

            OleDbParameter Cedula = new OleDbParameter("CEDULA", DbType.String);
            OleDbParameter Nombre = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter Apellidos = new OleDbParameter("APELLIDOS", DbType.String);
            OleDbParameter CorreoElectronico = new OleDbParameter("CORREO_ELECTRONICO", DbType.String);
            OleDbParameter NombreDelDepartamento = new OleDbParameter("NOMBRE_DEPARTAMENTO", DbType.String);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);


            Cedula.Value = ElTecnico.Cedula;
            Nombre.Value = ElTecnico.Nombre;
            Apellidos.Value = ElTecnico.Apellidos;
            CorreoElectronico.Value = ElTecnico.CorreoElectronico;
            NombreDelDepartamento.Value = ElTecnico.NombreDelDepartamento;
            Estado.Value = ElTecnico.Estado;


            cmd.Parameters.Add(Cedula);
            cmd.Parameters.Add(Nombre);
            cmd.Parameters.Add(Apellidos);
            cmd.Parameters.Add(CorreoElectronico);
            cmd.Parameters.Add(NombreDelDepartamento);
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

        public void CambioDeEstado(Models.Tecnico ElTecnico)
        {


            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "UPDATE TECNICO SET ESTADO = ? WHERE ID='" + ElTecnico.ID + "'";

            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.String);

            Estado.Value = ElTecnico.Estado;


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

        public String ObtenerNombreDelTecnico(int IdTecnico) {

            Models.Tecnico Tecnico = new Models.Tecnico();

            try
            {
                String queryString = "SELECT NOMBRE FROM TECNICO WHERE ID='" + IdTecnico + "';";
                conexion.Open();


                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {


                        Tecnico.Nombre = reader[0].ToString().ToUpper();


                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                return "Ha ocurrido un error, favor comuniquese con el administrador. El error es: " + e;
            }
            return Tecnico.Nombre;

        }

        public List<Models.Tecnico> ObtenerTecnicosNoAsignados(int NumeroDeTiquete) {
            List<Models.Tecnico> LaListaDeTecnicos = new List<Models.Tecnico>();

            try
            {
                String queryString = "SELECT  TECNICO.ID, NUMERO_EMPLEADO, NOMBRE, APELLIDOS FROM TECNICO LEFT JOIN TECNICO_TIQUETE ON TECNICO.ID = TECNICO_TIQUETE.FK_ID_TECNICO WHERE TECNICO.ESTADO=1 " +
"EXCEPT SELECT TECNICO.ID, NUMERO_EMPLEADO, NOMBRE, APELLIDOS FROM TECNICO RIGHT JOIN TECNICO_TIQUETE ON TECNICO.ID = TECNICO_TIQUETE.FK_ID_TECNICO "+
"WHERE TECNICO_TIQUETE.FK_ID_TIQUETE = '"+NumeroDeTiquete+ "' AND TECNICO_TIQUETE.ESTADO IN (1,2,3,4,6,10,11,12)";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tecnico Tecnico = new Models.Tecnico();

                        Tecnico.ID = int.Parse(reader[0].ToString());
                        Tecnico.NumeroDeEmpleado = reader[1].ToString();
                        Tecnico.Nombre = reader[2].ToString().ToUpper();
                        Tecnico.Apellidos = reader[3].ToString().ToUpper();
                        LaListaDeTecnicos.Add(Tecnico);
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

        public int ObtenerIdTecnicoConNombre(String NombreTecnico)
        {
            int IdTecnico = 0;

            try
            {
                String queryString = "SELECT ID FROM TECNICO WHERE CONCAT(NOMBRE,' ',APELLIDOS) = '" + NombreTecnico + "';";
                conexion.Open();


                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {


                        IdTecnico = int.Parse(reader[0].ToString());


                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return IdTecnico;

        }

    }
}
