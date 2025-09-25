using ProyectoMesaDeServicioV2.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.AccesoADatos
{
    public class GestorDeInventarioSICOI
    {
        static String Cadena = ConfigurationManager.ConnectionStrings["InventariosEquiposConection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);
        static String CadenaDfl = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public OleDbConnection conexiondfl = new OleDbConnection(CadenaDfl);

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

        public List<ProyectoMesaDeServicioV2.Models.ProyectosSICOI> ObtenerProyectos()
        {

            List<ProyectoMesaDeServicioV2.Models.ProyectosSICOI> LaListaDeProyectos = new List<ProyectoMesaDeServicioV2.Models.ProyectosSICOI>();

            try
            {
                String queryString = "SELECT ID,NOMBRE" +
                                     " FROM PROYECTOS";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectosSICOI Elproyecto = new ProyectosSICOI();
                        Elproyecto.ID = int.Parse(reader[0].ToString());
                        Elproyecto.NOMBRE = reader[1].ToString();

                        LaListaDeProyectos.Add(Elproyecto);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeProyectos;
        }
        public List<ProyectoMesaDeServicioV2.Models.EdificiosSICOI> ObtenerEdificios()
        {

            List<ProyectoMesaDeServicioV2.Models.EdificiosSICOI> LaListaDeEdificios = new List<ProyectoMesaDeServicioV2.Models.EdificiosSICOI>();

            try
            {
                String queryString = "SELECT ID,NOMBRE" +
                                     " FROM EDIFICIOS WHERE ESTADO = 1";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        EdificiosSICOI ElEdificio = new EdificiosSICOI();
                        ElEdificio.ID = int.Parse(reader[0].ToString());
                        ElEdificio.NOMBRE = reader[1].ToString();

                        LaListaDeEdificios.Add(ElEdificio);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEdificios;
        }
        public List<ProyectoMesaDeServicioV2.Models.EdificiosSICOI> ObtenerEdificios(String ACTIVO,String SERIE)
        {

            List<ProyectoMesaDeServicioV2.Models.EdificiosSICOI> LaListaDeEdificios = new List<ProyectoMesaDeServicioV2.Models.EdificiosSICOI>();

            try
            {
                String queryString = "SELECT E.ID,E.NOMBRE" +
                                     " FROM [VINVENTARIO] V" +
                                    " INNER JOIN EDIFICIOS E ON V.EDIFICIO=E.NOMBRE" +
                                    " WHERE V.ACTIVO='"+ACTIVO+"' AND V.SERIE='"+SERIE+"'";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        EdificiosSICOI ElEdificio = new EdificiosSICOI();
                        ElEdificio.ID = int.Parse(reader[0].ToString());
                        ElEdificio.NOMBRE = reader[1].ToString();

                        LaListaDeEdificios.Add(ElEdificio);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEdificios;
        }
        public List<ProyectoMesaDeServicioV2.Models.PisosSICOI> ObtenerPisos(int Edificio)
        {

            List<ProyectoMesaDeServicioV2.Models.PisosSICOI> LaListaDePisos= new List<ProyectoMesaDeServicioV2.Models.PisosSICOI>();

            try
            {
                String queryString = "SELECT ID,NOMBRE" +
                                     " FROM PISOS" +
                                     " where ID_EDIFICIO="+Edificio+"";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        PisosSICOI ElPiso = new PisosSICOI();
                        ElPiso.ID = int.Parse(reader[0].ToString());
                        ElPiso.NOMBRE = reader[1].ToString();

                        LaListaDePisos.Add(ElPiso);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDePisos;
        }

        public void AgregarInventario(ProyectoMesaDeServicioV2.Models.Inventario.InventarioSugerido ElNuevoInventario,int idUsuario)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO dbo.INVENTARIO_SUGERIDO (NOMBRE,ID_PROYECTO,ID_PISO, ID_MODELO, IP_INTERNA1, MONITOREABLE, " +
                              "FECHA_ENTREGA,NUMERO_ACTA,UNIDAD_PROGRAMATICA, ORDEN_SERVICIO, ACTIVO, SERIE, MACADDRESS, SWITCH_ASOCIADO, " +
                              "IPSWITCH_ASOCIADO,PUERTO_ASOCIADO,SALA,RACK,ID_USUARIO,FECHA_REGISTRO,ESTADO, CONFIRMADO)  VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,GETDATE(),4,0)";

            OleDbParameter p1 = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter p2 = new OleDbParameter("ID_PROYECTO", DbType.Int32);
            OleDbParameter p3 = new OleDbParameter("ID_PISO", DbType.Int32);
            OleDbParameter p4 = new OleDbParameter("ID_MODELO", DbType.Int32);
            OleDbParameter p5 = new OleDbParameter("IP_INTERNA1", DbType.String);
            OleDbParameter p6 = new OleDbParameter("MONITOREABLE", DbType.Boolean);
            OleDbParameter p7 = new OleDbParameter("FECHA_ENTREGA", DbType.Date);
            OleDbParameter p8 = new OleDbParameter("NUMERO_ACTA", DbType.String);
            OleDbParameter p9 = new OleDbParameter("UNIDAD_PROGRAMATICA", DbType.String);
            OleDbParameter p10 = new OleDbParameter("ORDEN_SERVICIO", DbType.String);
            OleDbParameter p11 = new OleDbParameter("ACTIVO", DbType.String);
            OleDbParameter p12 = new OleDbParameter("SERIE", DbType.String);
            OleDbParameter p13 = new OleDbParameter("MACADDRESS", DbType.String);
            OleDbParameter p14 = new OleDbParameter("SWITCH_ASOCIADO", DbType.String);
            OleDbParameter p15 = new OleDbParameter("IPSWITCH_ASOCIADO", DbType.String);
            OleDbParameter p16 = new OleDbParameter("PUERTO_ASOCIADO", DbType.String);
            OleDbParameter p17 = new OleDbParameter("SALA", DbType.String);
            OleDbParameter p18 = new OleDbParameter("RACK", DbType.String);
            OleDbParameter p19 = new OleDbParameter("ID_USUARIO", DbType.Int32);

            p1.Value = ElNuevoInventario.NOMBRE;
            p2.Value = ElNuevoInventario.ID_PROYECTO;
            p3.Value = ElNuevoInventario.ID_PISO;
            p4.Value = ElNuevoInventario.MODELO;
            p5.Value = ElNuevoInventario.IP_INTERNA;
            p6.Value = ElNuevoInventario.MONITOREABLE;
            p7.Value = ElNuevoInventario.FECHA_ENTREGA;

            p8.Value = ElNuevoInventario.NUMERO_ACTA;
            p9.Value = ElNuevoInventario.UNIDAD_PROGRAMATICA;
            p10.Value = ElNuevoInventario.ORDEN_SERVICIO;
            p11.Value = ElNuevoInventario.ACTIVO;
            p12.Value = ElNuevoInventario.SERIE;
            p13.Value = ElNuevoInventario.MACADDRESS;
            p14.Value = ElNuevoInventario.SWITCH_ASOCIADO;
            p15.Value = ElNuevoInventario.IP_SWITCH_ASOCIADO;
            p16.Value = ElNuevoInventario.PUERTO_ASOCIADO;
            p17.Value = ElNuevoInventario.SALA;
            p18.Value = ElNuevoInventario.RACK;
            p19.Value = idUsuario;


            cmd.Parameters.Add(p1);
            cmd.Parameters.Add(p2);
            cmd.Parameters.Add(p3);
            cmd.Parameters.Add(p4);
            cmd.Parameters.Add(p5);
            cmd.Parameters.Add(p6);
            cmd.Parameters.Add(p7);
            cmd.Parameters.Add(p8);
            cmd.Parameters.Add(p9);
            cmd.Parameters.Add(p10);
            cmd.Parameters.Add(p11);
            cmd.Parameters.Add(p12);
            cmd.Parameters.Add(p13);
            cmd.Parameters.Add(p14);
            cmd.Parameters.Add(p15);
            cmd.Parameters.Add(p16);
            cmd.Parameters.Add(p17);
            cmd.Parameters.Add(p18);
            cmd.Parameters.Add(p19);
     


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

        public Models.Inventario.InventarioSugerido ObtenerRegistroInventario(String ACTIVO,String SERIE)
        {


            Models.Inventario.InventarioSugerido ElInventario = new Models.Inventario.InventarioSugerido();

            try
            {
                String queryString = "SELECT " +
                                         "[PROYECTO] " +
                                         " ,[EDIFICIO]" +
                                         " ,[PISO]" +
                                         " ,[SALA]" +
                                         " ,[RACK]" +
                                         " ,[MODELO]" +
                                         " ,[NOMBRE]" +
                                         " ,[IP_INTERNA1]" +
                                         " ,[MONITOREABLE]" +
                                         " ,[FECHA_ENTREGA]" +
                                         " ,[NUMERO_ACTA]" +
                                         " ,[UNIDAD_PROGRAMATICA]" +
                                         " ,[ORDEN_SERVICIO]" +
                                         " ,[ACTIVO]" +
                                         " ,[SERIE]" +
                                         " ,[MACADDRESS]" +
                                         " ,[SWITCH_ASOCIADO]" +
                                         " ,[IPSWITCH_ASOCIADO]" +
                                         " ,[PUERTO_ASOCIADO]" +
                                         ",(SELECT top 1 E.ID FROM [VINVENTARIO] V INNER JOIN EDIFICIOS E ON V.EDIFICIO=E.NOMBRE WHERE V.ACTIVO='" + ACTIVO + "') AS ID_EDIFICIO" +
                                         ",(SELECT top 1 V.ID_PISO FROM INVENTARIO V WHERE ACTIVO ='" + ACTIVO + "') AS ID_PISO" +
                                         ",(SELECT top 1 V.ID_MODELO FROM INVENTARIO V WHERE ACTIVO = '" + ACTIVO + "') AS ID_MODELO,ID" +
                                       " FROM [VINVENTARIO]" +
                                       " WHERE ACTIVO='" + ACTIVO + "' AND ESTADO <> 'EN CUSTODIA DEL ICE'" +
                                       "UNION ALL" +
                                       " SELECT [PROYECTO]  ,[EDIFICIO] ,[PISO] ,'' AS SALA,'' AS RACK,[MODELO],'' AS NOMBRE,'' AS IP_INTERNA1,'' AS MONITOREABLE" +
                                       " ,'' AS FECHA_ENTREGA,'' AS NUMERO_ACTA,'' AS UNIDAD_PROGRAMATICA,'' AS ORDEN_SERVICIO,[ACTIVO],[SERIE],'' AS MACADDRESS" +
                                      "  ,'' AS SWITCH_ASOCIADO,'' AS IPSWITCH_ASOCIADO,'' AS PUERTO_ASOCIADO," +
                                       " (SELECT E.ID FROM [VINVENTARIO_ICE] V INNER JOIN EDIFICIOS E ON V.EDIFICIO = E.NOMBRE WHERE SERIE LIKE '%"+SERIE+"%') AS ID_EDIFICIO," +
                                       " (SELECT TOP 1 V.ID_PISO FROM INVENTARIO_ICE V WHERE  SERIE LIKE '%" + SERIE + "%') AS ID_PISO," +
                                       " (SELECT TOP 1 V.ID_MODELO FROM INVENTARIO_ICE V WHERE SERIE LIKE '%" + SERIE + "%') AS ID_MODELO,ID" +
                                       " FROM [VINVENTARIO_ICE] WHERE SERIE LIKE '%" + SERIE + "%' AND ESTADO <>4";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ElInventario.ID_PROYECTO = reader[0].ToString();
                        ElInventario.EDIFICIO = reader[1].ToString();
                        ElInventario.PISO = int.Parse(reader[2].ToString());
                        ElInventario.SALA = reader[3].ToString();
                        ElInventario.RACK = reader[4].ToString();
                        ElInventario.MODELO = reader[5].ToString();
                        ElInventario.NOMBRE = reader[6].ToString();
                        ElInventario.IP_INTERNA = reader[7].ToString();
                        ElInventario.MONITOREABLE = Convert.ToBoolean(reader[8].ToString());
                        ElInventario.FECHA_ENTREGA = reader[9].ToString();
                        if (ElInventario.FECHA_ENTREGA == "1/1/1900 00:00:00")
                        {
                            ElInventario.FECHA_ENTREGA = "";
                        }
                        ElInventario.NUMERO_ACTA = reader[10].ToString();
                        ElInventario.UNIDAD_PROGRAMATICA = reader[11].ToString();
                        ElInventario.ORDEN_SERVICIO = reader[12].ToString();
                        ElInventario.ACTIVO = reader[13].ToString();
                        ElInventario.SERIE = reader[14].ToString();
                        ElInventario.MACADDRESS = reader[15].ToString();
                        ElInventario.SWITCH_ASOCIADO = reader[16].ToString();
                        ElInventario.IP_SWITCH_ASOCIADO = reader[17].ToString();
                        ElInventario.PUERTO_ASOCIADO = reader[18].ToString();
                        ElInventario.ID_EDIFICIO = int.Parse(reader[19].ToString());
                        ElInventario.ID_PISO = int.Parse(reader[20].ToString());
                        ElInventario.ID_MODELO = int.Parse(reader[21].ToString());
                        ElInventario.ID = int.Parse(reader[22].ToString());
            
                       

                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElInventario;
        }
        public int ObtenerIdPisos(int Edificio)
        {

            int IDPISO = 0;
            try
            {
                String queryString = "SELECT ID,NOMBRE" +
                                     " FROM PISOS" +
                                     " where ID_EDIFICIO=" + Edificio + "";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        PisosSICOI ElPiso = new PisosSICOI();
                        ElPiso.ID = int.Parse(reader[0].ToString());
                        ElPiso.NOMBRE = reader[1].ToString();

                        IDPISO = ElPiso.ID;
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return IDPISO;
        }

     
        public List<ProyectoMesaDeServicioV2.Models.Inventario.Modelos> ObtenerModelos(String ACTIVO,String SERIE)
        {

            List<ProyectoMesaDeServicioV2.Models.Inventario.Modelos> LaListaDeEdificios = new List<ProyectoMesaDeServicioV2.Models.Inventario.Modelos>();

            try
            {
                String queryString = "SELECT E.ID,E.NOMBRE"+
                                       " FROM [VINVENTARIO] V" +
                                       " INNER JOIN MODELOS E ON V.MODELO = E.NOMBRE" +
                                       "  WHERE V.ACTIVO = '"+ACTIVO+"'" +
                                       "  UNION ALL" +
                                       "  SELECT E.ID,E.NOMBRE" +
                                       " FROM [VINVENTARIO_ICE] V" +
                                       " INNER JOIN MODELOS E ON V.MODELO = E.NOMBRE" +
                                       "  WHERE V.ACTIVO = '" + ACTIVO + "' AND SERIE = '" + SERIE + "'";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.Inventario.Modelos ElModelo = new Models.Inventario.Modelos();
                        ElModelo.Id = int.Parse(reader[0].ToString());
                        ElModelo.Nombre = reader[1].ToString();

                        LaListaDeEdificios.Add(ElModelo);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEdificios;
        }

        public Models.Historial.HistoricoDelInventario ObtenerUltimaEntradaUsuario(int IdUsuario)
        {


            Models.Historial.HistoricoDelInventario ElHistorial = new Models.Historial.HistoricoDelInventario();

            try
            {
                String queryString = "SELECT TOP 1 *, CASE WHEN VALOR_ANTERIOR LIKE '%SIGA%' THEN SUBSTRING(VALOR_ANTERIOR,31,40) ELSE ' ' END AS SIGA FROM HISTORIAL_INVENTARIO WHERE ID_USUARIO = " + IdUsuario +
                                     " AND (VALOR_ACTUAL LIKE 'INSTALADO EN EL CLIENTE%' OR VALOR_ACTUAL LIKE 'EN CUSTODIA DEL ICE%') " +
                                     "ORDER BY FECHA_REGISTRO DESC ";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElHistorial.Id = int.Parse(reader[0].ToString());
                        ElHistorial.Accion = reader[1].ToString();
                        ElHistorial.IdUsuario = int.Parse(reader[2].ToString());
                        ElHistorial.IdIObjeto = int.Parse(reader[3].ToString());
                        ElHistorial.ValorAnterior = reader[4].ToString();
                        ElHistorial.ValorActual = reader[5].ToString();
                        ElHistorial.FechaRegistro = DateTime.Parse(reader[6].ToString());
                        ElHistorial.Siga = reader[7].ToString();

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

        public String ObtenerUltimoRegistroUsuario(int IdUsuario)
        {
            String Registro = "";

            try
            {
                String queryString = "SELECT TOP 1 VALOR_ACTUAL FROM HISTORIAL_INVENTARIO WHERE ID_USUARIO = " + IdUsuario +
                                     " ORDER BY FECHA_REGISTRO DESC ";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Registro = reader[0].ToString();

                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Registro;
        }

        public Models.Inventario.InventarioSugerido ObtenerInventarioAnteriorxUsuario(int IdUsuario)
        {


            Models.Inventario.InventarioSugerido ElInventario = new Models.Inventario.InventarioSugerido();

            try
            {
                String queryString = "SELECT MACADDRESS, NUMERO_ACTA, UNIDAD_PROGRAMATICA, ORDEN_SERVICIO, MONITOREABLE, FECHA_ENTREGA" +
                                     ",RACK, ID_PISO,ID_PROYECTO, SALA, NOMBRE , SWITCH_ASOCIADO,IPSWITCH_ASOCIADO, PUERTO_ASOCIADO" +
                                     ",(SELECT TOP 1 P.ID_EDIFICIO FROM PISOS P WHERE P.ID=ID_PISO) AS IDE_DIFICIO,SERIE,ACTIVO" +
                                    " FROM INVENTARIO WHERE ID = (SELECT TOP 1 ID_INVENTARIO FROM HISTORIAL_INVENTARIO WHERE ID_USUARIO = " + IdUsuario +
                                     " AND (VALOR_ACTUAL LIKE 'INSTALADO EN EL CLIENTE%' OR VALOR_ACTUAL LIKE 'EN CUSTODIA DEL ICE%') " +
                                     "ORDER BY FECHA_REGISTRO DESC) ";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElInventario.MACADDRESS = reader[0].ToString();
                        ElInventario.NUMERO_ACTA = reader[1].ToString();
                        ElInventario.UNIDAD_PROGRAMATICA = reader[2].ToString();
                        ElInventario.ORDEN_SERVICIO = reader[3].ToString();
                        ElInventario.MONITOREABLE = Convert.ToBoolean(reader[4].ToString());
                        ElInventario.FECHA_ENTREGA = reader[5].ToString();
                        ElInventario.RACK = reader[6].ToString();
                        ElInventario.ID_PISO = Int32.Parse(reader[7].ToString());
                        ElInventario.ID_PROYECTO = reader[8].ToString();
                        ElInventario.SALA = reader[9].ToString();
                        ElInventario.NOMBRE = reader[10].ToString();
                        ElInventario.SWITCH_ASOCIADO = reader[11].ToString();
                        ElInventario.IP_SWITCH_ASOCIADO = reader[12].ToString();
                        ElInventario.PUERTO_ASOCIADO = reader[13].ToString();
                        ElInventario.ID_EDIFICIO = Int32.Parse(reader[14].ToString());
                        ElInventario.SERIE = reader[15].ToString();
                        ElInventario.ACTIVO = reader[16].ToString();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElInventario;
        }

        public int ObtenerIdfamiliaxModelo(int Modelo)
        {

            int IdFamilia = 0;
            try
            {
                String queryString = "SELECT ID_FAMILIA FROM MODELOS WHERE ID = " + Modelo;

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        IdFamilia = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return IdFamilia;
        }

        public List<Models.Solicitud_Cliente> ObtenerSeriesPorUsuario(int IdUsuario)
        {
            List<Models.Solicitud_Cliente> LaListaSeries = new List<Models.Solicitud_Cliente>();
            try
            {
                String dbName = conexiondfl.Database;

                String queryString = "SELECT SERIE FROM INVENTARIO WHERE ID_PROYECTO IN (SELECT FK_PROYECTO_ID FROM " + dbName + 
                                     ".dbo.USUARIOS_CLIENTES_PROYECTOS WHERE FK_USUARIO_ID = " + IdUsuario + ") AND SERIE NOT LIKE '%N/A%' AND ID_MODELO > 0 ";
                conexion.Open();

                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Solicitud_Cliente ElEquipo = new Models.Solicitud_Cliente();
                        ElEquipo.Serie = reader[0].ToString();
                        LaListaSeries.Add(ElEquipo);
                    }
                }

                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaSeries;
        }

        public List<Models.Solicitud_Cliente> ObtenerSeriesPorProyecto(String Contrato)
        {
            List<Models.Solicitud_Cliente> LaListaSeries = new List<Models.Solicitud_Cliente>();
            try
            {
                String dbName = conexiondfl.Database;

                String queryString = "SELECT DISTINCT SERIE FROM INVENTARIO WHERE ID_PROYECTO IN (SELECT C.ID_PROYECTO FROM FDB_HELPDESK.dbo.CONTRATOS C "+
                                     " WHERE C.NUMERO_CONTRATO = '"+Contrato+ "') AND SERIE NOT LIKE '%N/A%' AND ID_MODELO > 0 AND ESTADO NOT IN (0,12,8,10,9,5)" +
                                     "AND SERIE IS NOT NULL AND SERIE NOT LIKE '' ";
                conexion.Open();

                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Solicitud_Cliente ElEquipo = new Models.Solicitud_Cliente();
                        ElEquipo.Serie = reader[0].ToString();
                        LaListaSeries.Add(ElEquipo);
                    }
                }

                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaSeries;
        }

        public List<Models.ModelosEquipos> ObtenerModelosPorProyecto(int Proyecto)
        {
            List<Models.ModelosEquipos> LaListaModelos = new List<Models.ModelosEquipos>();
            try
            {
                String dbName = conexiondfl.Database;

                String queryString = "SELECT I.ID_MODELO AS Id, M.NOMBRE AS Modelo FROM INVENTARIO I JOIN MODELOS M ON I.ID_MODELO = M.ID " +
                                     "WHERE I.ID_PROYECTO = " + Proyecto;
                conexion.Open();

                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.ModelosEquipos ElEquipo = new Models.ModelosEquipos();
                        ElEquipo.ID_Modelo = int.Parse(reader[0].ToString());
                        ElEquipo.NombreModelo = reader[1].ToString();
                        LaListaModelos.Add(ElEquipo);
                    }
                }

                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaModelos;
        }

        public bool ACTUALIZA_INVENTARIO(ProyectoMesaDeServicioV2.Models.Inventario.InventarioSugerido ElInventario)
        {
            bool resultado = false;
            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE [dbo].[INVENTARIO] " +
                             "  SET"+
                                 " [PUERTO_ASOCIADO] = ? " +
                                 " ,[FECHA_MODIFICACION] = GETDATE() " +
                                " WHERE ID = '" + ElInventario.ID + "' ";

      
            OleDbParameter Puerto = new OleDbParameter("PUERTO_ASOCIADO", DbType.String);


            Puerto.Value = ElInventario.PUERTO_ASOCIADO;

            cmd.Parameters.Add(Puerto);
          
            try
            {
                cmd.ExecuteNonQuery();
                resultado = true;
            }
            catch (Exception errorMens)
            {
                String ERROR = errorMens.Message;
                resultado = false;
            }
            finally
            {
                cmd.Connection.Close();
            }
            return resultado;
        }
    }
}
