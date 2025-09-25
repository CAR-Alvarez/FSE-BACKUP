using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.AccesoADatos
{
    public class GestorDeMatrizDeAsignacion
    {
        static String Cadena = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);
        public List<Models.MatrizDeAsignaciones.MatrizDeAsignaciones> ObtenerMatrizDeDesicionPorZona(int zona) 
        {
            List<Models.MatrizDeAsignaciones.MatrizDeAsignaciones> LaMatriz = new List<Models.MatrizDeAsignaciones.MatrizDeAsignaciones>();
            try
            {
                String queryString = "SELECT MATRIZ_DE_ASIGNACION.ID,MATRIZ_DE_ASIGNACION.ID_USUARIO," +
                                    " MATRIZ_DE_ASIGNACION.PRIORIDAD,MATRIZ_DE_ASIGNACION.ESTADO,"+
                                " TECNICO.ID FROM MATRIZ_DE_ASIGNACION" +
                                " INNER JOIN TECNICO ON TECNICO.FK_ID_USUARIO = MATRIZ_DE_ASIGNACION.ID_USUARIO" +
                                " INNER JOIN ZONAS ON MATRIZ_DE_ASIGNACION.ID_ZONA = ZONAS.ID"+
                                " WHERE ZONAS.ID_LUGAR_DE_ATENCION = '"+zona+"';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);
                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.MatrizDeAsignaciones.MatrizDeAsignaciones LaColumna = new Models.MatrizDeAsignaciones.MatrizDeAsignaciones();
                        LaColumna.Id = int.Parse(reader[0].ToString());
                        LaColumna.IdUsuario = int.Parse(reader[1].ToString());
                        LaColumna.PrioridadDeAsignacion = int.Parse(reader[2].ToString());
                        LaColumna.Estado = int.Parse(reader[3].ToString());
                        LaColumna.IdZona = int.Parse(reader[4].ToString());
                        LaMatriz.Add(LaColumna);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaMatriz;
        }
    }
}
