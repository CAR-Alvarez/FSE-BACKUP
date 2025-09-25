using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Web;


namespace ProyectoMesaDeServicioV2.UI.Data
{
    public class Common
    {
        
        static String Cadena = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        static String CadenaHistorial = ConfigurationManager.ConnectionStrings["HistorialConection"].ConnectionString;
        static String CadenaInventario = ConfigurationManager.ConnectionStrings["InventariosEquiposConection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);
        public OleDbConnection OpenDatabase()
        {
            try
            {
                conexion = new OleDbConnection(Cadena);
                if (conexion.State == ConnectionState.Closed)
                {
                    conexion.Open();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message.ToString());
            }
            return conexion;
        }
        public void CloseDatabase()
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
        public String Extension(String filename)
        {
            if (filename.IndexOf(".") == -1)
            {
                if (filename.IndexOf("IMG-") > -1)
                {
                    filename = filename + ".webp";
                }
                if (filename.IndexOf("DOC-") > -1)
                {
                    filename = filename + ".pdf";
                }
                if (filename.IndexOf("AUD-") > -1)
                {
                    filename = filename + ".mp4";
                }
                if (filename.IndexOf("VIA-") > -1 || filename.IndexOf("SAL-") > -1 || filename.IndexOf("ENT-") > -1)
                {
                    filename = filename + ".txt";
                }
            }
            return filename;
        }
        public String PDF(String ADJUNTO)
        {
            String retorno = "";

            try
            {
                String queryString = "SELECT NOMBRE,ISNULL([Adjunto],'')AS ADJUNTO  FROM ADJUNTOS_OBSERVACIONES WHERE ID=" + ADJUNTO;

                if (conexion.State == ConnectionState.Closed)
                {
                    conexion.Open();
                }
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                if (reader.Read())
                {
                    if (reader[1] != null)
                    {
                        int posicion = reader[1].ToString().IndexOf(",");
                        if (posicion > -1)
                        {
                            retorno = reader[0].ToString() + "|" + reader[1].ToString().Substring(0, posicion) + "|" + reader[1].ToString().Substring(posicion + 1);
                        }
                        else
                        {
                            retorno = "";
                        }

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
   
    }
}