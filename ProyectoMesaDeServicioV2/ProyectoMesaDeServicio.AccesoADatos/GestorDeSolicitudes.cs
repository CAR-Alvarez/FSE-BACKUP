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
    public class GestorDeSolicitudes
    {

        static String Cadena = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);
        //--------
        static String CadenaSICOI = ConfigurationManager.ConnectionStrings["InventariosEquiposConection"].ConnectionString;
        public OleDbConnection conexionSICOI = new OleDbConnection(CadenaSICOI);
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
        /////////////////////////////////////////////////////////////// SOLICITUDES
        public List<Models.SolicitudGeneral> ObtenerTodosLasSolicitudesPortal()
        {
            List<Models.SolicitudGeneral> LaListaDeSolicitudes = new List<Models.SolicitudGeneral>();

            try
            {
                String queryString = "SELECT SG.ID, SG.FK_SOLICITUD, SG.TIPO_SOLICITUD, SP.ID_TIPO_PETICION, " +
                    "SP.TITULO, ISNULL(U.NOMBRE,'N/R') AS NOMBRE, U.APELLIDOS, SG.FECHA_REGISTRO FROM SOLICITUDES_GENERAL SG " +
                    "JOIN SOLICITUDES_PREVENTA SP ON SG.FK_SOLICITUD = SP.NUMERO_SOLICITUD AND SG.TIPO_SOLICITUD = 5 " +
                    "LEFT OUTER JOIN USUARIOS U ON SP.ID_CONSULTOR = U.ID WHERE SG.ESTADO = 1 ORDER BY SG.FK_SOLICITUD DESC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.SolicitudGeneral LaSolicitudBuscada = new Models.SolicitudGeneral();

                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.NumeroDeSolicitud = int.Parse(reader[1].ToString());
                        LaSolicitudBuscada.TipoDeSolicitante = int.Parse(reader[2].ToString());
                        LaSolicitudBuscada.TipoSolicitud = int.Parse(reader[3].ToString());
                        LaSolicitudBuscada.Titulo = reader[4].ToString();
                        LaSolicitudBuscada.Solicitante = reader[5].ToString() + " " + reader[6].ToString();
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[7].ToString());
                        LaListaDeSolicitudes.Add(LaSolicitudBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeSolicitudes;

        }
        public List<Models.Solicitud> ObtenerTodosLasSolicitudesDelCliente(int IdUsuario)
        {
            List<Models.Solicitud> LaListaDeSolicitudes = new List<Models.Solicitud>();

            try
            {
                String queryString = "SELECT ID,NUMERO_CASO,NOMBRE_EMPRESA,NOMBRE_CLIENTE,APELLIDO_CLIENTE,NUMERO_CONTRATO" +
      ",CORREO_ELECTRONICO,TELEFONO_EMPRESA,EXTENSION_EMPRESA,LUGAR_DE_ATENCION,TITULO,DETALLE,SERIE_EQUIPO,MARCA,MODELO" +
      ",DESCRIPCION_EQUIPO,NUMERO_ACTIVO,FECHA_REGISTRO,FECHA_LIMITE,ID_USUARIO,NUMERO_TIQUETE,ESTADO FROM SOLICITUDES_ATENCION " +
      "WHERE ID_USUARIO ='" + IdUsuario + "' AND ESTADO ='1';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Solicitud LaSolicitudBuscada = new Models.Solicitud();

                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.NumeroDeCaso = reader[1].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDeEmpresa = reader[2].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDelCliente = reader[3].ToString().ToUpper();
                        LaSolicitudBuscada.ApellidoDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeContrato = reader[5].ToString();
                        LaSolicitudBuscada.CorreoElectronico = reader[6].ToString().ToUpper();
                        LaSolicitudBuscada.TelefonoEmpresa = reader[7].ToString();
                        LaSolicitudBuscada.ExtensionEmpresa = reader[8].ToString();
                        LaSolicitudBuscada.LugarDeAtencion = reader[9].ToString().ToUpper();
                        LaSolicitudBuscada.Titulo = reader[10].ToString().ToUpper();
                        LaSolicitudBuscada.Detalle = reader[11].ToString().ToUpper();
                        LaSolicitudBuscada.SerieDeEquipo = reader[12].ToString().ToUpper();
                        LaSolicitudBuscada.Marca = reader[13].ToString().ToUpper();
                        LaSolicitudBuscada.Modelo = reader[14].ToString().ToUpper();
                        LaSolicitudBuscada.DescripcionEquipo = reader[15].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeActivo = reader[16].ToString();
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[17].ToString());
                        LaSolicitudBuscada.FechaLimite = DateTime.Parse(reader[18].ToString());
                        LaSolicitudBuscada.IdUsuario = int.Parse(reader[19].ToString());
                        LaSolicitudBuscada.NumeroDeTiquete = int.Parse(reader[20].ToString());
                        LaSolicitudBuscada.Estado = int.Parse(reader[21].ToString());
                        LaListaDeSolicitudes.Add(LaSolicitudBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeSolicitudes;

        }
        public Models.Solicitud ObtenerSolicitud(int Id)
        {
            Models.Solicitud LaSolicitudBuscada = new Models.Solicitud();

            try
            {
                String queryString = "SELECT ID,NUMERO_CASO,NOMBRE_EMPRESA,NOMBRE_CLIENTE,APELLIDO_CLIENTE,NUMERO_CONTRATO" +
      ",CORREO_ELECTRONICO,TELEFONO_EMPRESA,EXTENSION_EMPRESA,LUGAR_DE_ATENCION,TITULO,DETALLE,SERIE_EQUIPO,MARCA,MODELO" +
      ",DESCRIPCION_EQUIPO,NUMERO_ACTIVO,FECHA_REGISTRO,FECHA_LIMITE,ID_USUARIO,NUMERO_TIQUETE,ESTADO FROM SOLICITUDES_ATENCION " +
      "WHERE ID ='" + Id + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {


                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.NumeroDeCaso = reader[1].ToString();
                        LaSolicitudBuscada.NombreDeEmpresa = reader[2].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDelCliente = reader[3].ToString().ToUpper();
                        LaSolicitudBuscada.ApellidoDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeContrato = reader[5].ToString();
                        LaSolicitudBuscada.CorreoElectronico = reader[6].ToString().ToUpper();
                        LaSolicitudBuscada.TelefonoEmpresa = reader[7].ToString();
                        LaSolicitudBuscada.ExtensionEmpresa = reader[8].ToString();
                        LaSolicitudBuscada.LugarDeAtencion = reader[9].ToString().ToUpper();
                        LaSolicitudBuscada.Titulo = reader[10].ToString().ToUpper();
                        LaSolicitudBuscada.Detalle = reader[11].ToString().ToUpper();
                        LaSolicitudBuscada.SerieDeEquipo = reader[12].ToString().ToUpper();
                        LaSolicitudBuscada.Marca = reader[13].ToString().ToUpper();
                        LaSolicitudBuscada.Modelo = reader[14].ToString().ToUpper();
                        LaSolicitudBuscada.DescripcionEquipo = reader[15].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeActivo = reader[16].ToString();
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[17].ToString());
                        LaSolicitudBuscada.FechaLimite = DateTime.Parse(reader[18].ToString());
                        LaSolicitudBuscada.IdUsuario = int.Parse(reader[19].ToString());
                        LaSolicitudBuscada.NumeroDeTiquete = int.Parse(reader[20].ToString());
                        LaSolicitudBuscada.Estado = int.Parse(reader[21].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaSolicitudBuscada;

        }
        public Models.Solicitud_Preventa ObtenerPreventaPorValores(String titulo, int idUsuario, String Detalle)
        {
            Models.Solicitud_Preventa LaSolicitudBuscada = new Models.Solicitud_Preventa();

            try
            {
                String queryString = "SELECT ID,NUMERO_PROYECTO,NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDOS_CLIENTE, NUMERO_CONTRATO," +
                            " CORREO_ELECTRONICO, TELEFONO_EMPRESA, " +
                            "EXTENSION_EMPRESA, LUGAR_DE_ATENCION, TITULO, DETALLE, FECHA_REGISTRO,FECHA_LIMITE," +
                            "ID_USUARIO,NUMERO_TIQUETE,ESTADO,NOMBRE_CONSULTOR,FECHA_PLANEADA_CLIENTE,FECHA_PLANEADA_FONT," +
                            "TIPO_PREVENTA,TIPO_SERVICIO_PREVENTA,TIPO_TECNOLOGIA FROM SOLICITUDES_PREVENTA " +
                            "WHERE TITULO='" + titulo + "' AND ID_USUARIO='" + idUsuario + "' AND DETALLE='" + Detalle + "' AND ESTADO ='1';";


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.NumeroDeProyecto = reader[1].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDeEmpresa = reader[2].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDelCliente = reader[3].ToString().ToUpper();
                        LaSolicitudBuscada.ApellidoDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeContrato = reader[5].ToString();
                        LaSolicitudBuscada.CorreoElectronico = reader[6].ToString().ToUpper();
                        LaSolicitudBuscada.TelefonoEmpresa = reader[7].ToString();
                        LaSolicitudBuscada.ExtensionEmpresa = reader[8].ToString();
                        LaSolicitudBuscada.LugarDeAtencion = reader[9].ToString().ToUpper();
                        LaSolicitudBuscada.Titulo = reader[10].ToString().ToUpper();
                        LaSolicitudBuscada.Detalle = reader[11].ToString().ToUpper();
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[12].ToString());
                        // LaSolicitudBuscada.FechaLimite = DateTime.Parse(reader[13].ToString());
                        LaSolicitudBuscada.IdUsuario = int.Parse(reader[14].ToString());
                        //LaSolicitudBuscada.NumeroDeTiquete = int.Parse(reader[15].ToString());
                        LaSolicitudBuscada.Estado = int.Parse(reader[16].ToString());
                        // LaSolicitudBuscada.NombreConsultor = reader[17].ToString().ToUpper();
                        LaSolicitudBuscada.FechaPlaneadaCliente = DateTime.Parse(reader[18].ToString());
                        LaSolicitudBuscada.FechaPlaneadaEmpresa = DateTime.Parse(reader[19].ToString());
                        LaSolicitudBuscada.TipoPreventa = reader[20].ToString().ToUpper();
                        //LaSolicitudBuscada.TipoServicio = reader[21].ToString().ToUpper();
                        //LaSolicitudBuscada.TipoTecnologia = reader[22].ToString().ToUpper();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaSolicitudBuscada;


        }
        public List<Models.Solicitud> ObtenerTodosLasSolicitudesDelClienteEnProceso(int IdUsuario)
        {
            List<Models.Solicitud> LaListaDeSolicitudes = new List<Models.Solicitud>();

            try
            {
                String queryString = "SELECT ID,NUMERO_CASO,NOMBRE_EMPRESA,NOMBRE_CLIENTE,APELLIDO_CLIENTE,NUMERO_CONTRATO" +
   ",CORREO_ELECTRONICO,TELEFONO_EMPRESA,EXTENSION_EMPRESA,LUGAR_DE_ATENCION,TITULO,DETALLE,SERIE_EQUIPO,MARCA,MODELO" +
   ",DESCRIPCION_EQUIPO,NUMERO_ACTIVO,FECHA_REGISTRO,FECHA_LIMITE,ID_USUARIO,NUMERO_TIQUETE,ESTADO FROM SOLICITUDES_ATENCION " +
   "WHERE ID_USUARIO ='" + IdUsuario + "' AND (ESTADO ='2' OR ESTADO= '3');";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Solicitud LaSolicitudBuscada = new Models.Solicitud();

                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.NumeroDeCaso = reader[1].ToString();
                        LaSolicitudBuscada.NombreDeEmpresa = reader[2].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDelCliente = reader[3].ToString().ToUpper();
                        LaSolicitudBuscada.ApellidoDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeContrato = reader[5].ToString();
                        LaSolicitudBuscada.CorreoElectronico = reader[6].ToString().ToUpper();
                        LaSolicitudBuscada.TelefonoEmpresa = reader[7].ToString();
                        LaSolicitudBuscada.ExtensionEmpresa = reader[8].ToString();
                        LaSolicitudBuscada.LugarDeAtencion = reader[9].ToString().ToUpper();
                        LaSolicitudBuscada.Titulo = reader[10].ToString().ToUpper();
                        LaSolicitudBuscada.Detalle = reader[11].ToString().ToUpper();
                        LaSolicitudBuscada.SerieDeEquipo = reader[12].ToString().ToUpper();
                        LaSolicitudBuscada.Marca = reader[13].ToString().ToUpper();
                        LaSolicitudBuscada.Modelo = reader[14].ToString().ToUpper();
                        LaSolicitudBuscada.DescripcionEquipo = reader[15].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeActivo = reader[16].ToString();
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[17].ToString());
                        LaSolicitudBuscada.FechaLimite = DateTime.Parse(reader[18].ToString());
                        LaSolicitudBuscada.IdUsuario = int.Parse(reader[19].ToString());
                        LaSolicitudBuscada.NumeroDeTiquete = int.Parse(reader[20].ToString());
                        LaSolicitudBuscada.Estado = int.Parse(reader[21].ToString());
                        LaListaDeSolicitudes.Add(LaSolicitudBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeSolicitudes;

        }
        public List<Models.Solicitud_Preventa> ObtenerLasSolicitudesEnProcesoDelClienteInterno(int IdUsuario)
        {
            List<Models.Solicitud_Preventa> LaListaDeSolicitudes = new List<Models.Solicitud_Preventa>();

            try
            {
                String queryString = "SELECT ID,NUMERO_PROYECTO,NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDOS_CLIENTE, NUMERO_CONTRATO," +
                            " CORREO_ELECTRONICO, TELEFONO_EMPRESA, " +
                            "EXTENSION_EMPRESA, LUGAR_DE_ATENCION, TITULO, DETALLE, FECHA_REGISTRO,FECHA_LIMITE," +
                            "ID_USUARIO,NUMERO_TIQUETE,ESTADO,NOMBRE_CONSULTOR,FECHA_PLANEADA_CLIENTE,FECHA_PLANEADA_FONT," +
                            "TIPO_PREVENTA,TIPO_SERVICIO_PREVENTA,TIPO_TECNOLOGIA FROM SOLICITUDES_PREVENTA " +
                            " WHERE ID_USUARIO ='" + IdUsuario + "' AND (ESTADO ='2' OR ESTADO= '3');";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Solicitud_Preventa LaSolicitudBuscada = new Models.Solicitud_Preventa();

                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.NumeroDeProyecto = reader[1].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDeEmpresa = reader[2].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDelCliente = reader[3].ToString().ToUpper();
                        LaSolicitudBuscada.ApellidoDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeContrato = reader[5].ToString();
                        LaSolicitudBuscada.CorreoElectronico = reader[6].ToString().ToUpper();
                        LaSolicitudBuscada.TelefonoEmpresa = reader[7].ToString();
                        LaSolicitudBuscada.ExtensionEmpresa = reader[8].ToString();
                        LaSolicitudBuscada.LugarDeAtencion = reader[9].ToString().ToUpper();
                        LaSolicitudBuscada.Titulo = reader[10].ToString().ToUpper();
                        LaSolicitudBuscada.Detalle = reader[11].ToString().ToUpper();
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[12].ToString());
                        // LaSolicitudBuscada.FechaLimite = DateTime.Parse(reader[13].ToString());
                        LaSolicitudBuscada.IdUsuario = int.Parse(reader[14].ToString());
                        //LaSolicitudBuscada.NumeroDeTiquete = int.Parse(reader[15].ToString());
                        LaSolicitudBuscada.Estado = int.Parse(reader[16].ToString());
                        //LaSolicitudBuscada.NombreConsultor = reader[17].ToString().ToUpper();
                        LaSolicitudBuscada.FechaPlaneadaCliente = DateTime.Parse(reader[18].ToString());
                        LaSolicitudBuscada.FechaPlaneadaEmpresa = DateTime.Parse(reader[19].ToString());
                        LaSolicitudBuscada.TipoPreventa = reader[20].ToString().ToUpper();
                        //LaSolicitudBuscada.TipoServicio = reader[21].ToString().ToUpper();
                        //LaSolicitudBuscada.TipoTecnologia = reader[22].ToString().ToUpper();
                        LaListaDeSolicitudes.Add(LaSolicitudBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeSolicitudes;

        }
        public List<Models.Solicitud> ObtenerTodosLasSolicitudesDelClienteTerminadas(int IdUsuario)
        {
            List<Models.Solicitud> LaListaDeSolicitudes = new List<Models.Solicitud>();

            try
            {
                String queryString = "SELECT ID,NUMERO_CASO,NOMBRE_EMPRESA,NOMBRE_CLIENTE,APELLIDO_CLIENTE,NUMERO_CONTRATO" +
   ",CORREO_ELECTRONICO,TELEFONO_EMPRESA,EXTENSION_EMPRESA,LUGAR_DE_ATENCION,TITULO,DETALLE,SERIE_EQUIPO,MARCA,MODELO" +
   ",DESCRIPCION_EQUIPO,NUMERO_ACTIVO,FECHA_REGISTRO,FECHA_LIMITE,ID_USUARIO,NUMERO_TIQUETE,ESTADO FROM SOLICITUDES_ATENCION " +
   "WHERE ID_USUARIO ='" + IdUsuario + "' AND (ESTADO ='4');";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Solicitud LaSolicitudBuscada = new Models.Solicitud();

                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.NumeroDeCaso = reader[1].ToString();
                        LaSolicitudBuscada.NombreDeEmpresa = reader[2].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDelCliente = reader[3].ToString().ToUpper();
                        LaSolicitudBuscada.ApellidoDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeContrato = reader[5].ToString();
                        LaSolicitudBuscada.CorreoElectronico = reader[6].ToString().ToUpper();
                        LaSolicitudBuscada.TelefonoEmpresa = reader[7].ToString();
                        LaSolicitudBuscada.ExtensionEmpresa = reader[8].ToString();
                        LaSolicitudBuscada.LugarDeAtencion = reader[9].ToString().ToUpper();
                        LaSolicitudBuscada.Titulo = reader[10].ToString().ToUpper();
                        LaSolicitudBuscada.Detalle = reader[11].ToString().ToUpper();
                        LaSolicitudBuscada.SerieDeEquipo = reader[12].ToString().ToUpper();
                        LaSolicitudBuscada.Marca = reader[13].ToString().ToUpper();
                        LaSolicitudBuscada.Modelo = reader[14].ToString().ToUpper();
                        LaSolicitudBuscada.DescripcionEquipo = reader[15].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeActivo = reader[16].ToString();
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[17].ToString());
                        LaSolicitudBuscada.FechaLimite = DateTime.Parse(reader[18].ToString());
                        LaSolicitudBuscada.IdUsuario = int.Parse(reader[19].ToString());
                        LaSolicitudBuscada.NumeroDeTiquete = int.Parse(reader[20].ToString());
                        LaSolicitudBuscada.Estado = int.Parse(reader[21].ToString());
                        LaListaDeSolicitudes.Add(LaSolicitudBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeSolicitudes;

        }
        public Models.SolicitudGeneral ObtenerSolicitudGeneral(int numeroSolicitud, int tipoSolicitud)
        {

            Models.SolicitudGeneral LaSolicitudBuscada = new Models.SolicitudGeneral();
            try
            {
                String queryString = "SELECT ID,FK_SOLICITUD,TIPO_SOLICITUD,FECHA_REGISTRO,ESTADO" +
                        " FROM SOLICITUDES_GENERAL" +
                        " WHERE FK_SOLICITUD ='" + numeroSolicitud + "'" +
                        " AND TIPO_SOLICITUD='" + tipoSolicitud + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.NumeroDeSolicitud = int.Parse(reader[1].ToString().ToUpper());
                        LaSolicitudBuscada.TipoSolicitud = int.Parse(reader[2].ToString().ToUpper());
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[3].ToString().ToUpper());
                        LaSolicitudBuscada.Estado = int.Parse(reader[4].ToString().ToUpper());

                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaSolicitudBuscada;

        }
        public Models.Solicitud_Preventa ObtenerSolicitudPreventa(int id, int numeroSolicitud, int tipoSolicitud)
        {
            Models.Solicitud_Preventa ElTiqueteBuscado = new Models.Solicitud_Preventa();
            try
            {
                String queryString = "SELECT sp.ID, sp.NUMERO_PROYECTO,sp.NOMBRE_EMPRESA,sp.NOMBRE_CLIENTE, sp.APELLIDOS_CLIENTE, " +
                            " sp.NUMERO_CONTRATO," +
                            " sp.CORREO_ELECTRONICO, sp.TELEFONO_EMPRESA, " +
                            " sp.EXTENSION_EMPRESA, sp.LUGAR_DE_ATENCION, sp.TITULO, sp.DETALLE" +
                        " FROM SOLICITUDES_GENERAL sg inner join SOLICITUDES_PREVENTA sp " +
                        " ON sg.FK_SOLICITUD=sp.ID" +
                        " WHERE sg.ID='" + id + "'" +
                        " AND sg.FK_SOLICITUD ='" + numeroSolicitud + "'" +
                        " AND sg.TIPO_SOLICITUD='" + tipoSolicitud + "'";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NumeroDeProyecto = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDeEmpresa = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.NombreDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.Detalle = reader[11].ToString().ToUpper();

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
        public Models.Solicitud ObtenerSolicitudExterna(int id, int numeroSolicitud, int tipoSolicitud)
        {
            Models.Solicitud ElTiqueteBuscado = new Models.Solicitud();
            try
            {
                String queryString = "SELECT sa.ID, sa.NOMBRE_EMPRESA,sa.NOMBRE_CLIENTE, sa.APELLIDO_CLIENTE, sa.NUMERO_CONTRATO" +
        ", sa.CORREO_ELECTRONICO, sa.TELEFONO_EMPRESA, sa.EXTENSION_EMPRESA, sa.LUGAR_DE_ATENCION" +
        ", sa.TITULO, DETALLE, sa.SERIE_EQUIPO, sa.MARCA, MODELO, sa.DESCRIPCION_EQUIPO, sa.NUMERO_CASO, sa.NUMERO_ACTIVO " +
        " FROM SOLICITUDES_GENERAL sg inner join SOLICITUDES_ATENCION sa " +
                        " ON sg.FK_SOLICITUD=sa.ID" +
                        " WHERE sg.ID='" + id + "'" +
                        " AND sg.FK_SOLICITUD ='" + numeroSolicitud + "'" +
                        " AND sg.TIPO_SOLICITUD='" + tipoSolicitud + "'";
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
                        ElTiqueteBuscado.CorreoElectronico = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Detalle = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[12].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.DescripcionEquipo = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeCaso = reader[15].ToString();
                        ElTiqueteBuscado.NumeroDeActivo = reader[16].ToString();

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
        public void AgregarSolicitudPortal(Models.Solicitud LaNuevaSolicitud)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO SOLICITUDES_ATENCION (NUMERO_CASO,NOMBRE_EMPRESA,NOMBRE_CLIENTE, APELLIDO_CLIENTE, NUMERO_CONTRATO," +
                            " CORREO_ELECTRONICO, TELEFONO_EMPRESA, " +
                            "EXTENSION_EMPRESA, LUGAR_DE_ATENCION, TITULO, DETALLE, FECHA_REGISTRO,FECHA_LIMITE," +
                            "SERIE_EQUIPO, MARCA, MODELO, DESCRIPCION_EQUIPO, NUMERO_ACTIVO" +
                            ",ID_USUARIO,NUMERO_TIQUETE,ESTADO) VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";

            OleDbParameter NumeroDeCaso = new OleDbParameter("NUMERO_CASO", DbType.String);
            OleDbParameter NombreEmpresa = new OleDbParameter("NOMBRE_EMPRESA", DbType.String);
            OleDbParameter NombreCliente = new OleDbParameter("NOMBRE_CLIENTE", DbType.String);
            OleDbParameter ApellidoDelCliente = new OleDbParameter("APELLIDO_CLIENTE", DbType.String);
            OleDbParameter NumeroContrato = new OleDbParameter("NUMERO_CONTRATO", DbType.String);
            OleDbParameter CorreoElectronico = new OleDbParameter("CORREO_ELECTRONICO", DbType.String);
            OleDbParameter TelefonoDeEmpresa = new OleDbParameter("TELEFONO_EMPRESA", DbType.String);
            OleDbParameter ExtensionDeEmpresa = new OleDbParameter("EXTENSION_EMPRESA", DbType.String);
            OleDbParameter LugarDeAtencion = new OleDbParameter("LUGAR_DE_ATENCION", DbType.String);
            OleDbParameter TituloDelTiquete = new OleDbParameter("TITULO", DbType.String);
            OleDbParameter Detalle = new OleDbParameter("DETALLE", DbType.String);
            OleDbParameter FechaDeRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter FechaLimite = new OleDbParameter("FECHA_LIMITE", DbType.DateTime);
            OleDbParameter SerieDelEquipo = new OleDbParameter("SERIE_EQUIPO", DbType.String);
            OleDbParameter MarcaDelEquipo = new OleDbParameter("MARCA", DbType.String);
            OleDbParameter ModeloDelEquipo = new OleDbParameter("MODELO", DbType.String);
            OleDbParameter DescripcionDelEquipo = new OleDbParameter("DESCRIPCION_EQUIPO", DbType.String);
            OleDbParameter NumeroDeActivo = new OleDbParameter("NUMERO_ACTIVO", DbType.String);
            OleDbParameter Usuario = new OleDbParameter("ID_USUARIO", DbType.Int64);
            OleDbParameter NumeroDeTiquete = new OleDbParameter("NUMERO_TIQUETE", DbType.Int64);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

            NumeroDeCaso.Value = LaNuevaSolicitud.NumeroDeCaso;
            NombreEmpresa.Value = LaNuevaSolicitud.NombreDeEmpresa;
            NombreCliente.Value = LaNuevaSolicitud.NombreDelCliente;
            ApellidoDelCliente.Value = LaNuevaSolicitud.ApellidoDelCliente;
            NumeroContrato.Value = LaNuevaSolicitud.NumeroDeContrato;
            CorreoElectronico.Value = LaNuevaSolicitud.CorreoElectronico;
            TelefonoDeEmpresa.Value = LaNuevaSolicitud.TelefonoEmpresa;
            ExtensionDeEmpresa.Value = LaNuevaSolicitud.ExtensionEmpresa;
            LugarDeAtencion.Value = LaNuevaSolicitud.LugarDeAtencion;
            TituloDelTiquete.Value = LaNuevaSolicitud.Titulo;
            Detalle.Value = LaNuevaSolicitud.Detalle;
            FechaDeRegistro.Value = LaNuevaSolicitud.FechaRegistro;
            FechaLimite.Value = LaNuevaSolicitud.FechaLimite;
            SerieDelEquipo.Value = LaNuevaSolicitud.SerieDeEquipo;
            MarcaDelEquipo.Value = LaNuevaSolicitud.Marca;
            ModeloDelEquipo.Value = LaNuevaSolicitud.Modelo;
            DescripcionDelEquipo.Value = LaNuevaSolicitud.DescripcionEquipo;
            NumeroDeActivo.Value = LaNuevaSolicitud.NumeroDeActivo;
            Usuario.Value = LaNuevaSolicitud.IdUsuario;
            NumeroDeTiquete.Value = LaNuevaSolicitud.NumeroDeTiquete;
            Estado.Value = LaNuevaSolicitud.Estado;

            cmd.Parameters.Add(NumeroDeCaso);
            cmd.Parameters.Add(NombreEmpresa);
            cmd.Parameters.Add(NombreCliente);
            cmd.Parameters.Add(ApellidoDelCliente);
            cmd.Parameters.Add(NumeroContrato);
            cmd.Parameters.Add(CorreoElectronico);
            cmd.Parameters.Add(TelefonoDeEmpresa);
            cmd.Parameters.Add(ExtensionDeEmpresa);
            cmd.Parameters.Add(LugarDeAtencion);
            cmd.Parameters.Add(TituloDelTiquete);
            cmd.Parameters.Add(Detalle);
            cmd.Parameters.Add(FechaDeRegistro);
            cmd.Parameters.Add(FechaLimite);
            cmd.Parameters.Add(SerieDelEquipo);
            cmd.Parameters.Add(MarcaDelEquipo);
            cmd.Parameters.Add(ModeloDelEquipo);
            cmd.Parameters.Add(DescripcionDelEquipo);
            cmd.Parameters.Add(NumeroDeActivo);
            cmd.Parameters.Add(Usuario);
            cmd.Parameters.Add(NumeroDeTiquete);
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
        public void AgregarSolicitudGeneral(Models.SolicitudGeneral LaNuevaSolicitudGeneral)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO SOLICITUDES_GENERAL (FK_SOLICITUD,TIPO_SOLICITUD,FECHA_REGISTRO,ESTADO) VALUES (?,?,?,?)";

            OleDbParameter NumeroDeSolicitud = new OleDbParameter("FK_SOLICITUD", DbType.Int64);
            OleDbParameter TipoDeSolicitud = new OleDbParameter("TIPO_SOLICITUD", DbType.Int64);
            OleDbParameter FechaDeRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);

            NumeroDeSolicitud.Value = LaNuevaSolicitudGeneral.NumeroDeSolicitud;
            TipoDeSolicitud.Value = LaNuevaSolicitudGeneral.TipoSolicitud;
            FechaDeRegistro.Value = LaNuevaSolicitudGeneral.FechaRegistro;
            Estado.Value = LaNuevaSolicitudGeneral.Estado;

            cmd.Parameters.Add(NumeroDeSolicitud);
            cmd.Parameters.Add(TipoDeSolicitud);
            cmd.Parameters.Add(FechaDeRegistro);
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
        public void CambiarEstado(Models.Solicitud LaSolicitud)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE SOLICITUDES_ATENCION SET ESTADO = ?  WHERE ID='" + LaSolicitud.Id + "'";

            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

            Estado.Value = LaSolicitud.Estado;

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
        public void CambiarEstadoYAgregarNumeroDeTiqueteInterno(Models.Solicitud_Preventa LaSolicitud)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE SOLICITUDES_PREVENTA SET NUMERO_TIQUETE=?,ESTADO = ?  WHERE ID='" + LaSolicitud.Id + "'";

            OleDbParameter NumeroDeTiquete = new OleDbParameter("NUMERO_TIQUETE", DbType.Int64);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);

            // NumeroDeTiquete.Value = LaSolicitud.NumeroDeTiquete;
            Estado.Value = LaSolicitud.Estado;

            cmd.Parameters.Add(NumeroDeTiquete);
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
        public void CambiarEstadoProcesoLaSolicitudGeneral(Models.SolicitudGeneral LaSolicitud)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            //cmd.CommandText = "UPDATE SOLICITUDES_GENERAL SET TIPO_SOLICITUD=?,ESTADO = ? WHERE FK_SOLICITUD='" + LaSolicitud.NumeroDeSolicitud + "'";
            cmd.CommandText = "UPDATE SOLICITUDES_GENERAL SET ESTADO = ? WHERE FK_SOLICITUD='" + LaSolicitud.NumeroDeSolicitud + "' AND  TIPO_SOLICITUD= " + LaSolicitud.TipoSolicitud;

            //OleDbParameter TipoSolicitud = new OleDbParameter("TIPO_SOLICITUD", DbType.Int64);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);

            //TipoSolicitud.Value = LaSolicitud.TipoSolicitud;
            Estado.Value = LaSolicitud.Estado;

            //cmd.Parameters.Add(TipoSolicitud);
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
        public List<ProyectoMesaDeServicioV2.Models.ServiciosPreventa> ObtenerTiposDeServicioPreventa()
        {
            List<ProyectoMesaDeServicioV2.Models.ServiciosPreventa> LaListaDeServicios = new List<ProyectoMesaDeServicioV2.Models.ServiciosPreventa>();

            try
            {
                String queryString = "SELECT ID" +
                                     ", TIPO_SERVICIO" +
                                     ", VALOR" +
                                     "  FROM TIPO_SERVICIOS_PREVENTA;";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.ServiciosPreventa TipoServicios = new ProyectoMesaDeServicioV2.Models.ServiciosPreventa();

                        TipoServicios.Id = int.Parse(reader[0].ToString());
                        TipoServicios.TipoServicio = reader[2].ToString().ToUpper();
                        TipoServicios.Valor = reader[3].ToString();

                        LaListaDeServicios.Add(TipoServicios);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeServicios;

        } //NO SE USA POR EL MOMENTO
        /////////////////////////////////////////////////////////////////////////////
        /////SOLICITUDES DE PREVENTA
        public bool AgregarSolicitudPreventas(Models.Solicitud_Preventa LaNuevaSolicitud)
        {
            bool Resultado = false;

            conexion.Open();

            OleDbCommand cmd = conexion.CreateCommand();
            try
            {
                cmd.CommandText = "{call REGISTRAR_SOLICITUD_PREVENTA(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)}";

                OleDbParameter Consecutivo = new OleDbParameter("CONSECUTIVO", DbType.Int64);
                OleDbParameter NumeroDeCaso = new OleDbParameter("PROYECTO", DbType.String);
                OleDbParameter NombreEmpresa = new OleDbParameter("EMPRESA", DbType.String);
                OleDbParameter NombreCliente = new OleDbParameter("NOMBRE_CLIENTE", DbType.String);
                OleDbParameter ApellidoDelCliente = new OleDbParameter("APELLIDOS_CLIENTE", DbType.String);
                OleDbParameter NumeroContrato = new OleDbParameter("NUMERO_CONTRATO", DbType.String);
                OleDbParameter CorreoElectronico = new OleDbParameter("CORREO_ELECTRONICO", DbType.String);
                OleDbParameter TelefonoDeEmpresa = new OleDbParameter("TELEFONO", DbType.String);
                OleDbParameter ExtensionDeEmpresa = new OleDbParameter("EXTENSION", DbType.String);
                OleDbParameter LugarDeAtencion = new OleDbParameter("LUGAR_ATENCION", DbType.String);
                OleDbParameter TituloDelTiquete = new OleDbParameter("TITULO", DbType.String);
                OleDbParameter Detalle = new OleDbParameter("DETALLE", DbType.String);
                OleDbParameter FechaDeRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
                OleDbParameter FechaConCliente = new OleDbParameter("FECHA_CLIENTE", DbType.DateTime);
                OleDbParameter FechaConEmpresa = new OleDbParameter("FECHA_CORPORATIVA", DbType.DateTime);
                OleDbParameter NumeroDeCompra = new OleDbParameter("NUMERO_COMPRA", DbType.String);
                OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);
                OleDbParameter Usuario = new OleDbParameter("ID_USUARIO", DbType.Int64);
                OleDbParameter NombreConsultor = new OleDbParameter("ID_CONSULTOR", DbType.Int64);
                OleDbParameter TipoDePeticion = new OleDbParameter("ID_PETICION", DbType.Int64);
                OleDbParameter TipoDePreventa = new OleDbParameter("ID_TIPO_PREVENTA", DbType.Int64);

                Consecutivo.Value = LaNuevaSolicitud.Consecutivo;
                NumeroDeCaso.Value = LaNuevaSolicitud.NumeroDeProyecto;
                NombreEmpresa.Value = LaNuevaSolicitud.NombreDeEmpresa;
                NombreCliente.Value = LaNuevaSolicitud.NombreDelCliente;
                ApellidoDelCliente.Value = LaNuevaSolicitud.ApellidoDelCliente;
                NumeroContrato.Value = LaNuevaSolicitud.NumeroDeContrato;
                CorreoElectronico.Value = LaNuevaSolicitud.CorreoElectronico;
                TelefonoDeEmpresa.Value = LaNuevaSolicitud.TelefonoEmpresa;
                ExtensionDeEmpresa.Value = LaNuevaSolicitud.ExtensionEmpresa;
                LugarDeAtencion.Value = LaNuevaSolicitud.LugarDeAtencion;
                TituloDelTiquete.Value = LaNuevaSolicitud.Titulo;
                Detalle.Value = LaNuevaSolicitud.Detalle;
                FechaDeRegistro.Value = LaNuevaSolicitud.FechaRegistro;
                FechaConCliente.Value = LaNuevaSolicitud.FechaPlaneadaCliente;
                FechaConEmpresa.Value = LaNuevaSolicitud.FechaPlaneadaEmpresa;

                NumeroDeCompra.Value = LaNuevaSolicitud.NumeroDeCompra;
                Estado.Value = LaNuevaSolicitud.Estado;
                Usuario.Value = LaNuevaSolicitud.IdUsuario;
                NombreConsultor.Value = LaNuevaSolicitud.IdConsultor;
                TipoDePeticion.Value = LaNuevaSolicitud.IdPeticion;
                TipoDePreventa.Value = LaNuevaSolicitud.IdPreventa;

                cmd.Parameters.Add(Consecutivo);
                cmd.Parameters.Add(NumeroDeCaso);
                cmd.Parameters.Add(NombreEmpresa);
                cmd.Parameters.Add(NombreCliente);
                cmd.Parameters.Add(ApellidoDelCliente);
                cmd.Parameters.Add(NumeroContrato);
                cmd.Parameters.Add(CorreoElectronico);
                cmd.Parameters.Add(TelefonoDeEmpresa);
                cmd.Parameters.Add(ExtensionDeEmpresa);
                cmd.Parameters.Add(LugarDeAtencion);
                cmd.Parameters.Add(TituloDelTiquete);
                cmd.Parameters.Add(Detalle);
                cmd.Parameters.Add(FechaDeRegistro);
                cmd.Parameters.Add(FechaConCliente);
                cmd.Parameters.Add(FechaConEmpresa);
                cmd.Parameters.Add(NumeroDeCompra);
                cmd.Parameters.Add(Estado);
                cmd.Parameters.Add(Usuario);
                cmd.Parameters.Add(NombreConsultor);
                cmd.Parameters.Add(TipoDePeticion);
                cmd.Parameters.Add(TipoDePreventa);

                cmd.ExecuteNonQuery();
                Resultado = true;
            }
            catch (Exception errorMens)
            {
                _ = errorMens.Message.ToString();
            }
            finally
            {
                cmd.Connection.Close();
            }

            return Resultado;
        }

        public void AgregarSolicitudHorasExtras(Models.Solicitud_Preventa LaNuevaSolicitud)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "{call REGISTRAR_SOLICITUD_HORAS(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)}";

            OleDbParameter IdTipoPeticion = new OleDbParameter("IdTipoPeticion", DbType.Int64);
            OleDbParameter IdTecnico = new OleDbParameter("IdTecnico", DbType.String);
            OleDbParameter JefeTecnico = new OleDbParameter("JefeTecnico", DbType.String);
            OleDbParameter Tiquete = new OleDbParameter("IdTiquete", DbType.String);
            OleDbParameter FechaDeRegistro = new OleDbParameter("HoraInicio", DbType.DateTime);
            OleDbParameter HoraInicio = new OleDbParameter("APELLIDOS_CLIENTE", DbType.Time);
            OleDbParameter HoraFin = new OleDbParameter("HoraFin", DbType.Time);
            OleDbParameter HoraSencillas = new OleDbParameter("HoraSencillas", DbType.String);
            OleDbParameter HoraDobles = new OleDbParameter("TELEFONO", DbType.String);
            OleDbParameter Tareas = new OleDbParameter("Tareas", DbType.String);


            IdTipoPeticion.Value = LaNuevaSolicitud.IdPeticion;
            IdTecnico.Value = LaNuevaSolicitud.IdUsuario;
            JefeTecnico.Value = LaNuevaSolicitud.JefeTecnico;
            Tiquete.Value = LaNuevaSolicitud.NumeroDeTiquete;
            FechaDeRegistro.Value = LaNuevaSolicitud.FechaRegistro;
            HoraInicio.Value = LaNuevaSolicitud.HoraInicio;
            HoraFin.Value = LaNuevaSolicitud.HoraFin;
            HoraSencillas.Value = LaNuevaSolicitud.HorasSencillas;
            HoraDobles.Value = LaNuevaSolicitud.HorasDobles;
            Tareas.Value = LaNuevaSolicitud.Tareas;


            cmd.Parameters.Add(IdTipoPeticion);
            cmd.Parameters.Add(IdTecnico);
            cmd.Parameters.Add(JefeTecnico);
            cmd.Parameters.Add(Tiquete);
            cmd.Parameters.Add(FechaDeRegistro);
            cmd.Parameters.Add(HoraInicio);
            cmd.Parameters.Add(HoraFin);
            cmd.Parameters.Add(HoraSencillas);
            cmd.Parameters.Add(HoraDobles);
            cmd.Parameters.Add(Tareas);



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
        public String AgregarTipoDeServicioDeSolicitud(List<Models.TipoDeServicioSolicitud> LaListaDeServicios)
        {
            String Retornar = "";
            foreach (var item in LaListaDeServicios)
            {
                conexion.Open();
                OleDbCommand cmd = conexion.CreateCommand();
                cmd.CommandText = "{call REGISTRAR_TIPO_SERVICIO_PREVENTA(?,?,?,?,?)}";

                OleDbParameter NumeroDeSolicitud = new OleDbParameter("NUMERO_SOLICITUD", DbType.Int64);
                OleDbParameter Nombre = new OleDbParameter("NOMBRE", DbType.String);
                OleDbParameter Valor = new OleDbParameter("VALOR", DbType.Int64);
                OleDbParameter FechaDeRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
                OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);

                NumeroDeSolicitud.Value = item.NumeroDeSolicitud;
                Nombre.Value = item.Nombre;
                Valor.Value = item.Valor;
                FechaDeRegistro.Value = item.FechaDeRegistro;
                Estado.Value = item.Estado;



                cmd.Parameters.Add(NumeroDeSolicitud);
                cmd.Parameters.Add(Nombre);
                cmd.Parameters.Add(Valor);
                cmd.Parameters.Add(FechaDeRegistro);
                cmd.Parameters.Add(Estado);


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
        public String AgregarTipoColaAsociadaALaSolicitud(List<Models.ColasAsociadasASolicitud> LaListaDeColas)
        {
            String Retornar = "";
            foreach (var item in LaListaDeColas)
            {
                conexion.Open();
                OleDbCommand cmd = conexion.CreateCommand();
                cmd.CommandText = "{call REGISTRAR_COLAS_ASOCIADAS_PREVENTA(?,?,?,?,?)}";

                OleDbParameter NumeroDeSolicitud = new OleDbParameter("NUMERO_SOLICITUD", DbType.Int64);
                OleDbParameter IdCola = new OleDbParameter("ID_TECNOLOGIA", DbType.Int64);
                OleDbParameter FechaDeRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
                OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);
                OleDbParameter Nombre = new OleDbParameter("NOMBRE", DbType.String);

                NumeroDeSolicitud.Value = item.NumeroDeSolicitud;
                IdCola.Value = item.IdTecnologia;
                FechaDeRegistro.Value = item.FechaDeRegistro;
                Estado.Value = item.Estado;
                Nombre.Value = item.Nombre;

                cmd.Parameters.Add(NumeroDeSolicitud);
                cmd.Parameters.Add(IdCola);
                cmd.Parameters.Add(FechaDeRegistro);
                cmd.Parameters.Add(Estado);
                cmd.Parameters.Add(Nombre);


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
        public List<Models.Solicitud_Preventa> ObtenerSolicitudesRegistradasPorConsultor(int IdUsuario, int Estado)
        {
            List<Models.Solicitud_Preventa> LaListaDeSolicitudes = new List<Models.Solicitud_Preventa>();

            try
            {
                String queryString = "SELECT SOLICITUDES_PREVENTA.ID,NUMERO_SOLICITUD,NUMERO_PROYECTO ,NOMBRE_EMPRESA,NOMBRE_CLIENTE " +
                ", APELLIDOS_CLIENTE, NUMERO_CONTRATO, SOLICITUDES_PREVENTA.CORREO_ELECTRONICO,TELEFONO_EMPRESA " +
                 ",EXTENSION_EMPRESA,LUGAR_DE_ATENCION,TITULO,DETALLE,SOLICITUDES_PREVENTA.FECHA_REGISTRO " +
                  ",FECHA_PLANEADA_CLIENTE,FECHA_PLANEADA_CORPORATIVA,NUMERO_COMPRA,SOLICITUDES_PREVENTA.ESTADO " +
                ",USUARIOS.NOMBRE,USUARIOS.APELLIDOS,ID_CONSULTOR,ID_TIPO_PETICION,ID_TIPO_PREVENTA " +
             "FROM SOLICITUDES_PREVENTA inner join USUARIOS ON SOLICITUDES_PREVENTA.ID_CONSULTOR = USUARIOS.ID " +
             "WHERE (SOLICITUDES_PREVENTA.ID_CONSULTOR = '" + IdUsuario + "' OR SOLICITUDES_PREVENTA.ID_USUARIO = '" + IdUsuario + "') AND SOLICITUDES_PREVENTA.ESTADO = '" + Estado + "' " +
             "ORDER BY NUMERO_SOLICITUD DESC";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);
                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Solicitud_Preventa LaSolicitudBuscada = new Models.Solicitud_Preventa();
                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.Consecutivo = int.Parse(reader[1].ToString().ToUpper());
                        LaSolicitudBuscada.NumeroDeProyecto = reader[2].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDeEmpresa = reader[3].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitudBuscada.ApellidoDelCliente = reader[5].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeContrato = reader[6].ToString();
                        LaSolicitudBuscada.CorreoElectronico = reader[7].ToString().ToUpper();
                        LaSolicitudBuscada.TelefonoEmpresa = reader[8].ToString();
                        LaSolicitudBuscada.ExtensionEmpresa = reader[9].ToString();
                        LaSolicitudBuscada.LugarDeAtencion = reader[10].ToString().ToUpper();
                        LaSolicitudBuscada.Titulo = reader[11].ToString().ToUpper();
                        LaSolicitudBuscada.Detalle = reader[12].ToString().ToUpper();
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[13].ToString());
                        LaSolicitudBuscada.FechaPlaneadaCliente = DateTime.Parse(reader[14].ToString());
                        LaSolicitudBuscada.FechaPlaneadaEmpresa = DateTime.Parse(reader[15].ToString());
                        LaSolicitudBuscada.NumeroDeCompra = reader[16].ToString().ToUpper();
                        LaSolicitudBuscada.Estado = int.Parse(reader[17].ToString());
                        LaSolicitudBuscada.NombreConsultor = reader[18].ToString().ToUpper()
                        + " " + reader[19].ToString().ToUpper();
                        LaSolicitudBuscada.IdPeticion = int.Parse(reader[21].ToString().ToUpper());
                        LaSolicitudBuscada.IdPreventa = int.Parse(reader[22].ToString().ToUpper());
                        LaListaDeSolicitudes.Add(LaSolicitudBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeSolicitudes;

        }
        public List<Models.Solicitud_Preventa> ObtenerSolicitudesRegistradas()
        {
            List<Models.Solicitud_Preventa> LaListaDeSolicitudes = new List<Models.Solicitud_Preventa>();

            try
            {
                String queryString = "SELECT SOLICITUDES_PREVENTA.ID,NUMERO_SOLICITUD,NUMERO_PROYECTO,NOMBRE_EMPRESA,NOMBRE_CLIENTE,APELLIDOS_CLIENTE " +
      ", NUMERO_CONTRATO, SOLICITUDES_PREVENTA.CORREO_ELECTRONICO,TELEFONO_EMPRESA,EXTENSION_EMPRESA,LUGAR_DE_ATENCION " +
      ",TITULO,DETALLE,SOLICITUDES_PREVENTA.FECHA_REGISTRO,FECHA_PLANEADA_CLIENTE,FECHA_PLANEADA_CORPORATIVA " +
      ",NUMERO_COMPRA,SOLICITUDES_PREVENTA.ESTADO ,USUARIOS.NOMBRE,USUARIOS.APELLIDOS,ID_CONSULTOR " +
      ",(SELECT NOMBRE FROM ESTADOS WHERE VALOR=ID_TIPO_PETICION AND OBJETO='TipoSolicitud') AS ID_TIPO_PETICION,ID_TIPO_PREVENTA " +
        "FROM SOLICITUDES_PREVENTA inner join USUARIOS ON SOLICITUDES_PREVENTA.ID_CONSULTOR = USUARIOS.ID " +
        "WHERE SOLICITUDES_PREVENTA.ESTADO = 1 ORDER BY NUMERO_SOLICITUD DESC";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Solicitud_Preventa LaSolicitudBuscada = new Models.Solicitud_Preventa();
                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.Consecutivo = int.Parse(reader[1].ToString().ToUpper());
                        LaSolicitudBuscada.NumeroDeProyecto = reader[2].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDeEmpresa = reader[3].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitudBuscada.ApellidoDelCliente = reader[5].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeContrato = reader[6].ToString();
                        LaSolicitudBuscada.CorreoElectronico = reader[7].ToString().ToUpper();
                        LaSolicitudBuscada.TelefonoEmpresa = reader[8].ToString();
                        LaSolicitudBuscada.ExtensionEmpresa = reader[9].ToString();
                        LaSolicitudBuscada.LugarDeAtencion = reader[10].ToString().ToUpper();
                        LaSolicitudBuscada.Titulo = reader[11].ToString().ToUpper();
                        LaSolicitudBuscada.Detalle = reader[12].ToString().ToUpper();
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[13].ToString());
                        LaSolicitudBuscada.FechaPlaneadaCliente = DateTime.Parse(reader[14].ToString());
                        LaSolicitudBuscada.FechaPlaneadaEmpresa = DateTime.Parse(reader[15].ToString());
                        LaSolicitudBuscada.NumeroDeCompra = reader[16].ToString().ToUpper();
                        LaSolicitudBuscada.Estado = int.Parse(reader[17].ToString());
                        LaSolicitudBuscada.NombreConsultor = reader[18].ToString().ToUpper()
                        + " " + reader[19].ToString().ToUpper();
                        //LaSolicitudBuscada.IdPeticion = int.Parse(reader[21].ToString().ToUpper());
                        LaSolicitudBuscada.TipoSolicitud = reader[21].ToString().ToUpper();
                        LaSolicitudBuscada.IdPreventa = int.Parse(reader[22].ToString().ToUpper());
                        LaListaDeSolicitudes.Add(LaSolicitudBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeSolicitudes;

        }
        public List<Models.Solicitud_Preventa> ObtenerSolicitudesEnProceso()
        {
            List<Models.Solicitud_Preventa> LaListaDeSolicitudes = new List<Models.Solicitud_Preventa>();

            try
            {
                String queryString = " SELECT SP.ID, SP.NUMERO_SOLICITUD,SP.NUMERO_PROYECTO,SP.NOMBRE_EMPRESA,SP.NOMBRE_CLIENTE, " +
                                     "SP.APELLIDOS_CLIENTE , SP.NUMERO_CONTRATO, SP.CORREO_ELECTRONICO,SP.TELEFONO_EMPRESA, " +
                                     "SP.EXTENSION_EMPRESA,SP.LUGAR_DE_ATENCION ,SP.TITULO,SP.DETALLE,SP.FECHA_REGISTRO,SP.FECHA_PLANEADA_CLIENTE , " +
                                     "SP.FECHA_PLANEADA_CORPORATIVA,SP.NUMERO_COMPRA, SP.ESTADO, U.NOMBRE,U.APELLIDOS, ID_TIPO_PETICION,ID_TIPO_PREVENTA, " +
                                     "SG.FK_NUMERO_TIQUETE, E.NOMBRE FROM SOLICITUDES_PREVENTA SP JOIN USUARIOS U ON SP.ID_CONSULTOR = U.ID " +
                                     "JOIN SOLICITUDES_GENERAL SG ON SG.FK_SOLICITUD = SP.NUMERO_SOLICITUD AND SG.TIPO_SOLICITUD = 5 " +
                                     "JOIN TIQUETE T ON SG.FK_NUMERO_TIQUETE = T.ID JOIN ESTADOS E ON T.ESTADO = E.VALOR AND E.OBJETO = 'Tiquete' " +
                                     "WHERE SP.ESTADO = 2 ORDER BY NUMERO_SOLICITUD DESC";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Solicitud_Preventa LaSolicitudBuscada = new Models.Solicitud_Preventa();
                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.Consecutivo = int.Parse(reader[1].ToString().ToUpper());
                        LaSolicitudBuscada.NumeroDeProyecto = reader[2].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDeEmpresa = reader[3].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitudBuscada.ApellidoDelCliente = reader[5].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeContrato = reader[6].ToString();
                        LaSolicitudBuscada.CorreoElectronico = reader[7].ToString().ToUpper();
                        LaSolicitudBuscada.TelefonoEmpresa = reader[8].ToString();
                        LaSolicitudBuscada.ExtensionEmpresa = reader[9].ToString();
                        LaSolicitudBuscada.LugarDeAtencion = reader[10].ToString().ToUpper();
                        LaSolicitudBuscada.Titulo = reader[11].ToString().ToUpper();
                        LaSolicitudBuscada.Detalle = reader[12].ToString().ToUpper();
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[13].ToString());
                        LaSolicitudBuscada.FechaPlaneadaCliente = DateTime.Parse(reader[14].ToString());
                        LaSolicitudBuscada.FechaPlaneadaEmpresa = DateTime.Parse(reader[15].ToString());
                        LaSolicitudBuscada.NumeroDeCompra = reader[16].ToString().ToUpper();
                        LaSolicitudBuscada.Estado = int.Parse(reader[17].ToString());
                        LaSolicitudBuscada.NombreConsultor = reader[18].ToString().ToUpper()
                        + " " + reader[19].ToString().ToUpper();
                        LaSolicitudBuscada.IdPeticion = int.Parse(reader[20].ToString().ToUpper());
                        LaSolicitudBuscada.IdPreventa = int.Parse(reader[21].ToString().ToUpper());
                        LaSolicitudBuscada.NumeroDeTiquete = int.Parse(reader[22].ToString().ToUpper());
                        LaSolicitudBuscada.Estado_Tiquete = reader[23].ToString().ToUpper();
                        LaListaDeSolicitudes.Add(LaSolicitudBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeSolicitudes;

        }
        public List<Models.Solicitud_Preventa> ObtenerSolicitudesEnProceso(int IdUsuario)
        {
            List<Models.Solicitud_Preventa> LaListaDeSolicitudes = new List<Models.Solicitud_Preventa>();

            try
            {
                String queryString = "SELECT SOLICITUDES_PREVENTA.ID ,NUMERO_SOLICITUD,NUMERO_PROYECTO,NOMBRE_EMPRESA,NOMBRE_CLIENTE,APELLIDOS_CLIENTE " +
      ", NUMERO_CONTRATO, SOLICITUDES_PREVENTA.CORREO_ELECTRONICO,TELEFONO_EMPRESA,EXTENSION_EMPRESA,LUGAR_DE_ATENCION " +
      ",TITULO,DETALLE,SOLICITUDES_PREVENTA.FECHA_REGISTRO,FECHA_PLANEADA_CLIENTE " +
      ",FECHA_PLANEADA_CORPORATIVA,NUMERO_COMPRA,SOLICITUDES_PREVENTA.ESTADO,USUARIOS.NOMBRE,USUARIOS.APELLIDOS " +
      ",ID_TIPO_PETICION,ID_TIPO_PREVENTA,ISNULL(SOLICITUDES_GENERAL.FK_NUMERO_TIQUETE,0) AS FK_NUMERO_TIQUETE " +
      "FROM SOLICITUDES_PREVENTA inner join USUARIOS ON SOLICITUDES_PREVENTA.ID_CONSULTOR = USUARIOS.ID " +
      "inner join SOLICITUDES_GENERAL ON SOLICITUDES_GENERAL.FK_SOLICITUD = SOLICITUDES_PREVENTA.NUMERO_SOLICITUD " +
      "WHERE SOLICITUDES_PREVENTA.ESTADO = 2 AND (SOLICITUDES_PREVENTA.ID_CONSULTOR = '" + IdUsuario + "' OR SOLICITUDES_PREVENTA.ID_USUARIO = '" + IdUsuario + "') ORDER BY NUMERO_SOLICITUD DESC";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Solicitud_Preventa LaSolicitudBuscada = new Models.Solicitud_Preventa();
                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.Consecutivo = int.Parse(reader[1].ToString().ToUpper());
                        LaSolicitudBuscada.NumeroDeProyecto = reader[2].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDeEmpresa = reader[3].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitudBuscada.ApellidoDelCliente = reader[5].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeContrato = reader[6].ToString();
                        LaSolicitudBuscada.CorreoElectronico = reader[7].ToString().ToUpper();
                        LaSolicitudBuscada.TelefonoEmpresa = reader[8].ToString();
                        LaSolicitudBuscada.ExtensionEmpresa = reader[9].ToString();
                        LaSolicitudBuscada.LugarDeAtencion = reader[10].ToString().ToUpper();
                        LaSolicitudBuscada.Titulo = reader[11].ToString().ToUpper();
                        LaSolicitudBuscada.Detalle = reader[12].ToString().ToUpper();
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[13].ToString());
                        LaSolicitudBuscada.FechaPlaneadaCliente = DateTime.Parse(reader[14].ToString());
                        LaSolicitudBuscada.FechaPlaneadaEmpresa = DateTime.Parse(reader[15].ToString());
                        LaSolicitudBuscada.NumeroDeCompra = reader[16].ToString().ToUpper();
                        LaSolicitudBuscada.Estado = int.Parse(reader[17].ToString());
                        LaSolicitudBuscada.NombreConsultor = reader[18].ToString().ToUpper()
                        + " " + reader[19].ToString().ToUpper();
                        LaSolicitudBuscada.IdPeticion = int.Parse(reader[20].ToString().ToUpper());
                        LaSolicitudBuscada.IdPreventa = int.Parse(reader[21].ToString().ToUpper());
                        LaSolicitudBuscada.NumeroDeTiquete = int.Parse(reader[22].ToString().ToUpper());
                        LaListaDeSolicitudes.Add(LaSolicitudBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeSolicitudes;

        }
        public List<Models.Solicitud_Preventa> ObtenerTodasSolicitudesTerminadas(String FechaInicio, String FechaFinal)
        {
            List<Models.Solicitud_Preventa> LaListaDeSolicitudes = new List<Models.Solicitud_Preventa>();

            try
            {
                String queryString = "SELECT SOLICITUDES_PREVENTA.ID ,NUMERO_SOLICITUD,NUMERO_PROYECTO,NOMBRE_EMPRESA,NOMBRE_CLIENTE,APELLIDOS_CLIENTE " +
      ", NUMERO_CONTRATO, SOLICITUDES_PREVENTA.CORREO_ELECTRONICO,TELEFONO_EMPRESA,EXTENSION_EMPRESA,LUGAR_DE_ATENCION " +
      ",TITULO,DETALLE,SOLICITUDES_PREVENTA.FECHA_REGISTRO,FECHA_PLANEADA_CLIENTE " +
      ",FECHA_PLANEADA_CORPORATIVA,NUMERO_COMPRA,SOLICITUDES_PREVENTA.ESTADO,USUARIOS.NOMBRE,USUARIOS.APELLIDOS " +
      ",ID_TIPO_PETICION,ID_TIPO_PREVENTA,SOLICITUDES_GENERAL.FK_NUMERO_TIQUETE " +
      "FROM SOLICITUDES_PREVENTA inner join USUARIOS ON SOLICITUDES_PREVENTA.ID_CONSULTOR = USUARIOS.ID " +
      "inner join SOLICITUDES_GENERAL ON SOLICITUDES_GENERAL.FK_SOLICITUD = SOLICITUDES_PREVENTA.NUMERO_SOLICITUD " +
      "WHERE SOLICITUDES_PREVENTA.ESTADO = 3 " +
      " AND SOLICITUDES_PREVENTA.FECHA_REGISTRO >= '" + FechaInicio + "' and SOLICITUDES_PREVENTA.FECHA_REGISTRO < dateadd(day, 1, '" + FechaFinal + "')" +
      "ORDER BY NUMERO_SOLICITUD DESC";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Solicitud_Preventa LaSolicitudBuscada = new Models.Solicitud_Preventa();
                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.Consecutivo = int.Parse(reader[1].ToString().ToUpper());
                        LaSolicitudBuscada.NumeroDeProyecto = reader[2].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDeEmpresa = reader[3].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitudBuscada.ApellidoDelCliente = reader[5].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeContrato = reader[6].ToString();
                        LaSolicitudBuscada.CorreoElectronico = reader[7].ToString().ToUpper();
                        LaSolicitudBuscada.TelefonoEmpresa = reader[8].ToString();
                        LaSolicitudBuscada.ExtensionEmpresa = reader[9].ToString();
                        LaSolicitudBuscada.LugarDeAtencion = reader[10].ToString().ToUpper();
                        LaSolicitudBuscada.Titulo = reader[11].ToString().ToUpper();
                        LaSolicitudBuscada.Detalle = reader[12].ToString().ToUpper();
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[13].ToString());
                        LaSolicitudBuscada.FechaPlaneadaCliente = DateTime.Parse(reader[14].ToString());
                        LaSolicitudBuscada.FechaPlaneadaEmpresa = DateTime.Parse(reader[15].ToString());
                        LaSolicitudBuscada.NumeroDeCompra = reader[16].ToString().ToUpper();
                        LaSolicitudBuscada.Estado = int.Parse(reader[17].ToString());
                        LaSolicitudBuscada.NombreConsultor = reader[18].ToString().ToUpper()
                        + " " + reader[19].ToString().ToUpper();
                        LaSolicitudBuscada.IdPeticion = int.Parse(reader[20].ToString().ToUpper());
                        LaSolicitudBuscada.IdPreventa = int.Parse(reader[21].ToString().ToUpper());
                        LaSolicitudBuscada.NumeroDeTiquete = int.Parse(reader[22].ToString().ToUpper());
                        LaListaDeSolicitudes.Add(LaSolicitudBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeSolicitudes;
        }
        public List<Models.Solicitud_Preventa> ObtenerTodasSolicitudesTerminadasPorConsultor(int IdUsuario, String FechaInicio, String FechaFinal)
        {
            List<Models.Solicitud_Preventa> LaListaDeSolicitudes = new List<Models.Solicitud_Preventa>();

            try
            {
                String queryString = "SELECT SOLICITUDES_PREVENTA.ID ,NUMERO_SOLICITUD,NUMERO_PROYECTO,NOMBRE_EMPRESA,NOMBRE_CLIENTE,APELLIDOS_CLIENTE " +
      ", NUMERO_CONTRATO, SOLICITUDES_PREVENTA.CORREO_ELECTRONICO,TELEFONO_EMPRESA,EXTENSION_EMPRESA,LUGAR_DE_ATENCION " +
      ",TITULO,DETALLE,SOLICITUDES_PREVENTA.FECHA_REGISTRO,FECHA_PLANEADA_CLIENTE " +
      ",FECHA_PLANEADA_CORPORATIVA,NUMERO_COMPRA,SOLICITUDES_PREVENTA.ESTADO,USUARIOS.NOMBRE,USUARIOS.APELLIDOS " +
      ",ID_TIPO_PETICION,ID_TIPO_PREVENTA,SOLICITUDES_GENERAL.FK_NUMERO_TIQUETE " +
      "FROM SOLICITUDES_PREVENTA inner join USUARIOS ON SOLICITUDES_PREVENTA.ID_CONSULTOR = USUARIOS.ID " +
      "inner join SOLICITUDES_GENERAL ON SOLICITUDES_GENERAL.FK_SOLICITUD = SOLICITUDES_PREVENTA.NUMERO_SOLICITUD " +
      "WHERE SOLICITUDES_PREVENTA.ESTADO = 3 AND (SOLICITUDES_PREVENTA.ID_CONSULTOR = '" + IdUsuario + "' OR SOLICITUDES_PREVENTA.ID_USUARIO = '" + IdUsuario + "') " +
      " AND SOLICITUDES_PREVENTA.FECHA_REGISTRO >= '" + FechaInicio + "' and SOLICITUDES_PREVENTA.FECHA_REGISTRO < dateadd(day, 1, '" + FechaFinal + "')" +
      "ORDER BY NUMERO_SOLICITUD DESC";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Solicitud_Preventa LaSolicitudBuscada = new Models.Solicitud_Preventa();
                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.Consecutivo = int.Parse(reader[1].ToString().ToUpper());
                        LaSolicitudBuscada.NumeroDeProyecto = reader[2].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDeEmpresa = reader[3].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitudBuscada.ApellidoDelCliente = reader[5].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeContrato = reader[6].ToString();
                        LaSolicitudBuscada.CorreoElectronico = reader[7].ToString().ToUpper();
                        LaSolicitudBuscada.TelefonoEmpresa = reader[8].ToString();
                        LaSolicitudBuscada.ExtensionEmpresa = reader[9].ToString();
                        LaSolicitudBuscada.LugarDeAtencion = reader[10].ToString().ToUpper();
                        LaSolicitudBuscada.Titulo = reader[11].ToString().ToUpper();
                        LaSolicitudBuscada.Detalle = reader[12].ToString().ToUpper();
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[13].ToString());
                        LaSolicitudBuscada.FechaPlaneadaCliente = DateTime.Parse(reader[14].ToString());
                        LaSolicitudBuscada.FechaPlaneadaEmpresa = DateTime.Parse(reader[15].ToString());
                        LaSolicitudBuscada.NumeroDeCompra = reader[16].ToString().ToUpper();
                        LaSolicitudBuscada.Estado = int.Parse(reader[17].ToString());
                        LaSolicitudBuscada.NombreConsultor = reader[18].ToString().ToUpper()
                        + " " + reader[19].ToString().ToUpper();
                        LaSolicitudBuscada.IdPeticion = int.Parse(reader[20].ToString().ToUpper());
                        LaSolicitudBuscada.IdPreventa = int.Parse(reader[21].ToString().ToUpper());
                        LaSolicitudBuscada.NumeroDeTiquete = int.Parse(reader[22].ToString().ToUpper());
                        LaListaDeSolicitudes.Add(LaSolicitudBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeSolicitudes;
        }
        public Models.Solicitud_Preventa ObtenerSolicitudPreventa(int Id)
        {
            Models.Solicitud_Preventa LaSolicitudBuscada = new Models.Solicitud_Preventa();

            try
            {
                String queryString = "SELECT SOLICITUDES_PREVENTA.ID,NUMERO_SOLICITUD,NUMERO_PROYECTO,NOMBRE_EMPRESA,NOMBRE_CLIENTE " +
      ", APELLIDOS_CLIENTE, NUMERO_CONTRATO, SOLICITUDES_PREVENTA.CORREO_ELECTRONICO,TELEFONO_EMPRESA " +
      ",EXTENSION_EMPRESA,LUGAR_DE_ATENCION,TITULO,DETALLE,SOLICITUDES_PREVENTA.FECHA_REGISTRO " +
      ",FECHA_PLANEADA_CLIENTE,FECHA_PLANEADA_CORPORATIVA,NUMERO_COMPRA,SOLICITUDES_PREVENTA.ESTADO " +
      ",USUARIOS.NOMBRE,USUARIOS.APELLIDOS,ID_CONSULTOR,ID_TIPO_PETICION,ID_TIPO_PREVENTA " +
      "FROM SOLICITUDES_PREVENTA JOIN USUARIOS ON SOLICITUDES_PREVENTA.ID_CONSULTOR = USUARIOS.ID " +
     " WHERE SOLICITUDES_PREVENTA.NUMERO_SOLICITUD = '" + Id + "'";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                var IdSolicitud = new OleDbParameter("@ID", OleDbType.Integer) { Value = Id };

                ConexionABaseDeDatos.Parameters.Add(IdSolicitud);


                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.Consecutivo = int.Parse(reader[1].ToString().ToUpper());
                        LaSolicitudBuscada.NumeroDeProyecto = reader[2].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDeEmpresa = reader[3].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitudBuscada.ApellidoDelCliente = reader[5].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeContrato = reader[6].ToString();
                        LaSolicitudBuscada.CorreoElectronico = reader[7].ToString().ToUpper();
                        LaSolicitudBuscada.TelefonoEmpresa = reader[8].ToString();
                        LaSolicitudBuscada.ExtensionEmpresa = reader[9].ToString();
                        LaSolicitudBuscada.LugarDeAtencion = reader[10].ToString().ToUpper();
                        LaSolicitudBuscada.Titulo = reader[11].ToString().ToUpper();
                        LaSolicitudBuscada.Detalle = reader[12].ToString().ToUpper();
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[13].ToString());
                        LaSolicitudBuscada.FechaPlaneadaCliente = DateTime.Parse(reader[14].ToString());
                        LaSolicitudBuscada.FechaPlaneadaEmpresa = DateTime.Parse(reader[15].ToString());
                        LaSolicitudBuscada.NumeroDeCompra = reader[16].ToString().ToUpper();
                        LaSolicitudBuscada.Estado = int.Parse(reader[17].ToString());
                        LaSolicitudBuscada.NombreConsultor = reader[18].ToString().ToUpper()
                        + " " + reader[19].ToString().ToUpper();
                        LaSolicitudBuscada.IdPeticion = int.Parse(reader[21].ToString().ToUpper());
                        LaSolicitudBuscada.IdPreventa = int.Parse(reader[22].ToString().ToUpper());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaSolicitudBuscada;
        }
        public List<Models.ColasAsociadasASolicitud> ObtenerColaPorSolicitud(int NumeroSolicitud)
        {
            List<Models.ColasAsociadasASolicitud> LaListaDeColas = new List<Models.ColasAsociadasASolicitud>();

            try
            {
                String queryString = "SELECT SERVICIO.NOMBRE FROM COLAS_ASOCIADAS_PREVENTA" +
                     " INNER JOIN SERVICIO ON SERVICIO.ID = COLAS_ASOCIADAS_PREVENTA.ID_TECNOLOGIA" +
                      " WHERE NUMERO_SOLICITUD = " + NumeroSolicitud + ";";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.ColasAsociadasASolicitud LaColaAsociada = new Models.ColasAsociadasASolicitud();
                        LaColaAsociada.Nombre = reader[0].ToString();
                        LaListaDeColas.Add(LaColaAsociada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeColas;

        }
        public List<Models.TipoDeServicioSolicitud> ObtenerServicioPorSolicitud(int NumeroSolicitud)
        {
            List<Models.TipoDeServicioSolicitud> LaListaDeColas = new List<Models.TipoDeServicioSolicitud>();

            try
            {
                //String queryString = "SELECT NUMERO_SOLICITUD,ID_TECNOLOGIA,FECHA_REGISTRO,ESTADO,NOMBRE FROM COLAS_ASOCIADAS_PREVENTA " +
                //                        "WHERE NUMERO_SOLICITUD = '"+NumeroSolicitud+"'";

                String queryString = "SELECT T.NUMERO_SOLICITUD,T.VALOR, T.FECHA_REGISTRO, T.ESTADO, S.NOMBRE FROM TIPO_SERVICIO_PREVENTA T " +
                                     "JOIN TIPO_SERVICIO_SOLICITUDES S ON T.VALOR = S.ID WHERE T.NUMERO_SOLICITUD = " + NumeroSolicitud;

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                //var Solicitud = new OleDbParameter("@NUMERO_SOLICITUD", OleDbType.Integer) { Value = NumeroSolicitud };

                //ConexionABaseDeDatos.Parameters.Add(Solicitud);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.TipoDeServicioSolicitud LaColaAsociada = new Models.TipoDeServicioSolicitud();
                        LaColaAsociada.NumeroDeSolicitud = int.Parse(reader[0].ToString());
                        LaColaAsociada.Valor = int.Parse(reader[1].ToString());
                        LaColaAsociada.FechaDeRegistro = DateTime.Parse(reader[2].ToString());
                        LaColaAsociada.Estado = int.Parse(reader[3].ToString());
                        LaColaAsociada.Nombre = reader[4].ToString();
                        //if (LaColaAsociada.Valor == 1)
                        //{
                        //    LaColaAsociada.Nombre = "ESTUDIO DE MERCADO";
                        //}
                        //if (LaColaAsociada.Valor == 2)
                        //{
                        //    LaColaAsociada.Nombre = "VISITA A SITIO";
                        //}
                        //if (LaColaAsociada.Valor == 3)
                        //{
                        //    LaColaAsociada.Nombre = "MUESTRA";
                        //}
                        //if (LaColaAsociada.Valor == 4)
                        //{
                        //    LaColaAsociada.Nombre = "CONFIGURACIÓN";
                        //}
                        //if (LaColaAsociada.Valor == 5)
                        //{
                        //    LaColaAsociada.Nombre = "REUNIÓN CON CLIENTE";
                        //}
                        //if (LaColaAsociada.Valor == 6)
                        //{
                        //    LaColaAsociada.Nombre = "CONTACTO CON CLIENTE";
                        //}
                        //if (LaColaAsociada.Valor == 7)
                        //{
                        //    LaColaAsociada.Nombre = "APOYO LICITACIONES";
                        //}
                        //if (LaColaAsociada.Valor == 8)
                        //{
                        //    LaColaAsociada.Nombre = "CONFIGURACIÓN (DISEÑO/PRESUPUESTO)";
                        //}
                        //if (LaColaAsociada.Valor == 9)
                        //{
                        //    LaColaAsociada.Nombre = "INSTALACIÓN DEMO";
                        //}
                        //if (LaColaAsociada.Valor == 10)
                        //{
                        //    LaColaAsociada.Nombre = "CÓMPUTO E IMPRESIÓN";
                        //}
                        LaListaDeColas.Add(LaColaAsociada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeColas;

        }
        public void CambiarEstadoSolicitudComercial(Models.Solicitud_Preventa LaSolicitud)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE SOLICITUDES_PREVENTA SET ESTADO = ?  WHERE NUMERO_SOLICITUD ='" + LaSolicitud.Id + "'";

            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);
            Estado.Value = LaSolicitud.Estado;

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
        public void AgregarNumeroDeTiqueteSolicitudDeComercial(Models.Solicitud_Preventa LaSolicitud)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE SOLICITUDES_GENERAL SET FK_NUMERO_TIQUETE=? WHERE FK_SOLICITUD='" + LaSolicitud.Id + "'";

            OleDbParameter NumeroDeTiquete = new OleDbParameter("NUMERO_TIQUETE", DbType.Int64);

            NumeroDeTiquete.Value = LaSolicitud.NumeroDeTiquete;

            cmd.Parameters.Add(NumeroDeTiquete);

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
        public String ActualizarEstado(int NumeroDeTiquete, int EstadoNuevo)
        {
            String Retornar = "";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "{call ACTUALIZAR_ESTADO_SOLICITUD_PREVENTA(?,?)}";

            OleDbParameter NumeroDetiquete = new OleDbParameter("NUMERO_TIQUETE", DbType.Int64);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);

            NumeroDetiquete.Value = NumeroDeTiquete;
            Estado.Value = EstadoNuevo;

            cmd.Parameters.Add(NumeroDetiquete);
            cmd.Parameters.Add(Estado);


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
        public int ObtenerusuarioDeLaSolicitud(int NumeroDeSolicitud)
        {
            int IdUsuario = 0;

            try
            {
                String queryString = "SELECT ID_USUARIO FROM SOLICITUDES_PREVENTA " +
                                     "WHERE NUMERO_SOLICITUD = '" + NumeroDeSolicitud + "'";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        IdUsuario = int.Parse(reader[0].ToString());
                    }
                }

                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return IdUsuario;

        }
        public int ObtenerIdUsuarioSolicitudPorTiquete(int NumeroDeTiquete)
        {
            int IdUsuario = 0;

            try
            {
                String queryString = "select ID_USUARIO from SOLICITUDES_GENERAL " +
                 " INNER JOIN SOLICITUDES_PREVENTA ON SOLICITUDES_GENERAL.FK_SOLICITUD = SOLICITUDES_PREVENTA.NUMERO_SOLICITUD " +
                   " WHERE SOLICITUDES_GENERAL.FK_NUMERO_TIQUETE = '" + NumeroDeTiquete + "'";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        IdUsuario = int.Parse(reader[0].ToString());
                    }
                }

                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return IdUsuario;
        }

        public List<Models.SolicitudGeneral> ObtenerTodosLasSolicitudesClientes()
        {
            List<Models.SolicitudGeneral> LaListaDeSolicitudes = new List<Models.SolicitudGeneral>();

            try
            {
                String queryString = "SELECT SG.ID, SG.FK_SOLICITUD, SG.TIPO_SOLICITUD, SC.TITULO, SC.NOMBRE_CLIENTE, SC.APELLIDOS_CLIENTE, " +
                    "SG.FECHA_REGISTRO FROM SOLICITUDES_GENERAL SG JOIN SOLICITUDES_CLIENTES SC ON SG.FK_SOLICITUD = SC.ID " +
                    "AND SG.TIPO_SOLICITUD = 6 WHERE SG.ESTADO = 1 ORDER BY SG.FK_SOLICITUD DESC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.SolicitudGeneral LaSolicitudBuscada = new Models.SolicitudGeneral();

                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.NumeroDeSolicitud = int.Parse(reader[1].ToString());
                        LaSolicitudBuscada.TipoSolicitud = int.Parse(reader[2].ToString());
                        LaSolicitudBuscada.Titulo = reader[3].ToString();
                        LaSolicitudBuscada.Solicitante = reader[4].ToString() + " " + reader[5].ToString();
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[6].ToString());
                        LaListaDeSolicitudes.Add(LaSolicitudBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeSolicitudes;

        }

        public Models.Solicitud_Cliente Obtener_Solicitud_Externa(int id, int numeroSolicitud, int tipoSolicitud)
        {
            Models.Solicitud_Cliente ElTiqueteBuscado = new Models.Solicitud_Cliente();
            String dbName = conexionSICOI.Database;
            try
            {
                String queryString = "SELECT sa.ID, sa.NOMBRE_EMPRESA,sa.NOMBRE_CLIENTE, sa.APELLIDOS_CLIENTE, sa.NUMERO_CONTRATO" +
                        ", sa.CORREO_ELECTRONICO, sa.TELEFONO_EMPRESA, sa.EXTENSION_EMPRESA, sa.LUGAR_DE_ATENCION" +
                        ", sa.TITULO, DETALLE,sa.MARCA,sa.MODELO,sa.SERIE,sa.ACTIVO," +
                        " (SELECT FAMILIA FROM " + dbName + ".dbo.VINVENTARIO WHERE ACTIVO=sa.ACTIVO COLLATE SQL_Latin1_General_CP1_CI_AS AND SERIE=sa.SERIE COLLATE SQL_Latin1_General_CP1_CI_AS) AS FAMILIA, sa.LUGAR_DE_ATENCION" +
                        " FROM SOLICITUDES_GENERAL sg inner join SOLICITUDES_CLIENTES  sa " +
                        " ON sg.FK_SOLICITUD=sa.ID" +
                        " WHERE sg.ID='" + id + "'" +
                        " AND sg.FK_SOLICITUD ='" + numeroSolicitud + "'" +
                        " AND sg.TIPO_SOLICITUD='" + tipoSolicitud + "'";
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
                        ElTiqueteBuscado.CorreoElectronico = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.Detalle = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.Marca = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[12].ToString().ToUpper();
                        ElTiqueteBuscado.Serie = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.Activo = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.Familia = reader[15].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[16].ToString().ToUpper();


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

        public void CambiarEstadoSolicitudExterna(Models.Solicitud LaSolicitud)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE SOLICITUDES_CLIENTES SET ESTADO = ?  WHERE NUMERO_SOLICITUD ='" + LaSolicitud.Id + "'";

            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);
            Estado.Value = LaSolicitud.Estado;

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
        public void AgregarNumeroDeTiqueteSolicitudExterna(Models.Solicitud LaSolicitud)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE SOLICITUDES_GENERAL SET FK_NUMERO_TIQUETE=? " +
                "WHERE FK_SOLICITUD='" + LaSolicitud.Id + "' AND TIPO_SOLICITUD = 6 ";


            OleDbParameter NumeroDeTiquete = new OleDbParameter("NUMERO_TIQUETE", DbType.Int64);

            NumeroDeTiquete.Value = LaSolicitud.NumeroDeTiquete;

            cmd.Parameters.Add(NumeroDeTiquete);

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

        public Models.Usuarios ObtenerConsultorDeLaSolicitud(int IdUsuarioConsultor)
        {
            Models.Usuarios ElConsultorBuscado = new Models.Usuarios();

            try
            {
                String queryString = "SELECT ID_USUARIO, U.NOMBRE, U.APELLIDOS FROM SOLICITUDES_PREVENTA SP " +
                    "JOIN USUARIOS U ON SP.ID_USUARIO = U.ID WHERE SP.ID_USUARIO =  " + IdUsuarioConsultor;

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ElConsultorBuscado.ID = int.Parse(reader[0].ToString());
                        ElConsultorBuscado.Nombre = reader[1].ToString();
                        ElConsultorBuscado.Apellidos = reader[2].ToString();
                    }
                }

                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return ElConsultorBuscado;

        }
        public List<Models.Solicitud_Preventa> BuscarNumSolicitud(int IdUsuario)
        {
            List<Models.Solicitud_Preventa> LaListaDeDuevelta = new List<Models.Solicitud_Preventa>();
            try
            {


                String queryString = "SELECT MAX(ID) ID FROM SOLICITUDES_PREVENTA WHERE ID_USUARIO=" + IdUsuario + "";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();


                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Solicitud_Preventa ElAdjuntoBuscado = new Models.Solicitud_Preventa();

                        ElAdjuntoBuscado.Id = Convert.ToInt32(reader[0].ToString());

                        LaListaDeDuevelta.Add(ElAdjuntoBuscado);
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

        public bool Agregar_Datos_Solicitud_Equipo(Models.Solicitud_Preventa LaNuevaSolicitud, int Id_Solicitud)
        {
            bool Resultado = false;

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO DATOS_SOLICITUD_EQUIPOS (FK_ID_SOLICITUD, FECHA_DEVOLUCION, AREA, TIPO_OPERACION,AUTORIZA, NUMERO_PARTE, " +
                              "DESCRIPCION, CANTIDAD, UBICACION, ACTIVO, SERIE, CONFIRIMADO) VALUES (?,?,?,?,?,?,?,?,?,?,?,?)";

            OleDbParameter NumeroDeSolicitud = new OleDbParameter("FK_ID_SOLICITUD", DbType.Int32);
            OleDbParameter FechaDevolucion = new OleDbParameter("FECHA_DEVOLUCION", DbType.Date);
            OleDbParameter Area = new OleDbParameter("AREA", DbType.String);
            OleDbParameter Tipo_Operacion = new OleDbParameter("TIPO_OPERACION", DbType.String);
            OleDbParameter Autorizador = new OleDbParameter("AUTORIZA", DbType.String);
            OleDbParameter Numero_Parte = new OleDbParameter("NUMERO_PARTE", DbType.String);
            OleDbParameter Descripcion = new OleDbParameter("DESCRIPCION", DbType.String);
            OleDbParameter Cantidad = new OleDbParameter("CANTIDAD", DbType.Int32);
            OleDbParameter Ubicacion = new OleDbParameter("UBICACION", DbType.String);
            OleDbParameter Activo = new OleDbParameter("ACTIVO", DbType.String);
            OleDbParameter Serie = new OleDbParameter("SERIE", DbType.String);
            OleDbParameter Confirmado = new OleDbParameter("CONFIRIMADO", DbType.Boolean);

            NumeroDeSolicitud.Value = Id_Solicitud;
            FechaDevolucion.Value = LaNuevaSolicitud.FechaDevolucion;
            Area.Value = LaNuevaSolicitud.Area;
            Tipo_Operacion.Value = LaNuevaSolicitud.Tipo_Operacion;
            Autorizador.Value = LaNuevaSolicitud.Autoriza;
            Numero_Parte.Value = LaNuevaSolicitud.NumeroParte;
            Descripcion.Value = LaNuevaSolicitud.DescripcionEquipo;
            Cantidad.Value = LaNuevaSolicitud.Cantidad;
            Ubicacion.Value = LaNuevaSolicitud.Ubicacion;
            Activo.Value = LaNuevaSolicitud.Activo;
            Serie.Value = LaNuevaSolicitud.Serie;
            Confirmado.Value = false;

            cmd.Parameters.Add(NumeroDeSolicitud);
            cmd.Parameters.Add(FechaDevolucion);
            cmd.Parameters.Add(Area);
            cmd.Parameters.Add(Tipo_Operacion);
            cmd.Parameters.Add(Autorizador);
            cmd.Parameters.Add(Numero_Parte);
            cmd.Parameters.Add(Descripcion);
            cmd.Parameters.Add(Cantidad);
            cmd.Parameters.Add(Ubicacion);
            cmd.Parameters.Add(Activo);
            cmd.Parameters.Add(Serie);
            cmd.Parameters.Add(Confirmado);

            try
            {
                cmd.ExecuteNonQuery();
                Resultado = true;
            }
            catch (Exception errorMens)
            {
                errorMens.Message.ToString();
            }
            finally
            {
                cmd.Connection.Close();
            }

            return Resultado;
        }

        public int ObtenerLineaConectividadDeSolicitud(int Id)
        {
            int Linea = 0;
            try
            {
                String queryString = "SELECT LINEA_CONECTIVIDAD FROM SOLICITUDES_CLIENTES WHERE ID ='" + Id + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {


                        Linea = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Linea;

        }

        public List<Models.Inventario.Equipos_Solicitados> ObtenerEquiposSolicitados(int Id)
        {
            List<Models.Inventario.Equipos_Solicitados> LosDatosBuscados = new List<Models.Inventario.Equipos_Solicitados>();

            try
            {
                String queryString = "SELECT S.ID, FK_ID_SOLICITUD, MODELO,G.FK_NUMERO_TIQUETE, S.FECHA_REGISTRO, S.ESTADO, S.NUMERO_PARTE " +
                                     "FROM EQUIPOS_SOLICITADOS S JOIN SOLICITUDES_GENERAL G ON S.FK_ID_SOLICITUD = G.FK_SOLICITUD AND TIPO_SOLICITUD = 5 " +
                                     "WHERE FK_ID_SOLICITUD = " + Id;

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Inventario.Equipos_Solicitados LosDatos = new Models.Inventario.Equipos_Solicitados();
                        LosDatos.Id = int.Parse(reader[0].ToString());
                        LosDatos.Id_Solicitud = int.Parse(reader[1].ToString());
                        LosDatos.Modelo = reader[2].ToString();
                        LosDatos.Id_Tiquete = int.Parse(reader[3].ToString().ToUpper());
                        LosDatos.Fecha_Registro = DateTime.Parse(reader[4].ToString().ToUpper());
                        LosDatos.Estado = int.Parse(reader[5].ToString());
                        LosDatos.NumeroParte = reader[6].ToString();
                        LosDatosBuscados.Add(LosDatos);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LosDatosBuscados;
        }

        public void AgregarSolicitarEquipo(int Id_Solicitud, String Modelo, String NumeroParte, DateTime Fecha, int Cantidad)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO EQUIPOS_SOLICITADOS (FK_ID_SOLICITUD,MODELO,FECHA_REGISTRO,ESTADO,NUMERO_PARTE, CANTIDAD) VALUES (?,?,?,?,?,?)";

            OleDbParameter NumeroDeSolicitud = new OleDbParameter("FK_SOLICITUD", DbType.Int64);
            OleDbParameter Modelo_Desc = new OleDbParameter("MODELO", DbType.String);
            OleDbParameter FechaDeRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);
            OleDbParameter Num_Parte = new OleDbParameter("NUMERO_PARTE", DbType.String);
            OleDbParameter Cant = new OleDbParameter("CANTIDAD", DbType.String);


            NumeroDeSolicitud.Value = Id_Solicitud;
            Modelo_Desc.Value = Modelo;
            FechaDeRegistro.Value = Fecha;
            Estado.Value = 1;
            Num_Parte.Value = NumeroParte;
            Cant.Value = Cantidad;

            cmd.Parameters.Add(NumeroDeSolicitud);
            cmd.Parameters.Add(Modelo_Desc);
            cmd.Parameters.Add(FechaDeRegistro);
            cmd.Parameters.Add(Estado);
            cmd.Parameters.Add(Num_Parte);
            cmd.Parameters.Add(Cant);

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

        public int ObtenerTiquetexSolicitud(int Id)
        {
            int Tiquete = 0;
            try
            {
                String queryString = "SELECT FK_NUMERO_TIQUETE FROM SOLICITUDES_GENERAL WHERE FK_SOLICITUD = " + Id + ";";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {


                        Tiquete = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Tiquete;

        }

        public List<Models.Solicitud_Preventa> ObtenerSolicitudesEnProcesoSinConsultor()
        {
            List<Models.Solicitud_Preventa> LaListaDeSolicitudes = new List<Models.Solicitud_Preventa>();

            try
            {
                String queryString = "SELECT SP.ID, SP.NUMERO_SOLICITUD,NUMERO_PROYECTO, SP.NOMBRE_EMPRESA, SP.NOMBRE_CLIENTE, APELLIDOS_CLIENTE , " +
                                     "SP.NUMERO_CONTRATO, SP.CORREO_ELECTRONICO, SP.TELEFONO_EMPRESA, SP.EXTENSION_EMPRESA, SP.LUGAR_DE_ATENCION , " +
                                     "SP.TITULO, SP.DETALLE, SP.FECHA_REGISTRO, FECHA_PLANEADA_CLIENTE, FECHA_PLANEADA_CORPORATIVA, NUMERO_COMPRA, " +
                                     "T.ESTADO,USUARIOS.NOMBRE,USUARIOS.APELLIDOS, ID_TIPO_PETICION, ID_TIPO_PREVENTA, " +
                                     "ISNULL(SG.FK_NUMERO_TIQUETE, 0) AS FK_NUMERO_TIQUETE FROM SOLICITUDES_PREVENTA SP " +
                                     "inner join USUARIOS ON SP.ID_CONSULTOR = USUARIOS.ID " +
                                     "inner join SOLICITUDES_GENERAL SG ON SG.FK_SOLICITUD = SP.NUMERO_SOLICITUD " +
                                     "JOIN TIQUETE T ON SG.FK_NUMERO_TIQUETE = T.ID WHERE SP.ESTADO = 2 ORDER BY SP.NUMERO_SOLICITUD DESC";

                //AND T.ESTADO NOT IN (10, 12, 11,23) 


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Solicitud_Preventa LaSolicitudBuscada = new Models.Solicitud_Preventa();
                        LaSolicitudBuscada.Id = int.Parse(reader[0].ToString());
                        LaSolicitudBuscada.Consecutivo = int.Parse(reader[1].ToString().ToUpper());
                        LaSolicitudBuscada.NumeroDeProyecto = reader[2].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDeEmpresa = reader[3].ToString().ToUpper();
                        LaSolicitudBuscada.NombreDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitudBuscada.ApellidoDelCliente = reader[5].ToString().ToUpper();
                        LaSolicitudBuscada.NumeroDeContrato = reader[6].ToString();
                        LaSolicitudBuscada.CorreoElectronico = reader[7].ToString().ToUpper();
                        LaSolicitudBuscada.TelefonoEmpresa = reader[8].ToString();
                        LaSolicitudBuscada.ExtensionEmpresa = reader[9].ToString();
                        LaSolicitudBuscada.LugarDeAtencion = reader[10].ToString().ToUpper();
                        LaSolicitudBuscada.Titulo = reader[11].ToString().ToUpper();
                        LaSolicitudBuscada.Detalle = reader[12].ToString().ToUpper();
                        LaSolicitudBuscada.FechaRegistro = DateTime.Parse(reader[13].ToString());
                        LaSolicitudBuscada.FechaPlaneadaCliente = DateTime.Parse(reader[14].ToString());
                        LaSolicitudBuscada.FechaPlaneadaEmpresa = DateTime.Parse(reader[15].ToString());
                        LaSolicitudBuscada.NumeroDeCompra = reader[16].ToString().ToUpper();
                        LaSolicitudBuscada.Estado = int.Parse(reader[17].ToString());
                        LaSolicitudBuscada.NombreConsultor = reader[18].ToString().ToUpper()
                        + " " + reader[19].ToString().ToUpper();
                        LaSolicitudBuscada.IdPeticion = int.Parse(reader[20].ToString().ToUpper());
                        LaSolicitudBuscada.IdPreventa = int.Parse(reader[21].ToString().ToUpper());
                        LaSolicitudBuscada.NumeroDeTiquete = int.Parse(reader[22].ToString().ToUpper());
                        LaListaDeSolicitudes.Add(LaSolicitudBuscada);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeSolicitudes;

        }

    }
}
