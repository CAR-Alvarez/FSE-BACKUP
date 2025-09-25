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
    public class GestorDeEquipos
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
        //**
        public void Agregar(ProyectoMesaDeServicioV2.Models.Equipo ElNuevoEquipo)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO EQUIPO(SERIE,DESCRIPCION,TIPO,MARCA,FAMILIA,MODELO,ESTADO) VALUES(?,?,?,?,?,?,?)";

            OleDbParameter Serie = new OleDbParameter("SERIE", DbType.String);
            OleDbParameter Descripcion = new OleDbParameter("DESCRIPCION", DbType.String);
            OleDbParameter TipoEquipo = new OleDbParameter("TIPO", DbType.String);
            OleDbParameter Marca = new OleDbParameter("MARCA", DbType.String);
            OleDbParameter Familia = new OleDbParameter("FAMILIA", DbType.String);
            OleDbParameter Modelo = new OleDbParameter("MODELO", DbType.String);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

            Serie.Value = ElNuevoEquipo.Serie;            
          //  Descripcion.Value = ElNuevoEquipo.Descripcion;
            TipoEquipo.Value = ElNuevoEquipo.Tipo;
            Marca.Value = ElNuevoEquipo.Marca;
           // Familia.Value = ElNuevoEquipo.Familia;
            Modelo.Value = ElNuevoEquipo.Modelo;
            Estado.Value = ElNuevoEquipo.Estado;

            cmd.Parameters.Add(Serie);            
            cmd.Parameters.Add(Descripcion);
            cmd.Parameters.Add(TipoEquipo);
            cmd.Parameters.Add(Marca);
            cmd.Parameters.Add(Familia);
            cmd.Parameters.Add(Modelo);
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
        //**
        public List<ProyectoMesaDeServicioV2.Models.Equipo> ObtenerTodosLosEquipos(int IdContrato)
        {
            List<ProyectoMesaDeServicioV2.Models.Equipo> LaListaDeEquipos = new List<ProyectoMesaDeServicioV2.Models.Equipo>();

            try
            {
                String queryString = "SELECT ID,CODIGO,MARCA,MODELO,NUMERO_SERIE,ACTIVO,NUMERO_INGRESO," +
      "VALOR_COMPRA,ID_PROYECTO,ID_CONTRATO,TIPO,ESTADO FROM EQUIPOS WHERE ID_CONTRATO='"+ IdContrato + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Equipo Equipo = new ProyectoMesaDeServicioV2.Models.Equipo();

                        Equipo.ID = int.Parse(reader[0].ToString());
                        Equipo.Codigo = reader[1].ToString().ToUpper();
                        Equipo.Marca = reader[2].ToString().ToUpper();
                        Equipo.Modelo = reader[3].ToString().ToUpper();
                        Equipo.Serie = reader[4].ToString().ToUpper();
                        Equipo.Activo = reader[5].ToString().ToUpper();
                        Equipo.NumeroDeIngreso = reader[6].ToString().ToUpper();
                      //  Equipo.FechaIngreso = DateTime.Parse(reader[7].ToString());
                      //  Equipo.FechaEntrega = DateTime.Parse(reader[8].ToString());
                        Equipo.ValorDeCompra = reader[7].ToString().ToUpper();
                        Equipo.IdProyecto = int.Parse(reader[8].ToString());
                        Equipo.IdContrato = int.Parse(reader[9].ToString());
                        Equipo.Tipo = reader[10].ToString().ToUpper();
                        Equipo.Estado = int.Parse(reader[11].ToString());
                        LaListaDeEquipos.Add(Equipo);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeEquipos;
        }
        public ProyectoMesaDeServicioV2.Models.Equipo ObtenerEquipo(String Serie)
        {
            ProyectoMesaDeServicioV2.Models.Equipo Equipo = new ProyectoMesaDeServicioV2.Models.Equipo();

            try
            {
                String queryString = "SELECT ID,CODIGO,MARCA,MODELO,NUMERO_SERIE,ACTIVO,NUMERO_INGRESO,FECHA_INGRESO" +
      ",FECHA_ENTREGA_CLIENTE,VALOR_COMPRA,ID_PROYECTO,ID_CONTRATO,TIPO,ESTADO FROM EQUIPOS WHERE NUMERO_SERIE='" + Serie +"'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                      
                        Equipo.ID = int.Parse(reader[0].ToString());
                        Equipo.Codigo = reader[1].ToString().ToUpper();
                        Equipo.Marca = reader[2].ToString().ToUpper();
                        Equipo.Modelo = reader[3].ToString().ToUpper();
                        Equipo.Serie = reader[4].ToString().ToUpper();
                        Equipo.Activo = reader[5].ToString().ToUpper();
                        Equipo.NumeroDeIngreso = reader[6].ToString().ToUpper();
                        Equipo.FechaIngreso = DateTime.Parse(reader[7].ToString());
                        Equipo.FechaEntrega = DateTime.Parse(reader[8].ToString());
                        Equipo.ValorDeCompra = reader[9].ToString().ToUpper();
                        Equipo.IdProyecto = int.Parse(reader[10].ToString());
                        Equipo.IdContrato = int.Parse(reader[11].ToString());
                        Equipo.Tipo = reader[12].ToString().ToUpper();
                        Equipo.Estado = int.Parse(reader[13].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Equipo;
        }
        public ProyectoMesaDeServicioV2.Models.Equipo ObtenerEquipoPorId(int Id)
        {
            
            ProyectoMesaDeServicioV2.Models.Equipo Equipo = new ProyectoMesaDeServicioV2.Models.Equipo();
            try
            {
                String queryString = "SELECT ID,CODIGO,MARCA,MODELO,NUMERO_SERIE,ACTIVO,NUMERO_INGRESO," +
      "VALOR_COMPRA,ID_PROYECTO,ID_CONTRATO,TIPO,ESTADO FROM EQUIPOS WHERE ID='" + Id + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                       

                        Equipo.ID = int.Parse(reader[0].ToString());
                        Equipo.Codigo = reader[1].ToString().ToUpper();
                        Equipo.Marca = reader[2].ToString().ToUpper();
                        Equipo.Modelo = reader[3].ToString().ToUpper();
                        Equipo.Serie = reader[4].ToString().ToUpper();
                        Equipo.Activo = reader[5].ToString().ToUpper();
                        Equipo.NumeroDeIngreso = reader[6].ToString().ToUpper();
                        //  Equipo.FechaIngreso = DateTime.Parse(reader[7].ToString());
                        //  Equipo.FechaEntrega = DateTime.Parse(reader[8].ToString());
                        Equipo.ValorDeCompra = reader[7].ToString().ToUpper();
                        Equipo.IdProyecto = int.Parse(reader[8].ToString());
                        Equipo.IdContrato = int.Parse(reader[9].ToString());
                        Equipo.Tipo = reader[10].ToString().ToUpper();
                        Equipo.Estado = int.Parse(reader[11].ToString());
               
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Equipo;
        }
        public void CambioDeEstado(ProyectoMesaDeServicioV2.Models.Equipo ElEquipo)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE TECNICO SET ESTADO = ? WHERE ID='" + ElEquipo.ID + "'";

            OleDbParameter EstadoEquipo = new OleDbParameter("ESTADO", DbType.Int32);

            EstadoEquipo.Value = ElEquipo.Estado;


            cmd.Parameters.Add(EstadoEquipo);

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
        public List<ProyectoMesaDeServicioV2.Models.Familia> ObtenerFamilias() {
            List<ProyectoMesaDeServicioV2.Models.Familia> LaListaDeFamilias = new List<ProyectoMesaDeServicioV2.Models.Familia>();

            try
            {
                String queryString = "SELECT ID, NOMBRE,DESCRIPCION,ESTADO,FECHA_REGISTRO FROM FAMILIA_EQUIPOS;";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Familia Familia = new ProyectoMesaDeServicioV2.Models.Familia();

                        Familia.Id = int.Parse(reader[0].ToString());
                        Familia.Nombre = reader[1].ToString().ToUpper();
                        Familia.Descripcion = reader[2].ToString().ToUpper();
                        Familia.Estado =int.Parse(reader[3].ToString());
                        Familia.FechaDeRegistro = DateTime.Parse(reader[4].ToString());
                     
                        LaListaDeFamilias.Add(Familia);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeFamilias;

        }
        public List<ProyectoMesaDeServicioV2.Models.Marca> ObtenerMarcas()
        {
            List<ProyectoMesaDeServicioV2.Models.Marca> LaListaDeMarcas = new List<ProyectoMesaDeServicioV2.Models.Marca>();

            try
            {
                String queryString = "SELECT ID, NOMBRE,DESCRIPCION,ESTADO,FECHA_REGISTRO, ID_FAMILIA FROM MARCA_EQUIPOS;";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Marca Marca = new ProyectoMesaDeServicioV2.Models.Marca();

                        Marca.Id = int.Parse(reader[0].ToString());
                        Marca.Nombre = reader[1].ToString().ToUpper();
                        Marca.Descripcion = reader[2].ToString().ToUpper();
                        Marca.Estado = int.Parse(reader[3].ToString());
                        Marca.FechaDeRegistro = DateTime.Parse(reader[4].ToString());
                        Marca.IdFamilia = int.Parse(reader[5].ToString());

                        LaListaDeMarcas.Add(Marca);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeMarcas;

        }
        public List<ProyectoMesaDeServicioV2.Models.Modelo> ObtenerModelos()
        {
            List<ProyectoMesaDeServicioV2.Models.Modelo> LaListaDeModelos = new List<ProyectoMesaDeServicioV2.Models.Modelo>();

            try
            {
                String queryString = "SELECT ID, NOMBRE,DESCRIPCION,ESTADO,FECHA_REGISTRO, ID_MARCA FROM MODELO_EQUIPOS;";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Modelo Modelo = new ProyectoMesaDeServicioV2.Models.Modelo();

                        Modelo.Id = int.Parse(reader[0].ToString());
                        Modelo.Nombre = reader[1].ToString().ToUpper();
                        Modelo.Descripcion = reader[2].ToString().ToUpper();
                        Modelo.Estado = int.Parse(reader[3].ToString().ToUpper());
                        Modelo.FechaDeRegistro = DateTime.Parse(reader[4].ToString().ToUpper());
                        Modelo.IdMarca = int.Parse(reader[5].ToString());
                        LaListaDeModelos.Add(Modelo);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeModelos;

        }

        

    }
}
