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
    public class GestorDeHorasDeTrabajo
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

        public List<ProyectoMesaDeServicioV2.Models.TiemposDeTraslado> ObtenerTiemposDeTrasladoPorAsignacion(int NumeroTiquete, int IdTecnico)
        {
            List<Models.TiemposDeTraslado> LaListaDeTraslados = new List<Models.TiemposDeTraslado>();
            try
            {
                String queryString = "SELECT ID,DESCRIPCION,TIPO_REGISTRO,FECHA_HORA" +
      ",FK_ID_TECNICO,FK_ID_TIQUETE,ESTADO FROM TIEMPOS_TRASLADO WHERE FK_ID_TIQUETE='"+NumeroTiquete+ "' AND FK_ID_TECNICO='"+IdTecnico+"';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.TiemposDeTraslado ElTiempoDeTraslado = new ProyectoMesaDeServicioV2.Models.TiemposDeTraslado();
                        ElTiempoDeTraslado.Id = int.Parse(reader[0].ToString());
                        ElTiempoDeTraslado.Descripcion = reader[1].ToString().ToUpper();
                        ElTiempoDeTraslado.TipoDeRegistro = reader[2].ToString().ToUpper();
                        ElTiempoDeTraslado.FechaDeRegistro = DateTime.Parse(reader[3].ToString());
                        ElTiempoDeTraslado.IdTecnico = int.Parse(reader[4].ToString());
                        ElTiempoDeTraslado.NumeroDeTiquete = int.Parse(reader[5].ToString());
                        ElTiempoDeTraslado.Estado = int.Parse(reader[6].ToString());
                        LaListaDeTraslados.Add(ElTiempoDeTraslado);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeTraslados;
        }

        public String AgregarTiempo(ProyectoMesaDeServicioV2.Models.TiemposDeTraslado ElNuevoTiempo)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO TIEMPOS_TRASLADO (DESCRIPCION,TIPO_REGISTRO,FECHA_HORA" +
      ",FK_ID_TECNICO,FK_ID_TIQUETE,ESTADO) VALUES(?,?,?,?,?,?)";

            OleDbParameter Descripcion = new OleDbParameter("DESCRIPCION", DbType.String);
            OleDbParameter TipoDeRegistro = new OleDbParameter("TIPO_REGISTRO", DbType.String);
            OleDbParameter FechaDeRegistro = new OleDbParameter("FECHA_HORA", DbType.DateTime);
            OleDbParameter IdTecnico = new OleDbParameter("FK_ID_TECNICO", DbType.Int64);
            OleDbParameter NumeroDeTiquete = new OleDbParameter("FK_ID_TIQUETE", DbType.Int64);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);

            Descripcion.Value = ElNuevoTiempo.Descripcion;
            TipoDeRegistro.Value = ElNuevoTiempo.TipoDeRegistro;
            FechaDeRegistro.Value = ElNuevoTiempo.FechaDeRegistro;
            IdTecnico.Value = ElNuevoTiempo.IdTecnico;
            NumeroDeTiquete.Value = ElNuevoTiempo.NumeroDeTiquete;
            Estado.Value = ElNuevoTiempo.Estado;
       

            cmd.Parameters.Add(Descripcion);
            cmd.Parameters.Add(TipoDeRegistro);
            cmd.Parameters.Add(FechaDeRegistro);
            cmd.Parameters.Add(IdTecnico);
            cmd.Parameters.Add(NumeroDeTiquete);
            cmd.Parameters.Add(Estado);

            try
            {
                cmd.ExecuteNonQuery();
                return "Se ha agregado con éxito.";
            }
            catch (Exception errorMens)
            {
                return "Ha ocurrido un error. El error es: " + errorMens.Message.ToString();
            }
            finally
            {
                cmd.Connection.Close();
            }
        }


    }
}
