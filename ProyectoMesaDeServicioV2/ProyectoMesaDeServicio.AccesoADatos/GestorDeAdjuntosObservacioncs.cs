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
    public class GestorDeAdjuntosObservacioncs
    {

        static String Cadena = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);

        static String CadenaHistorial = ConfigurationManager.ConnectionStrings["HistorialConection"].ConnectionString;
        public OleDbConnection conexionHistorial = new OleDbConnection(CadenaHistorial);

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

        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerAdjuntosTecnico(int idTiquete)
        {
            List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeTecnicos = new List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion>();

            try
            {
                String queryString = " SELECT DISTINCT T.NOMBRE+' '+T.APELLIDOS AS TECNICO,FK_ID_TECNICO AS ID_TECNICO " +
                                     " FROM OBSERVACIONES O" +
                                     " JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID" +
                                     " WHERE  O.ESTADO=1 AND O.FK_ID_TIQUETE = " + idTiquete + "";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion ElTecnico = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();

                        ElTecnico.NombreTecnico = reader[0].ToString();
                        ElTecnico.idTecnico = Convert.ToInt32(reader[1].ToString());


                        LaListaDeTecnicos.Add(ElTecnico);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTecnicos;

        }

        //
        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerObservacionesDelTecnico(int idtecnico, int idTiquete)
        {

            List<Models.AdjuntoObservacion> LaListaDeObservaciones = new List<Models.AdjuntoObservacion>();
            try
            {
                //String queryString = "SELECT O.FK_ID_TIQUETE AS TIQUETE,T.NOMBRE+' '+T.APELLIDOS AS TECNICO,O.OBSERVACION, "+
                //                       " case when AO.ADJUNTO <> '' then 'SI'" +
                //                       "  when AO.ADJUNTO = '' then 'NO'" +
                //                       " END AS ADJUNTO ,O.FECHA_HORA AS FECHA_OBSERVACION,AO.ID, " +
                //                       " CASE WHEN TI.ESTADO = 10 THEN(SELECT[OBSERVACIONES_TECNICO] FROM INFORME_TIQUETE WHERE FK_NUMERO_TIQUETE = "+idTiquete+")" +
                //                       " WHEN TI.ESTADO <> 10 THEN ''" +
                //                       " END AS DETALLE_CIERRE" +
                //                       " FROM ADJUNTOS_OBSERVACIONES AO" +
                //                       " JOIN OBSERVACIONES O ON O.ID = AO.FK_ID_OBSERVACION" +
                //                       " JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID" +
                //                       " INNER JOIN TIQUETE TI ON TI.ID = O.FK_ID_TIQUETE"+
                //                       " WHERE O.FK_ID_TECNICO = " + idtecnico + " and O.FK_ID_TIQUETE = " + idTiquete + "";


                String queryString = "SELECT O.FK_ID_TIQUETE AS TIQUETE,T.NOMBRE+' '+T.APELLIDOS AS TECNICO,O.OBSERVACION, " +
                                     "CASE WHEN (SELECT COUNT(*) FROM ADJUNTOS_OBSERVACIONES WHERE FK_ID_OBSERVACION = O.ID) > 0 THEN 'SI'  ELSE 'NO' END AS ADJUNTO, " +
                                     "O.FECHA_HORA AS FECHA_OBSERVACION, O.ID, " +
                                     " CASE WHEN TI.ESTADO IN (10,12) THEN(SELECT TOP 1 ISNULL(OBSERVACIONES_TECNICO,'') FROM INFORME_TIQUETE WHERE FK_NUMERO_TIQUETE = " + idTiquete + "  AND FK_ID_TECNICO = " + idtecnico + ")" +
                                     " WHEN TI.ESTADO <> 10 THEN '' END AS DETALLE_CIERRE " +
                                     "FROM OBSERVACIONES O JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID " +
                                     "INNER JOIN TIQUETE TI ON TI.ID = O.FK_ID_TIQUETE WHERE O.ESTADO=1 AND O.FK_ID_TECNICO = " + idtecnico + " AND O.FK_ID_TIQUETE = " + idTiquete;


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();
                        Observacion.idTiquete = int.Parse(reader[0].ToString());
                        Observacion.NombreTecnico = reader[1].ToString().ToUpper();
                        Observacion.Observacion = reader[2].ToString().ToUpper();
                        Observacion.Adjunto = reader[3].ToString().ToUpper();
                        Observacion.FECHAHORA_ADJUNTO = DateTime.Parse(reader[4].ToString());
                        Observacion.Id = int.Parse(reader[5].ToString());
                        Observacion.DetalleCierre = reader[6].ToString();


                        LaListaDeObservaciones.Add(Observacion);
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

        //public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerObservacionesDelTecnico(int id)
        //{

        //    List<Models.AdjuntoObservacion> LaListaDeObservaciones = new List<Models.AdjuntoObservacion>();
        //    try
        //    {
        //        String queryString = "SELECT ADJUNTO" +
        //                                " FROM ADJUNTOS_OBSERVACIONES " +
        //                                " WHERE ID = " + id +"";
        //        conexion.Open();
        //        OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

        //        OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
        //        while (reader.Read())
        //        {
        //            if (reader[0] != null)
        //            {

        //                ProyectoMesaDeServicioV2.Models.AdjuntoObservacion Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();

        //                Observacion.Adjunto = reader[0].ToString().ToUpper();

        //                LaListaDeObservaciones.Add(Observacion);
        //            }
        //        }
        //        conexion.Close();
        //    }
        //    catch (Exception e)
        //    {
        //        e.Message.ToString();
        //    }
        //    return LaListaDeObservaciones;
        //}
        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerArchivoDeObservacion(int id)
        {

            List<Models.AdjuntoObservacion> LaListaDeObservaciones = new List<Models.AdjuntoObservacion>();
            try
            {
                String queryString =  @"SELECT  CASE WHEN ADJUNTO LIKE 'image/png%' THEN SUBSTRING(ADJUNTO,11,LEN(ADJUNTO)) 
                                         WHEN ADJUNTO LIKE 'image/jpeg%' THEN SUBSTRING(ADJUNTO,12,LEN(ADJUNTO))   
                                         WHEN ADJUNTO LIKE 'application/pdf%' THEN SUBSTRING(ADJUNTO,17,LEN(ADJUNTO))   
                                         WHEN ADJUNTO LIKE 'audio/mpeg%' THEN SUBSTRING(ADJUNTO,12,LEN(ADJUNTO))   
                                         WHEN ADJUNTO LIKE '%application/vnd.openxmlformats-officedocument.wordprocessingml.document,%' THEN SUBSTRING(ADJUNTO,73,LEN(ADJUNTO))    
                                         -- WHEN ADJUNTO LIKE '%spreadsheetml.sheet%' THEN SUBSTRING(ADJUNTO,20,LEN(ADJUNTO))   
                                         WHEN ADJUNTO LIKE '%application/msword%' THEN SUBSTRING(ADJUNTO,19,LEN(ADJUNTO))   
                                         WHEN ADJUNTO LIKE '%application/vnd.ms-excel%' THEN SUBSTRING(ADJUNTO,26,LEN(ADJUNTO))   
                                         WHEN ADJUNTO LIKE 'text/plain%' THEN SUBSTRING(ADJUNTO,12,LEN(ADJUNTO))   
                                         WHEN ADJUNTO LIKE 'image/webp%' THEN SUBSTRING(ADJUNTO,12,LEN(ADJUNTO))    
                                         WHEN ADJUNTO LIKE 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet%' THEN SUBSTRING(ADJUNTO,67,LEN(ADJUNTO))   
                                         WHEN ADJUNTO LIKE 'application/vnd.oasis.opendocument.spreadsheet,%' THEN SUBSTRING(ADJUNTO,48,LEN(ADJUNTO))   
                                         END AS CORREGIDO, NOMBRE,   
                                         CASE WHEN ADJUNTO LIKE 'image/png%' THEN '.png'   
                                         WHEN ADJUNTO LIKE 'image/jpeg%' THEN '.jpeg'   
                                         WHEN ADJUNTO LIKE 'application/pdf%' THEN '.pdf'   
                                         WHEN ADJUNTO LIKE 'audio/mpeg%' THEN '.mp3'   
                                         WHEN ADJUNTO LIKE '%wordprocessingml.document%' THEN '.docx'   
                                         WHEN ADJUNTO LIKE '%spreadsheetml.sheet%' THEN '.xlsx'   
                                         WHEN ADJUNTO LIKE '%application/msword%' THEN '.doc'   
                                         WHEN ADJUNTO LIKE '%application/vnd.ms-excel%' THEN '.xls'    
                                         WHEN ADJUNTO LIKE 'text/plain%' THEN '.txt'   
                                         WHEN ADJUNTO LIKE 'image/webp%' THEN '.webp'   
                                         WHEN ADJUNTO LIKE 'application/vnd.oasis%' THEN '.ods'   
                                         END AS EXTENSION   
                                         FROM ADJUNTOS_OBSERVACIONES    
                                         WHERE ID = " +  id;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();

                        Observacion.Adjunto = reader[0].ToString();
                        Observacion.Nombre = reader[1].ToString();
                        Observacion.Extension = reader[2].ToString();

                        LaListaDeObservaciones.Add(Observacion);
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

        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerObservaciones_DelTecnico(int idtecnico, int idTiquete)
        {

            List<Models.AdjuntoObservacion> LaListaDeObservaciones = new List<Models.AdjuntoObservacion>();
            try
            {
                String queryString = "SELECT O.FK_ID_TIQUETE AS TIQUETE,T.NOMBRE+' '+T.APELLIDOS AS TECNICO,O.OBSERVACION, " +
                                      "  case when O.OBSERVACION <> '' then 'NO'  END AS ADJUNTO ," +
                                      "  O.FECHA_HORA AS FECHA_OBSERVACION,O.ID" +
                                      "  ,CASE WHEN TI.ESTADO = 10 THEN(SELECT[OBSERVACIONES_TECNICO] FROM INFORME_TIQUETE WHERE FK_NUMERO_TIQUETE = 16158) WHEN TI.ESTADO <> 10 THEN '' END AS DETALLE_CIERRE" +
                                      " FROM OBSERVACIONES O" +
                                      " JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID" +
                                      " INNER JOIN TIQUETE TI ON TI.ID = O.FK_ID_TIQUETE" +
                                      " WHERE O.ESTADO=1 AND O.FK_ID_TECNICO = " + idtecnico + " and O.FK_ID_TIQUETE = " + idTiquete + "";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();
                        Observacion.idTiquete = int.Parse(reader[0].ToString());
                        Observacion.NombreTecnico = reader[1].ToString().ToUpper();
                        Observacion.Observacion = reader[2].ToString().ToUpper();
                        Observacion.Adjunto = reader[3].ToString().ToUpper();
                        Observacion.FECHAHORA_ADJUNTO = DateTime.Parse(reader[4].ToString());
                        Observacion.Id = int.Parse(reader[5].ToString());
                        Observacion.DetalleCierre = reader[6].ToString();


                        LaListaDeObservaciones.Add(Observacion);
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
        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerObservacionesDelTecnico_Tiquete(int idtecnico, int idTiquete)
        {

            List<Models.AdjuntoObservacion> LaListaDeObservaciones = new List<Models.AdjuntoObservacion>();
            try
            {
                String queryString = "SELECT TOP 1 MAX(O.ID) AS NUMERO_TIQUETE,T.NOMBRE+' '+T.APELLIDOS AS TECNICO,O.OBSERVACION" +
                                       " FROM OBSERVACIONES O " +
                                       " JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID" +
                                       " WHERE O.ESTADO=1 AND O.FK_ID_TECNICO = " + idtecnico + " and O.FK_ID_TIQUETE = " + idTiquete + "" +
                                       " GROUP BY T.NOMBRE,T.APELLIDOS,O.OBSERVACION";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();
                        Observacion.idTiquete = int.Parse(reader[0].ToString());
                        Observacion.NombreTecnico = reader[1].ToString().ToUpper();
                        Observacion.Observacion = reader[2].ToString().ToUpper();



                        LaListaDeObservaciones.Add(Observacion);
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
        /// <summary>
        /// SE COLOCA PARA LAS SOLICITUDES DE CLIENTES
        /// </summary>
        /// <param name="idTiquete"></param>
        /// <returns></returns>

        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerObservacionesDelTecnico(int idTiquete)
        {

            List<Models.AdjuntoObservacion> LaListaDeObservaciones = new List<Models.AdjuntoObservacion>();
            try
            {

                String queryString = "SELECT O.FK_ID_TIQUETE AS TIQUETE,T.NOMBRE+' '+T.APELLIDOS AS TECNICO,O.OBSERVACION, " +
                                     "CASE WHEN (SELECT COUNT(*) FROM ADJUNTOS_OBSERVACIONES WHERE FK_ID_OBSERVACION = O.ID) > 0 THEN 'SI'  ELSE 'NO' END AS ADJUNTO, " +
                                     "O.FECHA_HORA AS FECHA_OBSERVACION, O.ID, " +
                                     " CASE WHEN TI.ESTADO = 10 THEN(SELECT[OBSERVACIONES_TECNICO] FROM INFORME_TIQUETE WHERE FK_NUMERO_TIQUETE = " + idTiquete + ")" +
                                       " WHEN TI.ESTADO <> 10 THEN ''" +
                                       " END AS DETALLE_CIERRE" +
                                     " FROM OBSERVACIONES O JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID " +
                                     "INNER JOIN TIQUETE TI ON TI.ID = O.FK_ID_TIQUETE WHERE O.ESTADO=1 AND O.FK_ID_TIQUETE = " + idTiquete;


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();
                        Observacion.idTiquete = int.Parse(reader[0].ToString());
                        Observacion.NombreTecnico = reader[1].ToString().ToUpper();
                        Observacion.Observacion = reader[2].ToString().ToUpper();
                        Observacion.Adjunto = reader[3].ToString().ToUpper();
                        Observacion.FECHAHORA_ADJUNTO = DateTime.Parse(reader[4].ToString());
                        Observacion.Id = int.Parse(reader[5].ToString());
                        Observacion.DetalleCierre = reader[6].ToString();


                        LaListaDeObservaciones.Add(Observacion);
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
        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerObservaciones_DelTecnico(int idTiquete)
        {

            List<Models.AdjuntoObservacion> LaListaDeObservaciones = new List<Models.AdjuntoObservacion>();
            try
            {
                String queryString = "SELECT O.FK_ID_TIQUETE AS TIQUETE,T.NOMBRE+' '+T.APELLIDOS AS TECNICO,O.OBSERVACION, " +
                                      "  case when O.OBSERVACION <> '' then 'NO'  END AS ADJUNTO ," +
                                      "  O.FECHA_HORA AS FECHA_OBSERVACION,O.ID" +
                                      "  ,CASE WHEN TI.ESTADO = 10 THEN(SELECT[OBSERVACIONES_TECNICO] FROM INFORME_TIQUETE WHERE FK_NUMERO_TIQUETE = 16158) WHEN TI.ESTADO <> 10 THEN '' END AS DETALLE_CIERRE" +
                                      " FROM OBSERVACIONES O" +
                                      " JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID" +
                                      " INNER JOIN TIQUETE TI ON TI.ID = O.FK_ID_TIQUETE" +
                                      " WHERE O.ESTADO=1 AND O.FK_ID_TIQUETE = " + idTiquete + "";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();
                        Observacion.idTiquete = int.Parse(reader[0].ToString());
                        Observacion.NombreTecnico = reader[1].ToString().ToUpper();
                        Observacion.Observacion = reader[2].ToString().ToUpper();
                        Observacion.Adjunto = reader[3].ToString().ToUpper();
                        Observacion.FECHAHORA_ADJUNTO = DateTime.Parse(reader[4].ToString());
                        Observacion.Id = int.Parse(reader[5].ToString());
                        Observacion.DetalleCierre = reader[6].ToString();


                        LaListaDeObservaciones.Add(Observacion);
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

        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerTiqueteAdjuntos(int idTiquete)
        {
            List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeTecnicos = new List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion>();

            try
            {
                String queryString = " SELECT TOP 1 O.FK_ID_TIQUETE " +
                                     " FROM OBSERVACIONES O" +
                                     " WHERE O.ESTADO=1 AND O.FK_ID_TIQUETE = " + idTiquete + "";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion ElTecnico = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();

                        ElTecnico.idTiquete = Convert.ToInt32(reader[0].ToString());



                        LaListaDeTecnicos.Add(ElTecnico);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTecnicos;

        }

        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerAdjuntosDelTecnico(int IdObservacion)
        {

            List<Models.AdjuntoObservacion> LaListaDeObservaciones = new List<Models.AdjuntoObservacion>();
            try
            {
                String queryString = "SELECT O.FK_ID_TIQUETE AS TIQUETE,T.NOMBRE+' '+T.APELLIDOS AS TECNICO, " +
                                     "CASE WHEN  tipo = 1 THEN 'Imagen' WHEN tipo = 2 THEN 'Documento' WHEN tipo = 3 THEN 'Audio' " +
                                     "WHEN tipo = 4 THEN 'Firma' WHEN tipo = 5 THEN 'Equipo' END AS TIPO, AO.NOMBRE AS ADJUNTO, " +
                                     "AO.FECHA_HORA AS FECHA_REGISTRO, AO.ID FROM ADJUNTOS_OBSERVACIONES AO JOIN OBSERVACIONES O ON O.ID = AO.FK_ID_OBSERVACION " +
                                     "JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID INNER JOIN TIQUETE TI ON TI.ID = O.FK_ID_TIQUETE WHERE AO.FK_ID_OBSERVACION = " + IdObservacion;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();
                        Observacion.idTiquete = int.Parse(reader[0].ToString());
                        Observacion.NombreTecnico = reader[1].ToString().ToUpper();
                        Observacion.Observacion = reader[2].ToString().ToUpper();
                        Observacion.Adjunto = reader[3].ToString().ToUpper();
                        Observacion.FECHAHORA_ADJUNTO = DateTime.Parse(reader[4].ToString());
                        Observacion.Id = int.Parse(reader[5].ToString());


                        LaListaDeObservaciones.Add(Observacion);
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

        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> DetalleEquiposSaliente(int IdTiquete)
        {

            List<Models.AdjuntoObservacion> LaListaDeObservaciones = new List<Models.AdjuntoObservacion>();
            try
            {
                String queryString = "SELECT AO.FK_ID_OBSERVACION, AO.NOMBRE, SUBSTRING(ADJUNTO,12,LEN(ADJUNTO)) AS ADJUNTO, " +
                    "O.FK_ID_TIQUETE, (T.NOMBRE + ' ' + T.APELLIDOS) AS NOMBRE_TECNICO FROM ADJUNTOS_OBSERVACIONES AO " +
                    "JOIN OBSERVACIONES O ON AO.FK_ID_OBSERVACION = O.ID JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID " +
                    "WHERE AO.NOMBRE LIKE 'SAL%' AND FK_ID_TIQUETE = " + IdTiquete;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();
                        Observacion.Id = int.Parse(reader[0].ToString());
                        Observacion.Nombre = reader[1].ToString().ToUpper();
                        Observacion.Adjunto = reader[2].ToString();
                        Observacion.idTiquete = int.Parse(reader[3].ToString());
                        Observacion.NombreTecnico = reader[4].ToString().ToUpper();


                        LaListaDeObservaciones.Add(Observacion);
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

        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> DetalleEquiposEntrante (int IdTiquete)
        {

            List<Models.AdjuntoObservacion> LaListaDeObservaciones = new List<Models.AdjuntoObservacion>();
            try
            {
                String queryString = "SELECT AO.FK_ID_OBSERVACION, AO.NOMBRE, SUBSTRING(ADJUNTO,12,LEN(ADJUNTO)) AS ADJUNTO, " +
                    "O.FK_ID_TIQUETE, (T.NOMBRE + ' ' + T.APELLIDOS) AS NOMBRE_TECNICO FROM ADJUNTOS_OBSERVACIONES AO " +
                    "JOIN OBSERVACIONES O ON AO.FK_ID_OBSERVACION = O.ID JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID " +
                    "WHERE AO.NOMBRE LIKE 'ENT%' AND FK_ID_TIQUETE = " + IdTiquete;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();
                        Observacion.Id = int.Parse(reader[0].ToString());
                        Observacion.Nombre = reader[1].ToString().ToUpper();
                        Observacion.Adjunto = reader[2].ToString();
                        Observacion.idTiquete = int.Parse(reader[3].ToString());
                        Observacion.NombreTecnico = reader[4].ToString().ToUpper();


                        LaListaDeObservaciones.Add(Observacion);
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

        public ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico ObtenerUltimaObservacion(int IdTiquete)
        {
            String dbName = conexionHistorial.Database;
            Models.ObservacionesDelTecnico LaListaDeObservaciones = new Models.ObservacionesDelTecnico();
            try
            {
                //String queryString = "SELECT OBSERVACION FROM OBSERVACIONES WHERE FK_ID_TIQUETE="+IdTiquete+" ORDER BY ID DESC";
                String queryString = "SELECT TOP 1 O.OBSERVACION,H.FECHA_REGISTRO,T.NOMBRE+' '+T.APELLIDOS AS TECNICO" +
                                        " FROM "+dbName+".dbo.HISTORIAL H"+
                                       " JOIN OBSERVACIONES O ON H.ID_OBJETO = O.FK_ID_TIQUETE"+
                                       " JOIN TECNICO T ON O.FK_ID_TECNICO=T.ID" +
                                       " WHERE O.ESTADO=1 AND H.ID_OBJETO = " + IdTiquete+" AND H.VALOR_ANTERIOR = 'Termina la asignación'"+
                                       " ORDER BY O.FECHA_HORA DESC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico Observacion = new ProyectoMesaDeServicioV2.Models.ObservacionesDelTecnico();
                        Observacion.Observacion = reader[0].ToString();
                        Observacion.TECNICO = reader[2].ToString();



                        LaListaDeObservaciones = Observacion; 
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

        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerFirmaDeObservacion(int idTiquete)
        {

            List<Models.AdjuntoObservacion> LaListaDeObservaciones = new List<Models.AdjuntoObservacion>();
            try
            {
                String queryString = "SELECT  CASE WHEN ADJUNTO LIKE 'image/png%' THEN SUBSTRING(ADJUNTO,11,LEN(ADJUNTO)) " +
                                       " WHEN ADJUNTO LIKE 'image/jpeg%' THEN SUBSTRING(ADJUNTO,12,LEN(ADJUNTO))" +
                                       " END AS CORREGIDO, NOMBRE," +
                                       " CASE WHEN ADJUNTO LIKE 'image/png%' THEN '.png'" +
                                       " WHEN ADJUNTO LIKE 'image/jpeg%' THEN '.jpeg'" +
                                       " END AS EXTENSION" +
                                       " FROM ADJUNTOS_OBSERVACIONES " +
                                       " WHERE  = " + idTiquete + "";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();

                        Observacion.Adjunto = reader[0].ToString();
                        Observacion.Nombre = reader[1].ToString();
                        Observacion.Extension = reader[2].ToString();

                        LaListaDeObservaciones.Add(Observacion);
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

        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerAdjuntosTecnicoSolicitud(int idTiquete)
        {
            List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> LaListaDeTecnicos = new List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion>();

            try
            {
                String queryString = " SELECT DISTINCT T.NOMBRE+' '+T.APELLIDOS AS TECNICO,FK_ID_TECNICO AS ID_TECNICO " +
                                     " FROM OBSERVACIONES O" +
                                     " JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID" +
                                     " WHERE O.ESTADO=1 AND O.FK_ID_SOLICITUD = " + idTiquete + "";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion ElTecnico = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();

                        ElTecnico.NombreTecnico = reader[0].ToString();
                        ElTecnico.idTecnico = Convert.ToInt32(reader[1].ToString());


                        LaListaDeTecnicos.Add(ElTecnico);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeTecnicos;

        }

        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerObservacionesDelTecnicoxSolicitud(int idtecnico, int idSolicitud, int tipoSolicitud)
        {

            List<Models.AdjuntoObservacion> LaListaDeObservaciones = new List<Models.AdjuntoObservacion>();
            try
            {
             
                String queryString = "SELECT O.FK_ID_SOLICITUD AS TIQUETE,T.NOMBRE+' '+T.APELLIDOS AS TECNICO,O.OBSERVACION, " +
                                     "CASE WHEN (SELECT COUNT(*) FROM ADJUNTOS_OBSERVACIONES WHERE FK_ID_OBSERVACION = O.ID) > 0 THEN 'SI'  ELSE 'NO' END AS ADJUNTO, " +
                                     "O.FECHA_HORA AS FECHA_OBSERVACION, O.ID, " +
                                     " ' ' AS DETALLE_CIERRE " +
                                     "FROM OBSERVACIONES O JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID " +
                                     "WHERE O.ESTADO=1 AND O.FK_ID_TECNICO = " + idtecnico +  " AND O.FK_ID_SOLICITUD = " + idSolicitud + " AND O.TIPO_SOLICITUD = " + tipoSolicitud +
                                     " ORDER BY O.FECHA_HORA ASC";


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();
                        Observacion.idTiquete = int.Parse(reader[0].ToString());
                        Observacion.NombreTecnico = reader[1].ToString().ToUpper();
                        Observacion.Observacion = reader[2].ToString().ToUpper();
                        Observacion.Adjunto = reader[3].ToString().ToUpper();
                        Observacion.FECHAHORA_ADJUNTO = DateTime.Parse(reader[4].ToString());
                        Observacion.Id = int.Parse(reader[5].ToString());
                        Observacion.DetalleCierre = reader[6].ToString();


                        LaListaDeObservaciones.Add(Observacion);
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

        public void AgregarTiquete_ObservacionesSolicitud(int IdTiquete, int IdSolicitud, int TipoSolicitud)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();


            cmd.CommandText = "UPDATE OBSERVACIONES SET FK_ID_TIQUETE = ?  WHERE FK_ID_SOLICITUD = " + IdSolicitud + " AND TIPO_SOLICITUD = " + TipoSolicitud;

            OleDbParameter tiquete = new OleDbParameter("FK_ID_TIQUETE", DbType.Int32);

            tiquete.Value = IdTiquete;

            cmd.Parameters.Add(tiquete);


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

        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerAdjuntosDelTecnicoxSolicitud(int IdObservacion)
        {

            List<Models.AdjuntoObservacion> LaListaDeObservaciones = new List<Models.AdjuntoObservacion>();
            try
            {
                String queryString = "SELECT O.FK_ID_SOLICITUD AS TIQUETE,T.NOMBRE+' '+T.APELLIDOS AS TECNICO, " +
                                     "CASE WHEN  tipo = 1 THEN 'Imagen' WHEN tipo = 2 THEN 'Documento' WHEN tipo = 3 THEN 'Audio' " +
                                     "WHEN tipo = 4 THEN 'Firma' WHEN tipo = 5 THEN 'Equipo' END AS TIPO, AO.NOMBRE AS ADJUNTO, " +
                                     "AO.FECHA_HORA AS FECHA_REGISTRO, AO.ID FROM ADJUNTOS_OBSERVACIONES AO JOIN OBSERVACIONES O ON O.ID = AO.FK_ID_OBSERVACION " +
                                     "JOIN TECNICO T ON O.FK_ID_TECNICO = T.ID WHERE AO.FK_ID_OBSERVACION = " + IdObservacion;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();
                        Observacion.idTiquete = int.Parse(reader[0].ToString());
                        Observacion.NombreTecnico = reader[1].ToString().ToUpper();
                        Observacion.Observacion = reader[2].ToString().ToUpper();
                        Observacion.Adjunto = reader[3].ToString().ToUpper();
                        Observacion.FECHAHORA_ADJUNTO = DateTime.Parse(reader[4].ToString());
                        Observacion.Id = int.Parse(reader[5].ToString());


                        LaListaDeObservaciones.Add(Observacion);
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

        public List<ProyectoMesaDeServicioV2.Models.AdjuntoObservacion> ObtenerAdjuntosDelTiquete( int idTiquete)
        {

            List<Models.AdjuntoObservacion> LaListaDeObservaciones = new List<Models.AdjuntoObservacion>();
            try
            {
                String dbName = conexionHistorial.Database;
                String queryString = "SELECT  CASE WHEN ADJUNTO LIKE 'image/png%' THEN SUBSTRING(ADJUNTO,11,LEN(ADJUNTO)) " +
                                       " WHEN ADJUNTO LIKE 'image/jpeg%' THEN SUBSTRING(ADJUNTO,12,LEN(ADJUNTO))" +
                                       " WHEN ADJUNTO LIKE 'application/pdf%' THEN SUBSTRING(ADJUNTO,17,LEN(ADJUNTO))" +
                                       " WHEN ADJUNTO LIKE 'audio/mpeg%' THEN SUBSTRING(ADJUNTO,12,LEN(ADJUNTO))" +
                                       " WHEN ADJUNTO LIKE '%application/vnd.openxmlformats-officedocument.wordprocessingml.document,%' THEN SUBSTRING(ADJUNTO,73,LEN(ADJUNTO)) " +
                                       //" WHEN ADJUNTO LIKE '%spreadsheetml.sheet%' THEN SUBSTRING(ADJUNTO,20,LEN(ADJUNTO))" +
                                       " WHEN ADJUNTO LIKE '%application/msword%' THEN SUBSTRING(ADJUNTO,19,LEN(ADJUNTO))" +
                                       " WHEN ADJUNTO LIKE '%application/vnd.ms-excel%' THEN SUBSTRING(ADJUNTO,26,LEN(ADJUNTO))" +
                                       " WHEN ADJUNTO LIKE 'text/plain%' THEN SUBSTRING(ADJUNTO,12,LEN(ADJUNTO))" +
                                       " WHEN ADJUNTO LIKE 'image/webp%' THEN SUBSTRING(ADJUNTO,12,LEN(ADJUNTO)) " +
                                       " WHEN ADJUNTO LIKE 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet%' THEN SUBSTRING(ADJUNTO,67,LEN(ADJUNTO))" +
                                       " WHEN ADJUNTO LIKE 'application/vnd.oasis.opendocument.spreadsheet,%' THEN SUBSTRING(ADJUNTO,48,LEN(ADJUNTO))" +
                                       " END AS CORREGIDO, NOMBRE," +
                                       " CASE WHEN ADJUNTO LIKE 'image/png%' THEN '.png'" +
                                       " WHEN ADJUNTO LIKE 'image/jpeg%' THEN '.jpeg'" +
                                       " WHEN ADJUNTO LIKE 'application/pdf%' THEN '.pdf'" +
                                       " WHEN ADJUNTO LIKE 'audio/mpeg%' THEN '.mp3'" +
                                       " WHEN ADJUNTO LIKE '%wordprocessingml.document%' THEN '.docx'" +
                                       " WHEN ADJUNTO LIKE '%spreadsheetml.sheet%' THEN '.xlsx'" +
                                       " WHEN ADJUNTO LIKE '%application/msword%' THEN '.doc'" +
                                       " WHEN ADJUNTO LIKE '%application/vnd.ms-excel%' THEN '.xls' " +
                                       " WHEN ADJUNTO LIKE 'text/plain%' THEN '.txt'" +
                                       " WHEN ADJUNTO LIKE 'image/webp%' THEN '.webp'" +
                                       " WHEN ADJUNTO LIKE 'application/vnd.oasis%' THEN '.ods'" +
                                       " END AS EXTENSION" +
                                       " FROM ADJUNTOS_OBSERVACIONES AO " +
                                       " JOIN OBSERVACIONES O ON AO.FK_ID_OBSERVACION=O.ID" +
                                       " WHERE O.ID=(SELECT TOP 1 O.ID" +
                                        " FROM "+dbName+".dbo.HISTORIAL H" +
                                        " JOIN OBSERVACIONES O ON H.ID_OBJETO = O.FK_ID_TIQUETE" +
                                        " JOIN ADJUNTOS_OBSERVACIONES AO ON AO.FK_ID_OBSERVACION=O.ID" +
                                        " WHERE H.ID_OBJETO = " + idTiquete + "  AND H.VALOR_ANTERIOR = 'Termina la asignación' ORDER BY O.FECHA_HORA DESC)" +
                                        " AND (AO.ADJUNTO LIKE 'application/pdf%' OR AO.ADJUNTO LIKE '%image/webp%' OR AO.ADJUNTO LIKE '%image/jpeg%'  OR AO.ADJUNTO LIKE '%image/png%') ";
                                        


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        ProyectoMesaDeServicioV2.Models.AdjuntoObservacion Observacion = new ProyectoMesaDeServicioV2.Models.AdjuntoObservacion();
                        Observacion.Adjunto = reader[0].ToString();
                        Observacion.Nombre = reader[1].ToString();
                        Observacion.Extension = reader[2].ToString();


                        LaListaDeObservaciones.Add(Observacion);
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
    }
}
