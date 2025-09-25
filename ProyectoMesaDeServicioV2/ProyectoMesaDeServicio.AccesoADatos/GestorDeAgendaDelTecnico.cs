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
    public class GestorDeAgendaDelTecnico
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

        public ProyectoMesaDeServicioV2.Models.AgendaDelTecnico ObtenerAgendaDelTecnicoPorNumeroDeTiquete(int NumeroDeTiquete)
        {
            ProyectoMesaDeServicioV2.Models.AgendaDelTecnico LaAgendaDelTecnico = new Models.AgendaDelTecnico();
            try
            {
                String queryString = "SELECT ID,ID_TECNICO,NUMERO_TIQUETE,FECHA_INICIO,FECHA_FINAL,ESTADO FROM AGENDA_TECNICO WHERE NUMERO_TIQUETE='" + NumeroDeTiquete + "' AND (ESTADO = 1 OR ESTADO =2);";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                      

                        LaAgendaDelTecnico.Id = int.Parse(reader[0].ToString());
                        LaAgendaDelTecnico.IdTecnico = int.Parse(reader[1].ToString());
                        LaAgendaDelTecnico.NumeroDeTiquete = int.Parse(reader[2].ToString());
                        LaAgendaDelTecnico.FechaInicio = DateTime.Parse(reader[3].ToString());
                        LaAgendaDelTecnico.FechaFinal = DateTime.Parse(reader[4].ToString());
                        LaAgendaDelTecnico.Estado = int.Parse(reader[5].ToString());
                
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaAgendaDelTecnico;
        }

        public ProyectoMesaDeServicioV2.Models.AgendaDelTecnico ObtenerAgendaDelTecnicoPorNumeroDeTiqueteEIdTecnico(int NumeroDeTiquete, int IdTecnico)
        {
            ProyectoMesaDeServicioV2.Models.AgendaDelTecnico LaAgendaDelTecnico = new Models.AgendaDelTecnico();
            try
            {
                String queryString = "SELECT ID,ID_TECNICO,NUMERO_TIQUETE,FECHA_INICIO,FECHA_FINAL,ESTADO FROM AGENDA_TECNICO WHERE NUMERO_TIQUETE='" + NumeroDeTiquete + "' AND ID_TECNICO='"+IdTecnico+"' AND (ESTADO = 1 OR ESTADO =2);";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {


                        LaAgendaDelTecnico.Id = int.Parse(reader[0].ToString());
                        LaAgendaDelTecnico.IdTecnico = int.Parse(reader[1].ToString());
                        LaAgendaDelTecnico.NumeroDeTiquete = int.Parse(reader[2].ToString());
                        LaAgendaDelTecnico.FechaInicio = DateTime.Parse(reader[3].ToString());
                        LaAgendaDelTecnico.FechaFinal = DateTime.Parse(reader[4].ToString());
                        LaAgendaDelTecnico.Estado = int.Parse(reader[5].ToString());

                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaAgendaDelTecnico;
        }

        public ProyectoMesaDeServicioV2.Models.AgendaDelTecnico ObtenerAgendaDelTecnicoPorNumeroDeTiqueteYIdTecnico(int NumeroDeTiquete, int IdTecnico)
        {
            ProyectoMesaDeServicioV2.Models.AgendaDelTecnico LaAgendaDelTecnico = new Models.AgendaDelTecnico();
            try
            {
                String queryString = "SELECT ID,ID_TECNICO,NUMERO_TIQUETE,FECHA_INICIO,FECHA_FINAL,ESTADO FROM AGENDA_TECNICO WHERE NUMERO_TIQUETE='" + NumeroDeTiquete + "' AND ID_TECNICO='" + IdTecnico + "' AND (ESTADO = 1 OR ESTADO =2);";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {


                        LaAgendaDelTecnico.Id = int.Parse(reader[0].ToString());
                        LaAgendaDelTecnico.IdTecnico = int.Parse(reader[1].ToString());
                        LaAgendaDelTecnico.NumeroDeTiquete = int.Parse(reader[2].ToString());
                        LaAgendaDelTecnico.FechaInicio = DateTime.Parse(reader[3].ToString());
                        LaAgendaDelTecnico.FechaFinal = DateTime.Parse(reader[4].ToString());
                        LaAgendaDelTecnico.Estado = int.Parse(reader[5].ToString());

                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaAgendaDelTecnico;
        }

        public List<ProyectoMesaDeServicioV2.Models.AgendaDelTecnico> ObtenerAgendaDelTecnico (int IdTecnico)
        {
            List<Models.AgendaDelTecnico> LaListaDeAgendaDelTecnico = new List<Models.AgendaDelTecnico>();
            try
            {
                String queryString = "SELECT ID,ID_TECNICO,NUMERO_TIQUETE,FECHA_INICIO,FECHA_FINAL,ESTADO FROM AGENDA_TECNICO WHERE ID_TECNICO='"+IdTecnico+"' AND (ESTADO = 1 OR ESTADO =2);";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.AgendaDelTecnico LaAgendaDelTecnico = new Models.AgendaDelTecnico();

                        LaAgendaDelTecnico.Id = int.Parse(reader[0].ToString());
                        LaAgendaDelTecnico.IdTecnico = int.Parse(reader[1].ToString());
                        LaAgendaDelTecnico.NumeroDeTiquete = int.Parse(reader[2].ToString());
                        LaAgendaDelTecnico.FechaInicio = DateTime.Parse(reader[3].ToString());
                        LaAgendaDelTecnico.FechaFinal = DateTime.Parse(reader[4].ToString());
                        LaAgendaDelTecnico.Estado = int.Parse(reader[5].ToString());
                        LaListaDeAgendaDelTecnico.Add(LaAgendaDelTecnico);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAgendaDelTecnico;
        }

        public void Agregar(ProyectoMesaDeServicioV2.Models.AgendaDelTecnico LaNuevaAsignacionEnAgenda)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO AGENDA_TECNICO(ID_TECNICO,NUMERO_TIQUETE,FECHA_INICIO, FECHA_FINAL, ESTADO) VALUES (?,?,?,?,?)";

            OleDbParameter IdTecnico = new OleDbParameter("ID_TECNICO", DbType.Int64);
            OleDbParameter NumeroDeTiquete = new OleDbParameter("NUMERO_TIQUETE", DbType.Int64);
            OleDbParameter FechaDeInicio = new OleDbParameter("FECHA_INICIO", DbType.DateTime);
            OleDbParameter FechaDeFinal = new OleDbParameter("FECHA_FINAL", DbType.DateTime);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);


            IdTecnico.Value = LaNuevaAsignacionEnAgenda.IdTecnico;
            NumeroDeTiquete.Value = LaNuevaAsignacionEnAgenda.NumeroDeTiquete;
            FechaDeInicio.Value = LaNuevaAsignacionEnAgenda.FechaInicio;
            FechaDeFinal.Value = LaNuevaAsignacionEnAgenda.FechaFinal;
            Estado.Value = LaNuevaAsignacionEnAgenda.Estado;

            cmd.Parameters.Add(IdTecnico);
            cmd.Parameters.Add(NumeroDeTiquete);
            cmd.Parameters.Add(FechaDeInicio);
            cmd.Parameters.Add(FechaDeFinal);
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

        public void CambiarEstado(Models.AgendaDelTecnico LaAgendaDelTecnico)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE AGENDA_TECNICO SET ESTADO = ?  WHERE ID='" + LaAgendaDelTecnico.Id + "'";

            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

            Estado.Value = LaAgendaDelTecnico.Estado;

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

        public void CambiarEstadoEnEliminacion(Models.AgendaDelTecnico LaAgendaDelTecnico)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE AGENDA_TECNICO SET ESTADO = ?  WHERE ID='" + LaAgendaDelTecnico.Id + "' AND ID_TECNICO='"+LaAgendaDelTecnico.IdTecnico+"';";

            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

            Estado.Value = LaAgendaDelTecnico.Estado;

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

        public void ActualizarAgenda(Models.AgendaDelTecnico LaAgendaDelTecnico)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE AGENDA_TECNICO SET FECHA_INICIO = ?, FECHA_FINAL=?  WHERE ID='" + LaAgendaDelTecnico.Id + "';";

            OleDbParameter FechaInicio = new OleDbParameter("FECHA_INICIO", DbType.DateTime);
            OleDbParameter FechaFinal = new OleDbParameter("FECHA_FINAL", DbType.DateTime);

            FechaInicio.Value = LaAgendaDelTecnico.FechaInicio;
            FechaFinal.Value = LaAgendaDelTecnico.FechaFinal;

            cmd.Parameters.Add(FechaInicio);
            cmd.Parameters.Add(FechaFinal);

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
    }
}
