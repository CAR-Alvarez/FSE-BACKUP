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
    public class GestorDeSolicitudesCliente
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

        public bool AgregarSolicitudCliente(ProyectoMesaDeServicioV2.Models.Solicitud_Cliente LaNuevaSolicitud)
        {
            bool resultado = false;
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO [dbo].[SOLICITUDES_CLIENTES]" +
                              " ([NOMBRE_EMPRESA]" +
                              " ,[NOMBRE_CLIENTE]" +
                              " ,[APELLIDOS_CLIENTE]" +
                              " ,[NUMERO_CONTRATO]" +
                              " ,[CORREO_ELECTRONICO]" +
                              " ,[TELEFONO_EMPRESA]" +
                              " ,[EXTENSION_EMPRESA]" +
                              " ,[LUGAR_DE_ATENCION]" +
                              " ,[TITULO]" +
                               " ,[DETALLE]" +
                              " ,[FECHA_REGISTRO]" +
                              " ,[ESTADO]" +
                              " ,[MARCA]" +
                              " ,[MODELO]" +
                              " ,[SERIE]" +
                              " ,[ACTIVO]" +
                              " ,[TIPO_PETICION]" +
                             // " ,[LINEA_CONECTIVIDAD]" +
                              ")" +
                              " VALUES (?,?,?,?,?,?,?,?,?,?,?,1,?,?,?,?,?)";

            OleDbParameter NombreEmpresa = new OleDbParameter("NOMBRE_EMPRESA", DbType.String);
            OleDbParameter NombreCliente = new OleDbParameter("NOMBRE_CLIENTE", DbType.String);
            OleDbParameter ApellidosCliente = new OleDbParameter("APELLIDOS_CLIENTE", DbType.String);
            OleDbParameter NumContrato = new OleDbParameter("NUMERO_CONTRATO", DbType.String);
            OleDbParameter Correo = new OleDbParameter("CORREO_ELECTRONICO", DbType.String);
            OleDbParameter TelefonoCliente = new OleDbParameter("TELEFONO_EMPRESA", DbType.String);
            OleDbParameter Extension = new OleDbParameter("EXTENSION_EMPRESA", DbType.String);
            OleDbParameter LugarAtencion = new OleDbParameter("LUGAR_DE_ATENCION", DbType.String);
            OleDbParameter Titulo = new OleDbParameter("TITULO", DbType.String);
            OleDbParameter Detalle = new OleDbParameter("DETALLE", DbType.String);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter marca = new OleDbParameter("MARCA", DbType.String);
            OleDbParameter modelo = new OleDbParameter("MODELO", DbType.String);
            OleDbParameter serie = new OleDbParameter("SERIE", DbType.String);
            OleDbParameter activo = new OleDbParameter("ACTIVO", DbType.String);
            OleDbParameter tipo_peticion = new OleDbParameter("TIPO_PETICION", DbType.String);
            //OleDbParameter LineaConectividad = new OleDbParameter("LINEA_CONECTIVIDAD", DbType.Int32);



            NombreEmpresa.Value = LaNuevaSolicitud.NombreDeEmpresa;
            NombreCliente.Value = LaNuevaSolicitud.NombreDelCliente;
            ApellidosCliente.Value = LaNuevaSolicitud.ApellidoDelCliente;
            NumContrato.Value = LaNuevaSolicitud.NumeroDeContrato;
            Correo.Value = LaNuevaSolicitud.CorreoElectronico;
            TelefonoCliente.Value = LaNuevaSolicitud.TelefonoEmpresa;
            Extension.Value = LaNuevaSolicitud.ExtensionEmpresa;
            LugarAtencion.Value = LaNuevaSolicitud.LugarDeAtencion;
            Titulo.Value = LaNuevaSolicitud.Titulo;
            Detalle.Value = LaNuevaSolicitud.Detalle;
            FechaRegistro.Value = LaNuevaSolicitud.FechaRegistro;
            marca.Value = LaNuevaSolicitud.Marca;
            modelo.Value = LaNuevaSolicitud.Modelo;
            serie.Value = LaNuevaSolicitud.Serie;
            activo.Value = LaNuevaSolicitud.Activo;
            tipo_peticion.Value = LaNuevaSolicitud.TipoDePeticion;
            //LineaConectividad.Value = LaNuevaSolicitud.LineaConectividad;

            cmd.Parameters.Add(NombreEmpresa);
            cmd.Parameters.Add(NombreCliente);
            cmd.Parameters.Add(ApellidosCliente);
            cmd.Parameters.Add(NumContrato);
            cmd.Parameters.Add(Correo);
            cmd.Parameters.Add(TelefonoCliente);
            cmd.Parameters.Add(Extension);
            cmd.Parameters.Add(LugarAtencion);
            cmd.Parameters.Add(Titulo);
            cmd.Parameters.Add(Detalle);
            cmd.Parameters.Add(FechaRegistro);
            cmd.Parameters.Add(marca);
            cmd.Parameters.Add(modelo);
            cmd.Parameters.Add(serie);
            cmd.Parameters.Add(activo);
            cmd.Parameters.Add(tipo_peticion);
            //cmd.Parameters.Add(LineaConectividad);

            try
            {
                cmd.ExecuteNonQuery();
                return resultado = true;
            }
            catch (Exception errorMens)
            {
                return resultado = false;
            }
            finally
            {
                cmd.Connection.Close();
            }

        }

        public List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente> ObtenerSolicitudesDeClientes(String Empresa)
        {
            List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente> LaListaDeClientes = new List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente>();

            try
            {
                //String queryString = "SELECT [ID]"+
                //                       "   ,[NOMBRE_EMPRESA]" +
                //                       "   ,[NOMBRE_CLIENTE]" +
                //                       "   ,[APELLIDOS_CLIENTE]" +
                //                       "   ,[NUMERO_CONTRATO]" +
                //                       "   ,[CORREO_ELECTRONICO]" +
                //                       "   ,[TELEFONO_EMPRESA]" +
                //                       "   ,[EXTENSION_EMPRESA]" +
                //                       "   ,[LUGAR_DE_ATENCION]" +
                //                       "   ,[DETALLE]" +
                //                       "   ,[FECHA_REGISTRO]" +
                //                       "   ,[MARCA]" +
                //                       "   ,[MODELO]" +
                //                       "   ,[SERIE]" +
                //                     " FROM[FDB_HELPDESK_TEST].[dbo].[SOLICITUDES_CLIENTES]" +
                //                     " WHERE NOMBRE_EMPRESA='"+ Empresa + "'"+
                //                     " ORDER BY FECHA_REGISTRO DESC";


                String queryString = "SELECT DISTINCT SC.ID, ISNULL(CONVERT(NVARCHAR, SG.FK_NUMERO_TIQUETE), 'N/A') AS TIQUETE, " +
                       "ISNULL((SELECT E.NOMBRE FROM ESTADOS E WHERE E.VALOR = T.ESTADO AND E.OBJETO = 'TIQUETE'), 'ENVIADO A MESA DE SERVICIO') AS ESTADO, " +
                       "SC.NOMBRE_EMPRESA, SC.NOMBRE_CLIENTE, APELLIDOS_CLIENTE, SC.NUMERO_CONTRATO, SC.CORREO_ELECTRONICO, " +
                       "SC.TELEFONO_EMPRESA, SC.EXTENSION_EMPRESA, SC.LUGAR_DE_ATENCION, SC.DETALLE, " +
                       "SC.FECHA_REGISTRO, SC.MARCA, SC.MODELO, SC.SERIE FROM SOLICITUDES_CLIENTES SC " +
                       "JOIN SOLICITUDES_GENERAL SG ON SC.ID = SG.FK_SOLICITUD " +
                       "FULL OUTER JOIN TIQUETE T ON SG.FK_NUMERO_TIQUETE = T.ID " +
                       "WHERE SC.NOMBRE_EMPRESA = '" + Empresa + "'" + " AND SG.TIPO_SOLICITUD = 6 " +
                       "ORDER BY SC.FECHA_REGISTRO DESC";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Solicitud_Cliente LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Cliente();

                        LaSolicitud.Id = int.Parse(reader[0].ToString());
                        LaSolicitud.IdTiquete = reader[1].ToString();
                        LaSolicitud.EstadoTiquete = reader[2].ToString().ToUpper();
                        LaSolicitud.NombreDeEmpresa = reader[3].ToString().ToUpper();
                        LaSolicitud.NombreDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitud.ApellidoDelCliente = reader[5].ToString().ToUpper();
                        LaSolicitud.NumeroDeContrato = reader[6].ToString();
                        LaSolicitud.CorreoElectronico = reader[7].ToString();
                        LaSolicitud.TelefonoEmpresa = reader[8].ToString();
                        LaSolicitud.ExtensionEmpresa = reader[9].ToString();
                        LaSolicitud.LugarDeAtencion = reader[10].ToString();
                        LaSolicitud.Detalle = reader[11].ToString();
                        LaSolicitud.FechaRegistro = DateTime.Parse(reader[12].ToString());
                        LaSolicitud.Marca = reader[13].ToString();
                        LaSolicitud.Modelo = reader[14].ToString();
                        LaSolicitud.Serie = reader[15].ToString();
                        LaListaDeClientes.Add(LaSolicitud);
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

        public int ObtenerUltimaSolicitudInsertada(String correo)
        {
            int retorno = 0;
            try
            {
                String queryString = "SELECT MAX(ID)ID FROM SOLICITUDES_CLIENTES WHERE CORREO_ELECTRONICO='" + correo + "'";

                conexion.Open();

                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                if (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        retorno = int.Parse(reader[0].ToString());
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

        public List<ProyectoMesaDeServicioV2.Models.Estados> ObtenerEstadosGenerales()
        {
            List<ProyectoMesaDeServicioV2.Models.Estados> LaListaDeEstados = new List<ProyectoMesaDeServicioV2.Models.Estados>();

            try
            {
                String queryString = "SELECT ID, VALOR" +
                                     ", NOMBRE" +
                                     ", OBJETO" +
                                     "  FROM ESTADOS WHERE OBJETO = 'General'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Estados Estado = new ProyectoMesaDeServicioV2.Models.Estados();

                        Estado.Id = int.Parse(reader[0].ToString());
                        Estado.Valor = int.Parse(reader[1].ToString());
                        Estado.Nombre = reader[2].ToString().ToUpper();
                        Estado.Objeto = reader[3].ToString();
                        LaListaDeEstados.Add(Estado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEstados;


        }
        public List<ProyectoMesaDeServicioV2.Models.Sucursales> ObtenerSucursales(String numContrato)
        {
            List<ProyectoMesaDeServicioV2.Models.Sucursales> LaLista = new List<ProyectoMesaDeServicioV2.Models.Sucursales>();

            try
            {
                String queryString = "SELECT  [ID] " +
                                     " ,[FK_ID_CLIENTE]" +
                                     " ,[FK_ID_CONTRATO]" +
                                     " ,[SURCURSAL]" +
                                     " FROM SUCURSALES" +
                                     " WHERE FK_ID_CONTRATO=" + numContrato + " ";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Sucursales LaCola = new ProyectoMesaDeServicioV2.Models.Sucursales();

                        LaCola.ID = int.Parse(reader[0].ToString());
                        LaCola.FK_ID_CLIENTE = int.Parse(reader[1].ToString().ToUpper());
                        LaCola.FK_ID_CONTRATO = int.Parse(reader[2].ToString());
                        LaCola.SUCURSAL = reader[3].ToString();
                        LaLista.Add(LaCola);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaLista;

        }
        public List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente> VerSolicitudesTiquetePorEstado(String Estado, String ClienteEmpresa)
        {
            List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente> LaListaDeClientes = new List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente>();

            try
            {
                String queryString = "";

                if (Estado == "Abiertos")
                {
                    queryString = "SELECT DISTINCT SC.ID, ISNULL(CONVERT(NVARCHAR, SG.FK_NUMERO_TIQUETE), 'N/A') AS TIQUETE, " +
                             "ISNULL((SELECT E.NOMBRE FROM ESTADOS E WHERE E.VALOR = T.ESTADO AND E.OBJETO = 'TIQUETE'), 'N/A') AS ESTADO, " +
                             "SC.NOMBRE_EMPRESA, SC.NOMBRE_CLIENTE, APELLIDOS_CLIENTE, SC.NUMERO_CONTRATO, SC.CORREO_ELECTRONICO, " +
                             "SC.TELEFONO_EMPRESA, SC.EXTENSION_EMPRESA, SC.LUGAR_DE_ATENCION, SC.DETALLE, " +
                             "SC.FECHA_REGISTRO, SC.MARCA, SC.MODELO, SC.SERIE FROM SOLICITUDES_CLIENTES SC " +
                             "JOIN SOLICITUDES_GENERAL SG ON SC.ID = SG.FK_SOLICITUD " +
                             "FULL OUTER JOIN TIQUETE T ON SG.FK_NUMERO_TIQUETE = T.ID " +
                             "WHERE SC.NOMBRE_EMPRESA = '" + ClienteEmpresa + "'" + " AND SG.TIPO_SOLICITUD = 6 AND T.ESTADO IN (2,3,4,5,6,7,8,9,15,19)" +
                             "ORDER BY SC.FECHA_REGISTRO DESC";

                }
                else if (Estado == "Sin asignar")
                {
                    queryString = "SELECT DISTINCT SC.ID, ISNULL(CONVERT(NVARCHAR, SG.FK_NUMERO_TIQUETE), 'N/A') AS TIQUETE, " +
                            "ISNULL((SELECT E.NOMBRE FROM ESTADOS E WHERE E.VALOR = T.ESTADO AND E.OBJETO = 'TIQUETE'), 'N/A') AS ESTADO, " +
                            "SC.NOMBRE_EMPRESA, SC.NOMBRE_CLIENTE, APELLIDOS_CLIENTE, SC.NUMERO_CONTRATO, SC.CORREO_ELECTRONICO, " +
                            "SC.TELEFONO_EMPRESA, SC.EXTENSION_EMPRESA, SC.LUGAR_DE_ATENCION, SC.DETALLE, " +
                            "SC.FECHA_REGISTRO, SC.MARCA, SC.MODELO, SC.SERIE FROM SOLICITUDES_CLIENTES SC " +
                            "JOIN SOLICITUDES_GENERAL SG ON SC.ID = SG.FK_SOLICITUD " +
                            "FULL OUTER JOIN TIQUETE T ON SG.FK_NUMERO_TIQUETE = T.ID " +
                            "WHERE SC.NOMBRE_EMPRESA = '" + ClienteEmpresa + "'" + " AND SG.TIPO_SOLICITUD = 6 AND T.ESTADO IN (1)" +
                            "ORDER BY SC.FECHA_REGISTRO DESC";

                }
                else if (Estado == "Terminados")
                {
                    queryString = "SELECT DISTINCT SC.ID, ISNULL(CONVERT(NVARCHAR, SG.FK_NUMERO_TIQUETE), 'N/A') AS TIQUETE, " +
                            "ISNULL((SELECT E.NOMBRE FROM ESTADOS E WHERE E.VALOR = T.ESTADO AND E.OBJETO = 'TIQUETE'), 'N/A') AS ESTADO, " +
                            "SC.NOMBRE_EMPRESA, SC.NOMBRE_CLIENTE, APELLIDOS_CLIENTE, SC.NUMERO_CONTRATO, SC.CORREO_ELECTRONICO, " +
                            "SC.TELEFONO_EMPRESA, SC.EXTENSION_EMPRESA, SC.LUGAR_DE_ATENCION, SC.DETALLE, " +
                            "SC.FECHA_REGISTRO, SC.MARCA, SC.MODELO, SC.SERIE FROM SOLICITUDES_CLIENTES SC " +
                            "JOIN SOLICITUDES_GENERAL SG ON SC.ID = SG.FK_SOLICITUD " +
                            "FULL OUTER JOIN TIQUETE T ON SG.FK_NUMERO_TIQUETE = T.ID " +
                            "WHERE SC.NOMBRE_EMPRESA = '" + ClienteEmpresa + "'" + " AND SG.TIPO_SOLICITUD = 6 AND T.ESTADO IN (10)" +
                            "ORDER BY SC.FECHA_REGISTRO DESC";

                }
                else if (Estado == "Cerrados")
                {
                    queryString = "SELECT DISTINCT SC.ID, ISNULL(CONVERT(NVARCHAR, SG.FK_NUMERO_TIQUETE), 'N/A') AS TIQUETE, " +
                            "ISNULL((SELECT E.NOMBRE FROM ESTADOS E WHERE E.VALOR = T.ESTADO AND E.OBJETO = 'TIQUETE'), 'N/A') AS ESTADO, " +
                            "SC.NOMBRE_EMPRESA, SC.NOMBRE_CLIENTE, APELLIDOS_CLIENTE, SC.NUMERO_CONTRATO, SC.CORREO_ELECTRONICO, " +
                            "SC.TELEFONO_EMPRESA, SC.EXTENSION_EMPRESA, SC.LUGAR_DE_ATENCION, SC.DETALLE, " +
                            "SC.FECHA_REGISTRO, SC.MARCA, SC.MODELO, SC.SERIE FROM SOLICITUDES_CLIENTES SC " +
                            "JOIN SOLICITUDES_GENERAL SG ON SC.ID = SG.FK_SOLICITUD " +
                            "FULL OUTER JOIN TIQUETE T ON SG.FK_NUMERO_TIQUETE = T.ID " +
                            "WHERE SC.NOMBRE_EMPRESA = '" + ClienteEmpresa + "'" + " AND SG.TIPO_SOLICITUD = 6 AND T.ESTADO IN (12)" +
                            "ORDER BY SC.FECHA_REGISTRO DESC";


                }
                else if (Estado == "Todos")
                {
                    queryString = "SELECT DISTINCT SC.ID, ISNULL(CONVERT(NVARCHAR, SG.FK_NUMERO_TIQUETE), 'N/A') AS TIQUETE, " +
                     "ISNULL((SELECT E.NOMBRE FROM ESTADOS E WHERE E.VALOR = T.ESTADO AND E.OBJETO = 'TIQUETE'), 'N/A') AS ESTADO, " +
                     "SC.NOMBRE_EMPRESA, SC.NOMBRE_CLIENTE, APELLIDOS_CLIENTE, SC.NUMERO_CONTRATO, SC.CORREO_ELECTRONICO, " +
                     "SC.TELEFONO_EMPRESA, SC.EXTENSION_EMPRESA, SC.LUGAR_DE_ATENCION, SC.DETALLE, " +
                     "SC.FECHA_REGISTRO, SC.MARCA, SC.MODELO, SC.SERIE FROM SOLICITUDES_CLIENTES SC " +
                     "JOIN SOLICITUDES_GENERAL SG ON SC.ID = SG.FK_SOLICITUD " +
                     "FULL OUTER JOIN TIQUETE T ON SG.FK_NUMERO_TIQUETE = T.ID " +
                     "WHERE SC.NOMBRE_EMPRESA = '" + ClienteEmpresa + "'" + " AND SG.TIPO_SOLICITUD = 6 " +
                     "ORDER BY SC.FECHA_REGISTRO DESC";
                }
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Solicitud_Cliente LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Cliente();

                        LaSolicitud.Id = int.Parse(reader[0].ToString());
                        LaSolicitud.IdTiquete = reader[1].ToString();
                        LaSolicitud.EstadoTiquete = reader[2].ToString().ToUpper();
                        LaSolicitud.NombreDeEmpresa = reader[3].ToString().ToUpper();
                        LaSolicitud.NombreDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitud.ApellidoDelCliente = reader[5].ToString().ToUpper();
                        LaSolicitud.NumeroDeContrato = reader[6].ToString();
                        LaSolicitud.CorreoElectronico = reader[7].ToString();
                        LaSolicitud.TelefonoEmpresa = reader[8].ToString();
                        LaSolicitud.ExtensionEmpresa = reader[9].ToString();
                        LaSolicitud.LugarDeAtencion = reader[10].ToString();
                        LaSolicitud.Detalle = reader[11].ToString();
                        LaSolicitud.FechaRegistro = DateTime.Parse(reader[12].ToString());
                        LaSolicitud.Marca = reader[13].ToString();
                        LaSolicitud.Modelo = reader[14].ToString();
                        LaSolicitud.Serie = reader[15].ToString();
                        LaListaDeClientes.Add(LaSolicitud);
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

        public bool AgregarSolicitudCliente_EDUS(ProyectoMesaDeServicioV2.Models.Solicitud_Cliente LaNuevaSolicitud)
        {
            bool resultado = false;
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO [dbo].[SOLICITUDES_CLIENTES]" +
                              " ([NOMBRE_EMPRESA]" +
                              " ,[NOMBRE_CLIENTE]" +
                              " ,[APELLIDOS_CLIENTE]" +
                              " ,[NUMERO_CONTRATO]" +
                              " ,[CORREO_ELECTRONICO]" +
                              " ,[TELEFONO_EMPRESA]" +
                              " ,[LUGAR_DE_ATENCION]" +
                              " ,[TITULO]" +
                               " ,[DETALLE]" +
                              " ,[FECHA_REGISTRO]" +
                              " ,[ESTADO]" +
                              " ,[ACTIVO]" +
                              " ,[ELEMENTO_REPORTADO]" +
                              " ,[SERVICIO]" +
                              " ,[LINEA_CONECTIVIDAD]" +
                              " ,[LINEA_VIRTUAL]" +
                              " ,[FECHA_HORA_RECEPCION]" +
                              " ,[FUNCIONARIO_RECEPCION]" +
                              " ,[TEL_FUNCIONARIO_RECEPCION]" +
                              ")" +
                              " VALUES (?,?,?,?,?,?,?,?,?,?,1,?,?,?,?,?,?,?,?)";

            OleDbParameter NombreEmpresa = new OleDbParameter("NOMBRE_EMPRESA", DbType.String);
            OleDbParameter NombreCliente = new OleDbParameter("NOMBRE_CLIENTE", DbType.String);
            OleDbParameter ApellidosCliente = new OleDbParameter("APELLIDOS_CLIENTE", DbType.String);
            OleDbParameter NumContrato = new OleDbParameter("NUMERO_CONTRATO", DbType.String);
            OleDbParameter Correo = new OleDbParameter("CORREO_ELECTRONICO", DbType.String);
            OleDbParameter TelefonoCliente = new OleDbParameter("TELEFONO_EMPRESA", DbType.String);
            OleDbParameter Extension = new OleDbParameter("EXTENSION_EMPRESA", DbType.String);
            OleDbParameter LugarAtencion = new OleDbParameter("LUGAR_DE_ATENCION", DbType.String);
            OleDbParameter Titulo = new OleDbParameter("TITULO", DbType.String);
            OleDbParameter Detalle = new OleDbParameter("DETALLE", DbType.String);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter activo = new OleDbParameter("ACTIVO", DbType.String);
            OleDbParameter Elemento = new OleDbParameter("ELEMENTO_REPORTADO", DbType.String);
            OleDbParameter Servicio = new OleDbParameter("SERVICIO", DbType.String);
            OleDbParameter Linea_Conectividad = new OleDbParameter("LINEA_CONECTIVIDAD", DbType.Int32);
            OleDbParameter Linea_Virtual = new OleDbParameter("LINEA_VIRTUAL", DbType.Int32);
            OleDbParameter FechaHora_Recepcion = new OleDbParameter("FECHA_HORA_RECEPCION", DbType.DateTime);
            OleDbParameter Funcionario_Recepcion = new OleDbParameter("FUNCIONARIO_RECEPCION", DbType.String);
            OleDbParameter Tel_Funcionario_Recepcion = new OleDbParameter("TEL_FUNCIONARIO_RECEPCION", DbType.String);



            NombreEmpresa.Value = LaNuevaSolicitud.NombreDeEmpresa;
            NombreCliente.Value = LaNuevaSolicitud.NombreDelCliente;
            ApellidosCliente.Value = LaNuevaSolicitud.ApellidoDelCliente;
            NumContrato.Value = LaNuevaSolicitud.NumeroDeContrato;
            Correo.Value = LaNuevaSolicitud.CorreoElectronico;
            TelefonoCliente.Value = LaNuevaSolicitud.TelefonoEmpresa;
            Extension.Value = LaNuevaSolicitud.ExtensionEmpresa;
            LugarAtencion.Value = LaNuevaSolicitud.LugarDeAtencion;
            Titulo.Value = LaNuevaSolicitud.Titulo;
            Detalle.Value = LaNuevaSolicitud.Detalle;
            FechaRegistro.Value = LaNuevaSolicitud.FechaRegistro;
            activo.Value = LaNuevaSolicitud.Activo;
            Elemento.Value = LaNuevaSolicitud.ElementoReportado;
            Servicio.Value = LaNuevaSolicitud.Servicio;
            Linea_Conectividad.Value = LaNuevaSolicitud.LineaConectividad;
            Linea_Virtual.Value = LaNuevaSolicitud.LineaVirtual;
            FechaHora_Recepcion.Value = LaNuevaSolicitud.FechaRecibeTecnico;
            Funcionario_Recepcion.Value = LaNuevaSolicitud.FuncionarioRecibeTecnico;
            Tel_Funcionario_Recepcion.Value = LaNuevaSolicitud.TelFuncionarioRecibeTecnico;

            cmd.Parameters.Add(NombreEmpresa);
            cmd.Parameters.Add(NombreCliente);
            cmd.Parameters.Add(ApellidosCliente);
            cmd.Parameters.Add(NumContrato);
            cmd.Parameters.Add(Correo);
            cmd.Parameters.Add(TelefonoCliente);
            cmd.Parameters.Add(Extension);
            cmd.Parameters.Add(LugarAtencion);
            cmd.Parameters.Add(Titulo);
            cmd.Parameters.Add(Detalle);
            cmd.Parameters.Add(FechaRegistro);
            cmd.Parameters.Add(activo);
            cmd.Parameters.Add(Elemento);
            cmd.Parameters.Add(Servicio);
            cmd.Parameters.Add(Linea_Conectividad);
            cmd.Parameters.Add(Linea_Virtual);
            cmd.Parameters.Add(FechaHora_Recepcion);
            cmd.Parameters.Add(Funcionario_Recepcion);
            cmd.Parameters.Add(Tel_Funcionario_Recepcion);
            try
            {
                cmd.ExecuteNonQuery();
                return resultado = true;
            }
            catch (Exception errorMens)
            {
                return resultado = false;
            }
            finally
            {
                cmd.Connection.Close();
            }
        }
        public List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente> ObtenerTiquetesEdus(String Empresa)
        {
            List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente> LaListaDeClientes = new List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente>();

            try
            {
                if (Empresa == "AC-002-14")
                {
                    Empresa = "GRUPO FYC S.A.";
                }
                else if (Empresa == "AC-027-17")
                {
                    Empresa = "MULTISERVICIOS FONT S.A";
                }


                String queryString = "SELECT DISTINCT '0',SC.ID AS TIQUETE, " +
                                   " ISNULL((SELECT E.NOMBRE FROM ESTADOS E WHERE E.VALOR = SC.ESTADO AND E.OBJETO = 'TIQUETE'), 'ENVIADO A MESA DE SERVICIO') AS ESTADO," +
                                   " SC.NOMBRE_EMPRESA, SC.NOMBRE_CLIENTE, APELLIDO_CLIENTE, SC.NUMERO_CONTRATO, SC.CORREO_ELECTRONICO, SC.TELEFONO_EMPRESA," +
                                   " SC.EXTENSION_EMPRESA, SC.LUGAR_DE_ATENCION, SC.DETALLE, SC.FECHA_REGISTRO, SC.MARCA, SC.MODELO, SC.SERIE_EQUIPO" +
                                   " FROM TIQUETE SC WHERE NOMBRE_EMPRESA = '" + Empresa + "' ORDER BY SC.FECHA_REGISTRO DESC";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Solicitud_Cliente LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Cliente();

                        LaSolicitud.Id = int.Parse(reader[0].ToString());
                        //LaSolicitud.Id = int.Parse(reader[0].ToString());
                        LaSolicitud.IdTiquete = reader[1].ToString();
                        LaSolicitud.EstadoTiquete = reader[2].ToString().ToUpper();
                        LaSolicitud.NombreDeEmpresa = reader[3].ToString().ToUpper();
                        LaSolicitud.NombreDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitud.ApellidoDelCliente = reader[5].ToString().ToUpper();
                        LaSolicitud.NumeroDeContrato = reader[6].ToString();
                        LaSolicitud.CorreoElectronico = reader[7].ToString();
                        LaSolicitud.TelefonoEmpresa = reader[8].ToString();
                        LaSolicitud.ExtensionEmpresa = reader[9].ToString();
                        LaSolicitud.LugarDeAtencion = reader[10].ToString();
                        LaSolicitud.Detalle = reader[11].ToString();
                        LaSolicitud.FechaRegistro = DateTime.Parse(reader[12].ToString());
                        LaSolicitud.Marca = reader[13].ToString();
                        LaSolicitud.Modelo = reader[14].ToString();
                        LaSolicitud.Serie = reader[15].ToString();
                        LaListaDeClientes.Add(LaSolicitud);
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

        public List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente> ObtenerTiquetesEstadoEdus(String Empresa,String Estado)
        {
            List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente> LaListaDeClientes = new List<ProyectoMesaDeServicioV2.Models.Solicitud_Cliente>();

            try
            {
                String queryString = "";
                if (Empresa == "AC-002-14")
                {
                    Empresa = "GRUPO FYC S.A.";
                }
                else if (Empresa == "AC-027-17")
                {
                    Empresa = "MULTISERVICIOS FONT S.A";
                }
                if (Estado == "Abiertos")
                {
                    queryString = "SELECT DISTINCT '0',SC.ID AS TIQUETE, " +
                                   " ISNULL((SELECT E.NOMBRE FROM ESTADOS E WHERE E.VALOR = SC.ESTADO AND E.OBJETO = 'TIQUETE'), 'ENVIADO A MESA DE SERVICIO') AS ESTADO," +
                                   " SC.NOMBRE_EMPRESA, SC.NOMBRE_CLIENTE, APELLIDO_CLIENTE, SC.NUMERO_CONTRATO, SC.CORREO_ELECTRONICO, SC.TELEFONO_EMPRESA," +
                                   " SC.EXTENSION_EMPRESA, SC.LUGAR_DE_ATENCION, SC.DETALLE, SC.FECHA_REGISTRO, SC.MARCA, SC.MODELO, SC.SERIE_EQUIPO" +
                                   " FROM TIQUETE SC WHERE NOMBRE_EMPRESA = '" + Empresa + "' AND  SC.ESTADO IN (2,3,4,5,6,7,8,9,15,19) ORDER BY SC.FECHA_REGISTRO DESC";

                 
                }
                else if (Estado == "Sin asignar")
                {
                    queryString = "SELECT DISTINCT '0',SC.ID AS TIQUETE, " +
                                   " ISNULL((SELECT E.NOMBRE FROM ESTADOS E WHERE E.VALOR = SC.ESTADO AND E.OBJETO = 'TIQUETE'), 'ENVIADO A MESA DE SERVICIO') AS ESTADO," +
                                   " SC.NOMBRE_EMPRESA, SC.NOMBRE_CLIENTE, APELLIDO_CLIENTE, SC.NUMERO_CONTRATO, SC.CORREO_ELECTRONICO, SC.TELEFONO_EMPRESA," +
                                   " SC.EXTENSION_EMPRESA, SC.LUGAR_DE_ATENCION, SC.DETALLE, SC.FECHA_REGISTRO, SC.MARCA, SC.MODELO, SC.SERIE_EQUIPO" +
                                   " FROM TIQUETE SC WHERE NOMBRE_EMPRESA = '" + Empresa + "' AND  SC.ESTADO IN (1) ORDER BY SC.FECHA_REGISTRO DESC";

                 

                }
                else if (Estado == "Terminados")
                {
                    queryString = "SELECT DISTINCT '0',SC.ID AS TIQUETE, " +
                                   " ISNULL((SELECT E.NOMBRE FROM ESTADOS E WHERE E.VALOR = SC.ESTADO AND E.OBJETO = 'TIQUETE'), 'ENVIADO A MESA DE SERVICIO') AS ESTADO," +
                                   " SC.NOMBRE_EMPRESA, SC.NOMBRE_CLIENTE, APELLIDO_CLIENTE, SC.NUMERO_CONTRATO, SC.CORREO_ELECTRONICO, SC.TELEFONO_EMPRESA," +
                                   " SC.EXTENSION_EMPRESA, SC.LUGAR_DE_ATENCION, SC.DETALLE, SC.FECHA_REGISTRO, SC.MARCA, SC.MODELO, SC.SERIE_EQUIPO" +
                                   " FROM TIQUETE SC WHERE NOMBRE_EMPRESA = '" + Empresa + "' AND  SC.ESTADO IN (10) ORDER BY SC.FECHA_REGISTRO DESC";

                }
                else if (Estado == "Cerrados")
                {
                    queryString = "SELECT DISTINCT '0',SC.ID AS TIQUETE, " +
                                   " ISNULL((SELECT E.NOMBRE FROM ESTADOS E WHERE E.VALOR = SC.ESTADO AND E.OBJETO = 'TIQUETE'), 'ENVIADO A MESA DE SERVICIO') AS ESTADO," +
                                   " SC.NOMBRE_EMPRESA, SC.NOMBRE_CLIENTE, APELLIDO_CLIENTE, SC.NUMERO_CONTRATO, SC.CORREO_ELECTRONICO, SC.TELEFONO_EMPRESA," +
                                   " SC.EXTENSION_EMPRESA, SC.LUGAR_DE_ATENCION, SC.DETALLE, SC.FECHA_REGISTRO, SC.MARCA, SC.MODELO, SC.SERIE_EQUIPO" +
                                   " FROM TIQUETE SC WHERE NOMBRE_EMPRESA = '" + Empresa + "' AND  SC.ESTADO IN (12) ORDER BY SC.FECHA_REGISTRO DESC";


                }
                else if (Estado == "Todos")
                {
                    queryString = "SELECT DISTINCT '0',SC.ID AS TIQUETE, " +
                                   " ISNULL((SELECT E.NOMBRE FROM ESTADOS E WHERE E.VALOR = SC.ESTADO AND E.OBJETO = 'TIQUETE'), 'ENVIADO A MESA DE SERVICIO') AS ESTADO," +
                                   " SC.NOMBRE_EMPRESA, SC.NOMBRE_CLIENTE, APELLIDO_CLIENTE, SC.NUMERO_CONTRATO, SC.CORREO_ELECTRONICO, SC.TELEFONO_EMPRESA," +
                                   " SC.EXTENSION_EMPRESA, SC.LUGAR_DE_ATENCION, SC.DETALLE, SC.FECHA_REGISTRO, SC.MARCA, SC.MODELO, SC.SERIE_EQUIPO" +
                                   " FROM TIQUETE SC WHERE NOMBRE_EMPRESA = '" + Empresa + "'  ORDER BY SC.FECHA_REGISTRO DESC";

                }


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Solicitud_Cliente LaSolicitud = new ProyectoMesaDeServicioV2.Models.Solicitud_Cliente();

                        LaSolicitud.Id = int.Parse(reader[0].ToString());
                        //LaSolicitud.Id = int.Parse(reader[0].ToString());
                        LaSolicitud.IdTiquete = reader[1].ToString();
                        LaSolicitud.EstadoTiquete = reader[2].ToString().ToUpper();
                        LaSolicitud.NombreDeEmpresa = reader[3].ToString().ToUpper();
                        LaSolicitud.NombreDelCliente = reader[4].ToString().ToUpper();
                        LaSolicitud.ApellidoDelCliente = reader[5].ToString().ToUpper();
                        LaSolicitud.NumeroDeContrato = reader[6].ToString();
                        LaSolicitud.CorreoElectronico = reader[7].ToString();
                        LaSolicitud.TelefonoEmpresa = reader[8].ToString();
                        LaSolicitud.ExtensionEmpresa = reader[9].ToString();
                        LaSolicitud.LugarDeAtencion = reader[10].ToString();
                        LaSolicitud.Detalle = reader[11].ToString();
                        LaSolicitud.FechaRegistro = DateTime.Parse(reader[12].ToString());
                        LaSolicitud.Marca = reader[13].ToString();
                        LaSolicitud.Modelo = reader[14].ToString();
                        LaSolicitud.Serie = reader[15].ToString();
                        LaListaDeClientes.Add(LaSolicitud);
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
    }
}
