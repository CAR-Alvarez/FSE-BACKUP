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
    public class GestorDeClientes
    {
        static String Cadena = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);

        static String CadenaInv = ConfigurationManager.ConnectionStrings["InventariosEquiposConection"].ConnectionString;
        public OleDbConnection conexion_inventario = new OleDbConnection(CadenaInv);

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

        public ProyectoMesaDeServicioV2.Models.Cliente ObtenerCliente(int id)
        {
            ProyectoMesaDeServicioV2.Models.Cliente Cliente = new ProyectoMesaDeServicioV2.Models.Cliente();
            try
            {
                String queryString = "SELECT c.ID,c.NOMBRE_EMPRESA,c.CEDULA,c.DIRECCION_EXACTA,c.FECHA_REGISTRO,c.ESTADO, c.CODIGO_JDE, UPPER(e.NOMBRE) as NOMBRE_ESTADO " +
                    "FROM CLIENTE c JOIN ESTADOS e ON c.ESTADO = e.VALOR WHERE c.id = " +id + " AND e.OBJETO = 'General';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Cliente.Id = int.Parse(reader[0].ToString());
                        Cliente.Nombre = reader[1].ToString().ToUpper();
                        Cliente.Cedula = reader[2].ToString().ToUpper();
                        Cliente.DireccionExacta = reader[3].ToString().ToUpper();
                        Cliente.FechaRegistro = DateTime.Parse(reader[4].ToString());
                        Cliente.Estado = int.Parse(reader[5].ToString());
                        Cliente.CodigoJDE = reader[6].ToString();
                        Cliente.NombreEstado = reader[7].ToString();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Cliente;
        }

        public ProyectoMesaDeServicioV2.Models.Cliente ObtenerClientePorCodigoJDE(String CodigoJDE)
        {
            ProyectoMesaDeServicioV2.Models.Cliente Cliente = new ProyectoMesaDeServicioV2.Models.Cliente();
            try
            {
                String queryString = "SELECT ID,NOMBRE_EMPRESA,CEDULA,DIRECCION_EXACTA,FECHA_REGISTRO,ESTADO,CODIGO_JDE FROM CLIENTE WHERE CODIGO_JDE='" + CodigoJDE + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Cliente.Id = int.Parse(reader[0].ToString());
                        Cliente.Nombre = reader[1].ToString().ToUpper();
                        Cliente.Cedula = reader[2].ToString().ToUpper();
                        Cliente.DireccionExacta = reader[3].ToString().ToUpper();
                        Cliente.FechaRegistro = DateTime.Parse(reader[4].ToString());
                        Cliente.Estado = int.Parse(reader[5].ToString());
                        Cliente.CodigoJDE = reader[6].ToString().ToUpper();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Cliente;
        }

        public List<ProyectoMesaDeServicioV2.Models.Cliente> ObtenerTodosLosClientes()
        {
            List<ProyectoMesaDeServicioV2.Models.Cliente> LaListaDeClientes = new List<ProyectoMesaDeServicioV2.Models.Cliente>();

            try
            {
                String queryString = "SELECT ID,NOMBRE_EMPRESA,CEDULA,DIRECCION_EXACTA,FECHA_REGISTRO,ESTADO,CODIGO_JDE FROM CLIENTE";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Cliente Cliente = new ProyectoMesaDeServicioV2.Models.Cliente();

                        Cliente.Id = int.Parse(reader[0].ToString());
                        Cliente.Nombre = reader[1].ToString().ToUpper();
                        Cliente.Cedula = reader[2].ToString().ToUpper();
                        Cliente.DireccionExacta = reader[3].ToString().ToUpper();
                        Cliente.FechaRegistro = DateTime.Parse(reader[4].ToString());
                        Cliente.Estado = int.Parse(reader[5].ToString());
                        Cliente.CodigoJDE = reader[6].ToString();
                        LaListaDeClientes.Add(Cliente);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeClientes;

        }

        public String ObtenerCodigoJDE(String NombreDeEmpresa) {
            ProyectoMesaDeServicioV2.Models.Cliente Cliente = new ProyectoMesaDeServicioV2.Models.Cliente();
            try
            {
                String queryString = "SELECT TOP 1 CODIGO_JDE FROM CLIENTE WHERE NOMBRE_EMPRESA LIKE'%" + NombreDeEmpresa + "%';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Cliente.CodigoJDE = reader[0].ToString();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Cliente.CodigoJDE;

        }
        public List<ProyectoMesaDeServicioV2.Models.Contactos> ObtenerTodosLosContactos(int IdCliente)
        {
            List<ProyectoMesaDeServicioV2.Models.Contactos> LaListaDeContactos = new List<ProyectoMesaDeServicioV2.Models.Contactos>();

            try
            {
                String queryString = "SELECT ID,NOMBRE,APELLIDOS,CORREO,ID_CLIENTE,ESTADO FROM CONTACTOS WHERE ID_CLIENTE='"+ IdCliente + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Contactos ElContacto = new ProyectoMesaDeServicioV2.Models.Contactos();

                        ElContacto.Id = int.Parse(reader[0].ToString());
                        ElContacto.Nombre = reader[1].ToString().ToUpper();
                        ElContacto.Apellidos = reader[2].ToString().ToUpper();
                        ElContacto.Correo = reader[3].ToString().ToUpper();
                        ElContacto.IdCliente = int.Parse(reader[4].ToString());
                        ElContacto.Estado = int.Parse(reader[5].ToString());
                        LaListaDeContactos.Add(ElContacto);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeContactos;

        }
        
        public List<ProyectoMesaDeServicioV2.Models.TelefonosDeClientes> ObtenerTodosLosTelefonosDeContactos(int IdCliente)
        {
            List<ProyectoMesaDeServicioV2.Models.TelefonosDeClientes> LaListaDeTelefonos = new List<ProyectoMesaDeServicioV2.Models.TelefonosDeClientes>();

            try
            {
                String queryString = "SELECT ID,TELEFONO,ID_CLIENTE,EXTENSION,EXTENSION_ALTERNATIVA,ESTADO FROM TELEFONOS WHERE ID_CLIENTE='" + IdCliente + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.TelefonosDeClientes ElTelefono = new ProyectoMesaDeServicioV2.Models.TelefonosDeClientes();

                        ElTelefono.Id = int.Parse(reader[0].ToString());
                        ElTelefono.Telefono = reader[1].ToString();
                        ElTelefono.IdCliente = int.Parse(reader[2].ToString());                       
                        ElTelefono.Extension = int.Parse(reader[3].ToString());
                        ElTelefono.ExtensionAlternativa = int.Parse(reader[4].ToString());
                        ElTelefono.Estado = int.Parse(reader[5].ToString());
                        LaListaDeTelefonos.Add(ElTelefono);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTelefonos;

        }

        public String AgregarCliente(ProyectoMesaDeServicioV2.Models.Cliente ElNuevoCliente)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO CLIENTE (CEDULA, NOMBRE_EMPRESA" +
                              ",DIRECCION_EXACTA,FECHA_REGISTRO,ESTADO,CODIGO_JDE) VALUES(?,?,?,?,1,?)";

            OleDbParameter Cedula = new OleDbParameter("CEDULA", DbType.String);
            OleDbParameter Nombre = new OleDbParameter("NOMBRE_EMPRESA", DbType.String);
            OleDbParameter DireccionExacta = new OleDbParameter("DIRECCION_EXACTA", DbType.String);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            
            OleDbParameter CodigoJDE = new OleDbParameter("CODIGO_JDE", DbType.String);

            Cedula.Value = ElNuevoCliente.Cedula;
            Nombre.Value = ElNuevoCliente.Nombre;
            DireccionExacta.Value = ElNuevoCliente.DireccionExacta;
            FechaRegistro.Value = ElNuevoCliente.FechaRegistro;
       
            CodigoJDE.Value = ElNuevoCliente.CodigoJDE;

            cmd.Parameters.Add(Cedula);
            cmd.Parameters.Add(Nombre);
            cmd.Parameters.Add(DireccionExacta);
            cmd.Parameters.Add(FechaRegistro);
  
            cmd.Parameters.Add(CodigoJDE);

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

        public String ActualizarCliente(Models.Cliente ElCliente)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE CLIENTE SET NOMBRE_EMPRESA = ?"+
                              "  ,CEDULA = ?" +
                              "  ,DIRECCION_EXACTA = ?" +
                              "  ,CODIGO_JDE = ? " +
                              "  ,ESTADO = ?  WHERE CODIGO_JDE='" + ElCliente.CodigoJDE + "'";

            OleDbParameter Nombre = new OleDbParameter("NOMBRE_EMPRESA", DbType.String);
            OleDbParameter Cedula = new OleDbParameter("CEDULA", DbType.String);
            OleDbParameter DireccionExacta = new OleDbParameter("DIRECCION_EXACTA", DbType.String);
            OleDbParameter CodigoJDE = new OleDbParameter("CODIGO_JDE", DbType.String);
            OleDbParameter EstadoCliente = new OleDbParameter("ESTADO", DbType.Int32);


            Nombre.Value = ElCliente.Nombre;
            Cedula.Value = ElCliente.Cedula;
            DireccionExacta.Value = ElCliente.DireccionExacta;
            CodigoJDE.Value = ElCliente.CodigoJDE;
            EstadoCliente.Value = ElCliente.Estado;


            cmd.Parameters.Add(Nombre);
            cmd.Parameters.Add(Cedula);
            cmd.Parameters.Add(DireccionExacta);
            cmd.Parameters.Add(CodigoJDE);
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

        public String CambioDeEstado(ProyectoMesaDeServicioV2.Models.Cliente ElCliente)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE CLIENTE SET ESTADO = ? WHERE CODIGO_JDE='" + ElCliente.CodigoJDE + "'";

            OleDbParameter EstadoCliente = new OleDbParameter("ESTADO", DbType.String);

            EstadoCliente.Value = ElCliente.Estado;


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

        public List<ProyectoMesaDeServicioV2.Models.Cliente> ObtenerClientesPorPatron(String Patron)
        {
            List<ProyectoMesaDeServicioV2.Models.Cliente> LaListaDeClientes = new List<ProyectoMesaDeServicioV2.Models.Cliente>();

            try
            {
                String queryString = "SELECT ID,NOMBRE_EMPRESA,CEDULA,DIRECCION_EXACTA,FECHA_REGISTRO,ESTADO,CODIGO_JDE, ISNULL((SELECT CASE WHEN COUNT(*) > 1 " +
                                     "THEN (SELECT SLA FROM SLA WHERE FK_ID_CLIENTE = C.ID AND PRIORIDAD LIKE '%MEDIO%') ELSE (SELECT SLA FROM SLA WHERE FK_ID_CLIENTE = C.ID) END FROM SLA WHERE FK_ID_CLIENTE = C.ID),0) AS SLA FROM CLIENTE C " +
                                     "WHERE  ESTADO = 1 AND  NOMBRE_EMPRESA LIKE '%" + Patron+ "%' OR CEDULA = '" + Patron + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Cliente Cliente = new ProyectoMesaDeServicioV2.Models.Cliente();

                        Cliente.Id = int.Parse(reader[0].ToString());
                        Cliente.Nombre = reader[1].ToString().ToUpper();
                        Cliente.Cedula = reader[2].ToString().ToUpper();
                        Cliente.DireccionExacta = reader[3].ToString().ToUpper();
                        Cliente.FechaRegistro = DateTime.Parse(reader[4].ToString());
                        Cliente.Estado = int.Parse(reader[5].ToString());
                        Cliente.CodigoJDE = reader[6].ToString();
                        Cliente.Sla = double.Parse(reader[7].ToString());
                        LaListaDeClientes.Add(Cliente);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeClientes;

        }

        public ProyectoMesaDeServicioV2.Models.Cliente ObtenerClientesPorNombre(String Patron)
        {
           ProyectoMesaDeServicioV2.Models.Cliente Cliente = new ProyectoMesaDeServicioV2.Models.Cliente();

            try
            {
                String queryString = "SELECT TOP 1 ID,NOMBRE_EMPRESA,CEDULA,DIRECCION_EXACTA,FECHA_REGISTRO,ESTADO,CODIGO_JDE FROM CLIENTE " +
                    "WHERE NOMBRE_EMPRESA LIKE '%" + Patron + "%';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        
                        Cliente.Id = int.Parse(reader[0].ToString());
                        Cliente.Nombre = reader[1].ToString().ToUpper();
                        Cliente.Cedula = reader[2].ToString().ToUpper();
                        Cliente.DireccionExacta = reader[3].ToString().ToUpper();
                        Cliente.FechaRegistro = DateTime.Parse(reader[4].ToString());
                        Cliente.Estado = int.Parse(reader[5].ToString());
                        Cliente.CodigoJDE = reader[6].ToString();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Cliente;

        }

        public List<Models.Contrato> ObtenerContratosporUsuarios(int IdUsuario)
        {
            List<Models.Contrato> LaListaContratos = new List<Models.Contrato>();
            try
            {
                String queryString = "SELECT I.NOMBRE_EMPRESA + ' - ' + C.NUMERO_CONTRATO, C.NUMERO_CONTRATO FROM CONTRATOS C JOIN CLIENTE I ON C.ID_CLIENTE = I.ID " +
                                     "WHERE I.ID IN(SELECT FK_ID_CLIENTE FROM USUARIOS_CLIENTES_PROYECTOS WHERE FK_USUARIO_ID = " + IdUsuario + ")";
                conexion.Open();

                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Contrato ElContrato = new Models.Contrato();
                        ElContrato.Detalle = reader[0].ToString();
                        ElContrato.Numero = reader[1].ToString();
                        LaListaContratos.Add(ElContrato);
                    }
                }
                
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaContratos;
        }
        public List<Models.Contrato> ObtenerContratospor_Contrato(int Rol)
        {
            List<Models.Contrato> LaListaContratos = new List<Models.Contrato>();
            try
            {
                String queryString = "SELECT CASE WHEN C.NUMERO_CONTRATO = 'AC-002-14' THEN 'EBAIS' "+
                                      "  WHEN C.NUMERO_CONTRATO = 'AC-027-17' THEN 'EDUS Hospitales' END" +
                                      "  + ' - ' + C.NUMERO_CONTRATO, C.NUMERO_CONTRATO" +
                                      "  FROM CONTRATOS C" +
                                      "  JOIN CLIENTE I ON C.ID_CLIENTE = I.ID" +
                                      "  WHERE I.ID IN(SELECT FK_ID_CLIENTE FROM USUARIOS_CLIENTES_PROYECTOS WHERE FK_USUARIO_ID ="+Rol+" )";
                conexion.Open();

                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Contrato ElContrato = new Models.Contrato();
                        ElContrato.Detalle = reader[0].ToString();
                        ElContrato.Numero = reader[1].ToString();
                        LaListaContratos.Add(ElContrato);
                    }
                }

                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaContratos;
        }

        public double ObtenerSlaPorPrioridad(String Prioridad, String Cliente)
        {
            double SLA = 0;

            try
            {
                String queryString = "SELECT CASE WHEN COUNT(*) > 1 THEN(SELECT SLA FROM SLA WHERE PRIORIDAD = '" + Prioridad + "' " +
                                     "AND FK_ID_CLIENTE = (SELECT ID FROM CLIENTE WHERE NOMBRE_EMPRESA = '" + Cliente + "')) ELSE " +
                                     "(SELECT SLA FROM SLA WHERE FK_ID_CLIENTE = (SELECT ID FROM CLIENTE WHERE NOMBRE_EMPRESA = '" + Cliente + "')) " +
                                     "END AS SLA FROM SLA WHERE FK_ID_CLIENTE = (SELECT ID FROM CLIENTE WHERE NOMBRE_EMPRESA = '"+ Cliente + "')";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        SLA = double.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return SLA;

        }

    }
}
