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
    public class GestorDeHistoriales
    {

        static String Cadena = ConfigurationManager.ConnectionStrings["HistorialConection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);
        static String CadenaInv = ConfigurationManager.ConnectionStrings["InventariosEquiposConection"].ConnectionString;
        public OleDbConnection conexion_inventario = new OleDbConnection(CadenaInv);
        static String CadenaDfl = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public OleDbConnection conexiondfl = new OleDbConnection(CadenaDfl);
        public IDbConnection Datos_conexion_default = new OleDbConnection(CadenaDfl);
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
        public List<Models.Historial.HistoricoVista> ObtenerHistorialDeTiquete(int NumeroTiquete)
        {
            List<Models.Historial.HistoricoVista> LaListaDelHistorial = new List<Models.Historial.HistoricoVista>();
            try
            {

                String queryString = "EXECUTE CONSULTA_HISTORIAL_HELPDESK_TIQUETE ?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

                var IdObjeto = new OleDbParameter("@ID_OBJETO", OleDbType.VarChar) { Value = NumeroTiquete };
                ConexionABaseDeDatos.Parameters.Add(IdObjeto);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Historial.HistoricoVista ElHistorial = new Models.Historial.HistoricoVista();
                        ElHistorial.IdObjeto = int.Parse(reader[0].ToString());
                        ElHistorial.Accion = reader[1].ToString();
                        ElHistorial.NombreDeUsuario = reader[2].ToString() + " " + reader[3].ToString();
                        ElHistorial.ValorAnterior = reader[4].ToString();
                        ElHistorial.ValorActual = reader[5].ToString();
                        ElHistorial.FechaRegistro = DateTime.Parse(reader[6].ToString());
                        ElHistorial.Valor = int.Parse(reader[7].ToString());
                        ElHistorial.Adjuntos = reader[8].ToString();
                        ElHistorial.FechaModificada = DateTime.Parse(reader[6].ToString()).ToString("yyyy/MM/dd HH:mm:ss");
                        LaListaDelHistorial.Add(ElHistorial);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDelHistorial;
        }
        public String AgregarHistorialDeTiquete(ProyectoMesaDeServicioV2.Models.HistorialDeTiquete ElNuevoHistorial)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO BITACORA_TIQUETE (NOMBRE_USUARIO,APELLIDO_USUARIO,TIPO_ACCION" +
      ",FECHA_HORA,FK_ID_TIQUETE,ESTADO) VALUES(?,?,?,?,?,?)";

            OleDbParameter NombreUsuario = new OleDbParameter("NOMBRE_USUARIO", DbType.String);
            OleDbParameter ApellidoUsuario = new OleDbParameter("APELLIDO_USUARIO", DbType.String);
            OleDbParameter TipoDeAccion = new OleDbParameter("TIPO_ACCION", DbType.String);
            OleDbParameter FechaDeRegistro = new OleDbParameter("FECHA_HORA", DbType.DateTime);
            OleDbParameter NumeroDeTiquete = new OleDbParameter("FK_ID_TIQUETE", DbType.Int64);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);

            NombreUsuario.Value = ElNuevoHistorial.NombreDelUsuario;
            ApellidoUsuario.Value = ElNuevoHistorial.ApellidoDeuUsuario;
            TipoDeAccion.Value = ElNuevoHistorial.TipoDeAccion;
            FechaDeRegistro.Value = ElNuevoHistorial.FechaDeRegistro;
            NumeroDeTiquete.Value = ElNuevoHistorial.NumeroDeTiquete;
            Estado.Value = ElNuevoHistorial.Estado;


            cmd.Parameters.Add(NombreUsuario);
            cmd.Parameters.Add(ApellidoUsuario);
            cmd.Parameters.Add(TipoDeAccion);
            cmd.Parameters.Add(FechaDeRegistro);
            cmd.Parameters.Add(NumeroDeTiquete);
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
        public ProyectoMesaDeServicioV2.Models.HistorialDeTiquete ObtenerHistorialDeTiqueteTerminado(int NumeroTiquete)
        {
            ProyectoMesaDeServicioV2.Models.HistorialDeTiquete ElHistorial = new Models.HistorialDeTiquete();
            try
            {
                String queryString = "SELECT FECHA_REGISTRO FROM HISTORIAL WHERE ID_OBJETO='" + NumeroTiquete + "' AND VALOR_ANTERIOR='Termina la Asignacion';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElHistorial.FechaDeRegistro = DateTime.Parse(reader[0].ToString());

                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElHistorial;
        } 
        public String Registrar(ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElNuevoHistorico)
        {

            String Retornar = "";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "{call REGISTRAR_HISTORIAL_HELPDESK(?,?,?,?,?,?,?,?)}";

            OleDbParameter IdAccion = new OleDbParameter("ID_ACCION", DbType.Int64);
            OleDbParameter IdUsuario = new OleDbParameter("ID_USUARIO", DbType.Int64);
            OleDbParameter IdTabla = new OleDbParameter("ID_TABLA", DbType.Int64);
            OleDbParameter IdObjeto = new OleDbParameter("ID_OBJETO", DbType.Int64);
            OleDbParameter ValorActual = new OleDbParameter("VALOR_ACTUAL", DbType.String);
            OleDbParameter ValorAnterior = new OleDbParameter("VALOR_ANTERIOR", DbType.String);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter Valor = new OleDbParameter("VALOR", DbType.Double);

            IdAccion.Value = ElNuevoHistorico.IdAccion;
            IdUsuario.Value = ElNuevoHistorico.IdUsuario;
            IdTabla.Value = ElNuevoHistorico.IdTabla;
            IdObjeto.Value = ElNuevoHistorico.IdIObjeto;
            ValorActual.Value = ElNuevoHistorico.ValorActual;
            ValorAnterior.Value = ElNuevoHistorico.ValorAnterior;
            FechaRegistro.Value = ElNuevoHistorico.FechaRegistro;
            Valor.Value = ElNuevoHistorico.Valor;

            cmd.Parameters.Add(IdAccion);
            cmd.Parameters.Add(IdUsuario);
            cmd.Parameters.Add(IdTabla);
            cmd.Parameters.Add(IdObjeto);
            cmd.Parameters.Add(ValorActual);
            cmd.Parameters.Add(ValorAnterior);
            cmd.Parameters.Add(FechaRegistro);
            cmd.Parameters.Add(Valor);

            try
            {
                cmd.ExecuteNonQuery();
                Retornar = "Exito";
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
        public String RegistrarGPS(ProyectoMesaDeServicioV2.Models.Historial.HistoricoDelTiquete ElNuevoHistorico)
        {

            String Retornar = "";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "{call REGISTRAR_HISTORIAL_HELPDESK_GPS(?,?,?,?,?,?,?,?,?,?)}";

            OleDbParameter IdAccion = new OleDbParameter("ID_ACCION", DbType.Int64);
            OleDbParameter IdUsuario = new OleDbParameter("ID_USUARIO", DbType.Int64);
            OleDbParameter IdTabla = new OleDbParameter("ID_TABLA", DbType.Int64);
            OleDbParameter IdObjeto = new OleDbParameter("ID_OBJETO", DbType.Int64);
            OleDbParameter ValorActual = new OleDbParameter("VALOR_ACTUAL", DbType.String);
            OleDbParameter ValorAnterior = new OleDbParameter("VALOR_ANTERIOR", DbType.String);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter Valor = new OleDbParameter("VALOR", DbType.Double);
            OleDbParameter Latitud = new OleDbParameter("LATITUD", DbType.Decimal);
            OleDbParameter Longitud = new OleDbParameter("LONGITUD", DbType.Decimal);

            IdAccion.Value = ElNuevoHistorico.IdAccion;
            IdUsuario.Value = ElNuevoHistorico.IdUsuario;
            IdTabla.Value = ElNuevoHistorico.IdTabla;
            IdObjeto.Value = ElNuevoHistorico.IdIObjeto;
            ValorActual.Value = ElNuevoHistorico.ValorActual;
            ValorAnterior.Value = ElNuevoHistorico.ValorAnterior;
            FechaRegistro.Value = ElNuevoHistorico.FechaRegistro;
            Valor.Value = ElNuevoHistorico.Valor;
            Latitud.Value = ElNuevoHistorico.Latitud;
            Longitud.Value = ElNuevoHistorico.Longitud;

            cmd.Parameters.Add(IdAccion);
            cmd.Parameters.Add(IdUsuario);
            cmd.Parameters.Add(IdTabla);
            cmd.Parameters.Add(IdObjeto);
            cmd.Parameters.Add(ValorActual);
            cmd.Parameters.Add(ValorAnterior);
            cmd.Parameters.Add(FechaRegistro);
            cmd.Parameters.Add(Valor);
            cmd.Parameters.Add(Latitud);
            cmd.Parameters.Add(Longitud);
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

        ///////////////// //////////////// REGISTRO DE INICIOS DE SESION
        public String RegistrarInicioDeSesion(ProyectoMesaDeServicioV2.Models.Historial.HistorialDeSesiones ElNuevoHistorico)
        {
            String Retornar = "";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "{call REGISTRO_SESION(?,?,?,?)}";

            OleDbParameter IdAccion = new OleDbParameter("ID_ACCION", DbType.Int64);
            OleDbParameter IdUsuario = new OleDbParameter("ID_USUARIO", DbType.Int64);
            OleDbParameter IdTabla = new OleDbParameter("ID_TABLA", DbType.Int64);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);

            IdAccion.Value = ElNuevoHistorico.IdAccion;
            IdUsuario.Value = ElNuevoHistorico.IdUsuario;
            IdTabla.Value = ElNuevoHistorico.IdTabla;
            FechaRegistro.Value = ElNuevoHistorico.FechaRegistro;

            cmd.Parameters.Add(IdAccion);
            cmd.Parameters.Add(IdUsuario);
            cmd.Parameters.Add(IdTabla);
            cmd.Parameters.Add(FechaRegistro);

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

        public List<Models.Historial.HistoricoVistaInventarios> ObtenerHistorialDeInventarios(int IdUsuario)
        {
            List<Models.Historial.HistoricoVistaInventarios> LaListaDelHistorial = new List<Models.Historial.HistoricoVistaInventarios>();
            try
            {
                String dbName = Datos_conexion_default.Database;

                String queryString = "SELECT H.ID, ACCION, U.NOMBRE + ' ' + U.APELLIDOS AS USUARIO, ID_INVENTARIO, " +
                                     "CASE WHEN H.VALOR_ANTERIOR = 'EN CUSTODIA DEL ICE' THEN(SELECT E.ACTIVO FROM INVENTARIO_ICE E  WHERE H.ID_INVENTARIO = E.ID) " +
                                     "ELSE(SELECT I.ACTIVO FROM INVENTARIO I  WHERE H.ID_INVENTARIO = I.ID) END AS ACTIVO, " +
                                     "CASE WHEN H.VALOR_ANTERIOR = 'EN CUSTODIA DEL ICE' THEN(SELECT E.SERIE FROM INVENTARIO_ICE E  WHERE H.ID_INVENTARIO = E.ID) " +
                                     "ELSE(SELECT I.SERIE FROM INVENTARIO I  WHERE H.ID_INVENTARIO = I.ID) END AS SERIE, VALOR_ANTERIOR , VALOR_ACTUAL, H.FECHA_REGISTRO " +
                                     "FROM HISTORIAL_INVENTARIO H JOIN " + dbName + ".DBO.USUARIOS U ON H.ID_USUARIO = U.ID " +
                                     //"WHERE(VALOR_ACTUAL LIKE 'INSTALADO EN EL CLIENTE%' OR VALOR_ACTUAL LIKE 'EN CUSTODIA DEL ICE%') " +
                                     //"AND(VALOR_ANTERIOR LIKE 'INSTALADO EN EL CLIENTE%' OR VALOR_ANTERIOR LIKE 'EN CUSTODIA DEL ICE%') AND H.ID_USUARIO = " + IdUsuario + " ORDER BY H.FECHA_REGISTRO";
                                     //"WHERE H.ID_USUARIO = " + IdUsuario + " ORDER BY H.FECHA_REGISTRO";
                                     " WHERE U.ROL=13 ORDER BY H.FECHA_REGISTRO";
                conexiondfl.Open();
                conexion_inventario.Open();

                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion_inventario);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Historial.HistoricoVistaInventarios ElHistorial = new Models.Historial.HistoricoVistaInventarios();
                        ElHistorial.ID = int.Parse(reader[0].ToString());
                        ElHistorial.Accion = reader[1].ToString();
                        ElHistorial.NombreDeUsuario = reader[2].ToString();
                        ElHistorial.ID_Inventario = int.Parse(reader[3].ToString());
                        ElHistorial.Activo = reader[4].ToString();
                        ElHistorial.Serie = reader[5].ToString();
                        ElHistorial.ValorAnterior = reader[6].ToString();
                        ElHistorial.ValorActual = reader[7].ToString();
                        ElHistorial.FechaRegistro = DateTime.Parse(reader[8].ToString());
                        LaListaDelHistorial.Add(ElHistorial);
                    }
                }
                conexiondfl.Close();
                conexion_inventario.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDelHistorial;
        }

        public List<Models.Historial.HistoricoVistaInventarios> DescargarExcelHistorialInventario(DateTime FechaAComparar,int IdUsuario)
        {
            List<Models.Historial.HistoricoVistaInventarios> LaListaDelHistorial = new List<Models.Historial.HistoricoVistaInventarios>();
            try
            {
                String dbName = Datos_conexion_default.Database;

                String queryString = "SELECT H.ID, ACCION, U.NOMBRE + ' ' + U.APELLIDOS AS USUARIO, ID_INVENTARIO, " +
                                     "CASE WHEN H.VALOR_ANTERIOR = 'EN CUSTODIA DEL ICE' THEN(SELECT E.ACTIVO FROM INVENTARIO_ICE E  WHERE H.ID_INVENTARIO = E.ID) " +
                                     "ELSE(SELECT I.ACTIVO FROM INVENTARIO I  WHERE H.ID_INVENTARIO = I.ID) END AS ACTIVO, " +
                                     "CASE WHEN H.VALOR_ANTERIOR = 'EN CUSTODIA DEL ICE' THEN(SELECT E.SERIE FROM INVENTARIO_ICE E  WHERE H.ID_INVENTARIO = E.ID) " +
                                     "ELSE(SELECT I.SERIE FROM INVENTARIO I  WHERE H.ID_INVENTARIO = I.ID) END AS SERIE, VALOR_ANTERIOR , VALOR_ACTUAL, H.FECHA_REGISTRO " +
                                     "FROM HISTORIAL_INVENTARIO H JOIN " + dbName + ".DBO.USUARIOS U ON H.ID_USUARIO = U.ID " +
                                     //"WHERE(VALOR_ACTUAL LIKE 'INSTALADO EN EL CLIENTE%' OR VALOR_ACTUAL LIKE 'EN CUSTODIA DEL ICE%') " +
                                     //"AND(VALOR_ANTERIOR LIKE 'INSTALADO EN EL CLIENTE%' OR VALOR_ANTERIOR LIKE 'EN CUSTODIA DEL ICE%') AND H.ID_USUARIO = " + IdUsuario + " ORDER BY H.FECHA_REGISTRO";
                                     "WHERE H.ID_USUARIO = " + IdUsuario + " AND MONTH(H.FECHA_REGISTRO) = '" + FechaAComparar.Month + "' AND YEAR(H.FECHA_REGISTRO) = '" + FechaAComparar.Year + "' ORDER BY H.FECHA_REGISTRO";
                conexiondfl.Open();
                conexion_inventario.Open();

                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion_inventario);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Historial.HistoricoVistaInventarios ElHistorial = new Models.Historial.HistoricoVistaInventarios();
                        ElHistorial.ID = int.Parse(reader[0].ToString());
                        ElHistorial.Accion = reader[1].ToString();
                        ElHistorial.NombreDeUsuario = reader[2].ToString();
                        ElHistorial.ID_Inventario = int.Parse(reader[3].ToString());
                        ElHistorial.Activo = reader[4].ToString();
                        ElHistorial.Serie = reader[5].ToString();
                        ElHistorial.ValorAnterior = reader[6].ToString();
                        ElHistorial.ValorActual = reader[7].ToString();
                        ElHistorial.FechaRegistro = DateTime.Parse(reader[8].ToString());
                        LaListaDelHistorial.Add(ElHistorial);
                    }
                }
                conexiondfl.Close();
                conexion_inventario.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDelHistorial;
        }

        public String ObtenerUltimoUsuario(int IdTiquete)
        {
            String Usuario = "";
            try
            {
                String dbName = Datos_conexion_default.Database;

                String queryString = "SELECT CASE WHEN (SELECT TOP 1 U.NOMBRE +' '+ U.APELLIDOS AS USUARIO FROM HISTORIAL H " +
                             "JOIN " + dbName + ".DBO.USUARIOS U ON H.ID_USUARIO = U.ID WHERE ID_OBJETO = " + IdTiquete +
                             "AND H.ID_USUARIO IN(SELECT FK_ID_USUARIO FROM " + dbName + ".DBO.TECNICO_TIQUETE WHERE FK_ID_TIQUETE = " + IdTiquete + " AND ESTADO NOT IN (5,6,8,9,7)) " +
                             "ORDER BY H.FECHA_REGISTRO DESC) IS NULL THEN " +
                             "(SELECT TOP 1 U.NOMBRE + ' ' + U.APELLIDOS AS USUARIO FROM " + dbName + ".DBO.TECNICO_TIQUETE TT " +
                             "JOIN " + dbName + ".DBO.USUARIOS U ON TT.FK_ID_USUARIO = U.ID WHERE FK_ID_TIQUETE = " + IdTiquete + " ORDER BY TT.FECHA_HORA DESC) " +
                             "ELSE (SELECT TOP 1 U.NOMBRE + ' ' + U.APELLIDOS AS USUARIO FROM HISTORIAL H JOIN " + dbName + ".DBO.USUARIOS U " +
                             "ON H.ID_USUARIO = U.ID WHERE ID_OBJETO = " + IdTiquete + " AND H.ID_USUARIO IN  " +
                             "(SELECT FK_ID_USUARIO FROM " + dbName + ".DBO.TECNICO_TIQUETE WHERE FK_ID_TIQUETE = " + IdTiquete + " AND ESTADO NOT IN (5,6,8,9,7)) ORDER BY H.FECHA_REGISTRO DESC) END AS USUARIO_ASIGNADO";

                conexiondfl.Open();
                conexion_inventario.Open();

                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion_inventario);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Usuario = reader[0].ToString();
                    }
                }
                conexiondfl.Close();
                conexion_inventario.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Usuario;
        }

        public String ObtenerMotivoPausa(int IdTiquete, int IdUsuario)
        {
            String Motivo = "";
            try
            {
                String queryString = "SELECT TOP 1 VALOR_ACTUAL FROM HISTORIAL WHERE ID_OBJETO = " + IdTiquete + " AND ID_USUARIO = " + IdUsuario +
                                     " AND VALOR_ANTERIOR = 'Se pone en pausa la asignación' ORDER BY FECHA_REGISTRO DESC";

                conexion.Open();

                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Motivo = reader[0].ToString();
                    }
                }
               
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Motivo;
        }
        public int ObtenerCantidadHorasPausado(int IdTiquete, int IdUsuario)
        {
            int HorasAcumuladas = 0;
            try
            {
                String queryString = "SELECT TOP 1 DATEDIFF(HOUR, FECHA_REGISTRO, GETDATE()) AS HORAS FROM HISTORIAL WHERE ID_OBJETO = " + IdTiquete + " AND ID_USUARIO = " + IdUsuario +
                                     " AND VALOR_ANTERIOR = 'Se pone en pausa la asignación' ORDER BY FECHA_REGISTRO DESC";

                
                conexion.Open();

                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        HorasAcumuladas = int.Parse(reader[0].ToString());
                    }
                }
                
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return HorasAcumuladas;
        }
    }
}
