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
    public class GestorDeObservaciones
    {
        static String Cadena = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);

        static String CadenaInventario = ConfigurationManager.ConnectionStrings["InventariosEquiposConection"].ConnectionString;
        public OleDbConnection conexion_inventario = new OleDbConnection(CadenaInventario);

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

        public List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> ObtenerObservacionesPorAsignacion(int NumeroTiquete, int IdTecnico)
        {
            List<Models.ObservacionesDelTecnico> LaListaDeObservaciones = new List<Models.ObservacionesDelTecnico>();
            try
            {
                String queryString = "SELECT ID,OBSERVACION,FECHA_HORA,FK_ID_TIQUETE" +
      ",FK_ID_TECNICO,ESTADO FROM OBSERVACIONES WHERE FK_ID_TIQUETE='" + NumeroTiquete + "' AND FK_ID_TECNICO='" + IdTecnico + "'  AND ESTADO=1 ORDER BY FECHA_HORA ASC;";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();
                        LaObservacion.Id = int.Parse(reader[0].ToString());
                        LaObservacion.Observacion = reader[1].ToString().ToUpper();
                        LaObservacion.FechaDeRegistro = DateTime.Parse(reader[2].ToString());
                        LaObservacion.NumeroTiquete = int.Parse(reader[3].ToString());
                        LaObservacion.IdTecnico = int.Parse(reader[4].ToString());
                        LaObservacion.Estado = int.Parse(reader[5].ToString());
                        LaListaDeObservaciones.Add(LaObservacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeObservaciones;
        }

        public int ObtenerUltimaObservacion(int NumeroTiquete, int IdTecnico)
        {
            int retorno = 0;
            try
            {
                String queryString = "SELECT MAX(ID)ID FROM OBSERVACIONES WHERE FK_ID_TIQUETE=" + NumeroTiquete + " AND ESTADO=1  AND FK_ID_TECNICO=" + IdTecnico;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                if (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        retorno = reader.GetInt32(0);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return retorno;
        }
        public List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> ObtenerObservacionesPorTiquete(int NumeroTiquete)
        {
            List<Models.ObservacionesDelTecnico> LaListaDeObservaciones = new List<Models.ObservacionesDelTecnico>();
            try
            {
                String queryString = "SELECT ID,OBSERVACION,FECHA_HORA,FK_ID_TIQUETE" +
      ",FK_ID_TECNICO,ESTADO,(SELECT COUNT(ID) FROM ADJUNTOS_OBSERVACIONES WHERE FK_ID_OBSERVACION =A.ID)AS ADJUNTOS FROM OBSERVACIONES A WHERE FK_ID_TIQUETE=" + NumeroTiquete + " AND ESTADO=1 ORDER BY ID ASC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();
                        LaObservacion.Id = int.Parse(reader[0].ToString());
                        LaObservacion.Observacion = reader[1].ToString();
                        LaObservacion.FechaDeRegistro = DateTime.Parse(reader[2].ToString());
                        LaObservacion.NumeroTiquete = int.Parse(reader[3].ToString());
                        LaObservacion.IdTecnico = int.Parse(reader[4].ToString());
                        LaObservacion.Estado = int.Parse(reader[5].ToString());
                        LaObservacion.Adjuntos = int.Parse(reader[6].ToString());
                        LaListaDeObservaciones.Add(LaObservacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeObservaciones;
        }
        public List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> ObtenerObservacionesPorTiqueteDetalle(int NumeroTiquete, String Serie)
        {
            List<Models.ObservacionesDelTecnico> LaListaDeObservaciones = new List<Models.ObservacionesDelTecnico>();
            try
            {
                String queryString = "SELECT ID,OBSERVACION,FECHA_HORA,FK_ID_TIQUETE" +
      ",FK_ID_TECNICO,ESTADO,(SELECT COUNT(ID) FROM ADJUNTOS_OBSERVACIONES WHERE FK_ID_OBSERVACION =A.ID)AS ADJUNTOS FROM OBSERVACIONES A WHERE FK_ID_TIQUETE=" + NumeroTiquete + " AND OBSERVACION LIKE '%" + Serie + "%' AND ESTADO=1 ORDER BY ID ASC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();
                        LaObservacion.Id = int.Parse(reader[0].ToString());
                        LaObservacion.Observacion = reader[1].ToString();
                        LaObservacion.FechaDeRegistro = DateTime.Parse(reader[2].ToString());
                        LaObservacion.NumeroTiquete = int.Parse(reader[3].ToString());
                        LaObservacion.IdTecnico = int.Parse(reader[4].ToString());
                        LaObservacion.Estado = int.Parse(reader[5].ToString());
                        LaObservacion.Adjuntos = int.Parse(reader[6].ToString());
                        LaListaDeObservaciones.Add(LaObservacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeObservaciones;
        }
        public List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> ObtenerObservacionesPorTiquete_Ultima_Observacion(int NumeroTiquete)
        {
            List<Models.ObservacionesDelTecnico> LaListaDeObservaciones = new List<Models.ObservacionesDelTecnico>();
            try
            {
                String queryString = "SELECT TOP 1 OBSERVACION,FECHA_REGISTRO,TECNICO FROM ( " +
                    "SELECT O.OBSERVACION,H.FECHA_REGISTRO,T.NOMBRE + ' ' + T.APELLIDOS AS TECNICO, O.FECHA_HORA " +
                    "FROM HISTORIAL_HELPDESK.dbo.HISTORIAL H JOIN OBSERVACIONES O ON H.ID_OBJETO = O.FK_ID_TIQUETE " +
                    "JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID WHERE H.ID_OBJETO = " + NumeroTiquete +" AND H.VALOR_ANTERIOR = 'Termina la asignación' " +
                    "UNION ALL " +
                    "SELECT O.OBSERVACION,H.FECHA_REGISTRO,T.NOMBRE + ' ' + T.APELLIDOS AS TECNICO, O.FECHA_HORA " +
                    "FROM HISTORIAL_TIQUETE H JOIN OBSERVACIONES O ON H.FK_ID_TIQUETE = O.FK_ID_TIQUETE " +
                    "JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID WHERE H.FK_ID_TIQUETE = " + NumeroTiquete + " AND H.VALOR_ANTERIOR = 'Termina la asignación') AS TABLAS ORDER BY FECHA_HORA DESC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();
                        LaObservacion.Observacion = reader[0].ToString();
                        LaObservacion.FechaDeRegistro = DateTime.Parse(reader[1].ToString());
                        LaObservacion.TECNICO = reader[2].ToString();

                        LaListaDeObservaciones.Add(LaObservacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeObservaciones;
        }
        public String EliminarObservacion(int IdObservacion)
        {
            String BDName = conexion_inventario.Database;
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];

            if (Compania == "FSE")
            {
                cmd.CommandText = "UPDATE OBSERVACIONES SET ESTADO=0 WHERE ID=" + IdObservacion;
            }
            else
            {


                cmd.CommandText = "UPDATE OBSERVACIONES SET ESTADO=0 WHERE ID=" + IdObservacion + ";";
                cmd.CommandText += "DELETE FROM " + BDName + ".DBO.INVENTARIO_SUGERIDO WHERE id in(SELECT ID_ISU FROM ADJUNTOS_OBSERVACIONES WHERE FK_ID_OBSERVACION = " + IdObservacion + " AND ID_ISU> 0);";
                cmd.CommandText += "DELETE FROM ADJUNTOS_OBSERVACIONES WHERE FK_ID_OBSERVACION = " + IdObservacion + ";";
            }
            try
            {
                cmd.ExecuteNonQuery();

                return "Se ha eliminado con éxito.";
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

        public String AgregarTiempo(ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaNuevaObservacion)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO OBSERVACIONES (OBSERVACION,FECHA_HORA,FK_ID_TIQUETE" +
      ",FK_ID_TECNICO,ESTADO) VALUES(?,?,?,?,?)";

            OleDbParameter Observacion = new OleDbParameter("OBSERVACION", DbType.String);
            OleDbParameter FechaDeRegistro = new OleDbParameter("FECHA_HORA", DbType.DateTime);
            OleDbParameter NumeroDeTiquete = new OleDbParameter("FK_ID_TIQUETE", DbType.Int64);
            OleDbParameter IdTecnico = new OleDbParameter("FK_ID_TECNICO", DbType.Int64);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);
            String caracteres = LaNuevaObservacion.Observacion.Replace("|", Environment.NewLine);
            Observacion.Value = caracteres;
            FechaDeRegistro.Value = LaNuevaObservacion.FechaDeRegistro;
            NumeroDeTiquete.Value = LaNuevaObservacion.NumeroTiquete;
            IdTecnico.Value = LaNuevaObservacion.IdTecnico;
            Estado.Value = LaNuevaObservacion.Estado;


            cmd.Parameters.Add(Observacion);
            cmd.Parameters.Add(FechaDeRegistro);
            cmd.Parameters.Add(NumeroDeTiquete);
            cmd.Parameters.Add(IdTecnico);
            cmd.Parameters.Add(Estado);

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

        public String AgregarAdjunto(int IdObservacion, int Tipo, String Nombre, String Adjunto, int Tipo_Viatico, String Consecutivo, Double Monto, String Voucher, int ISU)
        //public String AgregarAdjunto(int IdObservacion, int Tipo, String Nombre, String Adjunto, int Tipo_Viatico, String Consecutivo, Double Monto, String Voucher)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO ADJUNTOS_OBSERVACIONES (FK_ID_OBSERVACION,TIPO,NOMBRE, ADJUNTO,TIPO_VIATICO,CONSECUTIVO,MONTO,VOUCHER,ID_ISU,FECHA_HORA) VALUES(?,?,?,?,?,?,?,?,?,GETDATE())(SELECT SCOPE_IDENTITY())";

            OleDbParameter Observacion = new OleDbParameter("FK_ID_OBSERVACION", DbType.Int32);
            OleDbParameter tipo = new OleDbParameter("TIPO", DbType.Int32);
            OleDbParameter nombre = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter Archivo = new OleDbParameter("ADJUNTO", DbType.String);
            OleDbParameter tipo_Viatico = new OleDbParameter("TIPO_VIATICO", DbType.Int32);
            OleDbParameter consecutivo = new OleDbParameter("CONSECUTIVO", DbType.String);
            OleDbParameter monto = new OleDbParameter("MONTO", DbType.Double);
            OleDbParameter voucher = new OleDbParameter("VOUCHER", DbType.String);
            OleDbParameter ID_ISU = new OleDbParameter("ID_ISU", DbType.Int32);

            Observacion.Value = IdObservacion;
            tipo.Value = Tipo;
            nombre.Value = Nombre;
            Archivo.Value = Adjunto;
            tipo_Viatico.Value = Tipo_Viatico;
            consecutivo.Value = Consecutivo;
            monto.Value = Monto;
            voucher.Value = Voucher;
            ID_ISU.Value = ISU;

            cmd.Parameters.Add(Observacion);
            cmd.Parameters.Add(tipo);
            cmd.Parameters.Add(nombre);
            cmd.Parameters.Add(Archivo);
            cmd.Parameters.Add(tipo_Viatico);
            cmd.Parameters.Add(consecutivo);
            cmd.Parameters.Add(monto);
            cmd.Parameters.Add(voucher);
            cmd.Parameters.Add(ID_ISU);

            try
            {
                int Retorno = Convert.ToInt32(cmd.ExecuteScalar());
                if (Retorno > 0)
                {
                    return Retorno.ToString();
                }
                else
                {
                    return "0";
                }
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
        public String AgregarAdjuntoI(int IdObservacion, int Tipo, String Nombre, String Adjunto, int Tipo_Viatico, String Consecutivo, Double Monto, String Voucher, int Id_Inventario)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO ADJUNTOS_OBSERVACIONES (FK_ID_OBSERVACION,TIPO,NOMBRE, ADJUNTO,TIPO_VIATICO,CONSECUTIVO,MONTO,VOUCHER,FECHA_HORA,ID_INVENTARIO) VALUES(?,?,?,?,?,?,?,?,GETDATE(),?)(SELECT SCOPE_IDENTITY())";

            OleDbParameter Observacion = new OleDbParameter("FK_ID_OBSERVACION", DbType.Int32);
            OleDbParameter tipo = new OleDbParameter("TIPO", DbType.Int32);
            OleDbParameter nombre = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter Archivo = new OleDbParameter("ADJUNTO", DbType.String);
            OleDbParameter tipo_Viatico = new OleDbParameter("TIPO_VIATICO", DbType.Int32);
            OleDbParameter consecutivo = new OleDbParameter("CONSECUTIVO", DbType.String);
            OleDbParameter monto = new OleDbParameter("MONTO", DbType.Double);
            OleDbParameter voucher = new OleDbParameter("VOUCHER", DbType.String);
            OleDbParameter id_inventario = new OleDbParameter("ID_INVENTARIO", DbType.Int32);

            Observacion.Value = IdObservacion;
            tipo.Value = Tipo;
            nombre.Value = Nombre;
            Archivo.Value = Adjunto;
            tipo_Viatico.Value = Tipo_Viatico;
            consecutivo.Value = Consecutivo;
            monto.Value = Monto;
            voucher.Value = Voucher;
            id_inventario.Value = Id_Inventario;

            cmd.Parameters.Add(Observacion);
            cmd.Parameters.Add(tipo);
            cmd.Parameters.Add(nombre);
            cmd.Parameters.Add(Archivo);
            cmd.Parameters.Add(tipo_Viatico);
            cmd.Parameters.Add(consecutivo);
            cmd.Parameters.Add(monto);
            cmd.Parameters.Add(voucher);
            cmd.Parameters.Add(id_inventario);

            try
            {
                int Retorno = Convert.ToInt32(cmd.ExecuteScalar());
                if (Retorno > 0)
                {
                    return Retorno.ToString();
                }
                else
                {
                    return "0";
                }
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

        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerAdjuntoObservaciones(int IdObservacion)
        {
            List<Models.AdjuntoObservacion> LaListaDeAdjuntos = new List<Models.AdjuntoObservacion>();
            try
            {
                String queryString = "SELECT ID,FK_ID_OBSERVACION,TIPO, NOMBRE,'' AS ADJUNTO,TIPO_VIATICO,CONSECUTIVO,MONTO FROM ADJUNTOS_OBSERVACIONES WHERE FK_ID_OBSERVACION=" + IdObservacion + ";";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion ElAdjunto = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();
                        ElAdjunto.Id = int.Parse(reader[0].ToString());
                        ElAdjunto.IdObservacion = int.Parse(reader[1].ToString());
                        ElAdjunto.Tipo = int.Parse(reader[2].ToString());
                        ElAdjunto.Nombre = reader[3].ToString();
                        ElAdjunto.Adjunto = reader[4].ToString();

                        ElAdjunto.Tipo_Viatico = reader[5] != null ? reader[5].ToString().Length > 0 ? int.Parse(reader[5].ToString()) : 0 : 0;
                        ElAdjunto.Consecutivo = reader[6] != null ? reader[6].ToString().Trim() : "0";
                        ElAdjunto.Monto = reader[7] != null ? reader[7].ToString().Length > 0 ? Double.Parse(reader[7].ToString()) : 0 : 0;

                        LaListaDeAdjuntos.Add(ElAdjunto);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAdjuntos;
        }
        public Boolean ExisteConsecutivoHacienda(String consecutivo, double monto)
        {
            Boolean retorno = false;
            try
            {
                String queryString = "SELECT ID FROM ADJUNTOS_OBSERVACIONES WHERE CONSECUTIVO='" + consecutivo.Trim() + "' AND MONTO=" + monto + ";";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                if (reader.Read())
                {
                    retorno = true;
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return retorno;
        }

        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerAdjuntoObservaciones(int IdObservacion, int IdAdjunto)
        {
            List<Models.AdjuntoObservacion> LaListaDeAdjuntos = new List<Models.AdjuntoObservacion>();
            try
            {
                String queryString = "SELECT ID,FK_ID_OBSERVACION,TIPO, NOMBRE,ADJUNTO FROM ADJUNTOS_OBSERVACIONES WHERE FK_ID_OBSERVACION=" + IdObservacion + " AND ID= " + IdAdjunto;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                if (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion ElAdjunto = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();
                        ElAdjunto.Id = int.Parse(reader[0].ToString());
                        ElAdjunto.IdObservacion = int.Parse(reader[1].ToString());
                        ElAdjunto.Tipo = int.Parse(reader[2].ToString());
                        ElAdjunto.Nombre = reader[3].ToString();
                        ElAdjunto.Adjunto = reader[4].ToString();
                        LaListaDeAdjuntos.Add(ElAdjunto);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeAdjuntos;
        }
        public int EliminarAdjuntoObservaciones(int IdObservacion, int IdAdjunto)
        {
            int Retorno = 0;
            try
            {
                String queryString = "DELETE FROM ADJUNTOS_OBSERVACIONES WHERE FK_ID_OBSERVACION=" + IdObservacion + " AND ID= " + IdAdjunto;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                ConexionABaseDeDatos.ExecuteNonQuery();
                conexion.Close();
                Retorno = 1;
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Retorno;
        }

        public int Cierre_CambioParte(int IdTiquete)
        {
            int Retorno = 0;

            try
            {
                String queryString = "SELECT CASE WHEN COUNT(ID)=2 THEN 1 ELSE 0 END AS CAMBIO FROM ADJUNTOS_OBSERVACIONES WHERE FK_ID_OBSERVACION  IN " +
                                       "(SELECT max(ID)AS ID FROM OBSERVACIONES WHERE FK_ID_TIQUETE = " + IdTiquete + " AND ESTADO=1 )AND(NOMBRE LIKE '%ENT%' OR NOMBRE LIKE '%SAL%')";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                if (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Retorno = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Retorno;
        }
        public int ObtenerTecnicoObservacion(int IdObservacion)
        {
            int retorno = 0;
            try
            {
                String queryString = "SELECT FK_ID_TECNICO FROM OBSERVACIONES WHERE ID=" + IdObservacion + "  AND ESTADO=1 ";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                if (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        retorno = reader.GetInt32(0);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return retorno;
        }

        public String AgregarObservacionSolicitud(ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaNuevaObservacion)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO OBSERVACIONES (OBSERVACION,FECHA_HORA,FK_ID_SOLICITUD" +
                              ",FK_ID_TECNICO,ESTADO, TIPO_SOLICITUD) VALUES(?,?,?,?,?,?)";

            OleDbParameter Observacion = new OleDbParameter("OBSERVACION", DbType.String);
            OleDbParameter FechaDeRegistro = new OleDbParameter("FECHA_HORA", DbType.DateTime);
            OleDbParameter NumeroDeSolicitud = new OleDbParameter("FK_ID_SOLICITUD", DbType.Int64);
            OleDbParameter IdTecnico = new OleDbParameter("FK_ID_TECNICO", DbType.Int64);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);
            OleDbParameter Tipo = new OleDbParameter("TIPO_SOLICITUD", DbType.Int64);

            Observacion.Value = LaNuevaObservacion.Observacion;
            FechaDeRegistro.Value = LaNuevaObservacion.FechaDeRegistro;
            NumeroDeSolicitud.Value = LaNuevaObservacion.NumeroSolicitud;
            IdTecnico.Value = LaNuevaObservacion.IdTecnico;
            Estado.Value = LaNuevaObservacion.Estado;
            Tipo.Value = LaNuevaObservacion.TipoSolicitud;


            cmd.Parameters.Add(Observacion);
            cmd.Parameters.Add(FechaDeRegistro);
            cmd.Parameters.Add(NumeroDeSolicitud);
            cmd.Parameters.Add(IdTecnico);
            cmd.Parameters.Add(Estado);
            cmd.Parameters.Add(Tipo);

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

        public int ObtenerUltimaObservacionSolicitud(int Solicitud, int IdTecnico)
        {
            int retorno = 0;
            try
            {
                String queryString = "SELECT MAX(ID)ID FROM OBSERVACIONES WHERE FK_ID_SOLICITUD=" + Solicitud + " AND ESTADO=1  AND FK_ID_TECNICO=" + IdTecnico;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                if (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        retorno = reader.GetInt32(0);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return retorno;
        }

        public List<ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico> ObtenerObservacionesPorAsignacionSolicitud(int NumeroSolicitud, int IdTecnico, int tipoSolicitud)
        {
            List<Models.ObservacionesDelTecnico> LaListaDeObservaciones = new List<Models.ObservacionesDelTecnico>();
            try
            {
                String queryString = "SELECT ID,OBSERVACION,FECHA_HORA,FK_ID_SOLICITUD" +
      ",FK_ID_TECNICO,ESTADO FROM OBSERVACIONES WHERE FK_ID_SOLICITUD=" + NumeroSolicitud + " AND TIPO_SOLICITUD=" + tipoSolicitud + " AND FK_ID_TECNICO=" + IdTecnico + " AND ESTADO=1  ORDER BY FECHA_HORA ASC;";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico LaObservacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();
                        LaObservacion.Id = int.Parse(reader[0].ToString());
                        LaObservacion.Observacion = reader[1].ToString().ToUpper();
                        LaObservacion.FechaDeRegistro = DateTime.Parse(reader[2].ToString());
                        LaObservacion.NumeroTiquete = int.Parse(reader[3].ToString());
                        LaObservacion.IdTecnico = int.Parse(reader[4].ToString());
                        LaObservacion.Estado = int.Parse(reader[5].ToString());
                        LaListaDeObservaciones.Add(LaObservacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeObservaciones;
        }

        public int ObtenerTiquetexOservacion(int IdObservacion)
        {
            int NumeroTiquete = 0;
            try
            {
                String queryString = "SELECT ISNULL(FK_ID_TIQUETE,0) FROM OBSERVACIONES WHERE ID = " + IdObservacion;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        NumeroTiquete = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return NumeroTiquete;
        }
    }
}
