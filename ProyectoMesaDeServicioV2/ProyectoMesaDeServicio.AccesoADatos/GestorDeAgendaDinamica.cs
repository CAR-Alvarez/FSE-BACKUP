using Oracle.ManagedDataAccess.Client;
using ProyectoMesaDeServicioV2.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.AccesoADatos
{
    public class GestorDeAgendaDinamica
    {
        static String CadenaOracle = ConfigurationManager.ConnectionStrings["JDEConection"].ConnectionString;
        public OracleConnectionStringBuilder conexion = new OracleConnectionStringBuilder(CadenaOracle);
        public List<AgendaDinamica.EstructuraOrganizacional> ObtenerEstructurasOrganizacionales()
        {
            List<AgendaDinamica.EstructuraOrganizacional> ListaEstructuraOrganizacionalAgendaDinamica = new List<AgendaDinamica.EstructuraOrganizacional>();

            using (OracleConnection connection = new OracleConnection(conexion.ConnectionString))
            {
                try
                {

                    String query = $"SELECT cod_compania,cod_estructura_org,des_estructura_org FROM btisjde.vw_btisjde_estructura_org WHERE cod_compania = '00005' ORDER BY cod_estructura_org ASC";
                    connection.Open();

                    using (OracleCommand command = new OracleCommand(query, connection))
                    using (OracleDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {

                            AgendaDinamica.EstructuraOrganizacional data = new AgendaDinamica.EstructuraOrganizacional
                            {
                                CODIGO_COMPANIA = reader.GetString(0),
                                CODIGO_ESTRUCTURA_ORG = reader.IsDBNull(1) ? null : reader.GetString(1),
                                DESCRIPCION_ESTRUCTURA_ORG = reader.IsDBNull(2) ? null : reader.GetString(2),
                            };


                            ListaEstructuraOrganizacionalAgendaDinamica.Add(data);
                        }
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(ex.Message);
                }
            }
            return ListaEstructuraOrganizacionalAgendaDinamica;
        }

        public List<AgendaDinamica.Tecnico> ObtenerListaTecnicos()
        {
            List<AgendaDinamica.Tecnico> ListaTecnicosAgendaDinamica = new List<AgendaDinamica.Tecnico>();

            using (OracleConnection connection = new OracleConnection(conexion.ConnectionString))
            {
                try
                {

                    String query = $"SELECT cod_compania,cod_tecnico,des_tecnico,des_alias FROM btisjde.vw_btisjde_tecnicos WHERE cod_compania = '00005' ORDER BY cod_tecnico ASC";
                    connection.Open();

                    using (OracleCommand command = new OracleCommand(query, connection))
                    using (OracleDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {

                            AgendaDinamica.Tecnico data = new AgendaDinamica.Tecnico
                            {
                                CODIGO_COMPANIA = reader.GetString(0),
                                CODIGO_TECNICO = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1),
                                DESCRIPCION_TECNICO = reader.IsDBNull(2) ? null : reader.GetString(2),
                                DESCRIPCION_ALIAS = reader.IsDBNull(3) ? null : reader.GetString(3),
                            };


                            ListaTecnicosAgendaDinamica.Add(data);
                        }
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(ex.Message);
                }
            }
            return ListaTecnicosAgendaDinamica;
        }
        public List<AgendaDinamica> ObtenerDatosAgendaDinamica()
        {
            List<AgendaDinamica> ListaAgendaDinamica = new List<AgendaDinamica>();

            using (OracleConnection connection = new OracleConnection(conexion.ConnectionString))
            {
                try
                {

                    String query = $"SELECT cod_compania,num_orden,fec_orden,fec_inicio_prevista, fec_compromiso,cod_nombre,des_nombre,cod_lugar_servicio, des_lugar_servicio,tip_orden,des_tip_orden, cod_servicio,des_servicio,cod_estado,des_estado, cod_estructura_org,num_orden_compra,cod_vendedor,des_vendedor, des_solicitante,des_observaciones,des_equipo, num_contrato,cod_tecnico,bin_cierre_tecnico,des_direccion FROM btisjde.vw_btisjde_set_orden_agenda WHERE cod_compania = '00005' ORDER BY fec_inicio_prevista ASC ";
                    connection.Open();

                    using (OracleCommand command = new OracleCommand(query, connection))
                    using (OracleDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {

                            AgendaDinamica data = new AgendaDinamica
                            {
                                CODIGO_COMPANIA = reader.GetString(0),
                                NUMERO_ORDEN = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1),
                                FECHA_ORDEN = reader.GetDateTime(2),
                                FECHA_INICIO_PREVISTA = reader.GetDateTime(3),
                                FECHA_COMPROMISO = reader.GetDateTime(4),
                                CODIGO_CLIENTE = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5),
                                NOMBRE_CLIENTE = reader.IsDBNull(6) ? null : reader.GetString(6),
                                CODIGO_LUGAR_SERVICIO = reader.IsDBNull(7) ? null : reader.GetString(7),
                                DESCRIPCION_LUGAR_SERVICIO = reader.IsDBNull(8) ? null : reader.GetString(8),
                                TIPO_ORDEN = reader.IsDBNull(9) ? null : reader.GetString(9),
                                DESCRIPCION_TIPO_ORDEN = reader.IsDBNull(10) ? null : reader.GetString(10),
                                CODIGO_SERVICIO = reader.IsDBNull(11) ? null : reader.GetString(11),
                                DESCRIPCION_SERVICIO = reader.IsDBNull(12) ? null : reader.GetString(12),
                                CODIGO_ESTADO = reader.IsDBNull(13) ? null : reader.GetString(13),
                                DESCRIPCION_ESTADO = reader.IsDBNull(14) ? null : reader.GetString(14),
                                COD_ESTRUCTURA_ORG = reader.IsDBNull(15) ? null : reader.GetString(15),
                                NUMERO_ORDEN_COMPRA = reader.IsDBNull(16) ? null : reader.GetString(16),
                                CODIGO_VENDEDOR = reader.IsDBNull(17) ? (int?)null : reader.GetInt32(17),
                                DESCRIPCION_VENDEDOR = reader.IsDBNull(18) ? null : reader.GetString(18),
                                DESCRIPCION_SOLICITANTE = reader.IsDBNull(19) ? null : reader.GetString(19),
                                DESCRIPCION_OBSERVACIONES = reader.IsDBNull(20) ? null : reader.GetString(20),
                                DESCRIPCION_EQUIPO = reader.IsDBNull(21) ? null : reader.GetString(21),
                                NUM_CONTRATO = reader.IsDBNull(22) ? (int?)null : reader.GetInt32(22),
                                CODIGO_TECNICO = reader.IsDBNull(23) ? (int?)null : reader.GetInt32(23),
                                BIN_CIERRE_TECNICO = reader.IsDBNull(24) ? null : reader.GetString(24),
                                DESCRIPCION_DIRECCION = reader.IsDBNull(25) ? null : reader.GetString(25),
                            };


                            ListaAgendaDinamica.Add(data);
                        }
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(ex.Message);
                }
            }
            return ListaAgendaDinamica;
        }

        public List<AgendaDinamica.Tecnico> ObtenerDatosTecnicoByCodigoTecnico(int? CodigoTecnico)
        {
            List<AgendaDinamica.Tecnico> ListaTecnicosAgendaDinamica = new List<AgendaDinamica.Tecnico>();

            using (OracleConnection connection = new OracleConnection(conexion.ConnectionString))
            {
                try
                {

                    String query = $"SELECT cod_compania,cod_tecnico,des_tecnico,des_alias FROM btisjde.vw_btisjde_tecnicos WHERE cod_compania = '00005' AND cod_tecnico LIKE " + "'" + '%' + CodigoTecnico + '%' + "'" ;
                    connection.Open();

                    using (OracleCommand command = new OracleCommand(query, connection))
                    using (OracleDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {

                            AgendaDinamica.Tecnico data = new AgendaDinamica.Tecnico
                            {
                                CODIGO_COMPANIA = reader.GetString(0),
                                CODIGO_TECNICO = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1),
                                DESCRIPCION_TECNICO = reader.IsDBNull(2) ? null : reader.GetString(2),
                                DESCRIPCION_ALIAS = reader.IsDBNull(3) ? null : reader.GetString(3),
                            };


                            ListaTecnicosAgendaDinamica.Add(data);
                        }
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(ex.Message);
                }
            }
            return ListaTecnicosAgendaDinamica;
        }

        public List<AgendaDinamica.EstructuraOrganizacional> ObtenerEstructurasOrgByCodigoEstructuraOrg(String CodigoEstructura)
        {
            List<AgendaDinamica.EstructuraOrganizacional> ListaEstructuraOrganizacionalAgendaDinamica = new List<AgendaDinamica.EstructuraOrganizacional>();

            using (OracleConnection connection = new OracleConnection(conexion.ConnectionString))
            {
                try
                {

                    String query = $"SELECT cod_compania,cod_estructura_org,des_estructura_org FROM btisjde.vw_btisjde_estructura_org WHERE cod_compania = '00005' AND cod_estructura_org LIKE " + "'" + '%' + CodigoEstructura + '%' + "'";
                    connection.Open();

                    using (OracleCommand command = new OracleCommand(query, connection))
                    using (OracleDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {

                            AgendaDinamica.EstructuraOrganizacional data = new AgendaDinamica.EstructuraOrganizacional
                            {
                                CODIGO_COMPANIA = reader.GetString(0),
                                CODIGO_ESTRUCTURA_ORG = reader.IsDBNull(1) ? null : reader.GetString(1),
                                DESCRIPCION_ESTRUCTURA_ORG = reader.IsDBNull(2) ? null : reader.GetString(2),
                            };


                            ListaEstructuraOrganizacionalAgendaDinamica.Add(data);
                        }
                    }
                    connection.Close();
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(ex.Message);
                }
            }
            return ListaEstructuraOrganizacionalAgendaDinamica;
        }

        

    }
}
