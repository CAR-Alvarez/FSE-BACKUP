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
    public class GestorDeInformesDeTecnico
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
        public List<Models.InformeDelTecnico> ObtenerInformes(int IdTiquete)
        {

            List<Models.InformeDelTecnico> LaListaDeInformes = new List<Models.InformeDelTecnico>();
            try
            {
                String queryString = "SELECT ID, DETALLE_DEL_SERVICIO, OBSERVACIONES_TECNICO, FIRMA_CLIENTE"+
      ", FECHA_HORA, FK_ID_TECNICO, FK_NUMERO_TIQUETE, ESTADO, TIPO_REGISTRO, VALIDACION_FIRMA,DOCUMENTO_FINALIZACION FROM INFORME_TIQUETE WHERE FK_NUMERO_TIQUETE='" + IdTiquete+"';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.InformeDelTecnico ElInforme = new ProyectoMesaDeServicioV2.Models.InformeDelTecnico();
                        ElInforme.Id = int.Parse(reader[0].ToString());
                        ElInforme.Detalle = reader[1].ToString().ToUpper();
                        ElInforme.ObservacionDelTecnico = reader[2].ToString().ToUpper();
                        ElInforme.FirmaCliente = reader[3].ToString();
                        ElInforme.FechaDeRegistro = DateTime.Parse(reader[4].ToString());
                        ElInforme.IdTecnico = int.Parse(reader[5].ToString());
                        ElInforme.IdTiquete = int.Parse(reader[6].ToString());
                        ElInforme.Estado = int.Parse(reader[7].ToString());
                        ElInforme.TipoDeRegistro = reader[8].ToString().ToUpper();
                        ElInforme.ValidacionDeFirma = Boolean.Parse(reader[9].ToString());
                        ElInforme.DocumentoDeFinalizacion = reader[10].ToString();
                        LaListaDeInformes.Add(ElInforme);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeInformes;
        }

        public void Agregar(ProyectoMesaDeServicioV2.Models.InformeDelTecnico ElNuevoInforme)
        {

            String Respuesta = "";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "{call REGISTRAR_INFORME_TECNICO(?,?,?,?,?,?,?,?,?,?,?,?)}";

            OleDbParameter DetalleDeServicio = new OleDbParameter("DETALLE_DEL_SERVICIO", DbType.String);
            OleDbParameter Observaciones = new OleDbParameter("OBSERVACIONES_TECNICO", DbType.String);
            OleDbParameter TipoDeRegistro = new OleDbParameter("TIPO_REGISTRO", DbType.String);
            OleDbParameter ValidacionDeFirma = new OleDbParameter("VALIDACION_FIRMA", DbType.Boolean);
            OleDbParameter FirmaDeCliente = new OleDbParameter("FIRMA_CLIENTE", DbType.String);
            OleDbParameter DocumentoFinalizacion = new OleDbParameter("DOCUMENTO_FINALIZACION", DbType.String);
            OleDbParameter FechaDeRegistro = new OleDbParameter("FECHA_HORA", DbType.DateTime);
            OleDbParameter IdTecnico = new OleDbParameter("FK_ID_TECNICO", DbType.Int64);
            OleDbParameter IdTiquete = new OleDbParameter("FK_NUMERO_TIQUETE", DbType.Int64);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);
            OleDbParameter SerieEntrante = new OleDbParameter("SERIE_ENTRANTE", DbType.String);
            OleDbParameter SerieSaliente = new OleDbParameter("SERIE_SALIENTE", DbType.String);


            DetalleDeServicio.Value = ElNuevoInforme.Detalle;
            Observaciones.Value = ElNuevoInforme.ObservacionDelTecnico;
            TipoDeRegistro.Value = ElNuevoInforme.TipoDeRegistro;
            ValidacionDeFirma.Value = ElNuevoInforme.ValidacionDeFirma;
            FirmaDeCliente.Value = ElNuevoInforme.FirmaCliente;
            DocumentoFinalizacion.Value = ElNuevoInforme.DocumentoDeFinalizacion;
            FechaDeRegistro.Value = ElNuevoInforme.FechaDeRegistro;
            IdTecnico.Value = ElNuevoInforme.IdTecnico;
            IdTiquete.Value = ElNuevoInforme.IdTiquete;
            Estado.Value = ElNuevoInforme.Estado;
            SerieEntrante.Value = ElNuevoInforme.SerieEntrante;
            SerieSaliente.Value = ElNuevoInforme.SerieSaliente;


            cmd.Parameters.Add(DetalleDeServicio);
            cmd.Parameters.Add(Observaciones);
            cmd.Parameters.Add(TipoDeRegistro);
            cmd.Parameters.Add(ValidacionDeFirma);
            cmd.Parameters.Add(FirmaDeCliente);
            cmd.Parameters.Add(DocumentoFinalizacion);
            cmd.Parameters.Add(FechaDeRegistro);
            cmd.Parameters.Add(IdTecnico);
            cmd.Parameters.Add(IdTiquete);
            cmd.Parameters.Add(Estado);
            cmd.Parameters.Add(SerieEntrante);
            cmd.Parameters.Add(SerieSaliente);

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

        public List<Models.Models_TiquetesTerminados.TiquetesTerminados> ObtenerTiquetesTerminadosAPI(int IdTecnico)
        {
            List<Models.Models_TiquetesTerminados.TiquetesTerminados> LaListaDeTerminados = new List<Models.Models_TiquetesTerminados.TiquetesTerminados>();
            try
            {

                String queryString = " SELECT Distinct(i.FK_NUMERO_TIQUETE),i.FECHA_HORA,TIQUETE.ESTADO, TIQUETE.LUGAR_DE_ATENCION" +
                                         "  FROM INFORME_TIQUETE i INNER JOIN TIQUETE" +
                                         "  ON TIQUETE.ID = i.FK_NUMERO_TIQUETE" +
                                         " INNER JOIN ESTADOS ON TIQUETE.ESTADO = ESTADOS.VALOR" +
                                         " WHERE (i.FK_ID_TECNICO = '" + IdTecnico + "')" +
                                         " AND (TIQUETE.ESTADO = 12 OR TIQUETE.ESTADO = 10)";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Models.Models_TiquetesTerminados.TiquetesTerminados LaAsignacion = new Models.Models_TiquetesTerminados.TiquetesTerminados();
                        LaAsignacion.Id = int.Parse(reader[0].ToString());
                        LaAsignacion.FechaHora_Informe = DateTime.Parse(reader[1].ToString());
                        LaAsignacion.Estado = int.Parse(reader[2].ToString());
                        LaAsignacion.LugarDeAtencion = reader[3].ToString();

                        LaListaDeTerminados.Add(LaAsignacion);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeTerminados;

        }

        public Models.Models_TiquetesTerminados.TiquetesTerminados ObtenerTiqueteTerminadoAPI(int id)
        {
            Models.Models_TiquetesTerminados.TiquetesTerminados ElTiqueteBuscado = new Models.Models_TiquetesTerminados.TiquetesTerminados();
            try
            {
                String queryString = "SELECT TIQUETE.ID, TIQUETE.NOMBRE_CLIENTE, TIQUETE.APELLIDO_CLIENTE, TIQUETE.NUMERO_CONTRATO" +
                                     "    , TIQUETE.CORREO_ELECTRONICO, TIQUETE.TELEFONO_EMPRESA, TIQUETE.EXTENSION_EMPRESA" +
                                     "    , TIQUETE.LUGAR_DE_ATENCION, TIQUETE.TITULO, TIQUETE.TIPO_PETICION" +
                                     "    , TIQUETE.TIPO_SERVICIO, TIQUETE.FECHA_REGISTRO" +
                                     "    , TIQUETE.FECHA_CIERE, INFORME_TIQUETE.OBSERVACIONES_TECNICO" +
                                     "    , INFORME_TIQUETE.TIPO_REGISTRO,TIQUETE.MARCA, TIQUETE.MODELO, TIQUETE.NUMERO_ACTIVO" +
                                     "    , TIQUETE.DESCRIPCION_EQUIPO, INFORME_TIQUETE.SERIE_ENTRANTE, INFORME_TIQUETE.SERIE_SALIENTE" +
                                     "    FROM TIQUETE INNER JOIN INFORME_TIQUETE" +
                                     "    ON TIQUETE.ID = INFORME_TIQUETE.FK_NUMERO_TIQUETE" +
                                     "    WHERE TIQUETE.ID = '" + id + "';";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDelCliente = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[11].ToString());
                        ElTiqueteBuscado.FechaCierre = DateTime.Parse(reader[12].ToString());
                        ElTiqueteBuscado.ObservacionDelTecnico = reader[13].ToString();
                        ElTiqueteBuscado.TipoDeRegistro = reader[14].ToString();
                        ElTiqueteBuscado.Marca = reader[15].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[16].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeActivo = reader[17].ToString();
                        ElTiqueteBuscado.DescripcionEquipo = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieEntrante = reader[19].ToString();
                        ElTiqueteBuscado.SerieSaliente = reader[20].ToString();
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

        public Models.Models_TiquetesTerminados.TiquetesTerminados ObtenerDetallesTiqueteDiferidoTecnicoAPI(int idTiquete, int idTecnico)
        {
            Models.Models_TiquetesTerminados.TiquetesTerminados ElTiqueteBuscado = new Models.Models_TiquetesTerminados.TiquetesTerminados();
            try
            {
                String queryString = "SELECT INFORME_TIQUETE.ID,TIQUETE.ID, TIQUETE.NOMBRE_CLIENTE, TIQUETE.APELLIDO_CLIENTE, TIQUETE.NUMERO_CONTRATO " +
                                     "   , TIQUETE.CORREO_ELECTRONICO, TIQUETE.TELEFONO_EMPRESA, TIQUETE.EXTENSION_EMPRESA" +
                                     "   , TIQUETE.LUGAR_DE_ATENCION, TIQUETE.TITULO, TIQUETE.TIPO_PETICION" +
                                     "   , TIQUETE.TIPO_SERVICIO, TIQUETE.FECHA_REGISTRO" +
                                     "   , INFORME_TIQUETE.FECHA_HORA, INFORME_TIQUETE.OBSERVACIONES_TECNICO" +
                                     "   , TIQUETE.ESTADO,TIQUETE.MARCA, TIQUETE.MODELO, TIQUETE.NUMERO_ACTIVO" +
                                     "   , TIQUETE.DESCRIPCION_EQUIPO, TIQUETE.SERIE_EQUIPO, INFORME_TIQUETE.DETALLE_DEL_SERVICIO" +
                                     "   FROM TIQUETE INNER JOIN INFORME_TIQUETE" +
                                     "   ON TIQUETE.ID = INFORME_TIQUETE.FK_NUMERO_TIQUETE" +
                                     "   WHERE TIQUETE.ID  = '" + idTiquete + "'AND INFORME_TIQUETE.FK_ID_TECNICO = '" + idTecnico + "'" +
                                     "   Order by INFORME_TIQUETE.ID desc";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTiqueteBuscado.IdInforme = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Id = int.Parse(reader[1].ToString());
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[12].ToString());
                        ElTiqueteBuscado.FechaHora_Informe = DateTime.Parse(reader[13].ToString()); 
                        ElTiqueteBuscado.ObservacionDelTecnico = reader[14].ToString();
                        ElTiqueteBuscado.Estado = int.Parse(reader[15].ToString());
                        ElTiqueteBuscado.Marca = reader[16].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeActivo = reader[18].ToString();
                        ElTiqueteBuscado.DescripcionEquipo = reader[19].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[20].ToString();
                        ElTiqueteBuscado.DetalleInforme = reader[21].ToString();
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

        public Models.Models_TiquetesTerminados.TiquetesTerminados ObtenerDetallesTiqueteDiferidoMesaAPI(int idTiquete, int idTecnico)
        {
            Models.Models_TiquetesTerminados.TiquetesTerminados ElTiqueteBuscado = new Models.Models_TiquetesTerminados.TiquetesTerminados();
            try
            {
                String queryString = "SELECT TIQUETE.ID, TIQUETE.NOMBRE_CLIENTE, TIQUETE.APELLIDO_CLIENTE, TIQUETE.NUMERO_CONTRATO "+
                                     "    , TIQUETE.CORREO_ELECTRONICO, TIQUETE.TELEFONO_EMPRESA, TIQUETE.EXTENSION_EMPRESA " +
                                     "    , TIQUETE.LUGAR_DE_ATENCION, TIQUETE.TITULO, TIQUETE.TIPO_PETICION " +
                                     "    , TIQUETE.TIPO_SERVICIO, TIQUETE.FECHA_REGISTRO " +
                                     "    , TIQUETE.ESTADO,TIQUETE.MARCA, TIQUETE.MODELO, TIQUETE.NUMERO_ACTIVO " +
                                     "    , TIQUETE.DESCRIPCION_EQUIPO, TIQUETE.SERIE_EQUIPO " +
                                     "    FROM TIQUETE INNER JOIN TECNICO_TIQUETE " +
                                     "    ON TIQUETE.ID = TECNICO_TIQUETE.FK_ID_TIQUETE " +
                                     "    WHERE TIQUETE.ID = '" + idTiquete + "' AND TECNICO_TIQUETE.FK_ID_TECNICO = '" + idTecnico + "';";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTiqueteBuscado.Id = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.NombreDelCliente = reader[1].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[11].ToString());
                        ElTiqueteBuscado.Estado = int.Parse(reader[12].ToString());
                        ElTiqueteBuscado.Marca = reader[13].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[14].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeActivo = reader[15].ToString();
                        ElTiqueteBuscado.DescripcionEquipo = reader[16].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[17].ToString();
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

        public Models.Models_TiquetesTerminados.TiquetesTerminados ObtenerDetallesTiqueteEsperaPartesAPI(int idTiquete, int idTecnico)
        {
            Models.Models_TiquetesTerminados.TiquetesTerminados ElTiqueteBuscado = new Models.Models_TiquetesTerminados.TiquetesTerminados();
            try
            {
                String queryString = "SELECT INFORME_TIQUETE.ID,TIQUETE.ID, TIQUETE.NOMBRE_CLIENTE, TIQUETE.APELLIDO_CLIENTE, TIQUETE.NUMERO_CONTRATO "+
                                        " , TIQUETE.CORREO_ELECTRONICO, TIQUETE.TELEFONO_EMPRESA, TIQUETE.EXTENSION_EMPRESA "+
                                        " , TIQUETE.LUGAR_DE_ATENCION, TIQUETE.TITULO, TIQUETE.TIPO_PETICION" +
                                        " , TIQUETE.TIPO_SERVICIO, TIQUETE.FECHA_REGISTRO" +
                                        " , INFORME_TIQUETE.FECHA_HORA, INFORME_TIQUETE.OBSERVACIONES_TECNICO" +
                                        " , TIQUETE.ESTADO,TIQUETE.MARCA, TIQUETE.MODELO, TIQUETE.NUMERO_ACTIVO" +
                                        " , TIQUETE.DESCRIPCION_EQUIPO, TIQUETE.SERIE_EQUIPO, INFORME_TIQUETE.DETALLE_DEL_SERVICIO" +
                                        " FROM TIQUETE INNER JOIN INFORME_TIQUETE" +
                                        " ON TIQUETE.ID = INFORME_TIQUETE.FK_NUMERO_TIQUETE" +
                                        " WHERE TIQUETE.ID  = '" + idTiquete + "'AND INFORME_TIQUETE.FK_ID_TECNICO = '" + idTecnico + "'"+
                                        " Order by INFORME_TIQUETE.ID desc";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElTiqueteBuscado.IdInforme = int.Parse(reader[0].ToString());
                        ElTiqueteBuscado.Id = int.Parse(reader[1].ToString());
                        ElTiqueteBuscado.NombreDelCliente = reader[2].ToString().ToUpper();
                        ElTiqueteBuscado.ApellidoDelCliente = reader[3].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeContrato = reader[4].ToString().ToUpper();
                        ElTiqueteBuscado.CorreoElectronico = reader[5].ToString().ToUpper();
                        ElTiqueteBuscado.TelefonoEmpresa = reader[6].ToString().ToUpper();
                        ElTiqueteBuscado.ExtensionEmpresa = reader[7].ToString().ToUpper();
                        ElTiqueteBuscado.LugarDeAtencion = reader[8].ToString().ToUpper();
                        ElTiqueteBuscado.Titulo = reader[9].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDePeticion = reader[10].ToString().ToUpper();
                        ElTiqueteBuscado.TipoDeServicio = reader[11].ToString().ToUpper();
                        ElTiqueteBuscado.FechaRegistro = DateTime.Parse(reader[12].ToString());
                        ElTiqueteBuscado.FechaHora_Informe = DateTime.Parse(reader[13].ToString());
                        ElTiqueteBuscado.ObservacionDelTecnico = reader[14].ToString();
                        ElTiqueteBuscado.Estado = int.Parse(reader[15].ToString());
                        ElTiqueteBuscado.Marca = reader[16].ToString().ToUpper();
                        ElTiqueteBuscado.Modelo = reader[17].ToString().ToUpper();
                        ElTiqueteBuscado.NumeroDeActivo = reader[18].ToString();
                        ElTiqueteBuscado.DescripcionEquipo = reader[18].ToString().ToUpper();
                        ElTiqueteBuscado.SerieDeEquipo = reader[20].ToString();
                        ElTiqueteBuscado.DetalleInforme = reader[21].ToString();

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

        public Models.InformeDelTecnico ObtenerInformeInsertado(String detalles, String observaciones, String tipoRegistro)
        {

            Models.InformeDelTecnico ElInforme = new Models.InformeDelTecnico();
            try
            {

                String queryString = "EXECUTE OBTENER_INFORME_INSERTADO ?,?,?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);


                var detallesInforme = new OleDbParameter("@DETALLE_DEL_SERVICIO", OleDbType.VarChar) { Value = detalles };
                var observacionInforme = new OleDbParameter("@OBSERVACIONES_TECNICO", OleDbType.VarChar) { Value = observaciones };
                var tipoDeRegistro = new OleDbParameter("@TIPO_REGISTRO", OleDbType.VarChar) { Value = tipoRegistro };

                ConexionABaseDeDatos.Parameters.Add(detallesInforme);
                ConexionABaseDeDatos.Parameters.Add(observacionInforme);
                ConexionABaseDeDatos.Parameters.Add(tipoDeRegistro);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ElInforme.Id = int.Parse(reader[0].ToString());
                     
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return ElInforme;
        }
    }
}
