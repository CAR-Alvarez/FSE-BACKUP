using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.AccesoADatos
{
    public class GestorDeUsuarios
    {
        static String Cadena = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);
        public GestorDeUsuarios()
        {
            int a = 1;
        }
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
        public Models.Usuarios EsValido(string Correo, string Clave)
        {

            Models.Usuarios ElUsuarioLogeado = new Models.Usuarios();
            try
            {

                String queryString = "SELECT ID,ROL, ESTADO FROM USUARIOS WHERE CORREO_ELECTRONICO = ? and CLAVE = ?  AND ESTADO = 1";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

                var CorreoElectronico = new OleDbParameter("@CORREO_ELECTRONICO", OleDbType.VarChar) { Value = Correo };
                var ClaveUsuario = new OleDbParameter("@CLAVE", OleDbType.VarChar) { Value = Clave };

                ConexionABaseDeDatos.Parameters.Add(CorreoElectronico);
                ConexionABaseDeDatos.Parameters.Add(ClaveUsuario);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElUsuarioLogeado.ID = int.Parse(reader[0].ToString());
                        ElUsuarioLogeado.Rol = int.Parse(reader[1].ToString());
                        ElUsuarioLogeado.Estado = int.Parse(reader[2].ToString());
                    }
                    else
                    {
                        ElUsuarioLogeado.Rol = 0;
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                _ = e.Message.ToString();
            }
            return ElUsuarioLogeado;

        }
        public void AgregarUsuario(ProyectoMesaDeServicioV2.Models.Usuarios ElNuevoUsuario)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO USUARIOS(NUMERO_EMPLEADO,CEDULA,NOMBRE,APELLIDOS,CORREO_ELECTRONICO,CLAVE" +
           ",CENTRO_DE_COSTOS,TELEFONO,FECHA_REGISTRO,ROL,ESTADO) VALUES(?,?,?,?,?,?,?,?,?,?,?);";

            OleDbParameter NumeroDeEmpleado = new OleDbParameter("NUMERO_EMPLEADO", DbType.String);
            OleDbParameter Cedula = new OleDbParameter("CEDULA", DbType.String);
            OleDbParameter Nombre = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter Apellidos = new OleDbParameter("APELLIDOS", DbType.String);
            OleDbParameter Correo = new OleDbParameter("CORREO_ELECTRONICO", DbType.String);
            OleDbParameter Clave = new OleDbParameter("CLAVE", DbType.String);
            OleDbParameter CentroDeCostos = new OleDbParameter("CENTRO_DE_COSTOS", DbType.String);
            OleDbParameter Telefono = new OleDbParameter("TELEFONO", DbType.String);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter Rol = new OleDbParameter("ROL", DbType.String);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

            NumeroDeEmpleado.Value = ElNuevoUsuario.NumeroDeEmpleado;
            Cedula.Value = ElNuevoUsuario.Cedula;
            Nombre.Value = ElNuevoUsuario.Nombre;
            Apellidos.Value = ElNuevoUsuario.Apellidos;
            Correo.Value = ElNuevoUsuario.CorreoElectronico;
            Clave.Value = ElNuevoUsuario.Clave;
            CentroDeCostos.Value = ElNuevoUsuario.CentroDeCostos;
            Telefono.Value = ElNuevoUsuario.Telefono;
            FechaRegistro.Value = ElNuevoUsuario.FechaRegistro;
            Rol.Value = ElNuevoUsuario.Rol;
            Estado.Value = ElNuevoUsuario.Estado;

            cmd.Parameters.Add(NumeroDeEmpleado);
            cmd.Parameters.Add(Cedula);
            cmd.Parameters.Add(Nombre);
            cmd.Parameters.Add(Apellidos);
            cmd.Parameters.Add(Correo);
            cmd.Parameters.Add(Clave);
            cmd.Parameters.Add(CentroDeCostos);
            cmd.Parameters.Add(Telefono);
            cmd.Parameters.Add(FechaRegistro);
            cmd.Parameters.Add(Rol);
            cmd.Parameters.Add(Estado);

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception errorMens)
            {
                _ = errorMens.Message.ToString();
            }
            finally
            {
                cmd.Connection.Close();
            }
        }
        public Models.Usuarios ObtenerUsuarioTecnico(String NumeroDeCedula)
        {
            Models.Usuarios ElTecnicoBuscado = new Models.Usuarios();
            try
            {
                String queryString = "SELECT ID,CEDULA,NOMBRE,APELLIDOS,CORREO_ELECTRONICO" +
      ",TELEFONO,ROL,ESTADO FROM USUARIOS WHERE NUMERO_EMPLEADO='" + NumeroDeCedula + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ElTecnicoBuscado.ID = int.Parse(reader[0].ToString());
                        ElTecnicoBuscado.Cedula = reader[1].ToString();
                        ElTecnicoBuscado.Nombre = reader[2].ToString();
                        ElTecnicoBuscado.Apellidos = reader[3].ToString();
                        ElTecnicoBuscado.CorreoElectronico = reader[4].ToString();
                        ElTecnicoBuscado.Telefono = reader[5].ToString();
                        ElTecnicoBuscado.Rol = int.Parse(reader[6].ToString());
                        ElTecnicoBuscado.Estado = int.Parse(reader[7].ToString());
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
        public void CambioDeClave(Models.Usuarios ElUsuario)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE USUARIOS SET CLAVE = ? WHERE CORREO_ELECTRONICO='" + ElUsuario.CorreoElectronico + "'";

            OleDbParameter clave = new OleDbParameter("CLAVE", DbType.String);

            clave.Value = ElUsuario.Clave;

            cmd.Parameters.Add(clave);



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
        public int EsValidoApi(string Correo, string Clave)
        {

            int Condicion = 0;
            try
            {
                String queryString = "SELECT ID,NOMBRE" +
                                     ",CLAVE" +
                                     " ,ESTADO" +
                                     "  FROM USUARIOS WHERE CORREO_ELECTRONICO='" + Correo + "' and CLAVE= '" + Clave + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Condicion = int.Parse(reader[0].ToString());
                    }
                    else
                    {
                        Condicion = 0;
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Condicion;

        }

        public ProyectoMesaDeServicioV2.Models.Usuarios EsValidoApi(string Correo, string Clave, int Token)
        {
            ProyectoMesaDeServicioV2.Models.Usuarios usuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
            int Condicion = 0;
            try
            {
                String queryString = "SELECT ID,(NOMBRE + ' '+APELLIDOS) AS NOMBRE,CLAVE ,ESTADO,(SELECT ID FROM TECNICO WHERE FK_ID_USUARIO=A.ID)AS ID_TECNICO  FROM USUARIOS A  WHERE CORREO_ELECTRONICO='" + Correo + "' and CLAVE= '" + Clave + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);
                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                if (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        usuario.ID = Int32.Parse(reader[0].ToString());
                        usuario.Nombre = reader[1].ToString();
                        usuario.ID_Tecnico = Int32.Parse(reader[4].ToString());
                    }
                    else
                    {
                        Condicion = 0;
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return usuario;

        }
        public List<Models.Usuarios> ObtenerUsuariosTecnicosSinAsignar()
        {
            List<Models.Usuarios> LaListaDeTecnicos = new List<Models.Usuarios>();


            try
            {
                String queryString = "SELECT ID,CEDULA,NOMBRE,APELLIDOS,CORREO_ELECTRONICO" +
      ",TELEFONO,ROL,ESTADO,NUMERO_EMPLEADO FROM USUARIOS WHERE ROL='Tecnico' AND ESTADO= '1';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Usuarios ElTecnicoBuscado = new Models.Usuarios();
                        ElTecnicoBuscado.ID = int.Parse(reader[0].ToString());
                        ElTecnicoBuscado.Cedula = reader[1].ToString();
                        ElTecnicoBuscado.Nombre = reader[2].ToString();
                        ElTecnicoBuscado.Apellidos = reader[3].ToString();
                        ElTecnicoBuscado.CorreoElectronico = reader[4].ToString();
                        ElTecnicoBuscado.Telefono = reader[5].ToString();
                        ElTecnicoBuscado.Rol = int.Parse(reader[6].ToString());
                        ElTecnicoBuscado.Estado = int.Parse(reader[7].ToString());
                        ElTecnicoBuscado.NumeroDeEmpleado = reader[8].ToString();
                        LaListaDeTecnicos.Add(ElTecnicoBuscado);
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
        public Models.Usuarios ObtenerUsuarioPorCorreo(String CorreoUsuario)
        {


            Models.Usuarios ElUsuario = new Models.Usuarios();

            try
            {
                String queryString = "SELECT TOP 1 ID,CEDULA,NOMBRE,APELLIDOS" +
      ",TELEFONO,ROL,ESTADO,CENTRO_DE_COSTOS,CORREO_ELECTRONICO,NUMERO_EMPLEADO,(SELECT TOP 1 ID FROM TECNICO WHERE FK_ID_USUARIO = U.ID ) AS ID_TECNICO FROM USUARIOS U WHERE CORREO_ELECTRONICO='" + CorreoUsuario + "' AND ESTADO = 1;";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ElUsuario.ID = int.Parse(reader[0].ToString());
                        ElUsuario.Cedula = reader[1].ToString();
                        ElUsuario.Nombre = reader[2].ToString();
                        ElUsuario.Apellidos = reader[3].ToString();
                        ElUsuario.Telefono = reader[4].ToString();
                        ElUsuario.Rol = int.Parse(reader[5].ToString());
                        ElUsuario.Estado = int.Parse(reader[6].ToString());
                        ElUsuario.CentroDeCostos = reader[7].ToString();
                        ElUsuario.CorreoElectronico = reader[8].ToString();
                        ElUsuario.NumeroDeEmpleado = reader[9].ToString();
                        ElUsuario.ID_Tecnico = int.Parse(reader[10].ToString());

                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElUsuario;
        }
        public Models.Usuarios ObtenerUsuarioPorID(int IdUsuario)
        {


            Models.Usuarios ElUsuario = new Models.Usuarios();

            try
            {
                String queryString = "SELECT NUMERO_EMPLEADO,CEDULA,NOMBRE,APELLIDOS" +
      ",CORREO_ELECTRONICO,CLAVE,CENTRO_DE_COSTOS,TELEFONO,ROL,ID FROM USUARIOS WHERE ID='" + IdUsuario + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElUsuario.NumeroDeEmpleado = reader[0].ToString();
                        ElUsuario.Cedula = reader[1].ToString();
                        ElUsuario.Nombre = reader[2].ToString();
                        ElUsuario.Apellidos = reader[3].ToString();
                        ElUsuario.CorreoElectronico = reader[4].ToString();
                        ElUsuario.MotrarPassword = reader[5].ToString();
                        ElUsuario.CentroDeCostos = reader[6].ToString();
                        ElUsuario.Telefono = reader[7].ToString();
                        ElUsuario.Rol = int.Parse(reader[8].ToString());
                        ElUsuario.ID = int.Parse(reader[9].ToString());

                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElUsuario;
        }
        public void CambioDeEstadoPorCedula(Models.Usuarios ElUsuario)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE USUARIOS SET ESTADO = ? WHERE CEDULA='" + ElUsuario.Cedula + "'";

            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

            Estado.Value = ElUsuario.Estado;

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
        public List<Models.Usuarios> ObtenerTodosLosUsuarios()
        {
            List<Models.Usuarios> LaListaDeUsuarios = new List<Models.Usuarios>();

            try
            {
                String queryString = "SELECT ID,NUMERO_EMPLEADO,CEDULA,NOMBRE,APELLIDOS,CORREO_ELECTRONICO" +
      ",TELEFONO,ROL,ESTADO, CENTRO_DE_COSTOS FROM USUARIOS WHERE ESTADO = 1 AND ROL NOT LIKE 14 ORDER BY NOMBRE";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Usuarios ElUsuario = new Models.Usuarios();
                        ElUsuario.ID = int.Parse(reader[0].ToString());
                        ElUsuario.NumeroDeEmpleado = reader[1].ToString();
                        ElUsuario.Cedula = reader[2].ToString();
                        ElUsuario.Nombre = reader[3].ToString();
                        ElUsuario.Apellidos = reader[4].ToString();
                        ElUsuario.CorreoElectronico = reader[5].ToString();
                        ElUsuario.Telefono = reader[6].ToString();
                        ElUsuario.Rol = int.Parse(reader[7].ToString());
                        ElUsuario.Estado = int.Parse(reader[8].ToString());
                        ElUsuario.CentroDeCostos = reader[9].ToString();

                        LaListaDeUsuarios.Add(ElUsuario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeUsuarios;
        }


        public ProyectoMesaDeServicioV2.Models.Usuarios ObtenerUsuario(string numeroDeEmpleado)
        {
            ProyectoMesaDeServicioV2.Models.Usuarios Usuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
            try
            {
                String queryString = "SELECT NUMERO_EMPLEADO,CEDULA,NOMBRE,APELLIDOS,CORREO_ELECTRONICO,CENTRO_DE_COSTOS, TELEFONO, ROL, ESTADO FROM USUARIOS WHERE NUMERO_EMPLEADO='" + numeroDeEmpleado + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Usuario.NumeroDeEmpleado = reader[0].ToString();
                        Usuario.Cedula = reader[1].ToString().ToUpper();
                        Usuario.Nombre = reader[2].ToString().ToUpper();
                        Usuario.Apellidos = reader[3].ToString().ToUpper();
                        Usuario.CorreoElectronico = reader[4].ToString();
                        Usuario.CentroDeCostos = reader[5].ToString();
                        Usuario.Telefono = reader[6].ToString();
                        Usuario.Rol = int.Parse(reader[7].ToString());
                        Usuario.Estado = int.Parse(reader[8].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Usuario;
        }

        public ProyectoMesaDeServicioV2.Models.Usuarios ObtenerUsuarioCorreo(string CORREO)
        {
            ProyectoMesaDeServicioV2.Models.Usuarios Usuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
            try
            {
                String queryString = "SELECT ID, NOMBRE,CORREO_ELECTRONICO, TELEFONO FROM USUARIOS WHERE CORREO_ELECTRONICO='" + CORREO + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Usuario.ID = int.Parse(reader[0].ToString());
                        Usuario.Nombre = reader[1].ToString().ToUpper();
                        Usuario.CorreoElectronico = reader[2].ToString();
                        Usuario.Telefono = reader[3].ToString();
                     
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Usuario;
        }


        public String ActualizarUsuario(int usuario, ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE USUARIOS SET CEDULA = ?,NOMBRE = ? " +
                              " ,APELLIDOS = ? " +
                              "  ,CORREO_ELECTRONICO = ?" +
                              "  ,CENTRO_DE_COSTOS = ?" +
                              "  ,TELEFONO = ? " +
                              "  ,ROL=?" +
                               "  ,ESTADO=?" +
                                "  ,NUMERO_EMPLEADO=?" +
                              " WHERE ID='" + ElUsuario.ID + "'";

            OleDbParameter Cedula = new OleDbParameter("CEDULA", DbType.String);
            OleDbParameter Nombre = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter Apellidos = new OleDbParameter("APELLIDOS", DbType.String);
            OleDbParameter Correo = new OleDbParameter("CORREO_ELECTRONICO", DbType.String);
            OleDbParameter CentroDeCostos = new OleDbParameter("CENTRO_DE_COSTOS", DbType.String);
            OleDbParameter Telefono = new OleDbParameter("TELEFONO", DbType.String);
            OleDbParameter Rol = new OleDbParameter("ROL", DbType.String);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);
            OleDbParameter NumEmpleado = new OleDbParameter("NUMERO_EMPLEADO", DbType.String);

            Cedula.Value = ElUsuario.Cedula;
            Nombre.Value = ElUsuario.Nombre;
            Apellidos.Value = ElUsuario.Apellidos;
            Correo.Value = ElUsuario.CorreoElectronico;
            CentroDeCostos.Value = ElUsuario.CentroDeCostos;
            Telefono.Value = ElUsuario.Telefono;
            Rol.Value = ElUsuario.Rol;
            Estado.Value = ElUsuario.Estado;
            NumEmpleado.Value = ElUsuario.NumeroDeEmpleado;

            cmd.Parameters.Add(Cedula);
            cmd.Parameters.Add(Nombre);
            cmd.Parameters.Add(Apellidos);
            cmd.Parameters.Add(Correo);
            cmd.Parameters.Add(CentroDeCostos);
            cmd.Parameters.Add(Telefono);
            cmd.Parameters.Add(Rol);
            cmd.Parameters.Add(Estado);
            cmd.Parameters.Add(NumEmpleado);

            try
            {
                cmd.ExecuteNonQuery();
                return "Se ha actualizado con éxito.";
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
        public String ActivarInactivarUsuario(int usuario, ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE USUARIOS SET ESTADO = ? " +
                              " WHERE ID='" + ElUsuario.ID + "'";

            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

            Estado.Value = ElUsuario.Estado;

            cmd.Parameters.Add(Estado);

            try
            {
                cmd.ExecuteNonQuery();
                return "Se ha actualizado con éxito.";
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
        public List<Models.Usuarios> ObtenerUsuariosConsultoresActivos()
        {
            List<Models.Usuarios> ListaDeConsultores = new List<Models.Usuarios>();
            try
            {
                String queryString = "EXECUTE CONSULTAR_USUARIO_CONSULTOR_COMERCIAL";


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.Usuarios ElUsuario = new Models.Usuarios();
                        ElUsuario.ID = int.Parse(reader[0].ToString());
                        ElUsuario.Nombre = reader[1].ToString().ToUpper() + " " + reader[2].ToString().ToUpper();
                        ListaDeConsultores.Add(ElUsuario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return ListaDeConsultores;
        }
        public List<Models.Usuarios> ObtenerJefesTecnicos()
        {
            List<Models.Usuarios> ListaDeConsultores = new List<Models.Usuarios>();
            try
            {
                String queryString = "EXECUTE CONSULTAR_USUARIO_JEFE_TECNICO";


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.Usuarios ElUsuario = new Models.Usuarios();
                        ElUsuario.ID = int.Parse(reader[0].ToString());
                        ElUsuario.Nombre = reader[1].ToString().ToUpper() + " " + reader[2].ToString().ToUpper();
                        ListaDeConsultores.Add(ElUsuario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return ListaDeConsultores;
        }
        ///////////////////////////////////////////////////////USUARIOS EXTERNOS
        ///
        public Models.UsuariosExternos EsValidoClienteExterno(string Correo, string Clave)
        {

            Models.UsuariosExternos ElUsuarioLogeado = new Models.UsuariosExternos();
            try
            {
                String queryString = "SELECT ID,ROL,ESTADO FROM USUARIOS_EXTERNOS WHERE CORREO_ELECTRONICO = ? and CLAVE = ?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

                var CorreoElectronico = new OleDbParameter("@CORREO_ELECTRONICO", OleDbType.VarChar) { Value = Correo };
                var ClaveUsuario = new OleDbParameter("@CLAVE", OleDbType.VarChar) { Value = Clave };

                ConexionABaseDeDatos.Parameters.Add(CorreoElectronico);
                ConexionABaseDeDatos.Parameters.Add(ClaveUsuario);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElUsuarioLogeado.Id = int.Parse(reader[0].ToString());
                        ElUsuarioLogeado.Rol = int.Parse(reader[1].ToString());
                        ElUsuarioLogeado.Estado = int.Parse(reader[2].ToString());
                    }
                    else
                    {
                        ElUsuarioLogeado.Rol = 0;
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return ElUsuarioLogeado;

        }
        public void AgregarUsuarioExterno(ProyectoMesaDeServicioV2.Models.UsuariosExternos ElNuevoUsuario)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO USUARIOS_EXTERNOS(CEDULA,NOMBRE,APELLIDOS,EMPRESA,CORREO_ELECTRONICO,CLAVE" +
           ",TELEFONO,FECHA_REGISTRO,ROL,CODIGO_REGISTRO,ESTADO) VALUES(?,?,?,?,?,?,?,?,?,?,?);";

            OleDbParameter Empresa = new OleDbParameter("EMPRESA", DbType.String);
            OleDbParameter Cedula = new OleDbParameter("CEDULA", DbType.String);
            OleDbParameter Nombre = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter Apellidos = new OleDbParameter("APELLIDOS", DbType.String);
            OleDbParameter Correo = new OleDbParameter("CORREO_ELECTRONICO", DbType.String);
            OleDbParameter Clave = new OleDbParameter("CLAVE", DbType.String);
            OleDbParameter Telefono = new OleDbParameter("TELEFONO", DbType.String);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter Rol = new OleDbParameter("ROL", DbType.String);
            OleDbParameter CodigoRegistro = new OleDbParameter("CODIGO_REGISTRO", DbType.String);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);


            Cedula.Value = ElNuevoUsuario.Cedula;
            Nombre.Value = ElNuevoUsuario.Nombre;
            Apellidos.Value = ElNuevoUsuario.Apellidos;
            Empresa.Value = ElNuevoUsuario.Empresa;
            Correo.Value = ElNuevoUsuario.CorreoElectronico;
            Clave.Value = ElNuevoUsuario.Clave;
            Telefono.Value = ElNuevoUsuario.Telefono;
            FechaRegistro.Value = ElNuevoUsuario.FechaRegistro;
            Rol.Value = ElNuevoUsuario.Rol;
            CodigoRegistro.Value = ElNuevoUsuario.CodigoDeRegistro;
            Estado.Value = ElNuevoUsuario.Estado;


            cmd.Parameters.Add(Cedula);
            cmd.Parameters.Add(Nombre);
            cmd.Parameters.Add(Apellidos);
            cmd.Parameters.Add(Empresa);
            cmd.Parameters.Add(Correo);
            cmd.Parameters.Add(Clave);
            cmd.Parameters.Add(Telefono);
            cmd.Parameters.Add(FechaRegistro);
            cmd.Parameters.Add(Rol);
            cmd.Parameters.Add(CodigoRegistro);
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
        public Models.UsuariosExternos ObtenerUsuarioExternoPorCorreo(String CorreoUsuario)
        {


            Models.UsuariosExternos ElUsuario = new Models.UsuariosExternos();

            try
            {
                String queryString = "SELECT ID,CEDULA,NOMBRE,APELLIDOS,EMPRESA,CORREO_ELECTRONICO,TELEFONO,FECHA_REGISTRO" +
                    ",ROL,CODIGO_REGISTRO,ESTADO FROM USUARIOS_EXTERNOS WHERE CORREO_ELECTRONICO='" + CorreoUsuario + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ElUsuario.Id = int.Parse(reader[0].ToString());
                        ElUsuario.Cedula = reader[1].ToString();
                        ElUsuario.Nombre = reader[2].ToString();
                        ElUsuario.Apellidos = reader[3].ToString();
                        ElUsuario.Empresa = reader[4].ToString();
                        ElUsuario.CorreoElectronico = reader[5].ToString();
                        ElUsuario.Telefono = reader[6].ToString();
                        ElUsuario.FechaRegistro = DateTime.Parse(reader[7].ToString());
                        ElUsuario.Rol = int.Parse(reader[8].ToString());
                        ElUsuario.CodigoDeRegistro = reader[9].ToString();
                        ElUsuario.Estado = int.Parse(reader[10].ToString());


                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElUsuario;
        }
        public void CambioDeClaveUsuarioExterno(Models.UsuariosExternos ElUsuario)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE USUARIOS_EXTERNOS SET CLAVE = ? WHERE CORREO_ELECTRONICO='" + ElUsuario.CorreoElectronico + "'";

            OleDbParameter clave = new OleDbParameter("CLAVE", DbType.String);

            clave.Value = ElUsuario.Clave;

            cmd.Parameters.Add(clave);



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
        public List<ProyectoMesaDeServicioV2.Models.Usuarios> ObtenerUsuarioPorPatron(String Patron)
        {
            List<ProyectoMesaDeServicioV2.Models.Usuarios> LaListaDeUsuarios = new List<ProyectoMesaDeServicioV2.Models.Usuarios>();

            try
            {
                String queryString = "SELECT ID,NOMBRE,APELLIDOS,CORREO_ELECTRONICO, CENTRO_DE_COSTOS" +
                    " FROM USUARIOS WHERE NOMBRE LIKE '%" + Patron + "%' and ROL=4 and ESTADO = 1;";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();

                        ElUsuario.ID = int.Parse(reader[0].ToString());
                        ElUsuario.Nombre = reader[1].ToString().ToUpper();
                        ElUsuario.Apellidos = reader[2].ToString().ToUpper();
                        ElUsuario.CorreoElectronico = reader[3].ToString().ToUpper();
                        ElUsuario.CentroDeCostos = reader[4].ToString();
                        LaListaDeUsuarios.Add(ElUsuario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeUsuarios;

        }
        
         public List<ProyectoMesaDeServicioV2.Models.Usuarios> ObtenerUsuarioPorNombre()
        {
            List<ProyectoMesaDeServicioV2.Models.Usuarios> LaListaDeUsuarios = new List<ProyectoMesaDeServicioV2.Models.Usuarios>();

            try
            {
                //String queryString = "SELECT DISTINCT CORREO_ELECTRONICO AS CorreoElectronico, NOMBRE+ ' ' + APELLIDOS AS NOMBRE" +
                //    " FROM USUARIOS";

                String queryString = "SELECT DISTINCT U.CORREO_ELECTRONICO AS CorreoElectronico, U.NOMBRE + ' ' + U.APELLIDOS AS NOMBRE  FROM USUARIOS U JOIN ROLES_USUARIOS RU ON U.ID = RU.ID_USUARIO WHERE RU.ID_ROL >=1";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();

                        
                        ElUsuario.Nombre = reader[0].ToString().ToUpper();
                        ElUsuario.CorreoElectronico = reader[1].ToString().ToUpper();
                      
                        LaListaDeUsuarios.Add(ElUsuario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeUsuarios;

        }
        public List<ProyectoMesaDeServicioV2.Models.Usuarios> ObtenerUsuarioPorNombreSGS()
        {
            List<ProyectoMesaDeServicioV2.Models.Usuarios> LaListaDeUsuarios = new List<ProyectoMesaDeServicioV2.Models.Usuarios>();

            try
            {
                //String queryString = "SELECT DISTINCT CORREO_ELECTRONICO AS CorreoElectronico, NOMBRE+ ' ' + APELLIDOS AS NOMBRE" +
                //    " FROM USUARIOS";

                String queryString = "SELECT DISTINCT U.CORREO_ELECTRONICO AS CorreoElectronico, U.NOMBRE + ' ' + U.APELLIDOS AS NOMBRE  FROM USUARIOS U JOIN ROLES_USUARIOS RU ON U.ID = RU.ID_USUARIO WHERE RU.ID_ROL >=1 AND CENTRO_DE_COSTOS in('1710', '1715','1719','0710','0705') ORDER BY NOMBRE";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();


                        ElUsuario.Nombre = reader[0].ToString().ToUpper();
                        ElUsuario.CorreoElectronico = reader[1].ToString();

                        LaListaDeUsuarios.Add(ElUsuario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeUsuarios;

        }
        public List<ProyectoMesaDeServicioV2.Models.Usuarios> ObtenerNombreUsuarioPorCola(int IdUsuario, string Cola)
        {
            List<ProyectoMesaDeServicioV2.Models.Usuarios> LaListaDeUsuarios = new List<ProyectoMesaDeServicioV2.Models.Usuarios>();

            try
            {
                conexion.Open();

                OleDbCommand _cmd = new OleDbCommand();
                _cmd.Connection = conexion;
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "ObtenerListaUsuariosPorCola";
                _cmd.Parameters.AddWithValue("@ID_USUARIO", IdUsuario);
                _cmd.Parameters.AddWithValue("@CENTRO_DE_COSTOS", Cola);

                OleDbDataReader reader = _cmd.ExecuteReader();

                while (reader.Read())
                {
                    ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();

                    ElUsuario.Nombre = reader[0].ToString().ToUpper();
                    ElUsuario.CorreoElectronico = reader[1].ToString();

                    LaListaDeUsuarios.Add(ElUsuario);
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeUsuarios;

        }
        public String CambioDeEstado(ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE USUARIOS SET ESTADO = ? WHERE ID='" + ElUsuario.ID + "'";

            OleDbParameter EstadoCliente = new OleDbParameter("ESTADO", DbType.String);

            EstadoCliente.Value = ElUsuario.Estado;


            cmd.Parameters.Add(EstadoCliente);

            try
            {
                cmd.ExecuteNonQuery();
                return "Se ha actualizado con éxito.";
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

        //consulta para traer el id del tecnico por el usuario

        public Models.Tecnico ObtenerTecnicoUsuarioPorCorreo(String CorreoUsuario)
        {


            Models.Tecnico ElTecnico = new Models.Tecnico();

            try
            {
                String queryString = " SELECT t.ID as CODIGO_TECNICO " +
                   " FROM USUARIOS u" +
                   " inner join TECNICO t on u.ID = t.FK_ID_USUARIO" +
                   " WHERE u.CORREO_ELECTRONICO='" + CorreoUsuario + "';";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ElTecnico.ID = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElTecnico;
        }

        public int UsuarioRolCliente(int IdUsuario)
        {

           int RolUsuario = 0;
            try
            {

                String queryString = "SELECT TOP 1 ID_ROL FROM ROLES_USUARIOS WHERE ID_USUARIO = " + IdUsuario + " AND ID_ROL IN (8,13, 14)";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        RolUsuario = int.Parse(reader[0].ToString());
                    }
                    else
                    {
                        RolUsuario = 0;
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return RolUsuario;

        }

        #region Private Methods
        private ProyectoMesaDeServicioV2.Models.Usuarios LoadUsuariosNombre(IDataReader ReadyUsuario)
        {
            return new ProyectoMesaDeServicioV2.Models.Usuarios
            {
                Nombre = Convert.ToString(ReadyUsuario["Nombre"]).ToUpper(),
                CorreoElectronico = Convert.ToString(ReadyUsuario["CorreoElectronico"]).ToUpper()

            };
        }
        #endregion

    }
}
