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
    public class GestorDeSubTiquetes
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
        public List<Models.SubTiquetes.ServiciosParaSubTiquetes> ObtenerServiciosSolicitados(int NumeroDeSolicitud)
        {

            List<Models.SubTiquetes.ServiciosParaSubTiquetes> LaListaDeServicios = new List<Models.SubTiquetes.ServiciosParaSubTiquetes>();
            try
            {

                String queryString = "EXECUTE OBTENER_SERVICIOS_PARA_CREAR_TIQUETE ?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);


                var Solicitud = new OleDbParameter("@NUMERO_SOLICITUD", OleDbType.Integer) { Value = NumeroDeSolicitud };

                ConexionABaseDeDatos.Parameters.Add(Solicitud);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.SubTiquetes.ServiciosParaSubTiquetes ElServicio = new Models.SubTiquetes.ServiciosParaSubTiquetes();
                        ElServicio.IdCola = int.Parse(reader[0].ToString());
                        ElServicio.NombreCola = reader[1].ToString();
                        ElServicio.IdServicio = int.Parse(reader[2].ToString());
                        ElServicio.NombreDelServicio = reader[3].ToString();
                        ElServicio.Responsable = reader[4].ToString() + " "+ reader[5].ToString();
                        LaListaDeServicios.Add(ElServicio);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeServicios;
        }
        public String Registrar_SubTiquete(List<Models.SubTiquetes.SubTiquete> LaListaDeSubTiquetes)
        {
            String Retornar = "";
            foreach (var item in LaListaDeSubTiquetes)
            {
                conexion.Open();
                OleDbCommand cmd = conexion.CreateCommand();
                cmd.CommandText = "{call REGISTRAR_SUBTIQUETE(?,?,?,?,?,?,?,?,?,?)}";

                OleDbParameter IdTiquete = new OleDbParameter("ID_TIQUETE", DbType.Double);
                OleDbParameter IdServicio = new OleDbParameter("ID_SERVICIO", DbType.Boolean);
                OleDbParameter Consecutivo = new OleDbParameter("CONSECUTIVO", DbType.Int64);
                OleDbParameter TipoSubtiquete = new OleDbParameter("TIPO_SUBTIQUETE", DbType.Int64);
                OleDbParameter FechaRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
                OleDbParameter FechaLimite = new OleDbParameter("FECHA_LIMITE", DbType.DateTime);
                OleDbParameter SLA = new OleDbParameter("SLA", DbType.Int64);
                OleDbParameter DetalleTerminado = new OleDbParameter("DETALLE_TERMINADO", DbType.String);
                OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);
                OleDbParameter Detalle = new OleDbParameter("DETALLE", DbType.String);

                IdTiquete.Value = item.IdTiquete;
                IdServicio.Value = item.IdServicio;
                Consecutivo.Value = item.Consecutivo;
                TipoSubtiquete.Value = item.TipoDeSubTiquete;
                FechaRegistro.Value = item.FechaRegistro;
                FechaLimite.Value = item.FechaLimite;
                SLA.Value = item.SLA;
                DetalleTerminado.Value = item.DetalleDeTerminado;
                Estado.Value = item.Estado;
                Detalle.Value = item.Detalle;

                cmd.Parameters.Add(IdTiquete);
                cmd.Parameters.Add(IdServicio);
                cmd.Parameters.Add(Consecutivo);
                cmd.Parameters.Add(TipoSubtiquete);
                cmd.Parameters.Add(FechaRegistro);
                cmd.Parameters.Add(FechaLimite);
                cmd.Parameters.Add(SLA);
                cmd.Parameters.Add(DetalleTerminado);
                cmd.Parameters.Add(Estado);
                cmd.Parameters.Add(Detalle);

                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (Exception errorMens)
                {
                    return errorMens.Message.ToString();
                }
                finally
                {
                    cmd.Connection.Close();
                }
            }
            return Retornar;
        } 
        public String Concluir_Asignacion(int Asignacion, int Tiquete, int consecutivo, DateTime FechaDeCierre, int EstadoDeAsignacion,
            int EstadoDeSubTiquete, String DetalleDeCierre) 
        {
            String Retornar = "";
                conexion.Open();
                OleDbCommand cmd = conexion.CreateCommand();
                cmd.CommandText = "{call CONCLUIR_ASIGNACION__WEB(?,?,?,?,?,?,?)}";

                OleDbParameter IdAsignacion = new OleDbParameter("ID_ASIGNACION", DbType.Int64);
                OleDbParameter IdTiquete = new OleDbParameter("NUMERO_TIQUETE", DbType.Int64);
                OleDbParameter Consecutivo = new OleDbParameter("NUMERO_SUBTIQUETE", DbType.Int64);
                OleDbParameter FechaCierre = new OleDbParameter("FECHA_CIERRE", DbType.DateTime);
                OleDbParameter EstadoAsignacion = new OleDbParameter("ESTADO_ASIGNACION", DbType.Int64);
                OleDbParameter EstadoSubTiquete = new OleDbParameter("ESTADO_SUBTIQUETE", DbType.Int64);
                OleDbParameter Detalle = new OleDbParameter("DETALLE", DbType.String);

                IdAsignacion.Value = Asignacion;
                IdTiquete.Value = Tiquete;
                Consecutivo.Value = consecutivo;
                FechaCierre.Value = FechaDeCierre;
                EstadoAsignacion.Value = EstadoDeAsignacion;
                EstadoSubTiquete.Value = EstadoDeSubTiquete;
                Detalle.Value = DetalleDeCierre;

                cmd.Parameters.Add(IdAsignacion);
                cmd.Parameters.Add(IdTiquete);
                cmd.Parameters.Add(Consecutivo);
                cmd.Parameters.Add(FechaCierre);
                cmd.Parameters.Add(EstadoAsignacion);
                cmd.Parameters.Add(EstadoSubTiquete);
                cmd.Parameters.Add(Detalle);

                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (Exception errorMens)
                {
                    return errorMens.Message.ToString();
                }
                finally
                {
                    cmd.Connection.Close();
                }
            
            return Retornar;
        }
        public int ObtenerCantidadDeSubTiquetesEnEstadoEnProceso(int IdTiquete) 
        {
            int Cantidad = 1;
            try
            {
                String queryString = "SELECT COUNT(*) FROM SUB_TIQUETES WHERE ID_TIQUETE = "+ IdTiquete + " AND ESTADO  = 1";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Cantidad = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Cantidad;
        }
        public List<Models.SubTiquetes.AsignacionDelSubtiquete> ObtenerListaDeSubTiquetesPorTiquete(int Tiquete) {
            List<Models.SubTiquetes.AsignacionDelSubtiquete> LaListaDeServicios = new List<Models.SubTiquetes.AsignacionDelSubtiquete>();
            try
            {

                String queryString = "SELECT SUB_TIQUETES.CONSECUTIVO,SERVICIO.NOMBRE,USUARIOS.NOMBRE,USUARIOS.APELLIDOS,SUB_TIQUETES.ESTADO " +
                                "FROM SUB_TIQUETES " +
                                "INNER JOIN TECNICO_TIQUETE ON TECNICO_TIQUETE.FK_ID_TIQUETE = SUB_TIQUETES.ID_TIQUETE " +
                                "AND TECNICO_TIQUETE.FK_NUMERO_SUB_TIQUETE = SUB_TIQUETES.CONSECUTIVO " +
                                "INNER JOIN USUARIOS ON TECNICO_TIQUETE.FK_ID_USUARIO = USUARIOS.ID " +
                                "INNER JOIN SERVICIO ON SUB_TIQUETES.ID_SERVICIO = SERVICIO.ID " +
                                "WHERE SUB_TIQUETES.ID_TIQUETE =" + Tiquete + ";";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);
                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.SubTiquetes.AsignacionDelSubtiquete ElServicio = new Models.SubTiquetes.AsignacionDelSubtiquete();
                        ElServicio.Consecutivo = int.Parse(reader[0].ToString());
                        ElServicio.NombreServicio = reader[1].ToString().ToUpper();
                        ElServicio.Asignacion = reader[2].ToString() + " " + reader[3].ToString();
                        ElServicio.Estado = int.Parse(reader[4].ToString());
                        LaListaDeServicios.Add(ElServicio);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeServicios;

        }  
        public String ObtenerDetalleConcluidoSubTiquete(int Consecutivo, int IdTiquete) 
        {
            String Cantidad = "";
            try
            {
                String queryString = "SELECT DETALLE_TERMINADO FROM SUB_TIQUETES WHERE CONSECUTIVO = " + Consecutivo + " AND ID_TIQUETE = " +IdTiquete+ ";";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Cantidad = reader[0].ToString();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Cantidad;
        }
    }
}
