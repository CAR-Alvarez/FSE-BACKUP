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
    public class GestorDeFotosInforme
    {
        static String Cadena = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public OleDbConnection conexion = new OleDbConnection(Cadena);

        public String AgregarFotosAlInforme(List<Models.FotosInforme> LasListaDeFotosDelInforme)
        {
            String Respuesta = "";
            
                foreach (var item in LasListaDeFotosDelInforme)
                {
                    conexion.Open();
                    OleDbCommand cmd = conexion.CreateCommand();
                    cmd.CommandText = "{call REGISTRAR_FOTOS_INFORME(?,?,?)}";

                    OleDbParameter Foto = new OleDbParameter("FOTO", DbType.String);
                    OleDbParameter FechaDeRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
                    OleDbParameter Fk_Tiquete = new OleDbParameter("FK_TIQUETE", DbType.Int64);

                    Foto.Value = item.Foto;
                    FechaDeRegistro.Value = item.FechaDeRegistro;
                    Fk_Tiquete.Value = item.Fk_Tiquete;


                    cmd.Parameters.Add(Foto);
                    cmd.Parameters.Add(FechaDeRegistro);
                    cmd.Parameters.Add(Fk_Tiquete);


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

                Respuesta= "Se ha registrado con éxito!";

            
            return Respuesta;
        }
    }
}
