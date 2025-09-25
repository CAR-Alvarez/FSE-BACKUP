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
   public class GestorDeContratos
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
        public ProyectoMesaDeServicioV2.Models.Contrato ObtenerContrato(String NumeroDeContrato)
        {
            ProyectoMesaDeServicioV2.Models.Contrato Contrato = new ProyectoMesaDeServicioV2.Models.Contrato();

            try
            {
                String queryString = "SELECT ID, ID_CLIENTE,SLA FROM CONTRATOS WHERE NUMERO_CONTRATO='" + NumeroDeContrato+"';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                    

                        Contrato.Id = int.Parse(reader[0].ToString());
                        Contrato.IdCliente = int.Parse(reader[1].ToString());
                        Contrato.TiempoDeDuracion = reader[2].ToString();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Contrato;
        }

        public ProyectoMesaDeServicioV2.Models.Contrato ObtenerContratoPorCodigoJdeDelCliente(int IdCliente)
        {
            ProyectoMesaDeServicioV2.Models.Contrato Contrato = new ProyectoMesaDeServicioV2.Models.Contrato();

            try
            {
                String queryString = "SELECT ID, ID_CLIENTE,SLA FROM CONTRATOS WHERE ID_CLIENTE='" + IdCliente + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {


                        Contrato.Id = int.Parse(reader[0].ToString());
                        Contrato.IdCliente = int.Parse(reader[1].ToString());
                        Contrato.TiempoDeDuracion = reader[2].ToString();
                        Contrato.Numero = reader[3].ToString();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Contrato;
        }

        public List<ProyectoMesaDeServicioV2.Models.Contrato> ObtenerContratosDelCliente(int idCliente)
        {

            List<Models.Contrato> LaListaDeContratos = new List<Models.Contrato>();
            try
            {
                String queryString = "SELECT ID, ID_CLIENTE,NUMERO_CONTRATO,DETALLE,SLA," +
                    "SECTOR,ID_PROYECTO,ESTADO " +
                    "FROM CONTRATOS WHERE ID_CLIENTE='" + idCliente + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.Contrato Contrato = new ProyectoMesaDeServicioV2.Models.Contrato();
                        Contrato.Id = int.Parse(reader[0].ToString());
                        Contrato.IdCliente = int.Parse(reader[1].ToString());
                        Contrato.Numero = reader[2].ToString().ToUpper();
                        Contrato.Detalle = reader[3].ToString().ToUpper();
                        Contrato.TiempoDeDuracion = reader[4].ToString().ToUpper(); ;
                        Contrato.Sector = reader[5].ToString().ToUpper();
                        Contrato.IdProyecto = int.Parse(reader[6].ToString());
                        Contrato.Estado = int.Parse(reader[7].ToString());
                        LaListaDeContratos.Add(Contrato);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeContratos;
        }

        public ProyectoMesaDeServicioV2.Models.Contrato Obtener_Contrato(String NumeroDeContrato)
        {
            ProyectoMesaDeServicioV2.Models.Contrato Contrato = new ProyectoMesaDeServicioV2.Models.Contrato();

            try
            {
                String queryString = "SELECT ID, ID_CLIENTE,SLA FROM CONTRATOS WHERE NUMERO_CONTRATO='" + NumeroDeContrato + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {


                        Contrato.Id = int.Parse(reader[0].ToString());
                        Contrato.IdCliente = int.Parse(reader[1].ToString());
                        Contrato.TiempoDeDuracion = reader[2].ToString();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Contrato;
        }

        public List<ProyectoMesaDeServicioV2.Models.Contrato> ObtenerTodosLosContratos()
        {
            List<ProyectoMesaDeServicioV2.Models.Contrato> ListaDeContratos = new List<ProyectoMesaDeServicioV2.Models.Contrato>();

            try
            {
                String queryString = "SELECT C.ID, C.NUMERO_CONTRATO, C.ID_CLIENTE, CL.NOMBRE_EMPRESA, C.SLA, C.FECHA_DE_INICIO, " +
                                     "C.FECHA_FINALIZACION FROM CONTRATOS C JOIN CLIENTE CL ON C.ID_CLIENTE = CL.ID ORDER BY C.NUMERO_CONTRATO; ";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.Contrato Contrato = new ProyectoMesaDeServicioV2.Models.Contrato();

                        Contrato.Id = int.Parse(reader[0].ToString());
                        Contrato.Numero = reader[1].ToString();
                        Contrato.IdCliente = int.Parse(reader[2].ToString());
                        Contrato.Cliente = reader[3].ToString();
                        Contrato.TiempoDeDuracion = reader[4].ToString();
                        Contrato.FechaDeRegistro = DateTime.Parse(reader[5].ToString());
                        Contrato.FechaFinalizacion = DateTime.Parse(reader[6].ToString());
                        ListaDeContratos.Add(Contrato);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return ListaDeContratos;
        }

        public String CambioDeEstado(int Id, int Estado)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE CONTRATOS SET ESTADO = " + Estado + " WHERE Id = " + Id;
            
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

        public String ActualizarContrato(Models.Contrato ElContrato)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE CONTRATO SET NUMERO_CONTRATO = ?" +
                              "  ,ID_CLIENTE = ?" +
                              "  ,SLA = ?" +
                              "  ,FECHA_DE_INICIO = ? " +
                              "  ,FECHA_FINALIZACION = ? " +
                              "  ,DETALLE = ? " +
                              "  ,ESTADO = ?  WHERE ID= " + ElContrato.Id;

            OleDbParameter Numero_Contrato = new OleDbParameter("NUMERO_CONTRATO", DbType.String);
            OleDbParameter Cliente = new OleDbParameter("ID_CLIENTE", DbType.Int32);
            OleDbParameter SLA = new OleDbParameter("SLA", DbType.String);
            OleDbParameter FechaInicio = new OleDbParameter("FECHA_DE_INICIO", DbType.DateTime);
            OleDbParameter FechaFin = new OleDbParameter("FECHA_FINALIZACION", DbType.DateTime);
            OleDbParameter Detalle = new OleDbParameter("DETALLE", DbType.String);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);


            Numero_Contrato.Value = ElContrato.Numero;
            Cliente.Value = ElContrato.IdCliente;
            SLA.Value = ElContrato.TiempoDeDuracion;
            FechaInicio.Value = ElContrato.FechaDeRegistro;
            FechaFin.Value = ElContrato.FechaFinalizacion;
            Detalle.Value = ElContrato.Detalle;
            Estado.Value = ElContrato.Estado;


            cmd.Parameters.Add(Numero_Contrato);
            cmd.Parameters.Add(Cliente);
            cmd.Parameters.Add(SLA);
            cmd.Parameters.Add(FechaInicio);
            cmd.Parameters.Add(FechaFin);
            cmd.Parameters.Add(Detalle);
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

        public ProyectoMesaDeServicioV2.Models.Contrato ObtenerContratoPorID(int id)
        {
            ProyectoMesaDeServicioV2.Models.Contrato Contrato = new ProyectoMesaDeServicioV2.Models.Contrato();

            try
            {
                String queryString = "SELECT C.ID, C.NUMERO_CONTRATO, C.ID_CLIENTE, CL.NOMBRE_EMPRESA, C.SLA, C.FECHA_DE_INICIO, " +
                                     "C.FECHA_FINALIZACION FROM CONTRATOS C JOIN CLIENTE CL ON C.ID_CLIENTE = CL.ID " +
                                     " WHERE C.ID = " + id + " ORDER BY C.NUMERO_CONTRATO; ";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {


                        Contrato.Id = int.Parse(reader[0].ToString());
                        Contrato.Numero = reader[1].ToString();
                        Contrato.IdCliente = int.Parse(reader[2].ToString());
                        Contrato.Cliente = reader[3].ToString();
                        Contrato.TiempoDeDuracion = reader[4].ToString();
                        Contrato.FechaDeRegistro = DateTime.Parse(reader[5].ToString());
                        Contrato.FechaFinalizacion = DateTime.Parse(reader[6].ToString());
                        
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Contrato;
        }
    }
}
