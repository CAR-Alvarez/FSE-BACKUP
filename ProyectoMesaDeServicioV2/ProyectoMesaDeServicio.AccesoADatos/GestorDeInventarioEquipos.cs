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
    public class GestorDeInventarioEquipos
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


        public List<ProyectoMesaDeServicioV2.Models.InventarioDelEquipo> ObtenerTodosElInventario()
        {

            List<ProyectoMesaDeServicioV2.Models.InventarioDelEquipo> LaListaDeInventarioEquipos = new List<ProyectoMesaDeServicioV2.Models.InventarioDelEquipo>();

            try
            {
                String queryString = "SELECT NOMBRE,FK_ID_PROYECTO,NUMERO_PISO,FK_ID_EQUIPO,IP_INTERNA,MONITOREABLE,FECHA_ENTREGA" +
      ",NUMERO_ACTA,UNIDAD_PROGRAMATICA,ACTIVO,SALA,RACK,FK_ID_CONTRATO,ESTADO,ID FROM INVENTARIO_EQUIPO";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.InventarioDelEquipo Inventario = new ProyectoMesaDeServicioV2.Models.InventarioDelEquipo();

                        Inventario.Nombre = reader[0].ToString();
                        Inventario.IdProyecto = int.Parse(reader[1].ToString());
                        Inventario.NumeroDePiso = reader[2].ToString().ToUpper();
                        Inventario.IdEquipo = int.Parse(reader[3].ToString());
                        Inventario.IpInterna = reader[4].ToString().ToUpper();
                        Inventario.Monitoreable = Boolean.Parse(reader[5].ToString());
                        Inventario.FechaDeEntrega = DateTime.Parse(reader[6].ToString());
                        Inventario.NumeroDeActa = reader[7].ToString().ToUpper();
                        Inventario.UnidadProgramatica = reader[8].ToString().ToUpper();
                        Inventario.Activo = reader[9].ToString().ToUpper();
                        Inventario.Sala = reader[10].ToString().ToUpper();
                        Inventario.Rack = reader[11].ToString().ToUpper();
                        Inventario.IdContrato = int.Parse(reader[12].ToString());
                        Inventario.Estado = int.Parse(reader[13].ToString());
                        Inventario.Id = int.Parse(reader[14].ToString());

                        LaListaDeInventarioEquipos.Add(Inventario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return LaListaDeInventarioEquipos;
        }

        public Models.InventarioDelEquipo ObtenerInventarioPorId(int Id)
        {

            ProyectoMesaDeServicioV2.Models.InventarioDelEquipo Inventario = new ProyectoMesaDeServicioV2.Models.InventarioDelEquipo();

            try
            {
                String queryString = "SELECT NOMBRE,FK_ID_PROYECTO,NUMERO_PISO,FK_ID_EQUIPO,IP_INTERNA,MONITOREABLE,FECHA_ENTREGA" +
      ",NUMERO_ACTA,UNIDAD_PROGRAMATICA,ACTIVO,SALA,RACK,FK_ID_CONTRATO,ESTADO,ID FROM INVENTARIO_EQUIPO WHERE ID='" + Id + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {

                        Inventario.Nombre = reader[0].ToString();
                        Inventario.IdProyecto = int.Parse(reader[1].ToString());
                        Inventario.NumeroDePiso = reader[2].ToString().ToUpper();
                        Inventario.IdEquipo = int.Parse(reader[3].ToString());
                        Inventario.IpInterna = reader[4].ToString().ToUpper();
                        Inventario.Monitoreable = Boolean.Parse(reader[5].ToString());
                        Inventario.FechaDeEntrega = DateTime.Parse(reader[6].ToString());
                        Inventario.NumeroDeActa = reader[7].ToString().ToUpper();
                        Inventario.UnidadProgramatica = reader[8].ToString().ToUpper();
                        Inventario.Activo = reader[9].ToString().ToUpper();
                        Inventario.Sala = reader[10].ToString().ToUpper();
                        Inventario.Rack = reader[11].ToString().ToUpper();
                        Inventario.IdContrato = int.Parse(reader[12].ToString());
                        Inventario.Estado = int.Parse(reader[13].ToString());
                        Inventario.Id = int.Parse(reader[14].ToString());


                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Inventario;
        }

        public Models.InventarioDelEquipo ObtenerUnInventarioEquipo(int IdDeEquipo, int IdDeContrato)
        {

            ProyectoMesaDeServicioV2.Models.InventarioDelEquipo Inventario = new ProyectoMesaDeServicioV2.Models.InventarioDelEquipo();

            try
            {
                String queryString = "SELECT" +
                                     ",NOMBRE" +
                                     ",FK_ID_PROYECTO" +
                                     ",NUMERO_PISO" +
                                     ",FK_ID_EQUIPO" +
                                     ",IP_INTERNA" +
                                     ",MONITOREABLE" +
                                     ",FECHA_ENTREGA" +
                                     ",NUMERO_ACTA" +
                                     ",UNIDAD_PROGRAMATICA" +
                                     ",ACTIVO" +
                                     ",SALA" +
                                     ",RACK" +
                                     ",FK_ID_CONTRATO" +
                                     ",ESTADO" +
                                     " ID" +
                                  " FROM INVENTARIO_EQUIPO where FK_ID_EQUIPO='" + IdDeEquipo + "' OR FK_ID_CONTRATO='" + IdDeContrato + "';";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {


                        Inventario.Nombre = reader[0].ToString().ToUpper();
                        Inventario.IdProyecto = int.Parse(reader[1].ToString());
                        Inventario.NumeroDePiso = reader[2].ToString().ToUpper();
                        Inventario.IdEquipo = int.Parse(reader[3].ToString());
                        Inventario.IpInterna = reader[4].ToString().ToUpper();
                        Inventario.Monitoreable = Boolean.Parse(reader[5].ToString());
                        Inventario.FechaDeEntrega = DateTime.Parse(reader[6].ToString());
                        Inventario.NumeroDeActa = reader[7].ToString().ToUpper();
                        Inventario.UnidadProgramatica = reader[8].ToString().ToUpper();
                        Inventario.Activo = reader[9].ToString().ToUpper();
                        Inventario.Sala = reader[10].ToString().ToUpper();
                        Inventario.Rack = reader[11].ToString().ToUpper();
                        Inventario.IdContrato = int.Parse(reader[12].ToString());
                        Inventario.Estado = int.Parse(reader[13].ToString());
                        Inventario.Id = int.Parse(reader[14].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
            return Inventario;
        }


        public void CambioDeEstado(ProyectoMesaDeServicioV2.Models.InventarioDelEquipo ElInventarioEquipo)
        {

            OleDbConnection myOleDbConnection = new OleDbConnection(Cadena);
            myOleDbConnection.Open();
            OleDbCommand cmd = myOleDbConnection.CreateCommand();
            cmd.CommandText = "UPDATE INVENTARIO_EQUIPO SET ESTADO = ? WHERE ID='" + ElInventarioEquipo.Id + "'";

            OleDbParameter EstadoInventarioEquipo = new OleDbParameter("ESTADO", DbType.Int32);

            EstadoInventarioEquipo.Value = ElInventarioEquipo.Estado;


            cmd.Parameters.Add(EstadoInventarioEquipo);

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

        public void Agregar(ProyectoMesaDeServicioV2.Models.InventarioDelEquipo ElNuevoInventarioEquipo)
        {
            /** conexion.Open();
             OleDbCommand cmd = conexion.CreateCommand();
             cmd.CommandText = "INSERT INTO INVENTARIO_EQUIPO (NOMBRE,FK_ID_PROYECTO ,NUMERO_PISO,FK_ID_EQUIPO,IP_INTERNA,MONITOREABLE" +
                               " ,FECHA_ENTREGA,NUMERO_ACTA,UNIDAD_PROGRAMATICA,ACTIVO,SALA,RACK,FK_ID_CONTRATO_EQUIPO,ESTADO) VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?)";

             OleDbParameter Nombre = new OleDbParameter("NOMBRE", DbType.String);
             OleDbParameter FkIdProyecto = new OleDbParameter("FK_ID_PROYECTO", DbType.Int32);
             OleDbParameter NumeroPiso = new OleDbParameter("NUMERO_PISO", DbType.String);
             OleDbParameter FkIdEquipo = new OleDbParameter("FK_ID_EQUIPO", DbType.Int32);
             OleDbParameter IpInterna = new OleDbParameter("IP_INTERNA", DbType.String);
             OleDbParameter Monitoreable = new OleDbParameter("MONITOREABLE", DbType.Boolean);
             OleDbParameter FechaEntrega = new OleDbParameter("FECHA_ENTREGA", DbType.DateTime);
             OleDbParameter NumeroActa = new OleDbParameter("NUMERO_ACTA", DbType.String);
             OleDbParameter UnidadProgramatica = new OleDbParameter("UNIDAD_PROGRAMATICA", DbType.String);
             OleDbParameter Activo = new OleDbParameter("ACTIVO", DbType.String);
             OleDbParameter Sala = new OleDbParameter("SALA", DbType.String);
             OleDbParameter Rack = new OleDbParameter("RACK", DbType.String);
             OleDbParameter FkIdContratoEquipo = new OleDbParameter("FK_ID_CONTRATO_EQUIPO", DbType.Int32);
             OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);

             Nombre.Value = ElNuevoInventarioEquipo.Nombre;
             FkIdProyecto.Value = ElNuevoInventarioEquipo.FkIdProyecto;
             NumeroPiso.Value = ElNuevoInventarioEquipo.NumeroPiso;
             FkIdEquipo.Value = ElNuevoInventarioEquipo.FkIdEquipo;
             IpInterna.Value = ElNuevoInventarioEquipo.IpInterna;
             Monitoreable.Value = ElNuevoInventarioEquipo.Monitoreable;
             FechaEntrega.Value = ElNuevoInventarioEquipo.FechaEntrega;
             NumeroActa.Value = ElNuevoInventarioEquipo.NumeroActa;
             UnidadProgramatica.Value = ElNuevoInventarioEquipo.UnidadProgramatica;
             Activo.Value = ElNuevoInventarioEquipo.Activo;
             Sala.Value = ElNuevoInventarioEquipo.Sala;
             FkIdContratoEquipo.Value = ElNuevoInventarioEquipo.FkIdContratoEquipo;
             Estado.Value = ElNuevoInventarioEquipo.Estado;

             cmd.Parameters.Add(Nombre);
             cmd.Parameters.Add(FkIdProyecto);
             cmd.Parameters.Add(NumeroPiso);
             cmd.Parameters.Add(FkIdEquipo);
             cmd.Parameters.Add(IpInterna);
             cmd.Parameters.Add(Monitoreable);
             cmd.Parameters.Add(FechaEntrega);
             cmd.Parameters.Add(NumeroActa);
             cmd.Parameters.Add(UnidadProgramatica);
             cmd.Parameters.Add(Activo);
             cmd.Parameters.Add(Sala);
             cmd.Parameters.Add(Rack);
             cmd.Parameters.Add(FkIdContratoEquipo);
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
             }*/

        }



        /////////////////////////////////////// NUEVAS CONSULTAS A BD INVENTAROS: FONTHELPEDESK ///////////////////////////////////////

        public List<ProyectoMesaDeServicioV2.Models.InventarioDelEquipo> ObtenerListasParaInventario()
        {
            List<ProyectoMesaDeServicioV2.Models.InventarioDelEquipo> ListaDeInventarios = new List<ProyectoMesaDeServicioV2.Models.InventarioDelEquipo>();

            try
            {

                String queryString = "SELECT SERIE, ACTIVO, NOMBRE FROM VINVENTARIO";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.InventarioDelEquipo ElInventario = new ProyectoMesaDeServicioV2.Models.InventarioDelEquipo();
                        ElInventario.Serie = reader[0].ToString();
                        ElInventario.Activo = reader[1].ToString();
                        ElInventario.Nombre = reader[2].ToString().ToUpper();

                        ListaDeInventarios.Add(ElInventario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeInventarios;
        }
        public List<ProyectoMesaDeServicioV2.Models.InventarioDelEquipo> ObtenerListadeSeries()
        {
            List<ProyectoMesaDeServicioV2.Models.InventarioDelEquipo> ListaDeInventarios = new List<ProyectoMesaDeServicioV2.Models.InventarioDelEquipo>();

            try
            {

                //String queryString = "SELECT SERIE FROM VINVENTARIO WHERE SERIE <> '' AND SERIE IS NOT NULL";
                String queryString = "SELECT DISTINCT SERIE FROM VINVENTARIO WHERE SERIE <> '' AND SERIE IS NOT NULL AND SERIE <> 'N/A'" +
                                     " UNION ALL" +
                                     " SELECT DISTINCT NOMBRE FROM VINVENTARIO WHERE NOMBRE <> '' AND NOMBRE IS NOT NULL AND NOMBRE <> 'N/A' AND SERIE<> NOMBRE";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.InventarioDelEquipo ElInventario = new ProyectoMesaDeServicioV2.Models.InventarioDelEquipo();
                        ElInventario.Serie = reader[0].ToString();

                        ListaDeInventarios.Add(ElInventario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeInventarios;
        }

        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeInventario(String Dato)
        {
            List<ProyectoMesaDeServicioV2.Models.Tiquete> ListaDeInventarios = new List<ProyectoMesaDeServicioV2.Models.Tiquete>();

            try
            {
                //String queryString = "SELECT FAMILIA, MARCA, MODELO, ACTIVO, SERIE, NOMBRE FROM VINVENTARIO" +
                //   " WHERE SERIE = '" + Dato + "' OR ACTIVO = '" + Dato + "' OR NOMBRE = '" + Dato + "'; ";

                String queryString = "SELECT F.NOMBRE AS FAMILIA ,M.NOMBRE AS MARCA, MO.NOMBRE AS MODELO FROM TIPOS T " +
                                " JOIN FAMILIAS F ON T.ID = F.ID_TIPO" +
                                " JOIN MARCAS M ON F.ID_MARCA = M.ID" +
                                " JOIN MODELOS MO ON F.ID = MO.ID_FAMILIA" +
                                " WHERE T.NOMBRE = '" + Dato + "' ORDER BY T.NOMBRE ASC";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Tiquete ElInventario = new ProyectoMesaDeServicioV2.Models.Tiquete();
                        ElInventario.DescripcionEquipo = reader[0].ToString().ToUpper();
                        ElInventario.Marca = reader[1].ToString().ToUpper();
                        ElInventario.Modelo = reader[2].ToString().ToUpper();
                        ListaDeInventarios.Add(ElInventario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeInventarios;
        }


        public bool CambiarEstado(int IdInventario, int Estado)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();

            cmd.CommandText = "UPDATE INVENTARIO SET ESTADO =" + Estado + ",FECHA_MODIFICACION = GETDATE() WHERE ID = " + IdInventario;



            try
            {
                cmd.ExecuteNonQuery();
                return true; //"Se ha actualizado con éxito.";
            }
            catch (Exception errorMens)
            {
                return false; //"Ha ocurrido un error. El error es: " + errorMens.Message.ToString();
            }
            finally
            {
                cmd.Connection.Close();
            }
        }

        public List<ProyectoMesaDeServicioV2.Models.MarcasEquipos> ObtenerMarcas()
        {
            List<ProyectoMesaDeServicioV2.Models.MarcasEquipos> ListaMostrar = new List<ProyectoMesaDeServicioV2.Models.MarcasEquipos>();

            try
            {

                String queryString = "SELECT ID, NOMBRE FROM MARCAS";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.MarcasEquipos LasMarcas = new ProyectoMesaDeServicioV2.Models.MarcasEquipos();
                        LasMarcas.ID_Marca = int.Parse(reader[0].ToString());
                        LasMarcas.NombreMarca = reader[1].ToString();
                        ListaMostrar.Add(LasMarcas);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }



            return ListaMostrar;
        }
        public List<ProyectoMesaDeServicioV2.Models.MarcasEquipos> ObtenerMarcas(int Tipo)
        {
            List<ProyectoMesaDeServicioV2.Models.MarcasEquipos> ListaMostrar = new List<ProyectoMesaDeServicioV2.Models.MarcasEquipos>();

            try
            {

                String queryString = "SELECT ID, NOMBRE FROM MARCAS WHERE ID IN (SELECT DISTINCT(ID_MARCA) FROM VMODELOS WHERE ID_TIPO=" + Tipo + ")";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.MarcasEquipos LasMarcas = new ProyectoMesaDeServicioV2.Models.MarcasEquipos();
                        LasMarcas.ID_Marca = int.Parse(reader[0].ToString());
                        LasMarcas.NombreMarca = reader[1].ToString();
                        ListaMostrar.Add(LasMarcas);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }



            return ListaMostrar;
        }
        public List<ProyectoMesaDeServicioV2.Models.TiposEquipos> ObtenerTipos(int Tipos)
        {
            List<ProyectoMesaDeServicioV2.Models.TiposEquipos> ListaMostrar = new List<ProyectoMesaDeServicioV2.Models.TiposEquipos>();

            try
            {
                String queryString = "";


                if (Tipos == 1)
                {
                    //String queryString = "SELECT ID, NOMBRE FROM TIPOS";
                    queryString = "SELECT DISTINCT TIPO" +
                                      "  FROM VINVENTARIO" +
                                      "  WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE','EN CUSTODIA DEL TÉCNICO/REGIONAL') AND PROYECTO='EDUS Hospitales')";
                }
                else
                {
                    queryString = "SELECT DISTINCT TIPO" +
                                    "  FROM VINVENTARIO" +
                                    "  WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE','EN CUSTODIA DEL TÉCNICO/REGIONAL') AND PROYECTO='EBAIS')";
                }
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.TiposEquipos LosTipos = new Models.TiposEquipos();
                        //LosTipos.ID_Tipo = int.Parse(reader[0].ToString());
                        LosTipos.NombreTipo = reader[0].ToString();
                        LosTipos.NombreTipo = reader[0].ToString();
                        ListaMostrar.Add(LosTipos);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }



            return ListaMostrar;
        }
        public List<ProyectoMesaDeServicioV2.Models.TiposEquipos> ObtenerTipos()
        {
            List<ProyectoMesaDeServicioV2.Models.TiposEquipos> ListaMostrar = new List<ProyectoMesaDeServicioV2.Models.TiposEquipos>();

            try
            {



                String queryString = "SELECT ID, NOMBRE FROM TIPOS";




                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Models.TiposEquipos LosTipos = new Models.TiposEquipos();
                        LosTipos.ID_Tipo = int.Parse(reader[0].ToString());
                        LosTipos.NombreTipo = reader[1].ToString();
                        ListaMostrar.Add(LosTipos);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }



            return ListaMostrar;
        }
        public List<ProyectoMesaDeServicioV2.Models.TiposProyectos> ObtenerProyectos()
        {
            List<ProyectoMesaDeServicioV2.Models.TiposProyectos> ListaMostrar = new List<ProyectoMesaDeServicioV2.Models.TiposProyectos>();

            try
            {

                String queryString = "SELECT ID, NOMBRE FROM PROYECTOS";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.TiposProyectos LosTipos = new ProyectoMesaDeServicioV2.Models.TiposProyectos();
                        LosTipos.ID_Tipo = int.Parse(reader[0].ToString());
                        LosTipos.NombreProyecto = reader[1].ToString();
                        ListaMostrar.Add(LosTipos);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }



            return ListaMostrar;
        }
        public List<ProyectoMesaDeServicioV2.Models.TiposEdificios> ObtenerEdificios(int ID_Proyecto)
        {
            List<ProyectoMesaDeServicioV2.Models.TiposEdificios> ListaMostrar = new List<ProyectoMesaDeServicioV2.Models.TiposEdificios>();

            try
            {
                String queryString = "SELECT ID, NOMBRE FROM EDIFICIOS WHERE ESTADO = 1 AND ID_Proyecto=" + ID_Proyecto;
                if (ID_Proyecto==9999)
                {
                    queryString = "SELECT ID, NOMBRE FROM EDIFICIOS WHERE ESTADO = 1 AND ID_Proyecto in (SELECT ID FROM PROYECTOS WHERE NOMBRE='EBAIS')";
                }

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.TiposEdificios LosTipos = new ProyectoMesaDeServicioV2.Models.TiposEdificios();
                        LosTipos.ID_Tipo = int.Parse(reader[0].ToString());
                        LosTipos.NombreEdificio = reader[1].ToString();
                        ListaMostrar.Add(LosTipos);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }



            return ListaMostrar;
        }

        public List<ProyectoMesaDeServicioV2.Models.TiposPisos> ObtenerPisos(int ID_Edificio)
        {
            List<ProyectoMesaDeServicioV2.Models.TiposPisos> ListaMostrar = new List<ProyectoMesaDeServicioV2.Models.TiposPisos>();

            try
            {

                String queryString = "SELECT ID, DESCRIPCION FROM PISOS WHERE ID_Edificio=" + ID_Edificio;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.TiposPisos LosTipos = new ProyectoMesaDeServicioV2.Models.TiposPisos();
                        LosTipos.ID_Tipo = int.Parse(reader[0].ToString());
                        LosTipos.NombrePisos = reader[1].ToString();
                        ListaMostrar.Add(LosTipos);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }



            return ListaMostrar;
        }

        public List<ProyectoMesaDeServicioV2.Models.FamiliasEquipos> ObtenerFamilias(int Marca, int Tipo)
        {
            List<ProyectoMesaDeServicioV2.Models.FamiliasEquipos> ListaMostrar = new List<ProyectoMesaDeServicioV2.Models.FamiliasEquipos>();

            try
            {

                String queryString = "SELECT ID, NOMBRE FROM FAMILIAS WHERE ID_MARCA = " + Marca + " AND ID_TIPO = " + Tipo;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.FamiliasEquipos LasFamilias = new ProyectoMesaDeServicioV2.Models.FamiliasEquipos();
                        LasFamilias.ID_Familia = int.Parse(reader[0].ToString());
                        LasFamilias.NombreFamilia = reader[1].ToString();
                        ListaMostrar.Add(LasFamilias);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }



            return ListaMostrar;
        }
        public List<ProyectoMesaDeServicioV2.Models.ModelosEquipos> ObtenerModelos(int Familia)
        {
            List<ProyectoMesaDeServicioV2.Models.ModelosEquipos> ListaMostrar = new List<ProyectoMesaDeServicioV2.Models.ModelosEquipos>();

            try
            {

                String queryString = "SELECT ID, NOMBRE FROM MODELOS WHERE ID_FAMILIA = " + Familia;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.ModelosEquipos LosModelos = new ProyectoMesaDeServicioV2.Models.ModelosEquipos();
                        LosModelos.ID_Modelo = int.Parse(reader[0].ToString());
                        LosModelos.NombreModelo = reader[1].ToString();
                        ListaMostrar.Add(LosModelos);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }



            return ListaMostrar;
        }
        public List<ProyectoMesaDeServicioV2.Models.Familia> ObtenerFamilias()
        {
            List<ProyectoMesaDeServicioV2.Models.Familia> LaListaDeFamilias = new List<ProyectoMesaDeServicioV2.Models.Familia>();

            try
            {
                String queryString = "SELECT ID, NOMBRE,DESCRIPCION FROM FAMILIAS;";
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
                        // Familia.Estado = int.Parse(reader[3].ToString());
                        //Familia.FechaDeRegistro = DateTime.Parse(reader[4].ToString());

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
        public List<ProyectoMesaDeServicioV2.Models.ModelosEquipos> ObtenerTodosLosModelos()
        {
            List<ProyectoMesaDeServicioV2.Models.ModelosEquipos> ListaMostrar = new List<ProyectoMesaDeServicioV2.Models.ModelosEquipos>();

            try
            {

                String queryString = "SELECT ID, NOMBRE FROM MODELOS";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.ModelosEquipos LosModelos = new ProyectoMesaDeServicioV2.Models.ModelosEquipos();
                        LosModelos.ID_Modelo = int.Parse(reader[0].ToString());
                        LosModelos.NombreModelo = reader[1].ToString();
                        ListaMostrar.Add(LosModelos);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }



            return ListaMostrar;
        }

        public bool RegistroDeInventario_Sugerido(ProyectoMesaDeServicioV2.Models.InventarioDelEquipo ElNuevoInventarioEquipo)
        {
            bool Resultado = false; //= "ERROR.. NO se realizó el registro de inventario.";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO INVENTARIO_SUGERIDO (NOMBRE, ID_MODELO, ACTIVO, SERIE, IP_INTERNA1, ID_USUARIO, FECHA_REGISTRO, ESTADO, CONFIRMADO) VALUES (?,?,?,?,?,?,?,?,?)";

            OleDbParameter Nombre = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter Modelo = new OleDbParameter("ID_MODELO", DbType.Int64);
            OleDbParameter Activo = new OleDbParameter("ACTIVO", DbType.String);
            OleDbParameter Serie = new OleDbParameter("SERIE", DbType.String);
            OleDbParameter IP = new OleDbParameter("IP_INTERNA1", DbType.String);
            OleDbParameter Usuario = new OleDbParameter("ID_USUARIO", DbType.Int64);
            OleDbParameter Fecha_Registro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);
            OleDbParameter Confirmado = new OleDbParameter("CONFIRMADO", DbType.Boolean);

            Nombre.Value = ElNuevoInventarioEquipo.Nombre;
            Modelo.Value = ElNuevoInventarioEquipo.Modelo;
            Activo.Value = ElNuevoInventarioEquipo.Activo;
            Serie.Value = ElNuevoInventarioEquipo.Serie;
            IP.Value = ElNuevoInventarioEquipo.IpInterna;
            Usuario.Value = ElNuevoInventarioEquipo.ID_Usuario;
            Fecha_Registro.Value = ElNuevoInventarioEquipo.FechaDeRegistro;
            Estado.Value = ElNuevoInventarioEquipo.Estado;
            Confirmado.Value = ElNuevoInventarioEquipo.Confirmado;

            cmd.Parameters.Add(Nombre);
            cmd.Parameters.Add(Modelo);
            cmd.Parameters.Add(Activo);
            cmd.Parameters.Add(Serie);
            cmd.Parameters.Add(IP);
            cmd.Parameters.Add(Usuario);
            cmd.Parameters.Add(Fecha_Registro);
            cmd.Parameters.Add(Estado);
            cmd.Parameters.Add(Confirmado);

            try
            {
                cmd.ExecuteNonQuery();
                Resultado = true; //"Se registró el inventario de forma exitosa.";
            }
            catch (Exception errorMens)
            {
                errorMens.Message.ToString();
                Resultado = false; //"Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + errorMens;
            }
            finally
            {
                cmd.Connection.Close();
            }
            return Resultado;
        }
        public bool RegistroDeInventario_Sugerido(int actual, ProyectoMesaDeServicioV2.Models.InventarioDelEquipo ElNuevoInventarioEquipo)
        {
            bool Resultado = false; //= "ERROR.. NO se realizó el registro de inventario.";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();


            OleDbParameter Nombre = new OleDbParameter("NOMBRE", DbType.String);
            OleDbParameter Modelo = new OleDbParameter("ID_MODELO", DbType.Int64);
            OleDbParameter Proyecto = new OleDbParameter("ID_PROYECTO", DbType.Int64);
            OleDbParameter Piso = new OleDbParameter("ID_PISO", DbType.Int64);
            OleDbParameter Activo = new OleDbParameter("ACTIVO", DbType.String);
            OleDbParameter Serie = new OleDbParameter("SERIE", DbType.String);
            OleDbParameter IP = new OleDbParameter("IP_INTERNA1", DbType.String);
            OleDbParameter Usuario = new OleDbParameter("ID_USUARIO", DbType.Int64);
            OleDbParameter Fecha_Registro = new OleDbParameter("FECHA_REGISTRO", DbType.DateTime);
            OleDbParameter Estado = new OleDbParameter("ESTADO", DbType.Int32);
            OleDbParameter Confirmado = new OleDbParameter("CONFIRMADO", DbType.Boolean);
            OleDbParameter Sala = new OleDbParameter("SALA", DbType.String);
            OleDbParameter Rack = new OleDbParameter("RACK", DbType.String);

            Nombre.Value = ElNuevoInventarioEquipo.Nombre;
            Modelo.Value = ElNuevoInventarioEquipo.Modelo;
            Proyecto.Value = ElNuevoInventarioEquipo.IdProyecto;
            Piso.Value = ElNuevoInventarioEquipo.IdPiso;
            Activo.Value = ElNuevoInventarioEquipo.Activo;
            Serie.Value = ElNuevoInventarioEquipo.Serie;
            IP.Value = ElNuevoInventarioEquipo.IpInterna;
            Usuario.Value = ElNuevoInventarioEquipo.ID_Usuario;
            Fecha_Registro.Value = ElNuevoInventarioEquipo.FechaDeRegistro;
            Estado.Value = ElNuevoInventarioEquipo.Estado;
            Confirmado.Value = ElNuevoInventarioEquipo.Confirmado;
            Sala.Value = ElNuevoInventarioEquipo.Sala;
            Rack.Value = ElNuevoInventarioEquipo.Rack;

            cmd.Parameters.Add(Nombre);
            cmd.Parameters.Add(Modelo);


            if (ElNuevoInventarioEquipo.IdProyecto == 9999)
            {
                cmd.CommandText = "INSERT INTO INVENTARIO_SUGERIDO (NOMBRE, ID_MODELO,ID_PISO, ACTIVO, SERIE, IP_INTERNA1, ID_USUARIO, FECHA_REGISTRO, ESTADO, CONFIRMADO,SALA,RACK,ID_PROYECTO) VALUES (?,?,?,?,?,?,?,?,?,?,?,?,(SELECT ID FROM PROYECTOS WHERE NOMBRE='IMP_EBAIS'))";
                cmd.Parameters.Add(Piso);
                cmd.Parameters.Add(Activo);
                cmd.Parameters.Add(Serie);
                cmd.Parameters.Add(IP);
                cmd.Parameters.Add(Usuario);
                cmd.Parameters.Add(Fecha_Registro);
                cmd.Parameters.Add(Estado);
                cmd.Parameters.Add(Confirmado);
                cmd.Parameters.Add(Sala);
                cmd.Parameters.Add(Rack);
            }
            else
            {
                cmd.CommandText = "INSERT INTO INVENTARIO_SUGERIDO (NOMBRE, ID_MODELO,ID_PROYECTO,ID_PISO, ACTIVO, SERIE, IP_INTERNA1, ID_USUARIO, FECHA_REGISTRO, ESTADO, CONFIRMADO,SALA,RACK) VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?)";
                cmd.Parameters.Add(Proyecto);
                cmd.Parameters.Add(Piso);
                cmd.Parameters.Add(Activo);
                cmd.Parameters.Add(Serie);
                cmd.Parameters.Add(IP);
                cmd.Parameters.Add(Usuario);
                cmd.Parameters.Add(Fecha_Registro);
                cmd.Parameters.Add(Estado);
                cmd.Parameters.Add(Confirmado);
                cmd.Parameters.Add(Sala);
                cmd.Parameters.Add(Rack);
            }

            try
            {
                cmd.ExecuteNonQuery();
                Resultado = true; //"Se registró el inventario de forma exitosa.";
            }
            catch (Exception errorMens)
            {
                errorMens.Message.ToString();
                Resultado = false; //"Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + errorMens;
            }
            finally
            {
                cmd.Connection.Close();
            }
            return Resultado;
        }

        public int NuevoEquipoRegistrado(int Modelo, String Activo, int Usuario)
        {
            int IDaMostrar = 0;

            try
            {

                String queryString = "SELECT MAX(ID) FROM INVENTARIO_SUGERIDO WHERE ID_MODELO = " + Modelo + " AND ACTIVO = '" + Activo +
                    "' AND ID_USUARIO = " + Usuario + " AND CONFIRMADO = 0";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        IDaMostrar = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }



            return IDaMostrar;
        }

        public String EstadoInventario(int IdInventario, String Tabla)
        {
            String EstadoaMostrar = "";

            try
            {

                String queryString = "SELECT e.NOMBRE FROM " + Tabla + " i JOIN ESTADOS e ON i.ESTADO = e.ID WHERE i.ID = " + IdInventario;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        EstadoaMostrar = reader[0].ToString();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }



            return EstadoaMostrar;
        }

        public String RegistrarHistorial(Models.Historial.HistoricoDelInventario ElNuevoHistorico)
        {
            String Resultado = "ERROR.. NO se realizó el registro del historial de inventario.";
            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "INSERT INTO HISTORIAL_INVENTARIO (ACCION,ID_USUARIO, ID_INVENTARIO, VALOR_ANTERIOR, VALOR_ACTUAL,FECHA_REGISTRO) VALUES (?,?,?,?,?,getdate())";

            OleDbParameter Accion = new OleDbParameter("ACCION", DbType.String);
            OleDbParameter Usuario = new OleDbParameter("ID_USUARIO", DbType.Int64);
            OleDbParameter Inventario = new OleDbParameter("ID_INVENTARIO", DbType.Int64);
            OleDbParameter ValorAnterior = new OleDbParameter("VALOR_ANTERIOR", DbType.String);
            OleDbParameter ValorActual = new OleDbParameter("VALOR_ACTUAL", DbType.String);

            Accion.Value = ElNuevoHistorico.Accion;
            Usuario.Value = ElNuevoHistorico.IdUsuario;
            Inventario.Value = ElNuevoHistorico.IdIObjeto;
            ValorAnterior.Value = ElNuevoHistorico.ValorAnterior;
            ValorActual.Value = ElNuevoHistorico.ValorActual;

            cmd.Parameters.Add(Accion);
            cmd.Parameters.Add(Usuario);
            cmd.Parameters.Add(Inventario);
            cmd.Parameters.Add(ValorAnterior);
            cmd.Parameters.Add(ValorActual);

            try
            {
                cmd.ExecuteNonQuery();
                Resultado = "Se registró el historial del inventario de forma exitosa.";
            }
            catch (Exception errorMens)
            {
                errorMens.Message.ToString();
                Resultado = "Ha ocurrido un error, favor comunicarse con el administrador. El error es: " + errorMens;
            }
            finally
            {
                cmd.Connection.Close();
            }
            return Resultado;
        }
        public bool CambiarEstadoEquipoICE(int IdInventario, int Estado)
        {

            conexion.Open();
            OleDbCommand cmd = conexion.CreateCommand();
            cmd.CommandText = "UPDATE INVENTARIO_ICE SET ESTADO =" + Estado + " WHERE ID = " + IdInventario;

            try
            {
                cmd.ExecuteNonQuery();
                return true; //"Se ha actualizado con éxito.";
            }
            catch (Exception errorMens)
            {
                return false; //"Ha ocurrido un error. El error es: " + errorMens.Message.ToString();
            }
            finally
            {
                cmd.Connection.Close();
            }
        }

        public String ObtenerClientexSerie(String Serie)
        {
            String NombreaMostrar = "";

            try
            {

                String queryString = "SELECT C.NOMBRE FROM INVENTARIO I JOIN PROYECTOS P ON I.ID_PROYECTO = P.ID JOIN CLIENTES C ON P.ID_CLIENTE = C.ID WHERE SERIE = '" + Serie + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        NombreaMostrar = reader[0].ToString();
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }



            return NombreaMostrar;
        }

        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeInventarioxSerie(String Dato)
        {
            List<ProyectoMesaDeServicioV2.Models.Tiquete> ListaDeInventarios = new List<ProyectoMesaDeServicioV2.Models.Tiquete>();

            try
            {

                String queryString = "SELECT FAMILIA, MARCA, MODELO, ACTIVO, SERIE, NOMBRE FROM VINVENTARIO" +
                    " WHERE SERIE = '" + Dato + "'";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Tiquete ElInventario = new ProyectoMesaDeServicioV2.Models.Tiquete();
                        ElInventario.DescripcionEquipo = reader[0].ToString().ToUpper();
                        ElInventario.Marca = reader[1].ToString().ToUpper();
                        ElInventario.Modelo = reader[2].ToString().ToUpper();
                        ElInventario.NumeroDeActivo = reader[3].ToString().ToUpper();
                        ElInventario.SerieDeEquipo = reader[4].ToString();
                        ElInventario.NombreDeEmpresa = reader[5].ToString(); // --> Se elije este campo para nombre de equipo para no crear otro campo
                        ListaDeInventarios.Add(ElInventario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeInventarios;
        }

        public int ObtenerIDInventarioxSerieActivoNombre(String Serie, String Activo, String Nombre)
        {
            int Inventario_ID = 0;

            try
            {

                String queryString = "SELECT ID FROM VINVENTARIO WHERE SERIE = '" + Serie + "' AND ACTIVO = '" + Activo + "' AND NOMBRE = '" + Nombre;
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Inventario_ID = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Inventario_ID;
        }
        public int ObtenerIDModeloxSKU(String SKU)
        {
            int Inventario_ID = 0;

            try
            {

                String queryString = "SELECT TOP 1 ID FROM MODELOS WHERE ltrim(rtrim(NUMERO_PARTE)) like '" + SKU + "%' ORDER BY FECHA_REGISTRO DESC";
                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        Inventario_ID = int.Parse(reader[0].ToString());
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return Inventario_ID;
        }

        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeFamilia(String Dato)
        {
            List<ProyectoMesaDeServicioV2.Models.Tiquete> ListaDeInventarios = new List<ProyectoMesaDeServicioV2.Models.Tiquete>();

            try
            {

                String queryString = "SELECT DISTINCT F.NOMBRE AS FAMILIA FROM TIPOS T " +
                                " JOIN FAMILIAS F ON T.ID = F.ID_TIPO" +
                                " WHERE T.NOMBRE = '" + Dato + "'";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Tiquete ElInventario = new ProyectoMesaDeServicioV2.Models.Tiquete();
                        ElInventario.DescripcionEquipo = reader[0].ToString().ToUpper();

                        ListaDeInventarios.Add(ElInventario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeInventarios;
        }


        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeFamiliaH(String Dato)
        {
            List<ProyectoMesaDeServicioV2.Models.Tiquete> ListaDeInventarios = new List<ProyectoMesaDeServicioV2.Models.Tiquete>();

            try
            {
                String queryString = "SELECT DISTINCT FAMILIA  FROM VINVENTARIO  WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE','EN CUSTODIA DEL TÉCNICO/REGIONAL')" +
                  " AND PROYECTO='EDUS Hospitales' AND TIPO = '" + Dato + "')";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Tiquete ElInventario = new ProyectoMesaDeServicioV2.Models.Tiquete();
                        ElInventario.DescripcionEquipo = reader[0].ToString().ToUpper();

                        ListaDeInventarios.Add(ElInventario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeInventarios;
        }
        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeFamiliaE(String Dato)
        {
            List<ProyectoMesaDeServicioV2.Models.Tiquete> ListaDeInventarios = new List<ProyectoMesaDeServicioV2.Models.Tiquete>();

            try
            {
                String queryString = "SELECT DISTINCT FAMILIA  FROM VINVENTARIO  WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE','EN CUSTODIA DEL TÉCNICO/REGIONAL')" +
                  " AND PROYECTO='EBAIS' AND TIPO = '" + Dato + "')";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Tiquete ElInventario = new ProyectoMesaDeServicioV2.Models.Tiquete();
                        ElInventario.DescripcionEquipo = reader[0].ToString().ToUpper();

                        ListaDeInventarios.Add(ElInventario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeInventarios;
        }
        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeMarcas(String Dato)
        {
            List<ProyectoMesaDeServicioV2.Models.Tiquete> ListaDeInventarios = new List<ProyectoMesaDeServicioV2.Models.Tiquete>();

            try
            {

                String queryString = "SELECT  DISTINCT M.NOMBRE AS MARCA FROM TIPOS T " +
                                    " JOIN FAMILIAS F ON T.ID = F.ID_TIPO" +
                                    " JOIN MARCAS M ON F.ID_MARCA = M.ID" +
                                    " WHERE T.NOMBRE = '" + Dato + "'";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Tiquete ElInventario = new ProyectoMesaDeServicioV2.Models.Tiquete();
                        ElInventario.Marca = reader[0].ToString().ToUpper();

                        ListaDeInventarios.Add(ElInventario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeInventarios;
        }
        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeMarcasH(String Dato)
        {
            List<ProyectoMesaDeServicioV2.Models.Tiquete> ListaDeInventarios = new List<ProyectoMesaDeServicioV2.Models.Tiquete>();

            try
            {

                String queryString = "SELECT DISTINCT MARCA  FROM VINVENTARIO  WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE','EN CUSTODIA DEL TÉCNICO/REGIONAL')" +
             " AND PROYECTO='EDUS Hospitales'  AND TIPO = '" + Dato + "')";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Tiquete ElInventario = new ProyectoMesaDeServicioV2.Models.Tiquete();
                        ElInventario.Marca = reader[0].ToString().ToUpper();

                        ListaDeInventarios.Add(ElInventario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeInventarios;
        }
        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeMarcasE(String Dato)
        {
            List<ProyectoMesaDeServicioV2.Models.Tiquete> ListaDeInventarios = new List<ProyectoMesaDeServicioV2.Models.Tiquete>();

            try
            {

                String queryString = "SELECT DISTINCT MARCA  FROM VINVENTARIO  WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE','EN CUSTODIA DEL TÉCNICO/REGIONAL')" +
             " AND PROYECTO='EBAIS'  AND TIPO = '" + Dato + "')";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Tiquete ElInventario = new ProyectoMesaDeServicioV2.Models.Tiquete();
                        ElInventario.Marca = reader[0].ToString().ToUpper();

                        ListaDeInventarios.Add(ElInventario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeInventarios;
        }

        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeModelos(String Dato)
        {
            List<ProyectoMesaDeServicioV2.Models.Tiquete> ListaDeInventarios = new List<ProyectoMesaDeServicioV2.Models.Tiquete>();

            try
            {

                String queryString = "SELECT DISTINCT MO.NOMBRE AS MODELO  FROM TIPOS T " +
                                    " JOIN FAMILIAS F ON T.ID = F.ID_TIPO" +
                                    " JOIN MODELOS MO ON F.ID = MO.ID_FAMILIA " +
                                    " WHERE T.NOMBRE = '" + Dato + "'";

                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Tiquete ElInventario = new ProyectoMesaDeServicioV2.Models.Tiquete();
                        ElInventario.Modelo = reader[0].ToString().ToUpper();

                        ListaDeInventarios.Add(ElInventario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeInventarios;
        }
        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeModelosH(String Dato)
        {
            List<ProyectoMesaDeServicioV2.Models.Tiquete> ListaDeInventarios = new List<ProyectoMesaDeServicioV2.Models.Tiquete>();

            try
            {
                String queryString = "SELECT DISTINCT MODELO  FROM VINVENTARIO  WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE','EN CUSTODIA DEL TÉCNICO/REGIONAL')" +
          " AND PROYECTO='EDUS Hospitales'  AND TIPO = '" + Dato + "')";


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Tiquete ElInventario = new ProyectoMesaDeServicioV2.Models.Tiquete();
                        ElInventario.Modelo = reader[0].ToString().ToUpper();

                        ListaDeInventarios.Add(ElInventario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeInventarios;
        }
        public List<ProyectoMesaDeServicioV2.Models.Tiquete> ObtenerDatosDeModelosE(String Dato)
        {
            List<ProyectoMesaDeServicioV2.Models.Tiquete> ListaDeInventarios = new List<ProyectoMesaDeServicioV2.Models.Tiquete>();

            try
            {
                String queryString = "SELECT DISTINCT MODELO  FROM VINVENTARIO  WHERE(ESTADO NOT IN('INACTIVO', 'EN CUSTODIA DEL ICE','EN CUSTODIA DEL TÉCNICO/REGIONAL')" +
          " AND PROYECTO='EBAIS'  AND TIPO = '" + Dato + "')";


                conexion.Open();
                OleDbCommand ConexionABaseDeDatos = new OleDbCommand(queryString, conexion);

                OleDbDataReader reader = ConexionABaseDeDatos.ExecuteReader();
                while (reader.Read())
                {
                    if (reader[0] != null)
                    {
                        ProyectoMesaDeServicioV2.Models.Tiquete ElInventario = new ProyectoMesaDeServicioV2.Models.Tiquete();
                        ElInventario.Modelo = reader[0].ToString().ToUpper();

                        ListaDeInventarios.Add(ElInventario);
                    }
                }
                conexion.Close();
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }

            return ListaDeInventarios;
        }
    }
}
