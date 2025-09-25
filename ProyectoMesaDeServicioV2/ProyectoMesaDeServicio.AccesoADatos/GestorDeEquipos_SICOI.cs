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
    public class GestorDeEquipos_SICOI
    {

        static String Cadena = ConfigurationManager.ConnectionStrings["InventariosEquiposConection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);
        static String CadenaSGS = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public OleDbConnection conexion_sgs = new OleDbConnection(CadenaSGS);
        public IDbConnection Datos_conexion_sgs = new OleDbConnection(CadenaSGS);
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
        //**

        //BUSQUEDA DE EQUIPOS EN EL INVENTARIO SICOI
        public List<Models.Equipo> BuscarEquipos(String tipoEquipo, String Activo, String Serie, String Edificio, String NombreEquipo)
        {
            List<Models.Equipo> LaListaDeDuevelta = new List<Models.Equipo>();
            try
            {


                String queryString = "SELECT PROYECTO, EDIFICIO, PISO, SALA, RACK, TIPO, MARCA, FAMILIA," +
                                       " MODELO, NOMBRE, IP_INTERNA1,ACTIVO,SERIE, MONITOREABLE, FECHA_ENTREGA," +
                                       " UNIDAD_PROGRAMATICA, ORDEN_SERVICIO, NUMERO_ACTA" +
                                       " FROM VINVENTARIO" +
                                       " WHERE(ESTADO NOT IN('INACTIVO'))" +
                                       " and" +
                                       " (TIPO like '%" + tipoEquipo + "%' and ACTIVO like '%" + Activo + "%' and SERIE like '%" + Serie + "%' and EDIFICIO like '%" + Edificio + "%' and NOMBRE like '%" + NombreEquipo + "%')";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();


                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Equipo ElEquipoBuscado = new Models.Equipo();
                        ElEquipoBuscado.PROYECTO = reader[0].ToString();
                        ElEquipoBuscado.EDIFICIO = reader[1].ToString().ToUpper();
                        ElEquipoBuscado.PISO = reader[2].ToString().ToUpper();
                        ElEquipoBuscado.SALA = reader[3].ToString().ToUpper();
                        ElEquipoBuscado.RACK = reader[4].ToString().ToUpper();
                        ElEquipoBuscado.Tipo = reader[5].ToString().ToUpper();
                        ElEquipoBuscado.Marca = reader[6].ToString().ToUpper();
                        ElEquipoBuscado.FAMILIA = reader[7].ToString().ToUpper();
                        ElEquipoBuscado.Modelo = reader[8].ToString().ToUpper();
                        ElEquipoBuscado.NOMBRE = reader[9].ToString().ToUpper();
                        ElEquipoBuscado.IP_INTERNA = reader[10].ToString().ToUpper();
                        ElEquipoBuscado.ACTIVO = reader[11].ToString().ToUpper();
                        ElEquipoBuscado.Serie = reader[12].ToString();
                        ElEquipoBuscado.MONITOREABLE = reader[13].ToString().ToUpper();
                        ElEquipoBuscado.FechaEntrega = DateTime.Parse(reader[14].ToString());
                        ElEquipoBuscado.UNIDADPROGRAMATICA = reader[15].ToString();
                        ElEquipoBuscado.ORDENSERVICIO = reader[16].ToString();
                        ElEquipoBuscado.NUMEROACTA = reader[17].ToString().ToUpper();




                        LaListaDeDuevelta.Add(ElEquipoBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeDuevelta;
        }
        //BUSQUEDA DE LUGARES EN EL INVENTARIO SICOI
        public List<Models.Equipo> BuscarLugares()
        {
            List<Models.Equipo> LaListaDeDuevelta = new List<Models.Equipo>();
            try
            {


                String queryString = "SELECT NOMBRE" +
                                       " FROM EDIFICIOS WHERE ESTADO = 1";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();


                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Equipo ElEquipoBuscado = new Models.Equipo();
                        ElEquipoBuscado.EDIFICIO = reader[0].ToString();


                        LaListaDeDuevelta.Add(ElEquipoBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeDuevelta;
        }
        //BUSQUEDA DE EQUIPOS EN EL INVENTARIO SICOI
        public List<Models.Equipo> BuscarConsolidado()
        {
            List<Models.Equipo> LaListaDeDuevelta = new List<Models.Equipo>();
            try
            {


                String queryString = "SELECT PROYECTO, EDIFICIO, PISO, SALA, RACK, TIPO, MARCA, FAMILIA," +
                                       " MODELO, NOMBRE, IP_INTERNA1,ACTIVO,SERIE, MONITOREABLE, FECHA_ENTREGA," +
                                       " UNIDAD_PROGRAMATICA, ORDEN_SERVICIO, NUMERO_ACTA" +
                                       " FROM VINVENTARIO" +
                                       " WHERE(ESTADO NOT IN('INACTIVO'))";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();


                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Equipo ElEquipoBuscado = new Models.Equipo();
                        ElEquipoBuscado.PROYECTO = reader[0].ToString();
                        ElEquipoBuscado.EDIFICIO = reader[1].ToString().ToUpper();
                        ElEquipoBuscado.PISO = reader[2].ToString().ToUpper();
                        ElEquipoBuscado.SALA = reader[3].ToString().ToUpper();
                        ElEquipoBuscado.RACK = reader[4].ToString().ToUpper();
                        ElEquipoBuscado.Tipo = reader[5].ToString().ToUpper();
                        ElEquipoBuscado.Marca = reader[6].ToString().ToUpper();
                        ElEquipoBuscado.FAMILIA = reader[7].ToString().ToUpper();
                        ElEquipoBuscado.Modelo = reader[8].ToString().ToUpper();
                        ElEquipoBuscado.NOMBRE = reader[9].ToString().ToUpper();
                        ElEquipoBuscado.IP_INTERNA = reader[10].ToString().ToUpper();
                        ElEquipoBuscado.ACTIVO = reader[11].ToString().ToUpper();
                        ElEquipoBuscado.Serie = reader[12].ToString();
                        ElEquipoBuscado.MONITOREABLE = reader[13].ToString().ToUpper();
                        ElEquipoBuscado.FechaEntrega = DateTime.Parse(reader[14].ToString());
                        ElEquipoBuscado.UNIDADPROGRAMATICA = reader[15].ToString();
                        ElEquipoBuscado.ORDENSERVICIO = reader[16].ToString();
                        ElEquipoBuscado.NUMEROACTA = reader[17].ToString().ToUpper();




                        LaListaDeDuevelta.Add(ElEquipoBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeDuevelta;
        }


        //BUSQUEDA DE EQUIPOS EN EL INVENTARIO ICE
        public List<Models.Equipo> BuscarEquiposICE(String tipoEquipo, String Activo, String Serie, String Edificio, String NombreEquipo)
        {
            List<Models.Equipo> LaListaDeDuevelta = new List<Models.Equipo>();
            try
            {


                String queryString = "SELECT PROYECTO, EDIFICIO, PISO, SALA, RACK, TIPO, MARCA, FAMILIA," +
                                      "  MODELO, NOMBRE, IP_INTERNA1,ACTIVO,SERIE, MONITOREABLE, FECHA_ENTREGA," +
                                      "  UNIDAD_PROGRAMATICA, ORDEN_SERVICIO, NUMERO_ACTA" +
                                      "  FROM VINVENTARIO" +
                                      "  WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE'))" +
                                      "  and" +
                                     " (TIPO like '%" + tipoEquipo + "%' and ACTIVO like '%" + Activo + "%' and SERIE like '%" + Serie + "%' and EDIFICIO like '%" + Edificio + "%' and NOMBRE like '%" + NombreEquipo + "%')" +
                                     " UNION ALL" +
                                     "  SELECT PROYECTO, EDIFICIO, PISO, '' AS SALA, '' AS RACK, '' AS TIPO, MARCA, FAMILIA," +
                                      "  MODELO, '' AS NOMBRE, '' AS IP_INTERNA1, ACTIVO, SERIE, '' AS MONITOREABLE, '' AS FECHA_ENTREGA," +
                                      "  '' AS UNIDAD_PROGRAMATICA, '' AS ORDEN_SERVICIO, '' AS NUMERO_ACTA" +
                                      "  FROM VINVENTARIO_ICE" +
                                      "  WHERE (ESTADO <> 4)" +
                                      "AND" +
                                      "(ACTIVO like '%" + Activo + "%' and SERIE like '%" + Serie + "%')";


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();


                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Equipo ElEquipoBuscado = new Models.Equipo();
                        ElEquipoBuscado.PROYECTO = reader[0].ToString();
                        ElEquipoBuscado.EDIFICIO = reader[1].ToString().ToUpper();
                        ElEquipoBuscado.PISO = reader[2].ToString().ToUpper();
                        ElEquipoBuscado.SALA = reader[3].ToString().ToUpper();
                        ElEquipoBuscado.RACK = reader[4].ToString().ToUpper();
                        ElEquipoBuscado.Tipo = reader[5].ToString().ToUpper();
                        ElEquipoBuscado.Marca = reader[6].ToString().ToUpper();
                        ElEquipoBuscado.FAMILIA = reader[7].ToString().ToUpper();
                        ElEquipoBuscado.Modelo = reader[8].ToString().ToUpper();
                        ElEquipoBuscado.NOMBRE = reader[9].ToString().ToUpper();
                        ElEquipoBuscado.IP_INTERNA = reader[10].ToString().ToUpper();
                        ElEquipoBuscado.ACTIVO = reader[11].ToString().ToUpper();
                        ElEquipoBuscado.Serie = reader[12].ToString();
                        ElEquipoBuscado.MONITOREABLE = reader[13].ToString().ToUpper();
                        ElEquipoBuscado.FechaEntrega = DateTime.Parse(reader[14].ToString());
                        ElEquipoBuscado.UNIDADPROGRAMATICA = reader[15].ToString();
                        ElEquipoBuscado.ORDENSERVICIO = reader[16].ToString();
                        ElEquipoBuscado.NUMEROACTA = reader[17].ToString().ToUpper();




                        LaListaDeDuevelta.Add(ElEquipoBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeDuevelta;
        }


        public List<Models.Equipo> BuscarEquiposxProyecto(String Activo, String Serie, String Usuario, String Contrato)
        {
            List<Models.Equipo> LaListaDeDuevelta = new List<Models.Equipo>();
            String dbName = Datos_conexion_sgs.Database;
            try
            {

                String queryString = "";
                if (Contrato == "AC-027-17" || Contrato== "AC-002-14")
                {
                    if (Contrato== "AC-027-17")
                    {
                        Contrato = "EDUS Hospitales";
                    }
                    else
                    {
                        Contrato = "EBAIS";
                    }
                    queryString = "SELECT PROYECTO, EDIFICIO, PISO, SALA, RACK, TIPO, MARCA, FAMILIA," +
                                                         "  MODELO, NOMBRE, IP_INTERNA1,ACTIVO,SERIE, MONITOREABLE, ISNULL(FECHA_ENTREGA,'') AS FECHA_ENTREGA," +
                                                         "  UNIDAD_PROGRAMATICA, ORDEN_SERVICIO, NUMERO_ACTA, NUMERO_PARTE" +
                                                         "  FROM VINVENTARIO" +
                                                         "  WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE'))" +
                                                         "  and" +
                                                         " (ACTIVO like '%" + Activo + "%' and SERIE like '%" + Serie + "%')" +
                                                         " AND PROYECTO IN ('" + Contrato + "')  " +
                                                         "UNION ALL" +
                                                         " SELECT PROYECTO, EDIFICIO, PISO, '' AS SALA, '' AS RACK, '' AS TIPO, MARCA, FAMILIA," +
                                                         " MODELO, '' AS NOMBRE, '' AS IP_INTERNA1, ACTIVO, SERIE, '' AS MONITOREABLE, '' AS FECHA_ENTREGA," +
                                                         " '' AS UNIDAD_PROGRAMATICA, '' AS ORDEN_SERVICIO, '' AS NUMERO_ACTA, NUMERO_PARTE" +
                                                         " FROM VINVENTARIO_ICE WHERE (ESTADO <> 4) AND (ACTIVO like '%" + Activo + "%' and SERIE like '%" + Serie + "%') " +
                                                          "AND PROYECTO IN ('"+Contrato+"')  ";


                }
                else
                {
                    queryString = "SELECT PROYECTO, EDIFICIO, PISO, SALA, RACK, TIPO, MARCA, FAMILIA," +
                                                         "  MODELO, NOMBRE, IP_INTERNA1,ACTIVO,SERIE, MONITOREABLE, ISNULL(FECHA_ENTREGA,'') AS FECHA_ENTREGA," +
                                                         "  UNIDAD_PROGRAMATICA, ORDEN_SERVICIO, NUMERO_ACTA, NUMERO_PARTE" +
                                                         "  FROM VINVENTARIO" +
                                                         "  WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE'))" +
                                                         "  and" +
                                                         " (ACTIVO like '%" + Activo + "%' and SERIE like '%" + Serie + "%')" +
                                                         " AND PROYECTO IN (SELECT O.NOMBRE FROM " + dbName + ".DBO.USUARIOS_CLIENTES_PROYECTOS P " +
                                                         "JOIN " + dbName + ".DBO.USUARIOS U ON P.FK_USUARIO_ID = U.ID " +
                                                         "JOIN PROYECTOS O ON P.FK_PROYECTO_ID = O.ID WHERE U.CORREO_ELECTRONICO = '" + Usuario + "')  " +
                                                         "UNION ALL" +
                                                         " SELECT PROYECTO, EDIFICIO, PISO, '' AS SALA, '' AS RACK, '' AS TIPO, MARCA, FAMILIA," +
                                                         " MODELO, '' AS NOMBRE, '' AS IP_INTERNA1, ACTIVO, SERIE, '' AS MONITOREABLE, '' AS FECHA_ENTREGA," +
                                                         " '' AS UNIDAD_PROGRAMATICA, '' AS ORDEN_SERVICIO, '' AS NUMERO_ACTA, NUMERO_PARTE" +
                                                         " FROM VINVENTARIO_ICE WHERE (ESTADO <> 4) AND (ACTIVO like '%" + Activo + "%' and SERIE like '%" + Serie + "%') " +
                                                          "AND PROYECTO IN (SELECT O.NOMBRE FROM " + dbName + ".DBO.USUARIOS_CLIENTES_PROYECTOS P " +
                                                         "JOIN " + dbName + ".DBO.USUARIOS U ON P.FK_USUARIO_ID = U.ID " +
                                                         "JOIN PROYECTOS O ON P.FK_PROYECTO_ID = O.ID WHERE U.CORREO_ELECTRONICO = '" + Usuario + "')  ";

                }




                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();


                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Equipo ElEquipoBuscado = new Models.Equipo();
                        ElEquipoBuscado.PROYECTO = reader[0].ToString();
                        ElEquipoBuscado.EDIFICIO = reader[1].ToString().ToUpper();
                        ElEquipoBuscado.PISO = reader[2].ToString().ToUpper();
                        ElEquipoBuscado.SALA = reader[3].ToString().ToUpper();
                        ElEquipoBuscado.RACK = reader[4].ToString().ToUpper();
                        ElEquipoBuscado.Tipo = reader[5].ToString().ToUpper();
                        ElEquipoBuscado.Marca = reader[6].ToString().ToUpper();
                        ElEquipoBuscado.FAMILIA = reader[7].ToString().ToUpper();
                        ElEquipoBuscado.Modelo = reader[8].ToString().ToUpper();
                        ElEquipoBuscado.NOMBRE = reader[9].ToString().ToUpper();
                        ElEquipoBuscado.IP_INTERNA = reader[10].ToString().ToUpper();
                        ElEquipoBuscado.ACTIVO = reader[11].ToString().ToUpper();
                        ElEquipoBuscado.Serie = reader[12].ToString();
                        ElEquipoBuscado.MONITOREABLE = reader[13].ToString().ToUpper();
                        ElEquipoBuscado.FechaEntrega = DateTime.Parse(reader[14].ToString());
                        ElEquipoBuscado.UNIDADPROGRAMATICA = reader[15].ToString();
                        ElEquipoBuscado.ORDENSERVICIO = reader[16].ToString();
                        ElEquipoBuscado.NUMEROACTA = reader[17].ToString().ToUpper();
                        ElEquipoBuscado.NUMERO_PARTE = reader[18].ToString().ToUpper();




                        LaListaDeDuevelta.Add(ElEquipoBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeDuevelta;
        }
        public List<Models.Equipo> BuscarEquiposX_Proyecto(String tipoEquipo, String Activo, String Serie, String Edificio, String NombreEquipo, String Proyecto)
        {
            List<Models.Equipo> LaListaDeDuevelta = new List<Models.Equipo>();
            try
            {
                String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];
                String queryString = "";

                if ((Proyecto == "GRUPO FYC S.A." || Proyecto == "SERVICIOS TECNOLOGICOS MODERNOS INTEGRADOS / SETEMI S.A.") && Compania !="FSE")
                {
                    queryString = "SELECT PROYECTO, EDIFICIO, PISO, SALA, RACK, TIPO, MARCA, FAMILIA," +
                                        "  MODELO, NOMBRE, IP_INTERNA1,ACTIVO,SERIE, MONITOREABLE, ISNULL(FECHA_ENTREGA,'')  AS FECHA_ENTREGA," +
                                        "  UNIDAD_PROGRAMATICA, ORDEN_SERVICIO, NUMERO_ACTA" +
                                        "  FROM CONSOLIDADO_ICE_EBAIS_V" +
                                         " WHERE TIPO LIKE '%" + tipoEquipo + "%' AND ACTIVO LIKE '%" + Activo + "%' AND SERIE LIKE '%" + Serie + "%' AND EDIFICIO LIKE '%" + Edificio + "%' and NOMBRE LIKE '%" + NombreEquipo + "%'";
                }
                else
                {
                    if ((Proyecto == "MULTISERVICIOS FONT S.A") && Compania != "FSE")
                    {
                        Proyecto = "'EDUS Hospitales'";
                    }

                    queryString = "SELECT PROYECTO, EDIFICIO, PISO, SALA, RACK, TIPO, MARCA, FAMILIA," +
                                          "  MODELO, NOMBRE, IP_INTERNA1,ACTIVO,SERIE, MONITOREABLE, ISNULL(FECHA_ENTREGA,'')  AS FECHA_ENTREGA," +
                                          "  UNIDAD_PROGRAMATICA, ORDEN_SERVICIO, NUMERO_ACTA" +
                                          "  FROM VINVENTARIO" +
                                          "  WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE','EN CUSTODIA DEL TÉCNICO/REGIONAL') AND PROYECTO IN (" + Proyecto + " ))" +
                                          "  and" +
                                         " (TIPO like '%" + tipoEquipo + "%' and ACTIVO like '%" + Activo + "%' and SERIE like '%" + Serie + "%' and EDIFICIO like '%" + Edificio + "%' and NOMBRE like '%" + NombreEquipo + "%')" +
                                         " UNION ALL" +
                                         " SELECT PROYECTO, EDIFICIO, PISO, SALA, RACK, TIPO, MARCA, FAMILIA," +
                                          "  MODELO, NOMBRE, IP_INTERNA1,ACTIVO,SERIE, MONITOREABLE, ISNULL(FECHA_ENTREGA,'')  AS FECHA_ENTREGA," +
                                          "  UNIDAD_PROGRAMATICA, ORDEN_SERVICIO, NUMERO_ACTA" +
                                          "  FROM VINVENTARIO_SUGERIDO" +
                                          "  WHERE(ESTADO_DESC NOT IN('EN INVENTARIO') AND PROYECTO IN (" + Proyecto + " ))" +
                                          "  and" +
                                         " (TIPO like '%" + tipoEquipo + "%' and ACTIVO like '%" + Activo + "%' and SERIE like '%" + Serie + "%' and EDIFICIO like '%" + Edificio + "%' and NOMBRE like '%" + NombreEquipo + "%')";
                }



                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();


                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Equipo ElEquipoBuscado = new Models.Equipo();
                        ElEquipoBuscado.PROYECTO = reader[0].ToString();
                        ElEquipoBuscado.EDIFICIO = reader[1].ToString().ToUpper();
                        ElEquipoBuscado.PISO = reader[2].ToString().ToUpper();
                        ElEquipoBuscado.SALA = reader[3].ToString().ToUpper();
                        ElEquipoBuscado.RACK = reader[4].ToString().ToUpper();
                        ElEquipoBuscado.Tipo = reader[5].ToString().ToUpper();
                        ElEquipoBuscado.Marca = reader[6].ToString().ToUpper();
                        ElEquipoBuscado.FAMILIA = reader[7].ToString().ToUpper();
                        ElEquipoBuscado.Modelo = reader[8].ToString().ToUpper();
                        ElEquipoBuscado.NOMBRE = reader[9].ToString().ToUpper();
                        ElEquipoBuscado.IP_INTERNA = reader[10].ToString().ToUpper();
                        ElEquipoBuscado.ACTIVO = reader[11].ToString().ToUpper();
                        ElEquipoBuscado.Serie = reader[12].ToString();
                        ElEquipoBuscado.MONITOREABLE = reader[13].ToString().ToUpper();
                        ElEquipoBuscado.FechaEntrega = DateTime.Parse(reader[14].ToString());
                        ElEquipoBuscado.UNIDADPROGRAMATICA = reader[15].ToString();
                        ElEquipoBuscado.ORDENSERVICIO = reader[16].ToString();
                        ElEquipoBuscado.NUMEROACTA = reader[17].ToString().ToUpper();




                        LaListaDeDuevelta.Add(ElEquipoBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeDuevelta;
        }

        public List<Models.Equipo> BuscarNumeroPartexModelo(String Modelo, String Usuario)
        {
            List<Models.Equipo> LaListaDeDuevelta = new List<Models.Equipo>();
            String dbName = Datos_conexion_sgs.Database;
            try
            {


                String queryString = "SELECT PROYECTO, FAMILIA, MODELO, NUMERO_PARTE, (SELECT COUNT(*) FROM VINVENTARIO V WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE')) AND (MODELO = '" + Modelo + "') " +
                    "AND PROYECTO IN(SELECT O.NOMBRE FROM " + dbName + ".DBO.USUARIOS_CLIENTES_PROYECTOS P JOIN " + dbName + ".DBO.USUARIOS U ON P.FK_USUARIO_ID = U.ID JOIN PROYECTOS O ON P.FK_PROYECTO_ID = O.ID " +
                    "WHERE U.CORREO_ELECTRONICO = '" + Usuario + "') AND MODELO = I.MODELO AND NUMERO_PARTE = I.NUMERO_PARTE) AS CANTIDAD, " +
                    "(SELECT COUNT(*) FROM " + dbName + ".dbo.EQUIPOS_SOLICITADOS E WHERE MODELO = '" + Modelo + "' AND NUMERO_PARTE = I.NUMERO_PARTE  collate Modern_Spanish_CI_AS AND ESTADO = 1 ) AS DISPONIBLE " +
                    "FROM VINVENTARIO I WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE')) and(MODELO = '" + Modelo + "') AND PROYECTO IN(SELECT O.NOMBRE FROM " + dbName + ".DBO.USUARIOS_CLIENTES_PROYECTOS P " +
                    "JOIN " + dbName + ".DBO.USUARIOS U ON P.FK_USUARIO_ID = U.ID JOIN PROYECTOS O ON P.FK_PROYECTO_ID = O.ID WHERE U.CORREO_ELECTRONICO = '" + Usuario + "')";


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();


                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Equipo ElEquipoBuscado = new Models.Equipo();
                        ElEquipoBuscado.PROYECTO = reader[0].ToString();
                        ElEquipoBuscado.FAMILIA = reader[1].ToString().ToUpper();
                        ElEquipoBuscado.Modelo = reader[2].ToString().ToUpper();
                        ElEquipoBuscado.NUMERO_PARTE = reader[3].ToString().ToUpper();
                        ElEquipoBuscado.CANTIDAD = int.Parse(reader[4].ToString());
                        ElEquipoBuscado.CANTIDAD_DISPONIBLE = int.Parse(reader[5].ToString());




                        LaListaDeDuevelta.Add(ElEquipoBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeDuevelta;
        }

        public List<Models.Equipo> BuscarEquiposxModelo(String Modelo, String Usuario)
        {
            List<Models.Equipo> LaListaDeDuevelta = new List<Models.Equipo>();
            String dbName = Datos_conexion_sgs.Database;
            try
            {


                String queryString = "SELECT I.PROYECTO, I.FAMILIA, I.MODELO, I.NUMERO_PARTE, I.SERIE, I.ACTIVO, ESTADO, " +
                                     "CASE WHEN ESTADO = 'PRESTAMO' OR ESTADO = 'DEMO' THEN CONVERT(NVARCHAR, (SELECT FECHA_DEVOLUCION FROM " + dbName + ".DBO.DATOS_SOLICITUD_EQUIPOS E " +
                                     "WHERE E.NUMERO_PARTE = I.NUMERO_PARTE collate Modern_Spanish_CI_AS),3) ELSE '' END AS FECHA_DEVOLUCION " +
                                     "FROM VINVENTARIO I WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE')) and(MODELO = '" + Modelo + "') " +
                                     "AND PROYECTO IN(SELECT O.NOMBRE FROM " + dbName + ".DBO.USUARIOS_CLIENTES_PROYECTOS P JOIN " + dbName + ".DBO.USUARIOS U ON P.FK_USUARIO_ID = U.ID " +
                                     "JOIN PROYECTOS O ON P.FK_PROYECTO_ID = O.ID WHERE U.CORREO_ELECTRONICO = '" + Usuario + "')";


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();


                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Equipo ElEquipoBuscado = new Models.Equipo();
                        ElEquipoBuscado.PROYECTO = reader[0].ToString();
                        ElEquipoBuscado.FAMILIA = reader[1].ToString().ToUpper();
                        ElEquipoBuscado.Modelo = reader[2].ToString().ToUpper();
                        ElEquipoBuscado.NUMERO_PARTE = reader[3].ToString().ToUpper();
                        ElEquipoBuscado.Serie = reader[4].ToString();
                        ElEquipoBuscado.ACTIVO = reader[5].ToString();
                        ElEquipoBuscado.ESTADO_DESC = reader[6].ToString();
                        ElEquipoBuscado.FECHA_DEV_DESC = reader[7].ToString();




                        LaListaDeDuevelta.Add(ElEquipoBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeDuevelta;
        }

        public Models.Equipo Buscar_Equipo_Filtro(String Filtro, String Proyecto)
        {
            Models.Equipo ElEquipoBuscado = new Models.Equipo();
            try
            {
                if (Proyecto == "GRUPO FYC S.A." || Proyecto == "SERVICIOS TECNOLOGICOS MODERNOS INTEGRADOS / SETEMI S.A.")
                {
                    Proyecto = "EBAIS";
                }
                else if (Proyecto == "MULTISERVICIOS FONT S.A")
                {
                    Proyecto = "EDUS Hospitales";
                }


                String queryString = "SELECT TOP 1 PROYECTO, EDIFICIO, PISO, SALA, RACK, TIPO, MARCA, FAMILIA," +
                                      "  MODELO, NOMBRE, IP_INTERNA1,ACTIVO,SERIE, MONITOREABLE, FECHA_ENTREGA," +
                                      "  UNIDAD_PROGRAMATICA, ORDEN_SERVICIO, NUMERO_ACTA" +
                                      "  FROM VINVENTARIO" +
                                      "  WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE','EN CUSTODIA DEL TÉCNICO/REGIONAL') AND PROYECTO='" + Proyecto + "' )" +
                                      "  AND " + Filtro;



                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();


                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        
                        ElEquipoBuscado.PROYECTO = reader[0].ToString();
                        ElEquipoBuscado.EDIFICIO = reader[1].ToString().ToUpper();
                        ElEquipoBuscado.PISO = reader[2].ToString().ToUpper();
                        ElEquipoBuscado.SALA = reader[3].ToString().ToUpper();
                        ElEquipoBuscado.RACK = reader[4].ToString().ToUpper();
                        ElEquipoBuscado.Tipo = reader[5].ToString().ToUpper();
                        ElEquipoBuscado.Marca = reader[6].ToString().ToUpper();
                        ElEquipoBuscado.FAMILIA = reader[7].ToString().ToUpper();
                        ElEquipoBuscado.Modelo = reader[8].ToString().ToUpper();
                        ElEquipoBuscado.NOMBRE = reader[9].ToString().ToUpper();
                        ElEquipoBuscado.IP_INTERNA = reader[10].ToString().ToUpper();
                        ElEquipoBuscado.ACTIVO = reader[11].ToString().ToUpper();
                        ElEquipoBuscado.Serie = reader[12].ToString();
                        ElEquipoBuscado.MONITOREABLE = reader[13].ToString().ToUpper();
                        ElEquipoBuscado.FechaEntrega = DateTime.Parse(reader[14].ToString());
                        ElEquipoBuscado.UNIDADPROGRAMATICA = reader[15].ToString();
                        ElEquipoBuscado.ORDENSERVICIO = reader[16].ToString();
                        ElEquipoBuscado.NUMEROACTA = reader[17].ToString().ToUpper();

                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return ElEquipoBuscado;
        }
        public Models.Equipo Buscar_Equipo(String Proyecto)
        {
            Models.Equipo ElEquipoBuscado = new Models.Equipo();
            try
            {
                if (Proyecto == "GRUPO FYC S.A." || Proyecto == "SERVICIOS TECNOLOGICOS MODERNOS INTEGRADOS / SETEMI S.A.")
                {
                    Proyecto = "EBAIS";
                }
                else if (Proyecto == "MULTISERVICIOS FONT S.A")
                {
                    Proyecto = "EDUS Hospitales";
                }


                String queryString = "SELECT TOP 1 PROYECTO, EDIFICIO, PISO, SALA, RACK, TIPO, MARCA, FAMILIA," +
                                      "  MODELO, NOMBRE, IP_INTERNA1,ACTIVO,SERIE, MONITOREABLE, FECHA_ENTREGA," +
                                      "  UNIDAD_PROGRAMATICA, ORDEN_SERVICIO, NUMERO_ACTA" +
                                      "  FROM VINVENTARIO" +
                                      "  WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE','EN CUSTODIA DEL TÉCNICO/REGIONAL') AND PROYECTO='" + Proyecto;



                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();


                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                       
                      
                        ElEquipoBuscado.Tipo = reader[0].ToString().ToUpper();
                        ElEquipoBuscado.Marca = reader[1].ToString().ToUpper();
                        ElEquipoBuscado.FAMILIA = reader[2].ToString().ToUpper();
                        ElEquipoBuscado.Modelo = reader[3].ToString().ToUpper();
                    

                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return ElEquipoBuscado;
        }
    }
}
