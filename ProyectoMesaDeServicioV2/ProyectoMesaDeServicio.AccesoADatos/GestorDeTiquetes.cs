using ProyectoMesaDeServicioV2.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;



namespace ProyectoMesaDeServicioV2.AccesoADatos
{
    public class GestorDeTiquetes
    {
        static String CadenaSQL = ConfigurationManager.ConnectionStrings["DefaultConnection2"].ConnectionString;
        static String Cadena = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        static String CadenaHistorial = ConfigurationManager.ConnectionStrings["HistorialConection"].ConnectionString;
        static String CadenaInventario = ConfigurationManager.ConnectionStrings["InventariosEquiposConection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);
        public OleDbConnection conexion_historial = new OleDbConnection(CadenaHistorial);
        public OleDbConnection conexion_inventario = new OleDbConnection(CadenaInventario);
        public IDbConnection Datos_conexion_historial = new OleDbConnection(CadenaHistorial);
        public IDbConnection Datos_conexion_Inventario = new OleDbConnection(CadenaInventario);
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

        ////////////////////////////////////////CONSULTAS TIQUETES MESA DE SERVICIO   
        /// <summary>
        /// 
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public List<Models.ECPDS_Equipos> ObtenerEquipos()
        {
            List<Models.ECPDS_Equipos> Equipos = new List<Models.ECPDS_Equipos>();
            String dbName = Datos_conexion_Inventario.Database;
            try
            {
                String queryString = "SELECT IDEQUIPO,NOMBREEQUIPO,DESCRIPCIONEQUIPO FROM ECPDS_EQUIPOS";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.ECPDS_Equipos Equipo = new Models.ECPDS_Equipos();
                        Equipo.IdEquipo = int.Parse(reader[0].ToString());
                        Equipo.NombreEquipo = reader[1].ToString();
                        Equipo.DescripcionEquipo = reader[2].ToString();
                        Equipos.Add(Equipo);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Equipos;
        }

        public List<Models.ECPDS_Categorias> ObtenerCategorias(int IdEquipo)
        {
            List<Models.ECPDS_Categorias> Categorias = new List<Models.ECPDS_Categorias>();
            String dbName = Datos_conexion_Inventario.Database;
            try
            {
                String queryString = " SELECT A.IDCATEGORIA,(SELECT NOMBRECATEGORIA FROM ECPDS_CATEGORIAS WHERE IDCATEGORIA = A.IDCATEGORIA)CATEGORIA FROM ECPDS_EQUIPOCATEGORIA A WHERE IDEQUIPO = " + IdEquipo;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.ECPDS_Categorias Categoria = new Models.ECPDS_Categorias();
                        Categoria.IdCategoria = int.Parse(reader[0].ToString());
                        Categoria.NombreCategoria = reader[1].ToString();

                        Categorias.Add(Categoria);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Categorias;
        }
        public List<Models.ECPDS_Diagnosticos> ObtenerDiagnosticos(int IdProblema)
        {
            List<Models.ECPDS_Diagnosticos> Diagnosticos = new List<Models.ECPDS_Diagnosticos>();
            String dbName = Datos_conexion_Inventario.Database;
            try
            {
                String queryString = "SELECT IDDIAGNOSTICO,NOMBREDIAGNOSTICO FROM ECPDS_Diagnosticos WHERE IdDiagnostico IN (SELECT IdDiagnostico FROM ECPDS_ProblemaDiagnostico WHERE IdProblema = " + IdProblema + ")";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.ECPDS_Diagnosticos Diagnostico = new Models.ECPDS_Diagnosticos();
                        Diagnostico.IdDiagnostico = int.Parse(reader[0].ToString());
                        Diagnostico.NombreDiagnostico = reader[1].ToString();

                        Diagnosticos.Add(Diagnostico);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Diagnosticos;
        }
        public List<Models.ECPDS_Soluciones> ObtenerSoluciones(int IdDiagnostico)
        {
            List<Models.ECPDS_Soluciones> Soluciones = new List<Models.ECPDS_Soluciones>();
            String dbName = Datos_conexion_Inventario.Database;
            try
            {
                String queryString = "SELECT IDSOLUCION,NOMBRESOLUCION FROM ECPDS_Soluciones WHERE IdSolucion IN (SELECT IdSolucion FROM ECPDS_DiagnosticoSolucion WHERE IdDiagnostico = " + IdDiagnostico + ")";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.ECPDS_Soluciones Solucion = new Models.ECPDS_Soluciones();
                        Solucion.IdSolucion = int.Parse(reader[0].ToString());
                        Solucion.NombreSolucion = reader[1].ToString();

                        Soluciones.Add(Solucion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Soluciones;
        }
        public List<Models.ECPDS_Problemas> ObtenerProblemas(int IdEquipo, int IdCategoria)
        {
            List<Models.ECPDS_Problemas> Problemas = new List<Models.ECPDS_Problemas>();
            String dbName = Datos_conexion_Inventario.Database;
            try
            {
                String queryString = "select IdProblema,NombreProblema from ECPDS_PROBLEMAS where idproblema in (select IdProblema from ECPDS_EQUIPOCATEGORIAPROBLEMA where idequipocategoria in(SELECT IdEquipoCategoria FROM ECPDS_EquipoCategoria WHERE IDEQUIPO = " + IdEquipo + " and IDCATEGORIA = " + IdCategoria + "))";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.ECPDS_Problemas Problema = new Models.ECPDS_Problemas();
                        Problema.IdProblema = int.Parse(reader[0].ToString());
                        Problema.NombreProblema = reader[1].ToString();

                        Problemas.Add(Problema);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Problemas;
        }

        public Models.ECPDSTiqueteDesc ObtenerECPDS(int id, int Tipo)
        {
            Models.ECPDSTiqueteDesc ElTiqueteBuscado = new Models.ECPDSTiqueteDesc();
            String dbName = Datos_conexion_Inventario.Database;
            try
            {
                String queryString = "select(select NombreEquipo from ECPDS_EQUIPOS WHERE IDEQUIPO = A.IDEQUIPO)Equipo,";
                queryString = queryString + "(select NombreCategoria from dbo.ECPDS_CategoriaS WHERE IDCategoria = A.IDCategoria)Categoria,";
                queryString = queryString + "(select NombreProblema from ECPDS_ProblemaS WHERE IDProblema = A.IDProblema)Problema,";
                queryString = queryString + "(select NombreDiagnostico from ECPDS_DiagnosticoS WHERE IDDiagnostico = A.IDDiagnostico)Diagnostico,";
                queryString = queryString + "(select NombreSolucion from ECPDS_SolucioneS WHERE IDSolucion = A.IDSolucion)Solucion";
                queryString = queryString + " from  ecpds_tiquete A";
                queryString = queryString + " where idtiquete = " + id + " and tipoecpdstiquete = " + Tipo;

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTiqueteBuscado.Equipo = reader[0].ToString();
                        ElTiqueteBuscado.Categoria = reader[1].ToString();
                        ElTiqueteBuscado.Problema = reader[2].ToString();
                        ElTiqueteBuscado.Diagnostico = reader[3].ToString();
                        ElTiqueteBuscado.Solucion = reader[4].ToString();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElTiqueteBuscado;
        }
        public Models.Tiquete ObtenerTiquete(int id)
        {
            Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
            String dbName = Datos_conexion_Inventario.Database;
            try
            {
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = conexion.CreateCommand();
                ConexionABaseDeDatos.CommandText = "{call OBTENER_TIQUETES_POR_ID(?)}";

                //        String queryString = "SELECT ID, NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
                //", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
                //", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
                //", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO,ESTADO,FECHA_ESTIMADA,NUMERO_CASO," +
                //"NUMERO_ACTIVO,FECHA_INGRESO_A_MESA, LINEA_CONECTIVIDAD,(SELECT count(*)CUENTA FROM OBSERVACIONES where FK_ID_TIQUETE=A.ID AND ESTADO=1 )OBSERVACIONES,CASE WHEN FECHA_ESTIMADA>=GETDATE() THEN 1 ELSE 0 END AS CUMPLE_SLA, ISNULL(FECHA_LIMITE, '1900-01-01 00:00:00.000') AS FECHA_LIMITE, SUCURSAL, " +
                //"CASE WHEN A.NUMERO_ACTIVO <> 'N/A' THEN ISNULL((SELECT TOP 1 I.NOMBRE FROM " + dbName + ".dbo.INVENTARIO I where I.ACTIVO = A.NUMERO_ACTIVO collate Modern_Spanish_CI_AS AND I.SERIE = A.SERIE_EQUIPO collate Modern_Spanish_CI_AS),'N/R') ELSE '' END AS NOMBRE_EQUIPO" +
                //"  FROM TIQUETE A WHERE ID ='" + id + "';";

                //OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbParameter IdTiquete = new OleDbParameter("ID_TIQUETE", DbType.Int32);

                IdTiquete.Value = id;

                ConexionABaseDeDatos.Parameters.Add(IdTiquete);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[25].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[26].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[27].ToString();
                        ElTiqueteBuscado.FechaDeLlegadaAMesa = DateTime.Parse(reader[28].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[29].ToString());
                        ElTiqueteBuscado.CantObservaciones = int.Parse(reader[30].ToString());
                        ElTiqueteBuscado.CumpleSLA = int.Parse(reader[31].ToString());
                        ElTiqueteBuscado.FechaLimite = DateTime.Parse(reader[32].ToString());
                        ElTiqueteBuscado.Sucursal = reader[33].ToString();
                        ElTiqueteBuscado.Nombre_Equipo = reader[34].ToString();
                        ElTiqueteBuscado.CondicionComercialDesc = reader[35].ToString();
                        ElTiqueteBuscado.TipoMonedaDesc = reader[36].ToString();
                        ElTiqueteBuscado.IdCondicionComercial = int.Parse(reader[37].ToString());
                        ElTiqueteBuscado.TipoMoneda = int.Parse(reader[38].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElTiqueteBuscado;
        }
        public Models.Tiquete ObtenerTiqueteF(int id)
        {
            Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
            String dbName = Datos_conexion_Inventario.Database;
            try
            {
                String queryString = "SELECT ID, NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
        ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
        ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
        ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO,ESTADO,FECHA_ESTIMADA,NUMERO_CASO," +
        "NUMERO_ACTIVO,FECHA_INGRESO_A_MESA, LINEA_CONECTIVIDAD,(SELECT count(*)CUENTA FROM OBSERVACIONES where FK_ID_TIQUETE=A.ID AND ESTADO=1 )OBSERVACIONES,CASE WHEN FECHA_ESTIMADA>=GETDATE() THEN 1 ELSE 0 END AS CUMPLE_SLA, ISNULL(FECHA_LIMITE, '1900-01-01 00:00:00.000') AS FECHA_LIMITE, SUCURSAL  FROM TIQUETE A WHERE ID ='" + id + "' AND ESTADO NOT IN (11,12,23);";

                //"SELECT ID, NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
                // ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
                // ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
                // ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO,ESTADO,FECHA_ESTIMADA,NUMERO_CASO," +
                // "NUMERO_ACTIVO,FECHA_INGRESO_A_MESA, LINEA_CONECTIVIDAD,(SELECT count(*)CUENTA FROM OBSERVACIONES where FK_ID_TIQUETE=A.ID)OBSERVACIONES,CASE WHEN FECHA_ESTIMADA>=GETDATE() THEN 1 ELSE 0 END AS CUMPLE_SLA" +
                // " ,(SELECT NOMBRE FROM "+dbName+".dbo.Inventario "+
                //"WHERE ACTIVO = (SELECT TOP 1 NUMERO_ACTIVO FROM TIQUETE WHERE ID = '"+id+"' COLLATE Modern_Spanish_CI_AS) COLLATE Modern_Spanish_CI_AS) AS NOMBRE_EQUIPO"+
                // "  FROM TIQUETE A WHERE ID ='" + id + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[25].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[26].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[27].ToString();
                        ElTiqueteBuscado.FechaDeLlegadaAMesa = DateTime.Parse(reader[28].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[29].ToString());
                        ElTiqueteBuscado.CantObservaciones = int.Parse(reader[30].ToString());
                        ElTiqueteBuscado.CumpleSLA = int.Parse(reader[31].ToString());
                        ElTiqueteBuscado.FechaLimite = DateTime.Parse(reader[32].ToString());
                        ElTiqueteBuscado.Sucursal = reader[33].ToString();
                        //ElTiqueteBuscado.Nombre_Equipo = reader[32].ToString();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElTiqueteBuscado;
        }
        public Boolean ObtenerEstadoDeTiquete(int id)
        {
            Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
            Boolean Condicion = false;
            try
            {

                String queryString = "SELECT ID, ESTADO FROM TIQUETE WHERE ID ='" + id + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[1].ToString());
                        if (ElTiqueteBuscado.Estado == 2 || ElTiqueteBuscado.Estado == 3 || ElTiqueteBuscado.Estado == 22)
                        {
                            Condicion = true;
                        }
                        else
                        {
                            Condicion = false;
                        }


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
        public Models.Tiquete ObtenerTiqueteAPI(int id)
        {
            Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
            try
            {
                String queryString = "SELECT ID, NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
     ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
     ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
     ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO,ESTADO,FECHA_ESTIMADA,NUMERO_CASO,(SELECT count(*)CUENTA FROM OBSERVACIONES where FK_ID_TIQUETE=A.ID AND ESTADO=1 )OBSERVACIONES,LINEA_CONECTIVIDAD FROM TIQUETE A WHERE ID ='" + id + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[25].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[26].ToString();
                        ElTiqueteBuscado.CantObservaciones = int.Parse(reader[27].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[28].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElTiqueteBuscado;
        }
        public List<Models.Tiquete> ObtenerTiqueteEnProcesoAPI(int id)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();
            try
            {
                String queryString = "SELECT ID,NOMBRE_EMPRESA, NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
     ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
     ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
     ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO,ESTADO FROM TIQUETE WHERE ID ='" + id + "' AND (ESTADO= '4' OR ESTADO='19');";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeTiquetes;
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnCola()
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();
            String dbName = Datos_conexion_historial.Database;

            try
            {
                String queryString = "SELECT ID, DATEDIFF(dd,GETDATE(),[FECHA_LIMITE]) AS DIAS_VENCIMIENTO,NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
                                     ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
                                     ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
                                     ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO,NUMERO_ACTIVO,FECHA_ESTIMADA, LINEA_CONECTIVIDAD, " +
                                     " CASE WHEN DATEADD(DAY,8,FECHA_REGISTRO) <= GETDATE() THEN 1 ELSE 0 END AS ANTIGUO, " +
                                     "ISNULL((SELECT OBSERVACION FROM OBSERVACIONES O WHERE O.ESTADO=1 AND O.FK_ID_TIQUETE = T.ID AND O.ID = " +
                                     "ISNULL((SELECT TOP 1 VALOR FROM " + dbName + ".DBO.HISTORIAL H WHERE ID_OBJETO = T.ID " +
                                     "AND H.VALOR_ANTERIOR LIKE 'Registra una observación' AND H.VALOR_ACTUAL LIKE '%tiquete sin asignar' " +
                                     "ORDER BY H.FECHA_REGISTRO DESC),0)),'') AS OBSERVACION FROM TIQUETE T " +
                                     "WHERE (ESTADO ='1' OR ESTADO ='7' OR ESTADO ='8'OR ESTADO ='9' OR ESTADO ='21')";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Duracion = reader[1].ToString();
                        ElTiqueteBuscado.NombreDeEmpresa = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[12].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[13].ToString());
                        ElTiqueteBuscado.Detalle = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[15].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[17].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[23].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[25].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[26].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[27].ToString();
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[28].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[29].ToString());
                        ElTiqueteBuscado.Antiguo = int.Parse(reader[30].ToString());
                        ElTiqueteBuscado.Observacion = reader[31].ToString();
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnColaFSE()
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();
            String dbName = Datos_conexion_historial.Database;

            try
            {
                String queryString = "SELECT ID, DATEDIFF(dd,GETDATE(),[FECHA_LIMITE]) AS DIAS_VENCIMIENTO,NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
                                     ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
                                     ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
                                     ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO,NUMERO_ACTIVO,FECHA_LIMITE, LINEA_CONECTIVIDAD, " +
                                     " CASE WHEN DATEADD(DAY,8,FECHA_REGISTRO) <= GETDATE() THEN 1 ELSE 0 END AS ANTIGUO, " +
                                     "ISNULL((SELECT OBSERVACION FROM OBSERVACIONES O WHERE O.ESTADO=1 AND O.FK_ID_TIQUETE = T.ID AND O.ID = " +
                                     "ISNULL((SELECT TOP 1 VALOR FROM " + dbName + ".DBO.HISTORIAL H WHERE ID_OBJETO = T.ID " +
                                     "AND H.VALOR_ANTERIOR LIKE 'Registra una observación' AND H.VALOR_ACTUAL LIKE '%tiquete sin asignar' " +
                                     "ORDER BY H.FECHA_REGISTRO DESC),0)),'') AS OBSERVACION FROM TIQUETE T " +
                                     "WHERE (ESTADO ='1' OR ESTADO ='7' OR ESTADO ='8'OR ESTADO ='9' OR ESTADO ='21')";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Duracion = reader[1].ToString();
                        ElTiqueteBuscado.NombreDeEmpresa = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[12].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[13].ToString());
                        ElTiqueteBuscado.Detalle = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[15].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[17].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[23].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[25].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[26].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[27].ToString();
                        ElTiqueteBuscado.FechaLimite = DateTime.Parse(reader[28].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[29].ToString());
                        ElTiqueteBuscado.Antiguo = int.Parse(reader[30].ToString());
                        ElTiqueteBuscado.Observacion = reader[31].ToString();
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnProcesoDeAtencionPorDepartamento(int IdDepartamelo)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID,NOMBRE_EMPRESA, NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
            ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
            ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
            ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO,NUMERO_ACTIVO FROM TIQUETE " +
            "WHERE (ESTADO='2' OR ESTADO='3' OR ESTADO ='4' OR ESTADO ='5' OR ESTADO ='6'  OR ESTADO='19');";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnProcesoDeAtencionPorDepartamentoParcial(int IdDepartamelo)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID,NOMBRE_EMPRESA, NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
            ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
            ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
            ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO,NUMERO_ACTIVO,FECHA_ESTIMADA" +
            " FROM TIQUETE WHERE (ESTADO='2' OR ESTADO='3' OR ESTADO ='4' OR ESTADO ='5' OR ESTADO ='6' OR ESTADO='19') AND FK_ID_DEPARTAMENTO='" + IdDepartamelo + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[27].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnColaAdministrativa()
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID,NOMBRE_EMPRESA, NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
            ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
            ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
            ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO,NUMERO_ACTIVO,FECHA_ESTIMADA, LINEA_CONECTIVIDAD" +
            " FROM TIQUETE WHERE (ESTADO='14' OR ESTADO='15');";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[27].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[28].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnProcesoDeAtencion()
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String BDName = Datos_conexion_Inventario.Database;
                String queryString = "SELECT ID,DATEDIFF(dd,GETDATE(),[FECHA_LIMITE]) AS DIAS_VENCIMIENTO,NOMBRE_EMPRESA, NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
      ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
      ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
      ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO,DESCRIPCION_EQUIPO , FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO,NUMERO_ACTIVO, " +
      "FECHA_ESTIMADA,FECHA_LIMITE, LINEA_CONECTIVIDAD FROM TIQUETE WHERE (ESTADO='2' OR ESTADO='3' OR ESTADO ='4' OR ESTADO ='5' OR ESTADO ='6' OR ESTADO='19');";

                //           String queryString = "SELECT ID,NOMBRE_EMPRESA, NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
                //", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
                //", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
                //", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO,NUMERO_ACTIVO, " +
                //"FECHA_ESTIMADA, LINEA_CONECTIVIDAD FROM TIQUETE WHERE (ESTADO='2' OR ESTADO='3' OR ESTADO ='4' OR ESTADO ='5' OR ESTADO ='6' OR ESTADO='19');";

                //           String queryString = "SELECT ID,NOMBRE_EMPRESA, NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
                //", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
                //", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, FECHA_CIERE" +
                //", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO,NUMERO_ACTIVO, " +
                //"FECHA_ESTIMADA, LINEA_CONECTIVIDAD FROM TIQUETE WHERE (ESTADO='2' OR ESTADO='3' OR ESTADO ='4' OR ESTADO ='5' OR ESTADO ='6' OR ESTADO='19');";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Duracion = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDeEmpresa = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[12].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[13].ToString());
                        ElTiqueteBuscado.Detalle = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[15].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[16].ToString());

                        // ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        //String fecha = DateTime.Today.ToShortDateString();
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[17].ToString());

                        ElTiqueteBuscado.TiempoEstimado = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[23].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[25].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[26].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[27].ToString();
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[28].ToString());
                        ElTiqueteBuscado.FechaLimite = DateTime.Parse(reader[29].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[30].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }

        public List<ModeloTiqueteDTO> ObtenerInformacionTiqueteAtencion_DesdeSP(IEnumerable<int> estados)
        {
            List<ModeloTiqueteDTO> source = new List<ModeloTiqueteDTO>();
            try
            {
                if (this.conexion.State != ConnectionState.Open)
                    this.conexion.Open();
                using (OleDbCommand oleDbCommand = new OleDbCommand("PA_ObtenerTiquetesPorEstado", this.conexion))
                {
                    oleDbCommand.CommandType = CommandType.StoredProcedure;
                    string str = string.Join<int>(",", estados);
                    oleDbCommand.Parameters.Add("@Estado", OleDbType.VarChar).Value = (object)str;
                    using (OleDbDataReader r = oleDbCommand.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            System.Func<string, string> func1 = (System.Func<string, string>)(name => r[name] != DBNull.Value ? r[name].ToString() : "");
                            System.Func<string, DateTime> func2 = (System.Func<string, DateTime>)(name => r[name] != DBNull.Value ? Convert.ToDateTime(r[name]) : DateTime.MinValue);
                            ModeloTiqueteDTO modeloTiqueteDto = new ModeloTiqueteDTO()
                            {
                                Id = Convert.ToInt32(r["ID"]),
                                Duracion = func1("DIAS_VENCIMIENTO"),
                                NombreDeEmpresa = func1("NOMBRE_EMPRESA").ToUpper(),
                                Tipo_Peticion = func1("TIPO_PETICION").ToUpper(),
                                Titulo = func1("TITULO").ToUpper(),
                                Estado = func1("ESTADO"),
                                NombreEstado = func1("NombreEstadoTiquete"),
                                NumeroDeCaso = func1("NUMERO_CASO").ToUpper(),
                                Detalle = func1("DETALLE").ToUpper(),
                                Prioridad = func1("PRIORIDAD"),
                                ActivoDelEquipo = func1("NUMERO_ACTIVO").ToUpper(),
                                SerieDelEquipo = func1("SERIE_EQUIPO").ToUpper(),
                                ModeloDeEquipo = func1("MODELO").ToUpper(),
                                DescripcionDeEquipo = func1("DESCRIPCION_EQUIPO").ToUpper(),
                                MarcaDeEquipo = func1("MARCA").ToUpper(),
                                TiempoEstimado = func1("TIEMPO_ESTIMADO").ToUpper(),
                                FechaDeRegistro = func2("FECHA_REGISTRO"),
                                FechaEstimada = func2("FECHA_ESTIMADA"),
                                Nombre_Contacto = func1("NOMBRE_CLIENTE").ToUpper(),
                                Apellido_Contacto = func1("APELLIDO_CLIENTE").ToUpper(),
                                Cola = func1("Cola").ToUpper(),
                                TecnicoLider = func1("Tecnico").ToUpper(),
                                EstadoAsignacion = func1("EstadoAsignacionTiquete")
                            };
                            modeloTiqueteDto.FechaActual = DateTime.Now;
                            modeloTiqueteDto.TiempoTranscurrido = (modeloTiqueteDto.FechaActual - modeloTiqueteDto.FechaDeRegistro).Days.ToString() + " días";
                            modeloTiqueteDto.Cumplimiento_SLA = modeloTiqueteDto.FechaActual <= modeloTiqueteDto.FechaEstimada ? "Cumple SLA" : "No Cumple SLA";
                            source.Add(modeloTiqueteDto);
                        }
                    }
                }
            }
            finally
            {
                if (this.conexion.State == ConnectionState.Open)
                    this.conexion.Close();
            }
            return source.OrderByDescending<ModeloTiqueteDTO, int>((System.Func<ModeloTiqueteDTO, int>)(t => t.Id)).ToList<ModeloTiqueteDTO>();
        }


        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnProcesoDeAtencionSGS()
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String BDName = Datos_conexion_Inventario.Database;
                String queryString = "SELECT ID,NOMBRE_EMPRESA, NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
      ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
      ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
      ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO,DESCRIPCION_EQUIPO , FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO,NUMERO_ACTIVO, " +
      "FECHA_ESTIMADA, LINEA_CONECTIVIDAD FROM TIQUETE WHERE (ESTADO='2' OR ESTADO='3' OR ESTADO ='4' OR ESTADO ='5' OR ESTADO ='6' OR ESTADO='19');";

                //           String queryString = "SELECT ID,NOMBRE_EMPRESA, NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
                //", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
                //", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
                //", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO,NUMERO_ACTIVO, " +
                //"FECHA_ESTIMADA, LINEA_CONECTIVIDAD FROM TIQUETE WHERE (ESTADO='2' OR ESTADO='3' OR ESTADO ='4' OR ESTADO ='5' OR ESTADO ='6' OR ESTADO='19');";

                //           String queryString = "SELECT ID,NOMBRE_EMPRESA, NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
                //", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
                //", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, FECHA_CIERE" +
                //", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO,NUMERO_ACTIVO, " +
                //"FECHA_ESTIMADA, LINEA_CONECTIVIDAD FROM TIQUETE WHERE (ESTADO='2' OR ESTADO='3' OR ESTADO ='4' OR ESTADO ='5' OR ESTADO ='6' OR ESTADO='19');";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());

                        // ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        String fecha = DateTime.Today.ToShortDateString();
                        ElTiqueteBuscado.FechaCierre = Convert.ToDateTime(fecha);

                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[27].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[28].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTiquetesEnEstadoAtendiendoYTerminado()
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID FROM TIQUETE WHERE (ESTADO='5' OR ESTADO='9' OR ESTADO='10' OR ESTADO='13' OR ESTADO='14'" +
                    "OR ESTADO='15' OR ESTADO='16' OR ESTADO='17');";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTiquetesPorDepartamentoEnCola(int IdDepartamento)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID, NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
      ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
      ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
      ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO,NUMERO_ACTIVO FROM TIQUETE WHERE FK_ID_DEPARTAMENTO='" + IdDepartamento + "'" +
      " AND (ESTADO ='1' OR ESTADO ='7' OR ESTADO ='8'OR ESTADO ='9');";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesTerminados()
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID,NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
      ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
      ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
      ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO,NUMERO_ACTIVO, LINEA_CONECTIVIDAD FROM TIQUETE" +
      " WHERE (ESTADO ='10' OR ESTADO='17')";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[27].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesTerminadosFSE()
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID, DATEDIFF(dd,GETDATE(),[FECHA_LIMITE]) AS DIAS_VENCIMIENTO,NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
      ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
      ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE,FECHA_LIMITE" +
      ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO,NUMERO_ACTIVO, LINEA_CONECTIVIDAD FROM TIQUETE" +
      " WHERE (ESTADO ='10' OR ESTADO='17')";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Duracion = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDeEmpresa = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[12].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[13].ToString());
                        ElTiqueteBuscado.Detalle = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[15].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[17].ToString());
                        ElTiqueteBuscado.FechaLimite = DateTime.Parse(reader[18].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[23].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[24].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[25].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[26].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[27].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[28].ToString();
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[29].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesCerrados(int IdDepartamento, DateTime FechaAComparar)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();


            String dbName = Datos_conexion_historial.Database;
            try
            {
                String queryString = "SELECT ID,NOMBRE_EMPRESA, NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
      ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
      ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
      ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO, NUMERO_ACTIVO,FECHA_ESTIMADA, LINEA_CONECTIVIDAD, " +
      "(SELECT TOP 1 ISNULL(FECHA_REGISTRO,'')  FROM " + dbName + ".DBO.HISTORIAL WHERE ID_OBJETO = T.ID and VALOR_ANTERIOR = 'Termina la asignación' ORDER BY FECHA_REGISTRO DESC) AS FECHA_TERMINADO " +
      "FROM TIQUETE T WHERE ESTADO ='12' AND MONTH(FECHA_CIERE) = '" + FechaAComparar.Month + "' AND YEAR(FECHA_CIERE) = '" + FechaAComparar.Year + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[27].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[28].ToString());
                        ElTiqueteBuscado.Fecha_Terminado = reader[29].ToString();
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }

        public List<Models.Tiquete> ObtenerTodosLosTiquetesCerradosRango(int IdDepartamento, DateTime FechaAComparar, DateTime FechaFinal)
        {

            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                SqlConnection _conn = new SqlConnection(CadenaSQL);
                _conn.Open();

                SqlCommand _cmd = new SqlCommand();
                _cmd.Connection = _conn;
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "PA_ObtenerTodosTiquetesCerrados";
                _cmd.Parameters.AddWithValue("@FechaInicio", FechaAComparar);
                _cmd.Parameters.AddWithValue("@FechaFin", FechaFinal);
                SqlDataReader reader = _cmd.ExecuteReader();

                while (reader.Read())
                {
                    Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                    ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                    ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                    ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                    ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                    ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                    ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                    ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                    ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                    ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                    ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                    ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                    ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                    ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                    ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                    ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                    ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                    ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                    ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                    ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                    ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                    ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                    ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                    ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                    ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                    ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                    ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                    ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                    ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[27].ToString());
                    ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[28].ToString());
                    ElTiqueteBuscado.Fecha_Terminado = reader[29].ToString();
                    LaListaDeTiquetes.Add(ElTiqueteBuscado);
                }
                _conn.Close();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            return LaListaDeTiquetes;
        }

        public List<ModeloTiqueteDTO> ObtenerTodosLosTiquetesCerradosRangoSP(DateTime fechaInicio, DateTime fechaFin)
        {
            var lista = new List<ModeloTiqueteDTO>();

            try
            {
                if (conexion.State != ConnectionState.Open)
                    conexion.Open();

                using (var cmd = new OleDbCommand("PA_ObtenerTiquetesCerradosPorFechas", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@FechaInicio", OleDbType.Date).Value = fechaInicio;
                    cmd.Parameters.Add("@FechaFin", OleDbType.Date).Value = fechaFin;

                    using (var r = cmd.ExecuteReader())
                    {
                        // Funciones auxiliares
                        Func<string, string> S = name =>
                            r[name] == DBNull.Value ? "" : r[name].ToString();

                        Func<string, DateTime> DT = name =>
                            r[name] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r[name]);

                        while (r.Read())
                        {
                            var tiquete = new ModeloTiqueteDTO
                            {
                                Id = Convert.ToInt32(r["ID"]),
                                NombreDeEmpresa = S("NOMBRE_EMPRESA").ToUpper(),
                                Tipo_Peticion = S("TIPO_PETICION").ToUpper(),
                                Titulo = S("TITULO").ToUpper(),
                                Estado = S("ESTADO"),
                                NombreEstado = S("NombreEstadoTiquete"),
                                NumeroDeCaso = S("NUMERO_CASO"),
                                Detalle = S("DETALLE").ToUpper(),
                                Prioridad = S("PRIORIDAD"),
                                ActivoDelEquipo = S("NUMERO_ACTIVO"),
                                SerieDelEquipo = S("SERIE_EQUIPO"),
                                ModeloDeEquipo = S("MODELO"),
                                DescripcionDeEquipo = S("DESCRIPCION_EQUIPO"),
                                MarcaDeEquipo = S("MARCA"),
                                TiempoEstimado = S("TIEMPO_ESTIMADO"),
                                FechaDeRegistro = DT("FECHA_REGISTRO"),
                                FechaEstimada = DT("FECHA_ESTIMADA"),
                                Nombre_Contacto = S("NOMBRE_CLIENTE").ToUpper(),
                                Apellido_Contacto = S("APELLIDO_CLIENTE").ToUpper(),
                                NumContrato = S("NUMERO_CONTRATO"),
                                Cola = S("Cola"),
                                TecnicoLider = S("Tecnico"),
                                FechaCierre = DT("FECHA_CIERE"),
                                DetalleCierre = S("DETALLE_CIERRE"),
                                EstadoAsignacion = S("EstadoAsignacionTiquete")
                            };

                            // Campos calculados
                            tiquete.FechaActual = DateTime.Now;
                            tiquete.TiempoTranscurrido = (tiquete.FechaActual - tiquete.FechaDeRegistro).Days + " días";
                            tiquete.Cumplimiento_SLA = (tiquete.FechaActual <= tiquete.FechaEstimada)
                                                    ? "Cumple SLA"
                                                    : "No Cumple SLA";
                            int diasFaltantes = (tiquete.FechaEstimada - tiquete.FechaActual).Days;
                            tiquete.Duracion = diasFaltantes + " días";

                            lista.Add(tiquete);
                        }
                    }
                }
            }
            finally
            {
                if (conexion.State == ConnectionState.Open)
                    conexion.Close();
            }

            // Orden descendente por ID (más recientes primero)
            return lista.OrderByDescending(t => t.Id).ToList();
        }




        public List<TipoMoneda> ObtenerTipoMoneda()
        {
            List<Models.TipoMoneda> LaListaDeTipoMoneda = new List<Models.TipoMoneda>();

            try
            {
                SqlConnection _conn = new SqlConnection(CadenaSQL);
                _conn.Open();

                SqlCommand _cmd = new SqlCommand();
                _cmd.Connection = _conn;
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "PA_ObtenerTodosTipoMoneda";
                SqlDataReader reader = _cmd.ExecuteReader();

                while (reader.Read())
                {
                    Models.TipoMoneda ElTipoMoneda = new Models.TipoMoneda();
                    ElTipoMoneda.IdMoneda = int.Parse(reader[0].ToString());
                    ElTipoMoneda.Nombre = reader[1].ToString().ToUpper();
                    ElTipoMoneda.CodigoMoneda = reader[2].ToString().ToUpper();
                    LaListaDeTipoMoneda.Add(ElTipoMoneda);
                }
                _conn.Close();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            return LaListaDeTipoMoneda;
        }
        public List<CondicionComercial> ObtenerCondicionComercial()
        {
            List<Models.CondicionComercial> LaListaDeCondicionComercial = new List<Models.CondicionComercial>();

            try
            {
                SqlConnection _conn = new SqlConnection(CadenaSQL);
                _conn.Open();

                SqlCommand _cmd = new SqlCommand();
                _cmd.Connection = _conn;
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "PA_ObtenerCondicionesComerciales";
                SqlDataReader reader = _cmd.ExecuteReader();

                while (reader.Read())
                {
                    Models.CondicionComercial ElTipoMoneda = new Models.CondicionComercial();
                    ElTipoMoneda.Id = int.Parse(reader[0].ToString());
                    ElTipoMoneda.Nombre = reader[1].ToString().ToUpper();
                    LaListaDeCondicionComercial.Add(ElTipoMoneda);
                }
                _conn.Close();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            return LaListaDeCondicionComercial;
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesCerradosGeneral(DateTime FechaAComparar)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID, DATEDIFF(dd,GETDATE(),[FECHA_LIMITE]) AS DIAS_VENCIMIENTO,NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
      ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
      ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE,FECHA_LIMITE" +
      ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO , NUMERO_ACTIVO, LINEA_CONECTIVIDAD FROM TIQUETE" +
      " WHERE ESTADO ='12' AND MONTH(FECHA_CIERE) = '" + FechaAComparar.Month + "' AND YEAR(FECHA_CIERE) = '" + FechaAComparar.Year + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Duracion = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDeEmpresa = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[12].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[13].ToString());
                        ElTiqueteBuscado.Detalle = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[15].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[17].ToString());
                        ElTiqueteBuscado.FechaLimite = DateTime.Parse(reader[18].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[23].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[24].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[25].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[26].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[27].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[28].ToString();
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[29].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesCerradosGeneralSGS(DateTime FechaAComparar)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID, NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
      ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
      ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
      ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO , NUMERO_ACTIVO, LINEA_CONECTIVIDAD FROM TIQUETE" +
      " WHERE ESTADO ='12' AND MONTH(FECHA_CIERE) = '" + FechaAComparar.Month + "' AND YEAR(FECHA_CIERE) = '" + FechaAComparar.Year + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[27].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public Models.Tiquete ObtenerTiquetePorValores(String Cliente, String Titulo, String Detalle, String NumeroCaso)
        {
            Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
            try
            {
                String queryString = "SELECT ID,ESTADO FROM TIQUETE WHERE (NUMERO_CASO = '" + NumeroCaso + "' AND DETALLE='" + Detalle + "' AND ESTADO = 1) OR (NOMBRE_EMPRESA = '" + Cliente + "' AND TITULO ='" + Titulo + "' AND DETALLE='" + Detalle + "' AND ESTADO = 1);";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[1].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElTiqueteBuscado;

        }
        public Models.Tiquete ObtenerTiqueteParaAgregarAlHistorialCrear(String Cliente, String Titulo, String Detalle, String NumeroCaso)
        {
            Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
            try
            {
                String queryString = "SELECT ID,ESTADO FROM TIQUETE WHERE (NUMERO_CASO = '" + NumeroCaso + "' AND DETALLE='" + Detalle + "' AND ESTADO = 1) OR (NOMBRE_EMPRESA = '" + Cliente + "' AND TITULO ='" + Titulo + "' AND DETALLE='" + Detalle + "' AND ESTADO = 1);";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[1].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElTiqueteBuscado;

        }
        public Models.Tiquete ObtenerTiqueteParaAgregarAlHistorialCrearSolicitudAsignada(String Cliente, String Titulo, String Detalle, String NumeroCaso)
        {
            Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
            try
            {
                String queryString = "SELECT ID,ESTADO FROM TIQUETE WHERE (NUMERO_CASO = '" + NumeroCaso + "' AND DETALLE='" + Detalle + "' AND ESTADO = 2) OR (NOMBRE_EMPRESA = '" + Cliente + "' AND TITULO ='" + Titulo + "' AND DETALLE='" + Detalle + "' AND ESTADO = 2);";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[1].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElTiqueteBuscado;

        }

        /// /////////////////////////////////////// Dashboard

        public List<Models.Tiquete> ObtenerTiquetesEnColaAlMes(DateTime FechaAComparar)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID, ESTADO, FK_ID_DEPARTAMENTO FROM TIQUETE WHERE MONTH(FECHA_REGISTRO) = '" + FechaAComparar.Month + "' AND YEAR(FECHA_REGISTRO) = '" + FechaAComparar.Year + "'" +
      " AND (ESTADO ='1' OR ESTADO ='7' OR ESTADO ='8'OR ESTADO ='9');";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[1].ToString());
                        ElTiqueteBuscado.IdCola = int.Parse(reader[2].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTiquetesEnAtencionAlMes(DateTime FechaAComparar)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID, ESTADO, FK_ID_DEPARTAMENTO FROM TIQUETE WHERE MONTH(FECHA_REGISTRO) = '" + FechaAComparar.Month + "' AND YEAR(FECHA_REGISTRO) = '" + FechaAComparar.Year + "'" +
      " AND (ESTADO='2' OR ESTADO='3' OR ESTADO ='4' OR ESTADO ='5' OR ESTADO ='6'  OR ESTADO='19');";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[1].ToString());
                        ElTiqueteBuscado.IdCola = int.Parse(reader[2].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTiquetesTerminadosAlMes(DateTime FechaAComparar)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID, ESTADO, FK_ID_DEPARTAMENTO FROM TIQUETE WHERE MONTH(FECHA_REGISTRO) = '" + FechaAComparar.Month + "' AND YEAR(FECHA_REGISTRO) = '" + FechaAComparar.Year + "'" +
      " AND ESTADO='10';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[1].ToString());
                        ElTiqueteBuscado.IdCola = int.Parse(reader[2].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTiquetesCerradasAlMes(DateTime FechaAComparar)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID, ESTADO, FK_ID_DEPARTAMENTO FROM TIQUETE WHERE MONTH(FECHA_REGISTRO) = '" + FechaAComparar.Month + "' AND YEAR(FECHA_REGISTRO) = '" + FechaAComparar.Year + "'" +
      " AND  ESTADO ='12';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[1].ToString());
                        ElTiqueteBuscado.IdCola = int.Parse(reader[2].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTiquetesEnColaAlMesPorCola(DateTime FechaAComparar, int IdCola)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID, ESTADO, FK_ID_DEPARTAMENTO FROM TIQUETE WHERE MONTH(FECHA_REGISTRO) = '" + FechaAComparar.Month + "' AND YEAR(FECHA_REGISTRO) = '" + FechaAComparar.Year + "'" +
      " AND (ESTADO ='1' OR ESTADO ='7' OR ESTADO ='8'OR ESTADO ='9') AND FK_ID_DEPARTAMENTO='" + IdCola + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[1].ToString());
                        ElTiqueteBuscado.IdCola = int.Parse(reader[2].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTiquetesEnAtencionAlMesPorCola(DateTime FechaAComparar, int IdCola)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID, ESTADO, FK_ID_DEPARTAMENTO FROM TIQUETE WHERE MONTH(FECHA_REGISTRO) = '" + FechaAComparar.Month + "' AND YEAR(FECHA_REGISTRO) = '" + FechaAComparar.Year + "'" +
      " AND (ESTADO='2' OR ESTADO='3' OR ESTADO ='4' OR ESTADO ='5' OR ESTADO ='6'  OR ESTADO='19') AND FK_ID_DEPARTAMENTO='" + IdCola + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[1].ToString());
                        ElTiqueteBuscado.IdCola = int.Parse(reader[2].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTiquetesTerminadosAlMesPorCola(DateTime FechaAComparar, int IdCola)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID, ESTADO, FK_ID_DEPARTAMENTO FROM TIQUETE WHERE MONTH(FECHA_REGISTRO) = '" + FechaAComparar.Month + "' AND YEAR(FECHA_REGISTRO) = '" + FechaAComparar.Year + "'" +
      " AND ESTADO='10' AND FK_ID_DEPARTAMENTO='" + IdCola + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[1].ToString());
                        ElTiqueteBuscado.IdCola = int.Parse(reader[2].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }


        /// /////////////////////////////////////// Dashboard

        public String AgregarTiquete(Models.Tiquete ElNuevoTiquete)
        {
            String retorno = "";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO TIQUETE (NUMERO_CASO,NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
      ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
      ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO,FECHA_ESTIMADA" +
      ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, NUMERO_ACTIVO,FK_ID_DEPARTAMENTO,ESTADO,FECHA_INGRESO_A_MESA, NUMERO_SOLICITUD, LINEA_CONECTIVIDAD, SUCURSAL, FECHA_LIMITE,TIPO_EQUIPO, FK_ID_CONDICION_COMERCIAL, FK_ID_TIPO_MONEDA)   OUTPUT Inserted.ID as RETORNO  VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";

            OleDbParameter NumeroDeCaso = new OleDbParameter("NUMERO_CASO", DbType.String);
            OleDbParameter NombreEmpresa = new OleDbParameter("NOMBRE_EMPRESA", DbType.String);
            OleDbParameter NombreCliente = new OleDbParameter("NOMBRE_CLIENTE", DbType.String);
            OleDbParameter ApellidoDelCliente = new OleDbParameter("APELLIDO_CLIENTE", DbType.String);
            OleDbParameter NumeroContrato = new OleDbParameter("NUMERO_CONTRATO", DbType.String);
            OleDbParameter CanalDeRecepcion = new OleDbParameter("CANAL_DE_RECEPCION", DbType.String);
            OleDbParameter CorreoElectronico = new OleDbParameter("CORREO_ELECTRONICO", DbType.String);
            OleDbParameter TelefonoDeEmpresa = new OleDbParameter("TELEFONO_EMPRESA", DbType.String);
            OleDbParameter ExtensionDeEmpresa = new OleDbParameter("EXTENSION_EMPRESA", DbType.String);
            OleDbParameter LugarDeAtencion = new OleDbParameter("LUGAR_DE_ATENCION", DbType.String);
            OleDbParameter TituloDelTiquete = new OleDbParameter("TITULO", DbType.String);
            OleDbParameter TipoDePeticion = new OleDbParameter("TIPO_PETICION", DbType.String);
            OleDbParameter Prioridad = new OleDbParameter("PRIORIDAD", DbType.Int32);
            OleDbParameter Detalle = new OleDbParameter("DETALLE", DbType.String);
            OleDbParameter TipoDeServicio = new OleDbParameter("TIPO_SERVICIO", DbType.String);
            OleDbParameter FechaDeRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter FechaEstimada = new OleDbParameter("FECHA_ESTIMADA", DbType.DateTime);
            // OleDbParameter FechaDeCierre = new OleDbParameter("FECHA_CIERE", DbType.DateTime);
            OleDbParameter TiempoEstimado = new OleDbParameter("TIEMPO_ESTIMADO", DbType.String);
            OleDbParameter DetalleDeCierre = new OleDbParameter("DETALLE_CIERRE", DbType.String);
            OleDbParameter SerieDelEquipo = new OleDbParameter("SERIE_EQUIPO", DbType.String);
            OleDbParameter MarcaDelEquipo = new OleDbParameter("MARCA", DbType.String);
            OleDbParameter ModeloDelEquipo = new OleDbParameter("MODELO", DbType.String);
            OleDbParameter DescripcionDelEquipo = new OleDbParameter("DESCRIPCION_EQUIPO", DbType.String);
            OleDbParameter NumeroDeActivo = new OleDbParameter("NUMERO_ACTIVO", DbType.String);
            OleDbParameter IdDepartamento = new OleDbParameter("FK_ID_DEPARTAMENTO", DbType.Int32);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);
            OleDbParameter FechaIngresoAMesa = new OleDbParameter("FECHA_INGRESO_A_MESA", DbType.DateTime);
            OleDbParameter Solicitud = new OleDbParameter("NUMERO_SOLICITUD", DbType.Int32);
            OleDbParameter LineaConectividad = new OleDbParameter("LINEA_CONECTIVIDAD", DbType.Int32);
            OleDbParameter Sucursal = new OleDbParameter("SUCURSAL", DbType.String);
            OleDbParameter FechaLimite = new OleDbParameter("FECHA_LIMITE", DbType.DateTime);
            OleDbParameter TipoEquipo = new OleDbParameter("TIPO_EQUIPO", DbType.String);
            OleDbParameter CondicionComercial = new OleDbParameter("FK_ID_CONDICION_COMERCIAL", DbType.Int32);
            OleDbParameter TipoMoneda = new OleDbParameter("FK_ID_TIPO_MONEDA", DbType.Int32);

            NumeroDeCaso.Value = ElNuevoTiquete.NumeroDeCaso;
            NombreEmpresa.Value = ElNuevoTiquete.NombreDeEmpresa;
            NombreCliente.Value = ElNuevoTiquete.NombreDelCliente;
            ApellidoDelCliente.Value = ElNuevoTiquete.ApellidoDelCliente;
            NumeroContrato.Value = ElNuevoTiquete.NumeroDeContrato;
            CanalDeRecepcion.Value = ElNuevoTiquete.CanalDeRecepcion;
            CorreoElectronico.Value = ElNuevoTiquete.CorreoElectronico;
            TelefonoDeEmpresa.Value = ElNuevoTiquete.TelefonoEmpresa;
            ExtensionDeEmpresa.Value = ElNuevoTiquete.ExtensionEmpresa;
            LugarDeAtencion.Value = ElNuevoTiquete.LugarDeAtencion;
            TituloDelTiquete.Value = ElNuevoTiquete.Titulo;
            TipoDePeticion.Value = ElNuevoTiquete.TipoDePeticion;
            Prioridad.Value = ElNuevoTiquete.Prioridad;
            Detalle.Value = ElNuevoTiquete.Detalle;
            TipoDeServicio.Value = ElNuevoTiquete.TipoDeServicio;
            FechaDeRegistro.Value = ElNuevoTiquete.FechaRegistro;
            FechaEstimada.Value = ElNuevoTiquete.FechaEstimada;
            // FechaDeCierre.Value = ElNuevoTiquete.FechaCierre;
            TiempoEstimado.Value = ElNuevoTiquete.TiempoEstimado;
            DetalleDeCierre.Value = ElNuevoTiquete.DetalleCierre;
            SerieDelEquipo.Value = ElNuevoTiquete.SerieDeEquipo;
            MarcaDelEquipo.Value = ElNuevoTiquete.Marca;
            ModeloDelEquipo.Value = ElNuevoTiquete.Modelo;
            DescripcionDelEquipo.Value = ElNuevoTiquete.DescripcionEquipo;
            NumeroDeActivo.Value = ElNuevoTiquete.NumeroDeActivo;
            IdDepartamento.Value = ElNuevoTiquete.IdCola;
            Estado.Value = ElNuevoTiquete.Estado;
            FechaIngresoAMesa.Value = ElNuevoTiquete.FechaDeLlegadaAMesa;
            Solicitud.Value = ElNuevoTiquete.NumeroDeSolicitud;
            LineaConectividad.Value = ElNuevoTiquete.Linea_Conectividad;
            Sucursal.Value = ElNuevoTiquete.Sucursal;
            FechaLimite.Value = ElNuevoTiquete.FechaLimite;
            TipoEquipo.Value = ElNuevoTiquete.Tipo_Equipo;
            CondicionComercial.Value = ElNuevoTiquete.IdCondicionComercial;
            TipoMoneda.Value = ElNuevoTiquete.TipoMoneda;


            cmd.Parameters.Add(NumeroDeCaso);
            cmd.Parameters.Add(NombreEmpresa);
            cmd.Parameters.Add(NombreCliente);
            cmd.Parameters.Add(ApellidoDelCliente);
            cmd.Parameters.Add(NumeroContrato);
            cmd.Parameters.Add(CanalDeRecepcion);
            cmd.Parameters.Add(CorreoElectronico);
            cmd.Parameters.Add(TelefonoDeEmpresa);
            cmd.Parameters.Add(ExtensionDeEmpresa);
            cmd.Parameters.Add(LugarDeAtencion);
            cmd.Parameters.Add(TituloDelTiquete);
            cmd.Parameters.Add(TipoDePeticion);
            cmd.Parameters.Add(Prioridad);
            cmd.Parameters.Add(Detalle);
            cmd.Parameters.Add(TipoDeServicio);
            cmd.Parameters.Add(FechaDeRegistro);
            cmd.Parameters.Add(FechaEstimada);
            //cmd.Parameters.Add(FechaDeCierre);
            cmd.Parameters.Add(TiempoEstimado);
            cmd.Parameters.Add(DetalleDeCierre);
            cmd.Parameters.Add(SerieDelEquipo);
            cmd.Parameters.Add(MarcaDelEquipo);
            cmd.Parameters.Add(ModeloDelEquipo);
            cmd.Parameters.Add(DescripcionDelEquipo);
            cmd.Parameters.Add(NumeroDeActivo);
            cmd.Parameters.Add(IdDepartamento);
            cmd.Parameters.Add(Estado);
            cmd.Parameters.Add(FechaIngresoAMesa);
            cmd.Parameters.Add(Solicitud);
            cmd.Parameters.Add(LineaConectividad);
            cmd.Parameters.Add(Sucursal);
            cmd.Parameters.Add(FechaLimite);
            cmd.Parameters.Add(TipoEquipo);
            cmd.Parameters.Add(CondicionComercial);
            cmd.Parameters.Add(TipoMoneda);
            cmd.CommandTimeout = 0;
            try
            {
                int Retorno = Convert.ToInt32(cmd.ExecuteScalar());
                if (Retorno > 0)
                {
                    try
                    {
                        if (ElNuevoTiquete.IdEquipo > 0 || ElNuevoTiquete.IdCategoria > 0 || ElNuevoTiquete.IdProblema > 0)
                        {
                            Models.ECPDSTiquete ECPDSTiquete = new Models.ECPDSTiquete();
                            ECPDSTiquete.IdTiquete = Retorno;
                            ECPDSTiquete.IdEquipo = ElNuevoTiquete.IdEquipo;
                            ECPDSTiquete.IdCategoria = ElNuevoTiquete.IdCategoria;
                            ECPDSTiquete.IdProblema = ElNuevoTiquete.IdProblema;
                            ECPDSTiquete.IdDiagnostico = ElNuevoTiquete.IdDiagnostico;
                            ECPDSTiquete.IdSolucion = ElNuevoTiquete.IdSolucion;
                            ECPDSTiquete.TipoECPDSTiquete = 1;
                            this.AgregarECPDS(ECPDSTiquete);
                        }
                    }
                    catch (Exception errorMens)
                    {
                    }
                    return "Exito";
                }
                else
                {
                    return "Error";
                }
            }
            catch (Exception errorMens)
            {
                retorno = "El error es: " + errorMens.Message.ToString();
                retorno = "Error";
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open) { cmd.Connection.Close(); }

            }
            return retorno;
        }
        public String AgregarECPDS(Models.ECPDSTiquete ECPDSTiquete)
        {
            String retorno = "";
            if (conexion.State == ConnectionState.Closed) { conexion.Open(); }

            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO ECPDS_Tiquete (IdTiquete,IdEquipo,IdCategoria, IdProblema, IdDiagnostico,IdSolucion,TipoECPDSTiquete)   OUTPUT Inserted.IdECPDSTiquete as RETORNO  VALUES (?,?,?,?,?,?,?)";

            OleDbParameter IdTiquete = new OleDbParameter("IdTiquete", DbType.Int32);
            OleDbParameter IdEquipo = new OleDbParameter("IdEquipo", DbType.Int32);
            OleDbParameter IdCategoria = new OleDbParameter("IdCategoria", DbType.Int32);
            OleDbParameter IdProblema = new OleDbParameter("IdProblema", DbType.Int32);
            OleDbParameter IdDiagnostico = new OleDbParameter("IdDiagnostico", DbType.Int32);
            OleDbParameter IdSolucion = new OleDbParameter("IdSolucion", DbType.Int32);
            OleDbParameter TipoECPDSTiquete = new OleDbParameter("TipoECPDSTiquete", DbType.Int32);

            IdTiquete.Value = ECPDSTiquete.IdTiquete;
            IdEquipo.Value = ECPDSTiquete.IdEquipo;
            IdCategoria.Value = ECPDSTiquete.IdCategoria;
            IdProblema.Value = ECPDSTiquete.IdProblema;
            IdDiagnostico.Value = ECPDSTiquete.IdDiagnostico;
            IdSolucion.Value = ECPDSTiquete.IdSolucion;
            TipoECPDSTiquete.Value = ECPDSTiquete.TipoECPDSTiquete;

            cmd.Parameters.Add(IdTiquete);
            cmd.Parameters.Add(IdEquipo);
            cmd.Parameters.Add(IdCategoria);
            cmd.Parameters.Add(IdProblema);
            cmd.Parameters.Add(IdDiagnostico);
            cmd.Parameters.Add(IdSolucion);
            cmd.Parameters.Add(TipoECPDSTiquete);

            try
            {
                int Retorno = Convert.ToInt32(cmd.ExecuteScalar());
                if (Retorno > 0)
                {

                    return "Exito";
                }
                else
                {
                    return "Error";
                }
            }
            catch (Exception errorMens)
            {
                retorno = "El error es: " + errorMens.Message.ToString();
                retorno = "Error";
            }
            finally
            {
                cmd.Connection.Close();

            }
            return retorno;
        }
        public void CambiarEstado(Models.Tiquete ElTiquete)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE TIQUETE SET ESTADO = ?  WHERE ID='" + ElTiquete.Id + "'";

            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

            Estado.Value = ElTiquete.Estado;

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

        public bool CerrarTiquete(Models.Tiquete ElTiquete)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE TIQUETE SET DETALLE_CIERRE = ?, FECHA_CIERE= ?, ESTADO = ?  WHERE ID='" + ElTiquete.Id + "'";

            OleDbParameter DetalleDeCierre = new OleDbParameter("DETALLE_CIERRE", DbType.AnsiStringFixedLength);
            OleDbParameter FechaDeCierre = new OleDbParameter("FECHA_CIERE", DbType.DateTime);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

            DetalleDeCierre.Value = ElTiquete.DetalleCierre;
            FechaDeCierre.Value = ElTiquete.FechaCierre;
            Estado.Value = ElTiquete.Estado;


            cmd.Parameters.Add(DetalleDeCierre);
            cmd.Parameters.Add(FechaDeCierre);
            cmd.Parameters.Add(Estado);

            try
            {
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception errorMens)
            {
                errorMens.ToString();
                return false;
            }
            finally
            {
                cmd.Connection.Close();
            }

        }
        public void CerrarTiqueteJefeTecnico(Models.Tiquete ElTiquete)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE TIQUETE SET DETALLE_CIERRE = ?, FECHA_CIERE= ?, ESTADO = ?  WHERE ID='" + ElTiquete.Id + "'";

            OleDbParameter DetalleDeCierre = new OleDbParameter("DETALLE_CIERRE", DbType.AnsiStringFixedLength);
            OleDbParameter FechaDeCierre = new OleDbParameter("FECHA_CIERE", DbType.DateTime);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

            DetalleDeCierre.Value = ElTiquete.DetalleCierre;
            FechaDeCierre.Value = ElTiquete.FechaCierre;
            Estado.Value = ElTiquete.Estado;


            cmd.Parameters.Add(DetalleDeCierre);
            cmd.Parameters.Add(FechaDeCierre);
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
        public void CambiarCola(Models.Tiquete ElTiquete)
        {
            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE TIQUETE SET FK_ID_DEPARTAMENTO = ?  WHERE ID='" + ElTiquete.Id + "'";

            OleDbParameter IdCola = new OleDbParameter("FK_ID_DEPARTAMENTO", DbType.Int32);

            IdCola.Value = ElTiquete.IdCola;

            cmd.Parameters.Add(IdCola);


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
        public String EditarTiquete(ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete)
        {
            String Exito = "Exito";
            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE TIQUETE SET TITULO=?,DETALLE=?,TIPO_SERVICIO=?, TIPO_PETICION=?, NUMERO_CASO=?, NUMERO_CONTRATO=?,NOMBRE_EMPRESA=?,NOMBRE_CLIENTE=?,APELLIDO_CLIENTE=?,TELEFONO_EMPRESA=?,PRIORIDAD=?,NUMERO_ACTIVO=?,SERIE_EQUIPO=?, TIEMPO_ESTIMADO=?, " +
                "LINEA_CONECTIVIDAD =?, LUGAR_DE_ATENCION = ( CASE WHEN LINEA_CONECTIVIDAD > 0 THEN (SELECT LUGAR FROM LUGAR_DE_ATENCION WHERE LINEA_CONECTIVIDAD = " + ElTiquete.Linea_Conectividad + ") ELSE (SELECT LUGAR_DE_ATENCION FROM TIQUETE WHERE ID = " + ElTiquete.Id + ") END) ,DESCRIPCION_EQUIPO=?,MODELO=?,MARCA=? WHERE ID=" + ElTiquete.Id;

            OleDbParameter Titulo = new OleDbParameter("TITULO", DbType.String);
            OleDbParameter Detalles = new OleDbParameter("DETALLE", DbType.String);
            OleDbParameter TipoDeServicio = new OleDbParameter("TIPO_SERVICIO", DbType.String);
            OleDbParameter TipoDePeticion = new OleDbParameter("TIPO_PETICION", DbType.String);
            OleDbParameter NumeroCaso = new OleDbParameter("NUMERO_CASO", DbType.String);
            OleDbParameter Contrato = new OleDbParameter("NUMERO_CONTRATO", DbType.String);
            OleDbParameter NombreDeEmpresa = new OleDbParameter("NOMBRE_EMPRESA", DbType.String);
            OleDbParameter NombreCliente = new OleDbParameter("NOMBRE_CLIENTE", DbType.String);
            OleDbParameter ApellidosCliente = new OleDbParameter("APELLIDO_CLIENTE", DbType.String);
            OleDbParameter TelefonoEmpresa = new OleDbParameter("TELEFONO_EMPRESA", DbType.String);
            OleDbParameter Prioridad = new OleDbParameter("PRIORIDAD", DbType.Int32);
            OleDbParameter Activo = new OleDbParameter("NUMERO_ACTIVO", DbType.String);
            OleDbParameter Serie = new OleDbParameter("SERIE_EQUIPO", DbType.String);
            //OleDbParameter FechaIngresoAMesa = new OleDbParameter("FECHA_INGRESO_A_MESA", DbType.DateTime);
            OleDbParameter TiempoEstimado = new OleDbParameter("TIEMPO_ESTIMADO", DbType.String);
            OleDbParameter Linea_Conectividad = new OleDbParameter("LINEA_CONECTIVIDAD", DbType.Int32);
            OleDbParameter Familia = new OleDbParameter("DESCRIPCION_EQUIPO", DbType.String);
            OleDbParameter Modelo = new OleDbParameter("MODELO", DbType.String);
            OleDbParameter Marca = new OleDbParameter("MARCA", DbType.String);

            Titulo.Value = ElTiquete.Titulo;
            Detalles.Value = ElTiquete.Detalle;
            TipoDeServicio.Value = ElTiquete.TipoDeServicio;
            TipoDePeticion.Value = ElTiquete.TipoDePeticion;
            NumeroCaso.Value = ElTiquete.NumeroDeCaso;
            Contrato.Value = ElTiquete.NumeroDeContrato;
            NombreDeEmpresa.Value = ElTiquete.NombreDeEmpresa;
            NombreCliente.Value = ElTiquete.NombreDelCliente;
            ApellidosCliente.Value = ElTiquete.ApellidoDelCliente;
            TelefonoEmpresa.Value = ElTiquete.TelefonoEmpresa;
            Prioridad.Value = ElTiquete.Prioridad;
            Activo.Value = ElTiquete.NumeroDeActivo;
            Serie.Value = ElTiquete.SerieDeEquipo;
            //FechaIngresoAMesa.Value = ElTiquete.FechaDeLlegadaAMesa;
            TiempoEstimado.Value = ElTiquete.TiempoEstimado;
            Linea_Conectividad.Value = ElTiquete.Linea_Conectividad;
            Familia.Value = ElTiquete.DescripcionEquipo;
            Modelo.Value = ElTiquete.Modelo;
            Marca.Value = ElTiquete.Marca;

            cmd.Parameters.Add(Titulo);
            cmd.Parameters.Add(Detalles);
            cmd.Parameters.Add(TipoDeServicio);
            cmd.Parameters.Add(TipoDePeticion);
            cmd.Parameters.Add(NumeroCaso);
            cmd.Parameters.Add(Contrato);
            cmd.Parameters.Add(NombreDeEmpresa);
            cmd.Parameters.Add(NombreCliente);
            cmd.Parameters.Add(ApellidosCliente);
            cmd.Parameters.Add(TelefonoEmpresa);
            cmd.Parameters.Add(Prioridad);
            cmd.Parameters.Add(Activo);
            cmd.Parameters.Add(Serie);
            //cmd.Parameters.Add(FechaIngresoAMesa);
            cmd.Parameters.Add(TiempoEstimado);
            cmd.Parameters.Add(Linea_Conectividad);
            cmd.Parameters.Add(Familia);
            cmd.Parameters.Add(Modelo);
            cmd.Parameters.Add(Marca);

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
            return Exito;
        }

        public String EditarTiqueteFSE(ProyectoMesaDeServicioV2.Models.Tiquete ElTiquete)
        {
            String Exito = "Exito";
            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE TIQUETE SET TITULO=?,DETALLE=?,TIPO_SERVICIO=?, TIPO_PETICION=?, NUMERO_CASO=?, NUMERO_CONTRATO=?,NOMBRE_EMPRESA=?,NOMBRE_CLIENTE=?,APELLIDO_CLIENTE=?,TELEFONO_EMPRESA=?,PRIORIDAD=?,NUMERO_ACTIVO=?,SERIE_EQUIPO=?, TIEMPO_ESTIMADO=?, " +
                "LINEA_CONECTIVIDAD =?,FECHA_LIMITE =?,CORREO_ELECTRONICO=? , LUGAR_DE_ATENCION =? ,DESCRIPCION_EQUIPO=?,MODELO=?,MARCA=?, FK_ID_CONDICION_COMERCIAL=?, FK_ID_TIPO_MONEDA=? WHERE ID=" + ElTiquete.Id;

            OleDbParameter Titulo = new OleDbParameter("TITULO", DbType.String);
            OleDbParameter Detalles = new OleDbParameter("DETALLE", DbType.String);
            OleDbParameter TipoDeServicio = new OleDbParameter("TIPO_SERVICIO", DbType.String);
            OleDbParameter TipoDePeticion = new OleDbParameter("TIPO_PETICION", DbType.String);
            OleDbParameter NumeroCaso = new OleDbParameter("NUMERO_CASO", DbType.String);
            OleDbParameter Contrato = new OleDbParameter("NUMERO_CONTRATO", DbType.String);
            OleDbParameter NombreDeEmpresa = new OleDbParameter("NOMBRE_EMPRESA", DbType.String);
            OleDbParameter NombreCliente = new OleDbParameter("NOMBRE_CLIENTE", DbType.String);
            OleDbParameter ApellidosCliente = new OleDbParameter("APELLIDO_CLIENTE", DbType.String);
            OleDbParameter TelefonoEmpresa = new OleDbParameter("TELEFONO_EMPRESA", DbType.String);
            OleDbParameter Prioridad = new OleDbParameter("PRIORIDAD", DbType.Int32);
            OleDbParameter Activo = new OleDbParameter("NUMERO_ACTIVO", DbType.String);
            OleDbParameter Serie = new OleDbParameter("SERIE_EQUIPO", DbType.String);
            //OleDbParameter FechaIngresoAMesa = new OleDbParameter("FECHA_INGRESO_A_MESA", DbType.DateTime);
            OleDbParameter TiempoEstimado = new OleDbParameter("TIEMPO_ESTIMADO", DbType.String);
            OleDbParameter Linea_Conectividad = new OleDbParameter("LINEA_CONECTIVIDAD", DbType.Int32);
            OleDbParameter FechaLimite = new OleDbParameter("FECHA_LIMITE", DbType.DateTime);
            OleDbParameter CORREO_ELECTRONICO = new OleDbParameter("CORREO_ELECTRONICO", DbType.String);
            OleDbParameter LUGAR_DE_ATENCION = new OleDbParameter("LUGAR_DE_ATENCION", DbType.String);
            OleDbParameter Familia = new OleDbParameter("DESCRIPCION_EQUIPO", DbType.String);
            OleDbParameter Modelo = new OleDbParameter("MODELO", DbType.String);
            OleDbParameter Marca = new OleDbParameter("MARCA", DbType.String);
            OleDbParameter CondicionComercial = new OleDbParameter("FK_ID_CONDICION_COMERCIAL", DbType.Int32);
            OleDbParameter TipoMoneda = new OleDbParameter("FK_ID_TIPO_MONEDA", DbType.Int32);


            Titulo.Value = ElTiquete.Titulo;
            Detalles.Value = ElTiquete.Detalle;
            TipoDeServicio.Value = ElTiquete.TipoDeServicio;
            TipoDePeticion.Value = ElTiquete.TipoDePeticion;
            NumeroCaso.Value = ElTiquete.NumeroDeCaso;
            Contrato.Value = ElTiquete.NumeroDeContrato;
            NombreDeEmpresa.Value = ElTiquete.NombreDeEmpresa;
            NombreCliente.Value = ElTiquete.NombreDelCliente;
            ApellidosCliente.Value = ElTiquete.ApellidoDelCliente;
            TelefonoEmpresa.Value = ElTiquete.TelefonoEmpresa;
            Prioridad.Value = ElTiquete.Prioridad;
            Activo.Value = ElTiquete.NumeroDeActivo;
            Serie.Value = ElTiquete.SerieDeEquipo;
            //FechaIngresoAMesa.Value = ElTiquete.FechaDeLlegadaAMesa;
            TiempoEstimado.Value = ElTiquete.TiempoEstimado;
            Linea_Conectividad.Value = ElTiquete.Linea_Conectividad;
            FechaLimite.Value = ElTiquete.FechaLimite;
            CORREO_ELECTRONICO.Value = ElTiquete.CorreoElectronico;
            LUGAR_DE_ATENCION.Value = ElTiquete.LugarDeAtencion;
            Familia.Value = ElTiquete.DescripcionEquipo;
            Modelo.Value = ElTiquete.Modelo;
            Marca.Value = ElTiquete.Marca;

            CondicionComercial.Value = ElTiquete.IdCondicionComercial;
            TipoMoneda.Value = ElTiquete.TipoMoneda;


            cmd.Parameters.Add(Titulo);
            cmd.Parameters.Add(Detalles);
            cmd.Parameters.Add(TipoDeServicio);
            cmd.Parameters.Add(TipoDePeticion);
            cmd.Parameters.Add(NumeroCaso);
            cmd.Parameters.Add(Contrato);
            cmd.Parameters.Add(NombreDeEmpresa);
            cmd.Parameters.Add(NombreCliente);
            cmd.Parameters.Add(ApellidosCliente);
            cmd.Parameters.Add(TelefonoEmpresa);
            cmd.Parameters.Add(Prioridad);
            cmd.Parameters.Add(Activo);
            cmd.Parameters.Add(Serie);
            //cmd.Parameters.Add(FechaIngresoAMesa);
            cmd.Parameters.Add(TiempoEstimado);
            cmd.Parameters.Add(Linea_Conectividad);
            cmd.Parameters.Add(FechaLimite);
            cmd.Parameters.Add(CORREO_ELECTRONICO);
            cmd.Parameters.Add(LUGAR_DE_ATENCION);
            cmd.Parameters.Add(Familia);
            cmd.Parameters.Add(Modelo);
            cmd.Parameters.Add(Marca);
            cmd.Parameters.Add(CondicionComercial);
            cmd.Parameters.Add(TipoMoneda);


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
            return Exito;
        }
        ///////////////////////////////////////////////////////////////PORTAL WEB
        public void AgregarTiquetePortal(Models.Tiquete ElNuevoTiquete)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO TIQUETE (NUMERO_CASO,NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
      ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
      ", TITULO, DETALLE, FECHA_REGISTRO,FECHA_ESTIMADA, FECHA_CIERE" +
      ", TIEMPO_ESTIMADO, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, NUMERO_ACTIVO,ESTADO, LINEA_CONECTIVIDAD) VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";

            OleDbParameter NumeroDeCaso = new OleDbParameter("NUMERO_CASO", DbType.String);
            OleDbParameter NombreEmpresa = new OleDbParameter("NOMBRE_EMPRESA", DbType.String);
            OleDbParameter NombreCliente = new OleDbParameter("NOMBRE_CLIENTE", DbType.String);
            OleDbParameter ApellidoDelCliente = new OleDbParameter("APELLIDO_CLIENTE", DbType.String);
            OleDbParameter NumeroContrato = new OleDbParameter("NUMERO_CONTRATO", DbType.String);
            OleDbParameter CanalDeRecepcion = new OleDbParameter("CANAL_DE_RECEPCION", DbType.String);
            OleDbParameter CorreoElectronico = new OleDbParameter("CORREO_ELECTRONICO", DbType.String);
            OleDbParameter TelefonoDeEmpresa = new OleDbParameter("TELEFONO_EMPRESA", DbType.String);
            OleDbParameter ExtensionDeEmpresa = new OleDbParameter("EXTENSION_EMPRESA", DbType.String);
            OleDbParameter LugarDeAtencion = new OleDbParameter("LUGAR_DE_ATENCION", DbType.String);
            OleDbParameter TituloDelTiquete = new OleDbParameter("TITULO", DbType.String);
            OleDbParameter Detalle = new OleDbParameter("DETALLE", DbType.String);
            OleDbParameter FechaDeRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter FechaEstimada = new OleDbParameter("FECHA_ESTIMADA", DbType.DateTime);
            OleDbParameter FechaDeCierre = new OleDbParameter("FECHA_CIERE", DbType.DateTime);
            OleDbParameter TiempoEstimado = new OleDbParameter("TIEMPO_ESTIMADO", DbType.String);
            OleDbParameter SerieDelEquipo = new OleDbParameter("SERIE_EQUIPO", DbType.String);
            OleDbParameter MarcaDelEquipo = new OleDbParameter("MARCA", DbType.String);
            OleDbParameter ModeloDelEquipo = new OleDbParameter("MODELO", DbType.String);
            OleDbParameter DescripcionDelEquipo = new OleDbParameter("DESCRIPCION_EQUIPO", DbType.String);
            OleDbParameter NumeroDeActivo = new OleDbParameter("NUMERO_ACTIVO", DbType.String);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);
            OleDbParameter Linea_Conectividad = new OleDbParameter("LINEA_CONECTIVIDAD", DbType.Int32);

            NumeroDeCaso.Value = ElNuevoTiquete.NumeroDeCaso;
            NombreEmpresa.Value = ElNuevoTiquete.NombreDeEmpresa;
            NombreCliente.Value = ElNuevoTiquete.NombreDelCliente;
            ApellidoDelCliente.Value = ElNuevoTiquete.ApellidoDelCliente;
            NumeroContrato.Value = ElNuevoTiquete.NumeroDeContrato;
            CanalDeRecepcion.Value = ElNuevoTiquete.CanalDeRecepcion;
            CorreoElectronico.Value = ElNuevoTiquete.CorreoElectronico;
            TelefonoDeEmpresa.Value = ElNuevoTiquete.TelefonoEmpresa;
            ExtensionDeEmpresa.Value = ElNuevoTiquete.ExtensionEmpresa;
            LugarDeAtencion.Value = ElNuevoTiquete.LugarDeAtencion;
            TituloDelTiquete.Value = ElNuevoTiquete.Titulo;
            Detalle.Value = ElNuevoTiquete.Detalle;
            FechaDeRegistro.Value = ElNuevoTiquete.FechaRegistro;
            FechaEstimada.Value = ElNuevoTiquete.FechaEstimada;
            FechaDeCierre.Value = ElNuevoTiquete.FechaCierre;
            TiempoEstimado.Value = ElNuevoTiquete.TiempoEstimado;
            SerieDelEquipo.Value = ElNuevoTiquete.SerieDeEquipo;
            MarcaDelEquipo.Value = ElNuevoTiquete.Marca;
            ModeloDelEquipo.Value = ElNuevoTiquete.Modelo;
            DescripcionDelEquipo.Value = ElNuevoTiquete.DescripcionEquipo;
            NumeroDeActivo.Value = ElNuevoTiquete.NumeroDeActivo;
            Estado.Value = ElNuevoTiquete.Estado;
            Linea_Conectividad.Value = ElNuevoTiquete.Linea_Conectividad;

            cmd.Parameters.Add(NumeroDeCaso);
            cmd.Parameters.Add(NombreEmpresa);
            cmd.Parameters.Add(NombreCliente);
            cmd.Parameters.Add(ApellidoDelCliente);
            cmd.Parameters.Add(NumeroContrato);
            cmd.Parameters.Add(CanalDeRecepcion);
            cmd.Parameters.Add(CorreoElectronico);
            cmd.Parameters.Add(TelefonoDeEmpresa);
            cmd.Parameters.Add(ExtensionDeEmpresa);
            cmd.Parameters.Add(LugarDeAtencion);
            cmd.Parameters.Add(TituloDelTiquete);
            cmd.Parameters.Add(Detalle);
            cmd.Parameters.Add(FechaDeRegistro);
            cmd.Parameters.Add(FechaEstimada);
            cmd.Parameters.Add(FechaDeCierre);
            cmd.Parameters.Add(TiempoEstimado);
            cmd.Parameters.Add(SerieDelEquipo);
            cmd.Parameters.Add(MarcaDelEquipo);
            cmd.Parameters.Add(ModeloDelEquipo);
            cmd.Parameters.Add(DescripcionDelEquipo);
            cmd.Parameters.Add(NumeroDeActivo);
            cmd.Parameters.Add(Estado);
            cmd.Parameters.Add(Linea_Conectividad);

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
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnPortal()
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID, TITULO, FECHA_REGISTRO,ESTADO FROM TIQUETE " +
                                     "WHERE (ESTADO ='18' AND CANAL_DE_RECEPCION='WEB')";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Titulo = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[2].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[3].ToString());

                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public void CambiarDetallesDeTiquetesNuevos(Models.Tiquete ElTiquete)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE TIQUETE SET TIPO_PETICION = ?,PRIORIDAD = ?,TIPO_SERVICIO = ?, FK_ID_DEPARTAMENTO=? ,ESTADO = ?  WHERE ID='" + ElTiquete.Id + "'";

            OleDbParameter TipoPeticion = new OleDbParameter("TIPO_PETICION", DbType.String);
            OleDbParameter Prioridad = new OleDbParameter("PRIORIDAD", DbType.String);
            OleDbParameter TipoServicio = new OleDbParameter("TIPO_SERVICIO", DbType.String);
            OleDbParameter Departamento = new OleDbParameter("FK_ID_DEPARTAMENTO", DbType.Int32);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

            TipoPeticion.Value = ElTiquete.TipoDePeticion;
            Prioridad.Value = ElTiquete.Prioridad;
            TipoServicio.Value = ElTiquete.TipoDeServicio;
            Departamento.Value = ElTiquete.IdCola;
            Estado.Value = ElTiquete.Estado;

            cmd.Parameters.Add(TipoPeticion);
            cmd.Parameters.Add(Prioridad);
            cmd.Parameters.Add(TipoServicio);
            cmd.Parameters.Add(Departamento);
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
        public Models.Tiquete ObtenerTiqueteNuevo(int id)
        {
            Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
            try
            {
                String queryString = "SELECT ID, NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
        ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
        ", TITULO, DETALLE,TIEMPO_ESTIMADO," +
        "SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, NUMERO_CASO,NUMERO_ACTIVO FROM TIQUETE WHERE ID ='" + id + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.Detalle = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.TiempoEstimado = reader[12].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[15].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[16].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeCaso = reader[17].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[18].ToString();

                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElTiqueteBuscado;
        }
        /////////////////////////////////////////////////////////// CONSULTAS GERENCIALES

        public List<Models.Tiquete> ObtenerTiquetesPendientesPorCola(List<Models.Cola> LaListaDeColas)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                foreach (var item in LaListaDeColas)
                {
                    String queryString = "SELECT ID,NOMBRE_EMPRESA, NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
          ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
          ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
          ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO,NUMERO_ACTIVO, " +
          "FECHA_ESTIMADA FROM TIQUETE WHERE (ESTADO='2' OR ESTADO='3' OR ESTADO ='4' OR ESTADO ='5' OR ESTADO ='6' OR ESTADO='19')" +
          "AND FK_ID_DEPARTAMENTO= '" + item.Id + "';";
                    conexion.Open();
                    OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                    OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                    while (reader.Read())
                    {
                        if (reader[0] != null)
                        {
                            Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                            ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                            ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                            ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                            ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                            ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                            ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                            ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                            ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                            ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                            ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                            ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                            ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                            ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                            ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                            ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                            ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                            ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                            ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                            ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                            ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                            ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                            ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                            ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                            ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                            ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                            ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                            ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                            ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[27].ToString());
                            LaListaDeTiquetes.Add(ElTiqueteBuscado);
                        }
                    }
                    conexion.Close();
                }
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTiquetesTerminadosPorCola(List<Models.Cola> LaListaDeColas)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                foreach (var item in LaListaDeColas)
                {
                    String queryString = "SELECT ID,NOMBRE_EMPRESA, NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
          ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
          ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
          ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO,NUMERO_ACTIVO, " +
          "FECHA_ESTIMADA FROM TIQUETE WHERE (ESTADO='10' OR ESTADO='12')" +
          "AND FK_ID_DEPARTAMENTO= '" + item.Id + "';";
                    conexion.Open();
                    OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                    OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                    while (reader.Read())
                    {
                        if (reader[0] != null)
                        {
                            Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                            ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                            ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                            ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                            ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                            ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                            ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                            ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                            ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                            ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                            ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                            ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                            ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                            ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                            ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                            ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                            ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                            ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                            ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                            ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                            ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                            ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                            ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                            ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                            ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                            ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                            ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                            ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                            ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[27].ToString());
                            LaListaDeTiquetes.Add(ElTiqueteBuscado);
                        }
                    }
                    conexion.Close();
                }
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }

        ////////////////////////////////////////////////////////REGISTRO DE TIEMPOS_EJECUCION GENERAL
        public String RegistrarTiempoEjecucion(Models.TiemposEjecucion ElNuevoTiempo)
        {
            String Respuesta = "";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "{call REGISTRAR_TIEMPO_EJECUCION(?,?,?,?)}";

            OleDbParameter Fecha = new OleDbParameter("FECHA", DbType.DateTime);
            OleDbParameter Tiquete = new OleDbParameter("FK_ID_TIQUETE", DbType.Int32);
            OleDbParameter Descripcion = new OleDbParameter("DESCRIPCION", DbType.Int32);
            OleDbParameter Justificacion = new OleDbParameter("JUSTIFICACION", DbType.String);

            Fecha.Value = ElNuevoTiempo.Fecha;
            Tiquete.Value = ElNuevoTiempo.FK_Tiquete;
            Descripcion.Value = ElNuevoTiempo.Descripcion;
            Justificacion.Value = ElNuevoTiempo.Justificacion;

            cmd.Parameters.Add(Fecha);
            cmd.Parameters.Add(Tiquete);
            cmd.Parameters.Add(Descripcion);
            cmd.Parameters.Add(Justificacion);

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
            return Respuesta;
        }

        /////////////////////////////////// OBTENER COLA DE DIFERIDOS
        ///
        public List<Models.Tiquete> ObtenerTodosLosTiquetesDiferidos()
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();
            String dbHistorial = Datos_conexion_historial.Database;
            try
            {
                String queryString = "SELECT DISTINCT T.ID,DATEDIFF(dd,GETDATE(),[FECHA_LIMITE]) AS DIAS_VENCIMIENTO,NOMBRE_EMPRESA, NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO  ," +
                       " CANAL_DE_RECEPCION, T.CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION ," +
                       " TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, T.FECHA_REGISTRO, ISNULL(FECHA_CIERE, '') AS FECHA_CIERE," +
                       "  TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, T.ESTADO," +
                       " NUMERO_CASO, NUMERO_ACTIVO, FECHA_ESTIMADA, LINEA_CONECTIVIDAD" +
                       " FROM TIQUETE T" +
                       " JOIN TECNICO_TIQUETE TT ON T.ID = TT.FK_ID_TIQUETE" +
                       " JOIN TECNICO TEC ON TT.FK_ID_TECNICO = TEC.ID" +
                       " WHERE" +
                       " (SELECT TOP 1 H.VALOR_ACTUAL FROM " + dbHistorial + ".DBO.HISTORIAL H" +
                       " WHERE H.ID_OBJETO = T.ID AND H.ID_USUARIO = TEC.FK_ID_USUARIO" +
                       " AND H.VALOR_ANTERIOR IN('Se pone en pausa la asignación') ORDER BY H.FECHA_REGISTRO DESC) = 'DIFERIDO'" +
                       " AND TT.ESTADO = 12";


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Duracion = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDeEmpresa = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[12].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[13].ToString());
                        ElTiqueteBuscado.Detalle = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[15].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[17].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[23].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[25].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[26].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[27].ToString();
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[28].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[29].ToString());

                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesCancelados()
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT ID,DATEDIFF(dd,GETDATE(),[FECHA_LIMITE]) AS DIAS_VENCIMIENTO,NOMBRE_EMPRESA, NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO " +
               " , CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
               " , TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
               " , TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO " +
               " ,FK_ID_DEPARTAMENTO, ESTADO, NUMERO_CASO, NUMERO_ACTIVO, FECHA_ESTIMADA, LINEA_CONECTIVIDAD" +
               " FROM TIQUETE WHERE (ESTADO = '23'); ";


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Duracion = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDeEmpresa = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[12].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[13].ToString());
                        ElTiqueteBuscado.Detalle = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[15].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[17].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[23].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[25].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[26].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[27].ToString();
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[28].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[29].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }

        //METODOS BUSCADOR GENERAL
        public List<Models.Tiquete> BuscarGeneralPorTiquete(int idTiquete)
        {
            List<Models.Tiquete> LaListaDeDuevelta = new List<Models.Tiquete>();
            try
            {

                String queryString = "EXECUTE BUSQUEDA_X_TIQUETE ?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

                var tiquete = new OleDbParameter("@TIQUETE", OleDbType.Integer) { Value = idTiquete };

                ConexionABaseDeDatos.Parameters.Add(tiquete);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[27].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[28].ToString());


                        LaListaDeDuevelta.Add(ElTiqueteBuscado);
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
        public List<Models.Tiquete> BuscarGeneralPorTiqueteFechas(DateTime fecha1, DateTime fecha2)
        {
            List<Models.Tiquete> LaListaDeDuevelta = new List<Models.Tiquete>();
            try
            {

                String queryString = "EXECUTE BUSQUEDA_X_TIQUETE_FECHAS ?,?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

                var fechaInicial = new OleDbParameter("@FECHA_INICIAL", OleDbType.Date) { Value = fecha1 };
                var fechaFinal = new OleDbParameter("@FECHA_FINAL", OleDbType.Date) { Value = fecha2 };

                ConexionABaseDeDatos.Parameters.Add(fechaInicial);
                ConexionABaseDeDatos.Parameters.Add(fechaFinal);


                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[27].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[28].ToString());


                        LaListaDeDuevelta.Add(ElTiqueteBuscado);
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
        public List<Models.Tiquete> BuscarGeneralPorCasoExterno(String numeroCaso)
        {
            List<Models.Tiquete> LaListaDeDuevelta = new List<Models.Tiquete>();
            try
            {

                String queryString = "EXECUTE BUSQUEDA_X_CASO ?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

                var caso = new OleDbParameter("@NUMERO_CASO", OleDbType.VarChar) { Value = numeroCaso };

                ConexionABaseDeDatos.Parameters.Add(caso);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[27].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[28].ToString());

                        LaListaDeDuevelta.Add(ElTiqueteBuscado);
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
        public List<Models.Tiquete> BuscarGeneralPorClienteFechas(String cliente, DateTime fecha1, DateTime fecha2)
        {
            List<Models.Tiquete> LaListaDeDuevelta = new List<Models.Tiquete>();
            try
            {

                String queryString = "EXECUTE BUSQUEDA_X_CLIENTE ?,?,?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

                var Cliente = new OleDbParameter("@CLIENTE", OleDbType.VarChar) { Value = cliente };
                var fechaInicial = new OleDbParameter("@FECHA_INICIAL", OleDbType.Date) { Value = fecha1 };
                var fechaFinal = new OleDbParameter("@FECHA_FINAL", OleDbType.Date) { Value = fecha2 };

                ConexionABaseDeDatos.Parameters.Add(Cliente);
                ConexionABaseDeDatos.Parameters.Add(fechaInicial);
                ConexionABaseDeDatos.Parameters.Add(fechaFinal);


                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[27].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[28].ToString());


                        LaListaDeDuevelta.Add(ElTiqueteBuscado);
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
        public List<Models.Tiquete> BuscarGeneralPorLineaConectividadFechas(String linea, DateTime fecha1, DateTime fecha2)
        {
            List<Models.Tiquete> LaListaDeDuevelta = new List<Models.Tiquete>();
            try
            {

                String queryString = "EXECUTE BUSQUEDA_X_LINEA_CONECTIVIDAD ?,?,?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

                var Linea = new OleDbParameter("@LINEA_CONECTIVIDAD", OleDbType.VarChar) { Value = linea };
                var fechaInicial = new OleDbParameter("@FECHA_INICIAL", OleDbType.Date) { Value = fecha1 };
                var fechaFinal = new OleDbParameter("@FECHA_FINAL", OleDbType.Date) { Value = fecha2 };

                ConexionABaseDeDatos.Parameters.Add(Linea);
                ConexionABaseDeDatos.Parameters.Add(fechaInicial);
                ConexionABaseDeDatos.Parameters.Add(fechaFinal);


                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[27].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[28].ToString());


                        LaListaDeDuevelta.Add(ElTiqueteBuscado);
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
        public List<Models.Tiquete> BuscarGeneralPorSerie(String serieEquipo, String valorMes)
        {
            List<Models.Tiquete> LaListaDeDuevelta = new List<Models.Tiquete>();
            try
            {

                String queryString = "EXECUTE BUSQUEDA_X_SERIE ?,?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

                var serie = new OleDbParameter("@SERIE_EQUIPO", OleDbType.VarChar) { Value = serieEquipo };
                var mes = new OleDbParameter("@MES_BUSCADO", OleDbType.VarChar) { Value = valorMes };

                ConexionABaseDeDatos.Parameters.Add(serie);
                ConexionABaseDeDatos.Parameters.Add(mes);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[27].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[28].ToString());

                        LaListaDeDuevelta.Add(ElTiqueteBuscado);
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
        public List<Models.Tiquete> BuscarGeneralPorActivo(String activoEquipo, String valorMes)
        {
            List<Models.Tiquete> LaListaDeDuevelta = new List<Models.Tiquete>();
            try
            {

                String queryString = "EXECUTE BUSQUEDA_X_ACTIVO ?,?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

                var activo = new OleDbParameter("@ACTIVO_EQUIPO", OleDbType.VarChar) { Value = activoEquipo };
                var mes = new OleDbParameter("@MES_BUSCADO", OleDbType.VarChar) { Value = valorMes };

                ConexionABaseDeDatos.Parameters.Add(activo);
                ConexionABaseDeDatos.Parameters.Add(mes);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[27].ToString());
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[28].ToString());

                        LaListaDeDuevelta.Add(ElTiqueteBuscado);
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


        //((((((((((((((((((((((((((((((((((((((((()))))))))))))))))))))))))))))))))))))))))
        public bool PonerEnEjecucionTiquete(int Id_Tiquete)
        {
            bool resultado = false;

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE TIQUETE SET ESTADO = 2 WHERE ID='" + Id_Tiquete + "'";

            try
            {
                cmd.ExecuteNonQuery();
                resultado = true;
            }
            catch (Exception e)
            {
                e.Message.ToString();
                resultado = false;
            }
            finally
            {
                cmd.Connection.Close();
            }
            return resultado;
        }
        public bool PonerEnEjecucionTecnico(int Id_Tiquete, int Id_Tecnico)
        {
            bool resultado = false;

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE TECNICO_TIQUETE SET ESTADO = 1 WHERE FK_ID_TIQUETE=" + Id_Tiquete + " and FK_ID_TECNICO =" + Id_Tecnico + "";

            try
            {
                cmd.ExecuteNonQuery();
                resultado = true;
            }
            catch (Exception e)
            {
                e.Message.ToString();
                resultado = false;
            }
            finally
            {
                cmd.Connection.Close();
            }
            return resultado;
        }

        public List<Models.Tiquete> ObtenerTodosLosTiquetesPausados()
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();
            String dbName = Datos_conexion_historial.Database;
            try
            {
                String queryString = "SELECT T.ID, NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
                                       " , CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
                                       " , TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
                                       " , TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO," +
                                       " T.ESTADO, NUMERO_CASO,NUMERO_ACTIVO, LINEA_CONECTIVIDAD, " +
                                       "ISNULL(UPPER((SELECT TOP 1 H.VALOR_ACTUAL FROM " + dbName + ".dbo.HISTORIAL H WHERE " +
                                       "H.ID_OBJETO = T.ID AND H.ID_USUARIO = TT.FK_ID_USUARIO AND H.VALOR_ANTERIOR = 'Se pone en pausa la asignación' " +
                                       "ORDER BY H.FECHA_REGISTRO DESC)), '') AS MOTIVO_PAUSA" +
                                       " FROM TIQUETE T INNER JOIN TECNICO_TIQUETE TT ON TT.FK_ID_TIQUETE = T.ID WHERE TT.ESTADO = 12";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[23].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[25].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[26].ToString();
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[27].ToString());
                        ElTiqueteBuscado.Motivo_Pausa = reader[28].ToString();
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public Models.Tiquete ObtenerTiqueteParaAgregarAlHistorialCrearSolicitudRegistrada(String Cliente, String Titulo, String Detalle, String NumeroCaso)
        {
            Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();
            try
            {
                String queryString = "SELECT ID,ESTADO FROM TIQUETE WHERE (NUMERO_CASO = '" + NumeroCaso + "' AND DETALLE='" + Detalle + "' AND ESTADO = 2) OR (NOMBRE_EMPRESA = '" + Cliente + "' AND TITULO ='" + Titulo + "' AND DETALLE='" + Detalle + "' AND ESTADO = 1);";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[1].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElTiqueteBuscado;

        }

        public List<Models.Tiquete> ObtenerTodosLosTiquetesPorFechas(String FechaInicio, String FechaFinal)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();
            String dbName = Datos_conexion_historial.Database;

            try
            {
                String queryString = "SELECT ID,DATEDIFF(dd,GETDATE(),[FECHA_LIMITE]) AS DIAS_VENCIMIENTO, NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
      ", CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
      ", TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
      ", TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO, ESTADO, " +
      "CASE WHEN ESTADO IN (1,7,8,9,21) THEN 'SIN ASIGNAR' WHEN ESTADO IN (2,3,4,5,6,19) AND " +
      "(SELECT COUNT(*) FROM TECNICO_TIQUETE WHERE FK_ID_TIQUETE = T.ID AND ESTADO = 12 ) = 0 THEN 'EN ATENCIÓN' " +
      "WHEN ESTADO IN(14, 15) THEN 'ADMINISTRATIVA' WHEN ESTADO IN(10, 17) THEN 'TERMINADO' WHEN ESTADO IN(22) THEN 'DIFERIDO' " +
      "WHEN ESTADO IN(23) THEN 'CANCELADO' WHEN ESTADO IN(12) THEN 'CERRADO' WHEN ESTADO IN(2, 3, 4, 5, 6, 19) AND " +
      "(SELECT COUNT(*) FROM TECNICO_TIQUETE WHERE FK_ID_TIQUETE = T.ID AND ESTADO = 12) > 0 THEN 'PAUSADO' " +
      "ELSE ' ' END AS ESTADO_ASIGNACION," +
      "ISNULL((SELECT OBSERVACION FROM OBSERVACIONES O WHERE O.ESTADO=1 AND O.FK_ID_TIQUETE = T.ID AND O. ID = " +
      "ISNULL((SELECT TOP 1 VALOR FROM " + dbName + ".DBO.HISTORIAL H WHERE ID_OBJETO = T.ID " +
      "AND H.VALOR_ANTERIOR LIKE 'Registra una observación' AND H.VALOR_ACTUAL LIKE '%tiquete sin asignar' " +
      "ORDER BY H.FECHA_REGISTRO DESC),0)),'') AS OBSERVACION, " +
      "NUMERO_CASO , NUMERO_ACTIVO, LINEA_CONECTIVIDAD FROM TIQUETE T " +
      "WHERE  FECHA_REGISTRO >= '" + FechaInicio + " 00:00:00.000' AND FECHA_REGISTRO < '" + FechaFinal + " 23:59:59.000'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Duracion = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDeEmpresa = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[12].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[13].ToString());
                        ElTiqueteBuscado.Detalle = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[15].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[17].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[23].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[25].ToString());
                        ElTiqueteBuscado.Estado_Asignacion = reader[26].ToString();
                        ElTiqueteBuscado.Observacion = reader[27].ToString();
                        ElTiqueteBuscado.NumeroDeCaso = reader[28].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[29].ToString();
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[30].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }

        public List<Models.Tiquete> ObtenerTodosLosTiquetesxEstado(String Estado, int IdTecnico)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT T.ID, NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
                                       " , CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
                                       " , TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
                                       " ,FECHA_ESTIMADA, TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO," +
                                       " T.ESTADO, NUMERO_CASO,NUMERO_ACTIVO, LINEA_CONECTIVIDAD" +
                                       " FROM TIQUETE T" +
                                       " INNER JOIN TECNICO_TIQUETE TT ON TT.FK_ID_TIQUETE = T.ID" +
                                       "  WHERE TT.ESTADO in (" + Estado + ") AND TT.FK_ID_TECNICO = " + IdTecnico + "ORDER BY T.FECHA_REGISTRO ASC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDeEmpresa = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Detalle = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[15].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.FechaEstimada = DateTime.Parse(reader[17].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[23].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[24].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[25].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[26].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[27].ToString();
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[28].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesxEstadoFSE(String Estado, int IdTecnico)
        {
            List<Models.Tiquete> LaListaDeTiquetes = new List<Models.Tiquete>();

            try
            {
                String queryString = "SELECT T.ID,DATEDIFF(dd,GETDATE(),[FECHA_LIMITE]) AS DIAS_VENCIMIENTO, NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO" +
                                       " , CANAL_DE_RECEPCION, CORREO_ELECTRONICO, TELEFONO_EMPRESA, EXTENSION_EMPRESA, LUGAR_DE_ATENCION" +
                                       " , TITULO, TIPO_PETICION, PRIORIDAD, DETALLE, TIPO_SERVICIO, FECHA_REGISTRO, ISNULL(FECHA_CIERE,'') AS FECHA_CIERE" +
                                       " ,FECHA_LIMITE, TIEMPO_ESTIMADO, DETALLE_CIERRE, SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, FK_ID_DEPARTAMENTO," +
                                       " T.ESTADO, NUMERO_CASO,NUMERO_ACTIVO, LINEA_CONECTIVIDAD" +
                                       " FROM TIQUETE T" +
                                       " INNER JOIN TECNICO_TIQUETE TT ON TT.FK_ID_TIQUETE = T.ID" +
                                       "  WHERE TT.ESTADO in (" + Estado + ") AND TT.FK_ID_TECNICO = " + IdTecnico + "ORDER BY T.FECHA_REGISTRO ASC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Tiquete ElTiqueteBuscado = new Models.Tiquete();

                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Duracion = reader[1].ToString();
                        ElTiqueteBuscado.NombreDeEmpresa = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CanalDeRecepcion = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[12].ToString().ToUpper();
                        ElTiqueteBuscado.Prioridad = int.Parse(reader[13].ToString());
                        ElTiqueteBuscado.Detalle = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[15].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[16].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[17].ToString());
                        ElTiqueteBuscado.FechaLimite = DateTime.Parse(reader[18].ToString());
                        ElTiqueteBuscado.TiempoEstimado = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.DetalleCierre = reader[20].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[21].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[22].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[23].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[24].ToString().ToUpper();
                        ElTiqueteBuscado.IdCola = int.Parse(reader[25].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[26].ToString());
                        ElTiqueteBuscado.NumeroDeCaso = reader[27].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[28].ToString();
                        ElTiqueteBuscado.Linea_Conectividad = int.Parse(reader[29].ToString());
                        LaListaDeTiquetes.Add(ElTiqueteBuscado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTiquetes;

        }
        public bool PuedeAtender(int IdTecnico)
        {
            bool AtenderTiquete = true;

            try
            {
                String queryString = "SELECT CASE WHEN COUNT(*) > 0 THEN CAST(0 AS BIT) ELSE CAST(1 AS BIT) END FROM TECNICO_TIQUETE WHERE FK_ID_TECNICO = " + IdTecnico + " AND ESTADO = 3";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        AtenderTiquete = bool.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return AtenderTiquete;

        }
        public int EstadoTecnicoTiquete(int IdTecnico, int IdTiquete)
        {
            int AtenderTiquete = 0;

            try
            {
                String queryString = "select ESTADO from TECNICO_TIQUETE WHERE FK_ID_TIQUETE=" + IdTiquete + " and FK_ID_TECNICO= " + IdTecnico;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                Object id = ConexionABaseDeDatos.ExecuteScalar();

                if (id != null)
                {
                    AtenderTiquete = (int)id;
                }

                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return AtenderTiquete;

        }
        public List<Models.Reporteria.Reporte_Kilometraje> Consulta_Kilometraje(DateTime FechaInicial, DateTime FechaFinal, double Costo)
        {
            List<Models.Reporteria.Reporte_Kilometraje> LaListaDeDuevelta = new List<Models.Reporteria.Reporte_Kilometraje>();
            try
            {

                String queryString = "EXECUTE CONSULTAR_KILOMETRAJE ?,?,?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

                var Fecha_Inicial = new OleDbParameter("@FECHAINICIAL", OleDbType.Date) { Value = FechaInicial };
                var Fecha_Final = new OleDbParameter("@FECHAFINAL", OleDbType.Date) { Value = FechaFinal };
                var CostoKm = new OleDbParameter("@COSTOKM", OleDbType.Double) { Value = Costo };

                ConexionABaseDeDatos.Parameters.Add(Fecha_Inicial);
                ConexionABaseDeDatos.Parameters.Add(Fecha_Final);
                ConexionABaseDeDatos.Parameters.Add(CostoKm);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Reporteria.Reporte_Kilometraje ElReporteBuscado = new Models.Reporteria.Reporte_Kilometraje();
                        ElReporteBuscado.Estructura = reader[0].ToString();
                        ElReporteBuscado.Tecnico = reader[1].ToString().ToUpper();
                        ElReporteBuscado.OT = reader[2].ToString().ToUpper();
                        ElReporteBuscado.Cliente = reader[3].ToString().ToUpper();
                        ElReporteBuscado.Objetivo = reader[4].ToString().ToUpper();
                        ElReporteBuscado.Lugar_Destino = reader[5].ToString().ToUpper();
                        ElReporteBuscado.Fecha_Hora_Partida = DateTime.Parse(reader[6].ToString());
                        ElReporteBuscado.Tiempo_Duracion_HHMM = reader[7].ToString().ToUpper();
                        ElReporteBuscado.Tipo_Transporte = reader[8].ToString().ToUpper();
                        ElReporteBuscado.Transporte = reader[9].ToString().ToUpper();
                        ElReporteBuscado.Km_Inicial = double.Parse(reader[10].ToString());
                        ElReporteBuscado.Km_Final = double.Parse(reader[11].ToString());
                        ElReporteBuscado.Km_Real = double.Parse(reader[12].ToString());
                        ElReporteBuscado.Monto = double.Parse(reader[13].ToString());


                        LaListaDeDuevelta.Add(ElReporteBuscado);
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

        public void CambiarSLA_FSE(int Id_Tiquete)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE TIQUETE SET TIEMPO_ESTIMADO = (SELECT DATEDIFF(HOUR, (SELECT FECHA_REGISTRO FROM TIQUETE WHERE ID = " + Id_Tiquete + "), " +
                              "(SELECT FECHA_LIMITE FROM TIQUETE WHERE ID = " + Id_Tiquete + ")) FROM TIQUETE WHERE ID = " + Id_Tiquete + ")  WHERE ID='" + Id_Tiquete + "'";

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
        public void CambiarSLA_AjustePausa(int IdTiquete, int AjusteSLA)
        {


            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();


            cmd.CommandText = "UPDATE TIQUETE SET TIEMPO_ESTIMADO = (TIEMPO_ESTIMADO + " + AjusteSLA + ")  WHERE ID = " + IdTiquete;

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

        public Boolean EliminarTiquetes()
        {
            Boolean retorno = false;

            try
            {
                String queryString = "DELETE FROM CARGA_DATOS_TIQUETES_PREV";
                if (conexion.State == ConnectionState.Closed)
                {
                    conexion.Open();
                }
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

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
        public Boolean Consulta_Existe_Lc(String LineaConectividad)
        {
            bool exist = false;
            try
            {

                String queryString = "EXECUTE ExisteLineaConectividad ?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

                var LineaCon = new OleDbParameter("@LineaConectividad", OleDbType.Integer) { Value = Convert.ToInt32(LineaConectividad) };
                ConexionABaseDeDatos.Parameters.Add(LineaCon);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        int lc = int.Parse(reader[0].ToString());
                        if (lc > 0)
                        {
                            exist = true;
                        }
                        else
                        {
                            exist = false;
                        }
                    }
                }

            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            finally
            {
                conexion.Close();
            }
            return exist;
        }

        public Boolean InsertarTiquetesAutomaticos()
        {
            Boolean retorno = false;

            try
            {
                conexion.Open();
                OleDbCommand _cmd = new OleDbCommand();
                _cmd.Connection = conexion;
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "DetalleTiqueteAdjunto";



                OleDbDataReader reader = _cmd.ExecuteReader();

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
    }
}
