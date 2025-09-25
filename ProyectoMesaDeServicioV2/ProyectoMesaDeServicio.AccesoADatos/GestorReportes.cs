using ProyectoMesaDeServicioV2.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.AccesoADatos
{
   public class GestorReportes
    {
        static String Report = ConfigurationManager.ConnectionStrings["ReporteConnection"].ConnectionString;
        
        public SqlConnection conexion = new SqlConnection(Report);
        public List<Models.Reporte_Historial> Historial_Tiquete(int Tiquete)
        {
            List<ProyectoMesaDeServicioV2.Models.Reporte_Historial> LaListaDeDuevelta = new List<ProyectoMesaDeServicioV2.Models.Reporte_Historial>();
            try
            {

                //String queryString = "EXECUTE OBTENER_HISTORIAL ?";
                conexion.Open();
                SqlCommand cmd = new SqlCommand("OBTENER_HISTORIAL", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

               
                var Tiquet = new SqlParameter("@TIQUETE", SqlDbType.Int) { Value = Tiquete };

              
                cmd.Parameters.Add(Tiquet);

                cmd.ExecuteNonQuery();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Reporte_Historial ElReporteBuscado = new ProyectoMesaDeServicioV2.Models.Reporte_Historial();

                   
                        ElReporteBuscado.ADJUNTOS = reader[0].ToString();
                        ElReporteBuscado.CANT_ADJUNTOS = Int32.Parse(reader[1].ToString());
                        ElReporteBuscado.CLIENTE = reader[2].ToString();
                        ElReporteBuscado.VALOR_ACTUAL = reader[3].ToString();
                        ElReporteBuscado.DETALLE = reader[4].ToString();
                        ElReporteBuscado.OBSERVACION = reader[5].ToString();
                        ElReporteBuscado.NOMBRE = reader[6].ToString();
                        ElReporteBuscado.FECHA_REGISTRO = reader[7].ToString();
                        ElReporteBuscado.Id_Observacion = reader[8].ToString();

                        //ElReporteBuscado.TELEFONO = reader[5].ToString();
                        //ElReporteBuscado.CORREO = reader[6].ToString();
                        //ElReporteBuscado.MODELO = reader[7].ToString();
                        //ElReporteBuscado.SERIE = reader[8].ToString();

                        //ElReporteBuscado.VALOR_ANTERIOR = reader[10].ToString();
                        //ElReporteBuscado.LATITUD = Decimal.Parse(reader[12].ToString());
                        //ElReporteBuscado.LONGITUD = Decimal.Parse(reader[13].ToString());
                        //ElReporteBuscado.NUMERO = Int32.Parse(reader[15].ToString());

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
        public List<Models.Reporte_Mensual> Reporte_Mensual(DateTime FechaInicial, DateTime FechaFinal, string Filtro)
        {
            List<ProyectoMesaDeServicioV2.Models.Reporte_Mensual> LaListaDeDuevelta = new List<ProyectoMesaDeServicioV2.Models.Reporte_Mensual>();
            try
            {

                //String queryString = "EXECUTE OBTENER_HISTORIAL ?";
                conexion.Open();
                SqlCommand cmd = new SqlCommand("OBTENER_TIQUETES_X_ESTADO", conexion);
                cmd.CommandType = CommandType.StoredProcedure;


                var Fecha_Inicial = new SqlParameter("@FechaInicio", SqlDbType.DateTime) { Value = FechaInicial };
                var Fecha_Final = new SqlParameter("@FechaFinal", SqlDbType.DateTime) { Value = FechaFinal };
                var Filtro_Estado = new SqlParameter("@Estados", SqlDbType.VarChar) { Value = Filtro };


                cmd.Parameters.Add(Fecha_Inicial);
                cmd.Parameters.Add(Fecha_Final);
                cmd.Parameters.Add(Filtro_Estado);

                cmd.ExecuteNonQuery();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Reporte_Mensual ElReporteBuscado = new ProyectoMesaDeServicioV2.Models.Reporte_Mensual();

                        ElReporteBuscado.TIQUETE= reader[0].ToString();
                        ElReporteBuscado.CLIENTE = reader[1].ToString();
                        ElReporteBuscado.FECHA_REGISTRO = reader[2].ToString();
                        ElReporteBuscado.FECHA_CIERRE = reader[3].ToString();
                        ElReporteBuscado.DURACION = reader[4].ToString();
                        ElReporteBuscado.DIVISION = reader[5].ToString();
                        ElReporteBuscado.ESTADO = reader[6].ToString();
                        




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
        public List<Models.Reporte_Tiquete> Reporte_Tiquete(int Tiquete)
        {
            List<ProyectoMesaDeServicioV2.Models.Reporte_Tiquete> LaListaDeDuevelta = new List<ProyectoMesaDeServicioV2.Models.Reporte_Tiquete>();
            try
            {

                //String queryString = "EXECUTE OBTENER_HISTORIAL ?";
                conexion.Open();
                SqlCommand cmd = new SqlCommand("OBTENER_HISTORIAL_X_TIQUETE", conexion);
                cmd.CommandType = CommandType.StoredProcedure;


                var Tiquet = new SqlParameter("@ID_TIQUETE", SqlDbType.Int) { Value = Tiquete };


                cmd.Parameters.Add(Tiquet);

                cmd.ExecuteNonQuery();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Reporte_Tiquete ElReporteBuscado = new ProyectoMesaDeServicioV2.Models.Reporte_Tiquete();

                        ElReporteBuscado.Nombre = reader[0].ToString();
                        ElReporteBuscado.Area = reader[1].ToString();
                        ElReporteBuscado.Duracion = reader[2].ToString();
                        ElReporteBuscado.Division = reader[3].ToString();
                        ElReporteBuscado.Estado = reader[4].ToString();
                     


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

        public List<Models.Reporte_Seguimiento> Reporte_Seguimiento()
        {
            List<ProyectoMesaDeServicioV2.Models.Reporte_Seguimiento> LaListaDeDuevelta = new List<ProyectoMesaDeServicioV2.Models.Reporte_Seguimiento>();
            try
            {

                //String queryString = "EXECUTE OBTENER_HISTORIAL ?";
                conexion.Open();
                SqlCommand cmd = new SqlCommand("OBTENER_TIQUETES_ESTADO_CUMPLIMIENTO", conexion);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.ExecuteNonQuery();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Reporte_Seguimiento ElReporteBuscado = new ProyectoMesaDeServicioV2.Models.Reporte_Seguimiento();

                        ElReporteBuscado.Tiquete = reader[0].ToString();
                        ElReporteBuscado.Cliente = reader[1].ToString();
                        ElReporteBuscado.Fecha_Solicitud = reader[2].ToString();
                        ElReporteBuscado.Fecha_Entrega = reader[3].ToString();
                        ElReporteBuscado.Division = reader[4].ToString();
                        ElReporteBuscado.Responsable = reader[5].ToString();
                        ElReporteBuscado.Dias_Faltantes = reader[6].ToString();
                        ElReporteBuscado.Estado_Cumplimiento = reader[7].ToString();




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

        public List<Models.ReporteGeneralTiquete> Reporte_General_Tiquetes()
        {
            List<ProyectoMesaDeServicioV2.Models.ReporteGeneralTiquete> LaListaDeDuevelta = new List<ProyectoMesaDeServicioV2.Models.ReporteGeneralTiquete>();
            try
            {

                //String queryString = "EXECUTE OBTENER_HISTORIAL ?";
                conexion.Open();
                SqlCommand cmd = new SqlCommand("OBTENER_DETALLE_TIQUETES", conexion);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.ExecuteNonQuery();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.ReporteGeneralTiquete ElReporteBuscado = new ProyectoMesaDeServicioV2.Models.ReporteGeneralTiquete();

                        ElReporteBuscado.Cliente = reader[0].ToString();
                        ElReporteBuscado.Tiquete = reader[1].ToString();
                        ElReporteBuscado.Estado = reader[2].ToString();
                        ElReporteBuscado.Fecha_Registro = reader[3].ToString();
                        ElReporteBuscado.Fecha_Cierre = reader[4].ToString();
                        ElReporteBuscado.Tecnico_Asignado = reader[5].ToString();
                        ElReporteBuscado.Observacion = reader[6].ToString();
                        ElReporteBuscado.Unidad_Negocio = reader[7].ToString();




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

        public List<Models.Reporte_Productividad> Reporte_Productividad(DateTime FechaInicial, DateTime FechaFinal)
        {
            List<ProyectoMesaDeServicioV2.Models.Reporte_Productividad> LaListaDeDuevelta = new List<ProyectoMesaDeServicioV2.Models.Reporte_Productividad>();
            try
            {

                //String queryString = "EXECUTE OBTENER_HISTORIAL ?";
                conexion.Open();
                SqlCommand cmd = new SqlCommand("OBTENER_TIQUETES_ESTADO_PRODUCTIVIDAD", conexion);
                cmd.CommandType = CommandType.StoredProcedure;


                var Fecha_Inicial = new SqlParameter("@FechaIni ", SqlDbType.DateTime) { Value = FechaInicial };
                var Fecha_Final = new SqlParameter("@FechaFin", SqlDbType.DateTime) { Value = FechaFinal };


                cmd.Parameters.Add(Fecha_Inicial);
                cmd.Parameters.Add(Fecha_Final);

                cmd.ExecuteNonQuery();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Reporte_Productividad ElReporteBuscado = new ProyectoMesaDeServicioV2.Models.Reporte_Productividad();

                        ElReporteBuscado.Usuario = reader[0].ToString();
                        ElReporteBuscado.Tiquetes_Procesados = reader[1].ToString();
                        ElReporteBuscado.Duracion_Promedio = reader[2].ToString();
 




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

        public List<Models.Reporte_Encuesta> Reporte_Encuesta(DateTime FechaInicial, DateTime FechaFinal)
        {
            List<ProyectoMesaDeServicioV2.Models.Reporte_Encuesta> LaListaDeDuevelta = new List<ProyectoMesaDeServicioV2.Models.Reporte_Encuesta>();
            try
            {

                //String queryString = "EXECUTE OBTENER_HISTORIAL ?";
                conexion.Open();
                SqlCommand cmd = new SqlCommand("OBTENER_REPORTE_ENCUESTAS", conexion);
                cmd.CommandType = CommandType.StoredProcedure;


                var Fecha_Inicial = new SqlParameter("@FechaIni ", SqlDbType.DateTime) { Value = FechaInicial };
                var Fecha_Final = new SqlParameter("@FechaFin", SqlDbType.DateTime) { Value = FechaFinal };


                cmd.Parameters.Add(Fecha_Inicial);
                cmd.Parameters.Add(Fecha_Final);

                cmd.ExecuteNonQuery();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Reporte_Encuesta ElReporteBuscado = new ProyectoMesaDeServicioV2.Models.Reporte_Encuesta();

                        ElReporteBuscado.Nombre_Cliente = reader[0].ToString();
                        ElReporteBuscado.Nombre_Contacto = reader[1].ToString();
                        ElReporteBuscado.Telefono = reader[2].ToString();
                        ElReporteBuscado.Correo = reader[3].ToString();
                        ElReporteBuscado.Division = reader[4].ToString();
                        ElReporteBuscado.Detalle = reader[5].ToString();
                        ElReporteBuscado.Fecha_Cierre = reader[6].ToString();
                        ElReporteBuscado.Tiquete = reader[7].ToString();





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
        public List<Models.Tiquete> ObtenerTiquetesPorTipoAsesor(DateTime FechaDeInicio, DateTime FechaFinal)
        {
            List<Models.Tiquete> LaListaDeDuevelta = new List<Models.Tiquete>();
            try
            {

                //String queryString = "EXECUTE OBTENER_HISTORIAL ?";
                conexion.Open();
                SqlCommand cmd = new SqlCommand("OBTENER_RESUMEN_TIQUETES_ASESOR", conexion);
                cmd.CommandType = CommandType.StoredProcedure;


                var Fecha_Inicial = new SqlParameter("@FechaIni ", SqlDbType.DateTime) { Value = FechaDeInicio };
                var Fecha_Final = new SqlParameter("@FechaFin", SqlDbType.DateTime) { Value = FechaFinal };


                cmd.Parameters.Add(Fecha_Inicial);
                cmd.Parameters.Add(Fecha_Final);

                cmd.ExecuteNonQuery();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Tiquete ElReporteBuscado = new ProyectoMesaDeServicioV2.Models.Tiquete();

                        ElReporteBuscado.NombreDeEmpresa = reader[0].ToString();
                        ElReporteBuscado.NombreDeEmpresa = reader[1].ToString();
                        ElReporteBuscado.Id = int.Parse(reader[2].ToString());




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

        public List<Models.Tiquete> ObtenerTiquetesPorDuracion(DateTime FechaDeInicio, DateTime FechaFinal)
        {
            List<Models.Tiquete> LaListaDeDuevelta = new List<Models.Tiquete>();
            try
            {

                //String queryString = "EXECUTE OBTENER_HISTORIAL ?";
                conexion.Open();
                SqlCommand cmd = new SqlCommand("OBTENER_PROMEDIO_ATENCION", conexion);
                cmd.CommandType = CommandType.StoredProcedure;


                var Fecha_Inicial = new SqlParameter("@FechaIni ", SqlDbType.DateTime) { Value = FechaDeInicio };
                var Fecha_Final = new SqlParameter("@FechaFin", SqlDbType.DateTime) { Value = FechaFinal };


                cmd.Parameters.Add(Fecha_Inicial);
                cmd.Parameters.Add(Fecha_Final);

                cmd.ExecuteNonQuery();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Tiquete ElReporteBuscado = new ProyectoMesaDeServicioV2.Models.Tiquete();


                        ElReporteBuscado.NombreDeEmpresa = reader[0].ToString();
                        ElReporteBuscado.Id = int.Parse(reader[1].ToString());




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
        public List<Models.Tiquete> ObtenerTiquetesPorDivision(DateTime FechaDeInicio, DateTime FechaFinal, String Estado)
        {
            List<Models.Tiquete> LaListaDeDuevelta = new List<Models.Tiquete>();
            try
            {

                //String queryString = "EXECUTE OBTENER_HISTORIAL ?";
                conexion.Open();
                SqlCommand cmd = new SqlCommand("OBTENER_RESUMEN_TIQUETES_X_DIVISION", conexion);
                cmd.CommandType = CommandType.StoredProcedure;


                var Fecha_Inicial = new SqlParameter("@FechaIni ", SqlDbType.DateTime) { Value = FechaDeInicio };
                var Fecha_Final = new SqlParameter("@FechaFin", SqlDbType.DateTime) { Value = FechaFinal };
                var Status = new SqlParameter("@Estado", SqlDbType.VarChar) { Value = Estado };


                cmd.Parameters.Add(Fecha_Inicial);
                cmd.Parameters.Add(Fecha_Final);
                cmd.Parameters.Add(Status);

                cmd.ExecuteNonQuery();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Tiquete ElReporteBuscado = new ProyectoMesaDeServicioV2.Models.Tiquete();

                        ElReporteBuscado.NombreDeEmpresa = reader[0].ToString();
                        ElReporteBuscado.Id = int.Parse(reader[1].ToString());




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
        public List<Models.Tiquete> ObtenerTiquetesAbiertosyCerrados(DateTime FechaDeInicio, DateTime FechaFinal)
        {
            List<Models.Tiquete> LaListaDeDuevelta = new List<Models.Tiquete>();
            try
            {

                //String queryString = "EXECUTE OBTENER_HISTORIAL ?";
                conexion.Open();
                SqlCommand cmd = new SqlCommand("OBTENER_RESUMEN_TIQUETES_ESTADO", conexion);
                cmd.CommandType = CommandType.StoredProcedure;


                var Fecha_Inicial = new SqlParameter("@FechaIni ", SqlDbType.DateTime) { Value = FechaDeInicio };
                var Fecha_Final = new SqlParameter("@FechaFin", SqlDbType.DateTime) { Value = FechaFinal };


                cmd.Parameters.Add(Fecha_Inicial);
                cmd.Parameters.Add(Fecha_Final);

                cmd.ExecuteNonQuery();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Tiquete ElReporteBuscado = new ProyectoMesaDeServicioV2.Models.Tiquete();

                        ElReporteBuscado.NombreDeEmpresa = reader[0].ToString();
                        ElReporteBuscado.Id = int.Parse(reader[1].ToString());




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
        public int ObtenerIdUsuario(String USUARIO)
        {
            int AtenderTiquete = 0;
            try
            {
                String queryString = "SELECT ID FROM USUARIOS WHERE  NOMBRE + ' ' + APELLIDOS ='" + USUARIO + "'";
                conexion.Open();
                SqlCommand ConexionABaseDeDatos = new SqlCommand(queryString, conexion);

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
        public List<Models.HistorialTiquetesFSE> ObtenerHistorialFSE(DateTime FechaDeInicio, DateTime FechaFinal,int IdUsuario)
        {
            List<Models.HistorialTiquetesFSE> LaListaDeDuevelta = new List<Models.HistorialTiquetesFSE>();
            try
            {

               
                conexion.Open();
                SqlCommand cmd = new SqlCommand("OBTENER_TIQUETES_DETALLE_PRODUCTIVIDAD", conexion);
                cmd.CommandType = CommandType.StoredProcedure;


                var Fecha_Inicial = new SqlParameter("@FechaIni", SqlDbType.DateTime) { Value = FechaDeInicio };
                var Fecha_Final = new SqlParameter("@FechaFin", SqlDbType.DateTime) { Value = FechaFinal };
                var UsuarioId = new SqlParameter("@FK_ID_USUARIO", SqlDbType.Int) { Value = IdUsuario };


                cmd.Parameters.Add(Fecha_Inicial);
                cmd.Parameters.Add(Fecha_Final);
                cmd.Parameters.Add(UsuarioId);
               

                cmd.ExecuteNonQuery();

                

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.HistorialTiquetesFSE ElReporteBuscado = new ProyectoMesaDeServicioV2.Models.HistorialTiquetesFSE();

                        
                        ElReporteBuscado.Tiquete = reader[0].ToString();
                        ElReporteBuscado.Caso_Externo = reader[1].ToString();
                        ElReporteBuscado.Fecha_Registro = reader[2].ToString();
                        ElReporteBuscado.Duracion_Tiquete = reader[3].ToString();
                        ElReporteBuscado.Tipo_Peticion = reader[4].ToString();
                        ElReporteBuscado.Titulo = reader[5].ToString();
                        ElReporteBuscado.Detalle = reader[6].ToString();
                    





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
    }
}
