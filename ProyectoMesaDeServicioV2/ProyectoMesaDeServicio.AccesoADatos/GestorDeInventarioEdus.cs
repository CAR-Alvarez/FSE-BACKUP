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
    public class GestorDeInventarioEdus
    {
        static String Cadena = ConfigurationManager.ConnectionStrings["InventariosEquiposConection"].ConnectionString;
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

        public List<Models.Inventario.InventarioEdusVistaApi> ConsultarEquipoSerieAPI(String serie)
        {
            List<Models.Inventario.InventarioEdusVistaApi> LaListaDeEquipos = new List<Models.Inventario.InventarioEdusVistaApi>();
            try
            {

                String queryString = "SELECT TOP 5 ROW_NUMBER() OVER (ORDER BY ACTIVO,SERIE) ID, NOMBRE,ACTIVO,SERIE,MODELO,TIPO,MARCA,IP_INTERNA1,FAMILIA,EDIFICIO,PISO,SALA,RACK FROM VINVENTARIO_API WHERE ACTIVO LIKE '%" + serie + "%' OR SERIE LIKE '%" + serie + "%'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                int i = 0;
                while (reader.Read())
                {
                    if (reader[i] != null)
                    {
                        Models.Inventario.InventarioEdusVistaApi ElInventario = new Models.Inventario.InventarioEdusVistaApi();
                        ElInventario.Id = int.Parse(reader[0].ToString());
                        ElInventario.Nombre = reader[1].ToString();
                        ElInventario.Activo = reader[2].ToString();
                        ElInventario.Serie = reader[3].ToString();
                        ElInventario.Modelo = reader[4].ToString();
                        ElInventario.Tipo = reader[5].ToString();
                        ElInventario.Marca = reader[6].ToString();
                        ElInventario.IPInterna = reader[7].ToString();
                        ElInventario.Familia = reader[8].ToString();
                        ElInventario.Edificio = reader[9].ToString();
                        ElInventario.Piso = reader[10].ToString();
                        ElInventario.Sala = reader[11].ToString();
                        ElInventario.Rack = reader[12].ToString();

                        LaListaDeEquipos.Add(ElInventario);
                    }
                    i++;
                }
                if (LaListaDeEquipos.Count == 0)
                {
                    LaListaDeEquipos = ConsultarEquipoSerieAPIImplementa(serie);
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeEquipos;
        }
        public List<Models.Inventario.InventarioEdusVistaApi> ConsultarEquipoSerieAPIImplementa(String serie)
        {
            List<Models.Inventario.InventarioEdusVistaApi> LaListaDeEquipos = new List<Models.Inventario.InventarioEdusVistaApi>();
            try
            {

                String queryString = "SELECT TOP 5 0 AS ID,NOMBRE,ACTIVO,SERIE,MODELO,TIPO,MARCA,IP_INTERNA1,FAMILIA,EDIFICIO,PISO,SALA,RACK FROM VINVENTARIO_SGL WHERE ACTIVO LIKE '%" + serie + "%' OR SERIE LIKE '%" + serie + "%'";
                if (conexion.State == ConnectionState.Closed)
                {
                    conexion.Open();
                }
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                int i = 0;
                while (reader.Read())
                {
                    if (reader[i] != null)
                    {
                        Models.Inventario.InventarioEdusVistaApi ElInventario = new Models.Inventario.InventarioEdusVistaApi();
                        ElInventario.Id = i+1;
                        ElInventario.Nombre = reader[1].ToString();
                        ElInventario.Activo = reader[2].ToString();
                        ElInventario.Serie = reader[3].ToString();
                        ElInventario.Modelo = reader[4].ToString();
                        ElInventario.Tipo = reader[5].ToString();
                        ElInventario.Marca = reader[6].ToString();
                        ElInventario.IPInterna = reader[7].ToString();
                        ElInventario.Familia = reader[8].ToString();
                        ElInventario.Edificio = reader[9].ToString();
                        ElInventario.Piso = reader[10].ToString();
                        ElInventario.Sala = reader[11].ToString();
                        ElInventario.Rack = reader[12].ToString();

                        LaListaDeEquipos.Add(ElInventario);
                    }
                    i++;
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeEquipos;
        }

        public Models.Inventario.InventarioEdusVistaApi ObtenerDetallesDelEquipoAPI(int idEquipo)
        {
            Models.Inventario.InventarioEdusVistaApi ElEquipoBuscado = new Models.Inventario.InventarioEdusVistaApi();
            try
            {
                String queryString = "EXECUTE DETALLES_DEL_EQUIPO ?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);

                var IdObjeto = new OleDbParameter("@ID", OleDbType.Integer) { Value = idEquipo };
                ConexionABaseDeDatos.Parameters.Add(IdObjeto);


                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ElEquipoBuscado.Id = int.Parse(reader[0].ToString());
                        ElEquipoBuscado.Nombre = reader[1].ToString();
                        ElEquipoBuscado.Tipo = reader[2].ToString().ToUpper();
                        ElEquipoBuscado.Modelo = reader[3].ToString().ToUpper();
                        ElEquipoBuscado.Familia = reader[4].ToString().ToUpper();
                        ElEquipoBuscado.Marca = reader[5].ToString().ToUpper();
                        ElEquipoBuscado.IPInterna = reader[6].ToString().ToUpper();
                        ElEquipoBuscado.Activo = reader[7].ToString().ToUpper();
                        ElEquipoBuscado.Serie = reader[8].ToString().ToUpper();
                        ElEquipoBuscado.Rack = reader[9].ToString().ToUpper();
                        ElEquipoBuscado.Cuarto = reader[10].ToString().ToUpper();
                        ElEquipoBuscado.Estado = reader[11].ToString().ToUpper();
                    }

                }

                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ElEquipoBuscado;
        }

        public List<Models.Inventario.Modelos> ObtenerModelosAPI()
        {
            List<Models.Inventario.Modelos> LaListaDeModelos = new List<Models.Inventario.Modelos>();
            try
            {

                String queryString = "EXECUTE CONSULTAR_MODELOS";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);
                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Inventario.Modelos ElModelo = new Models.Inventario.Modelos();
                        ElModelo.Id = int.Parse(reader[0].ToString());
                        ElModelo.Nombre = reader[1].ToString();
                        LaListaDeModelos.Add(ElModelo);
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
        public List<Models.Inventario.Familias> ObtenerFamiliaAPI(int idModelo)
        {
            List<Models.Inventario.Familias> LaListaDeFamilia = new List<Models.Inventario.Familias>();
            try
            {

                String queryString = "EXECUTE CONSULTAR_FAMILIA_POR_MODELO ?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);
                var IdObjeto = new OleDbParameter("@IDMODELO", OleDbType.Integer) { Value = idModelo };
                ConexionABaseDeDatos.Parameters.Add(IdObjeto);


                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Inventario.Familias LaFamilia = new Models.Inventario.Familias();
                        LaFamilia.Id = int.Parse(reader[0].ToString());
                        LaFamilia.Nombre = reader[1].ToString();
                        LaListaDeFamilia.Add(LaFamilia);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeFamilia;
        }


        public List<Models.Inventario.Marcas> ObtenerMarcaAPI(int idFamilia)
        {
            List<Models.Inventario.Marcas> LaListaDeMarcas = new List<Models.Inventario.Marcas>();
            try
            {

                String queryString = "EXECUTE CONSULTAR_MARCA_POR_FAMILIA ?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);
                var IdObjeto = new OleDbParameter("@IDFAMILIA", OleDbType.Integer) { Value = idFamilia };
                ConexionABaseDeDatos.Parameters.Add(IdObjeto);


                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Inventario.Marcas LaMarca = new Models.Inventario.Marcas();
                        LaMarca.Id = int.Parse(reader[0].ToString());
                        LaMarca.Nombre = reader[1].ToString();
                        LaListaDeMarcas.Add(LaMarca);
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

        public List<Models.Inventario.Tipos> ObtenerTipoAPI(int idFamilia)
        {
            List<Models.Inventario.Tipos> LaListaDeTipo = new List<Models.Inventario.Tipos>();
            try
            {

                String queryString = "EXECUTE CONSULTAR_TIPO_POR_FAMILIA ?";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString.ToString(), conexion);
                var IdObjeto = new OleDbParameter("@IDFAMILIA", OleDbType.Integer) { Value = idFamilia };
                ConexionABaseDeDatos.Parameters.Add(IdObjeto);


                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.Inventario.Tipos ElTipo = new Models.Inventario.Tipos();
                        ElTipo.Id = int.Parse(reader[0].ToString());
                        ElTipo.Nombre = reader[1].ToString();
                        LaListaDeTipo.Add(ElTipo);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return LaListaDeTipo;
        }

        public String AgregarEquipoNuevoApi(ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdus ElInventario)
        {

            String Respuesta = "";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "{call AGREGAR_EQUIPO(?,?,?,?,?,?,?,?,?,?,?,?,?,?)}";

            OleDbParameter Nombre = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter FKIdProyecto = new OleDbParameter("FK_ID_PROYECTO", DbType.Int64);
            OleDbParameter FKIdModelo = new OleDbParameter("FK_ID_MODELO", DbType.Int64);
            OleDbParameter IpInterna = new OleDbParameter("IP_INTERNA", DbType.String);
            OleDbParameter Monitoreable = new OleDbParameter("MONITOREABLE", DbType.Boolean);
            OleDbParameter FechaEntrega = new OleDbParameter("FECHA_ENTREGA", DbType.DateTime);
            OleDbParameter Activo = new OleDbParameter("ACTIVO", DbType.String);
            OleDbParameter Serie = new OleDbParameter("SERIE", DbType.String);
            OleDbParameter Rack = new OleDbParameter("RACK", DbType.String);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);
            OleDbParameter FKPiso = new OleDbParameter("FK_ID_PISO", DbType.Int64);
            OleDbParameter Cuarto = new OleDbParameter("CUARTO", DbType.String);
            OleDbParameter EDUS = new OleDbParameter("EDUS", DbType.String);

            Nombre.Value = ElInventario.Nombre;
            FKIdProyecto.Value = ElInventario.FK_IDProyecto;
            FKIdModelo.Value = ElInventario.FK_IDModelos;
            IpInterna.Value = ElInventario.IPInterna;
            Monitoreable.Value = ElInventario.Monitoreable;
            FechaEntrega.Value = ElInventario.FechaEntrega;
            Activo.Value = ElInventario.Activo;
            Serie.Value = ElInventario.Serie;
            Rack.Value = ElInventario.Rack;
            FechaRegistro.Value = ElInventario.FechaRegistro;
            Estado.Value = ElInventario.Estado;
            FKPiso.Value = ElInventario.FK_IDPiso;
            Cuarto.Value = ElInventario.Cuarto;
            EDUS.Value = ElInventario.EDUS;


            cmd.Parameters.Add(Nombre);
            cmd.Parameters.Add(FKIdProyecto);
            cmd.Parameters.Add(FKIdModelo);
            cmd.Parameters.Add(IpInterna);
            cmd.Parameters.Add(Monitoreable);
            cmd.Parameters.Add(FechaEntrega);
            cmd.Parameters.Add(Activo);
            cmd.Parameters.Add(Serie);
            cmd.Parameters.Add(Rack);
            cmd.Parameters.Add(FechaRegistro);
            cmd.Parameters.Add(Estado);
            cmd.Parameters.Add(FKPiso);
            cmd.Parameters.Add(Cuarto);
            cmd.Parameters.Add(EDUS);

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
            return Respuesta;
        }

        public String AgregarReemplazoEquipoApi(ProyectoMesaDeServicioV2.Models.Inventario.ReemplazoEquipo ElReemplazo)
        {

            String Respuesta = "";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "{call AGREGAR_REEMPLAZO_EQUIPO(?,?,?,?,?,?,?,?)}";

            OleDbParameter SerieEntrante = new OleDbParameter("SERIE_ENTRANTE", DbType.String);
            OleDbParameter SerieSaliente = new OleDbParameter("SERIE_SALIENTE", DbType.String);
            OleDbParameter Tiquete = new OleDbParameter("TIQUETE", DbType.Int64);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);
            OleDbParameter IdEquipo = new OleDbParameter("FK_ID_EQUIPO", DbType.Int64);
            OleDbParameter IdUsuario = new OleDbParameter("FK_ID_USUARIO", DbType.Int64);
            OleDbParameter ActivoNuevo = new OleDbParameter("ACTIVO_NUEVO", DbType.String);

            SerieEntrante.Value = ElReemplazo.SerieEntrante;
            SerieSaliente.Value = ElReemplazo.SerieSaliente;
            Tiquete.Value = ElReemplazo.Tiquete;
            FechaRegistro.Value = ElReemplazo.FechaRegistro;
            Estado.Value = ElReemplazo.Estado;
            IdEquipo.Value = ElReemplazo.FKIdEquipo;
            IdUsuario.Value = ElReemplazo.FKIdUsuario;
            ActivoNuevo.Value = ElReemplazo.activoNuevo;

            cmd.Parameters.Add(SerieEntrante);
            cmd.Parameters.Add(SerieSaliente);
            cmd.Parameters.Add(Tiquete);
            cmd.Parameters.Add(FechaRegistro);
            cmd.Parameters.Add(Estado);
            cmd.Parameters.Add(IdEquipo);
            cmd.Parameters.Add(IdUsuario);
            cmd.Parameters.Add(ActivoNuevo);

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
            return Respuesta;
        }

        public String AgregarBitacoraEquipo(ProyectoMesaDeServicioV2.Models.Inventario.BitacoraEquipo ElEquipo)
        {

            String Respuesta = "";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "{call INSERTAR_BITACORA_EQUIPO(?,?,?,?,?,?,?)}";

            OleDbParameter idEquipo = new OleDbParameter("FK_ID_EQUIPO", DbType.Int64);
            OleDbParameter idUsuario = new OleDbParameter("FK_ID_USUARIO", DbType.Int64);
            OleDbParameter tipoAccion = new OleDbParameter("TIPO_ACCION", DbType.Int64);
            OleDbParameter valorAnterior = new OleDbParameter("VALOR_ANTERIOR", DbType.String);
            OleDbParameter nuevoValor = new OleDbParameter("NUEVO_VALOR", DbType.String);
            OleDbParameter FechaRegistro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int64);

            idEquipo.Value = ElEquipo.FKIdEquipo;
            idUsuario.Value = ElEquipo.FKIdUsuario;
            tipoAccion.Value = ElEquipo.TipoAccion;
            valorAnterior.Value = ElEquipo.ValorAnterior;
            nuevoValor.Value = ElEquipo.NuevoValor;
            FechaRegistro.Value = ElEquipo.FechaRegistro;
            Estado.Value = ElEquipo.Estado;

            cmd.Parameters.Add(idEquipo);
            cmd.Parameters.Add(idUsuario);
            cmd.Parameters.Add(tipoAccion);
            cmd.Parameters.Add(valorAnterior);
            cmd.Parameters.Add(nuevoValor);
            cmd.Parameters.Add(FechaRegistro);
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
            return Respuesta;
        }

        public String ModificarSerieEquiposSalienteApi(ProyectoMesaDeServicioV2.Models.Inventario.InventarioEdus ElEquipo)
        {

            String Respuesta = "";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "{call MODIFICAR_SERIE_ENTRANTE(?,?,?)}";

            OleDbParameter idEquipo = new OleDbParameter("ID", DbType.Int64);
            OleDbParameter SerieNueva = new OleDbParameter("SERIE", DbType.String);
            OleDbParameter ActivoNuevo = new OleDbParameter("ACTIVO", DbType.String);

            idEquipo.Value = ElEquipo.Id;
            SerieNueva.Value = ElEquipo.Serie;
            ActivoNuevo.Value = ElEquipo.Activo;

            cmd.Parameters.Add(idEquipo);
            cmd.Parameters.Add(SerieNueva);
            cmd.Parameters.Add(ActivoNuevo);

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
            return Respuesta;
        }

    }
}
