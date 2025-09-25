using ProyectoMesaDeServicioV2.AccesoADatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinardorDeReportes
    {
        public List<Models.Reporte_Historial> Consulta_Historial_Tiquete(int Tiquete)
        {
            GestorReportes ElGestor = new GestorReportes();


            return ElGestor.Historial_Tiquete(Tiquete);

        }
        public List<Models.HistorialTiquetesFSE> Consulta_Historial_Tiquete_FSE(DateTime FechaInicial, DateTime FechaFinal,int IdUsuario)
        {
            GestorReportes ElGestor = new GestorReportes();


            return ElGestor.ObtenerHistorialFSE(FechaInicial, FechaFinal,IdUsuario);

        }
        public List<Models.Reporte_Mensual> Consulta_Reporte_Mensual(DateTime FechaInicial, DateTime FechaFinal, string Filtro)
        {
            GestorReportes ElGestor = new GestorReportes();

            return ElGestor.Reporte_Mensual(FechaInicial, FechaFinal, Filtro);

        }
        public List<Models.Reporte_Tiquete> Consulta_Tiquete(int Tiquete)
        {
            GestorReportes ElGestor = new GestorReportes();


            return ElGestor.Reporte_Tiquete(Tiquete);

        }

        public List<Models.Reporte_Seguimiento> Consulta_Reporte_Seguimiento()
        {
            GestorReportes ElGestor = new GestorReportes();

            return ElGestor.Reporte_Seguimiento();

        }

        public List<Models.ReporteGeneralTiquete> Consulta_Reporte_General_Tiquetes()
        {
            GestorReportes ElGestor = new GestorReportes();

            return ElGestor.Reporte_General_Tiquetes();

        }


        public List<Models.Reporte_Productividad> Consulta_Reporte_Productividad(DateTime FechaInicial, DateTime FechaFinal)
        {
            GestorReportes ElGestor = new GestorReportes();

            return ElGestor.Reporte_Productividad(FechaInicial, FechaFinal);

        }
        public List<Models.Reporte_Encuesta> Consulta_Reporte_Encuesta(DateTime FechaInicial, DateTime FechaFinal)
        {
            GestorReportes ElGestor = new GestorReportes();

            return ElGestor.Reporte_Encuesta(FechaInicial, FechaFinal);

        }

        public List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> CantidadDeTiquetesPorAsesor(DateTime FechaInicio, DateTime FechaFinal)
        {
            try
            {
                GestorReportes ElGestor = new GestorReportes();

                List<Models.Tiquete> LaListaDeTiquetes = ElGestor.ObtenerTiquetesPorTipoAsesor(FechaInicio, FechaFinal);
                List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaDeClientes = new List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente>();
                foreach (var item in LaListaDeTiquetes)
                {
                    Models.Models_Estadisticas.CantidadDeTiquetesPorCliente ElCliente = new Models.Models_Estadisticas.CantidadDeTiquetesPorCliente();
                    ElCliente.label = item.NombreDeEmpresa;
                    ElCliente.y = item.Id;
                    LaListaDeClientes.Add(ElCliente);
                }

                return LaListaDeClientes;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> CantidadDeTiquetesPorDuracion(DateTime FechaInicio, DateTime FechaFinal)
        {
            try
            {
                GestorReportes ElGestor = new GestorReportes();

                List<Models.Tiquete> LaListaDeTiquetes = ElGestor.ObtenerTiquetesPorDuracion(FechaInicio, FechaFinal);
                List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaDeClientes = new List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente>();
                foreach (var item in LaListaDeTiquetes)
                {
                    Models.Models_Estadisticas.CantidadDeTiquetesPorCliente ElCliente = new Models.Models_Estadisticas.CantidadDeTiquetesPorCliente();
                    //ElCliente.label = item.NombreDeEmpresa;
                    ElCliente.y = item.Id;
                    LaListaDeClientes.Add(ElCliente);
                }

                return LaListaDeClientes;
            }
            catch (Exception e)
            {
                return null;
            }
            //GestorReportes ElGestor = new GestorReportes();

            //return ElGestor.ObtenerTiquetesPorDuracion(FechaInicio, FechaFinal);
        }
        public List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> CantidadDeTiquetesPorDivision(DateTime FechaInicio, DateTime FechaFinal,String Estado)
        {
            try
            {
                GestorReportes ElGestor = new GestorReportes();
                List<Models.Tiquete> LaListaDeTiquetes = ElGestor.ObtenerTiquetesPorDivision(FechaInicio, FechaFinal, Estado);
                List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaDeClientes = new List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente>();
                foreach (var item in LaListaDeTiquetes)
                {
                    Models.Models_Estadisticas.CantidadDeTiquetesPorCliente ElCliente = new Models.Models_Estadisticas.CantidadDeTiquetesPorCliente();
                    ElCliente.label = item.NombreDeEmpresa;
                    ElCliente.y = item.Id;
                    LaListaDeClientes.Add(ElCliente);
                }

                return LaListaDeClientes;
            }
            catch (Exception e)
            {
                return null;
            }
        }
        public List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> CantidadDeTiquetesAbiertosyCerrados(DateTime FechaInicio, DateTime FechaFinal)
        {
            try
            {
                GestorReportes ElGestor = new GestorReportes();
                List<Models.Tiquete> LaListaDeTiquetes = ElGestor.ObtenerTiquetesAbiertosyCerrados(FechaInicio, FechaFinal);
                List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaDeClientes = new List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente>();
                foreach (var item in LaListaDeTiquetes)
                {
                    Models.Models_Estadisticas.CantidadDeTiquetesPorCliente ElCliente = new Models.Models_Estadisticas.CantidadDeTiquetesPorCliente();
                    ElCliente.label = item.NombreDeEmpresa;
                    ElCliente.y = item.Id;
                    LaListaDeClientes.Add(ElCliente);
                }

                return LaListaDeClientes;
            }
            catch (Exception e)
            {
                return null;
            }
        }
        public int ObtenerUsuario(String USUARIO)
        {
            int user;

            AccesoADatos.GestorReportes ElGestor = new AccesoADatos.GestorReportes();

            user = ElGestor.ObtenerIdUsuario(USUARIO);
            return user;
        }
    }
}
