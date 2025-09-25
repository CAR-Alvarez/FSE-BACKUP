using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{
    public class ExcelController : Controller
    {

        [WebMethod]
        public JsonResult DescargarExcelTiquetesTerminados(int Id)
        {

            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            ProyectoMesaDeServicioV2.Models.HistorialDeTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.HistorialDeTiquete();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesTerminados();
            List<Models.ModeloTiqueteExcelTerminado> LaListaConElModeloAMostrar = new List<ModeloTiqueteExcelTerminado>();
            DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
            foreach (var itemTiquete in LaListaDeTiquetes)
            {
                Models.ModeloTiqueteExcelTerminado ElModeloDeTiquete = new ModeloTiqueteExcelTerminado();
                ElHistorial = ElCoordinadorDeHistorial.ObtenerHistorialTerminado(itemTiquete.Id);
                ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerPrioridadTiquete(itemTiquete.Prioridad);
                ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                ElModeloDeTiquete.FECHA_TERMINADO = ElHistorial.FechaDeRegistro.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_TERMINADO = ElHistorial.FechaDeRegistro.ToString("HH:mm");
                TimeSpan TimeSpam = FechaActual - itemTiquete.FechaRegistro;
                String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
            }

            return Json(LaListaConElModeloAMostrar);

        }

        [WebMethod]
        public JsonResult DescargarExcelTiquetesEnAtencion(int Id)
        {
            String Compania = System.Configuration.ConfigurationManager.AppSettings["COMPANIA"];

            Session["COMPANIA"] = Compania;
            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = new List<ProyectoMesaDeServicioV2.Models.Tiquete>();
            if (Compania == "FSE")
            {
               
               LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTiquetesEnAtencion();

            }
            else
            {
                 LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTiquetesEnAtencionSGS();
            }
            List<Models.ModeloTiqueteExcel> LaListaConElModeloAMostrar = new List<ModeloTiqueteExcel>();
            DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
            foreach (var itemTiquete in LaListaDeTiquetes)
            {

                Models.ModeloTiqueteExcel ElModeloDeTiquete = new ModeloTiqueteExcel();
                ElModeloDeTiquete.DESCRIPCION_EQUIPO = itemTiquete.DescripcionEquipo;
                ElModeloDeTiquete.DETALLE_TIQUETE = itemTiquete.DescripcionEquipo;
                ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado;

                //ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeAsignaciones.Obtener_Tecnico(itemTiquete.Id);


                ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                ElModeloDeTiquete.FECHA_ACTUAL = FechaActual.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_ACTUAL = FechaActual.ToString("HH:mm");
                TimeSpan TimeSpam = FechaActual - itemTiquete.FechaRegistro;
                String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                if (itemTiquete.FechaEstimada > FechaActual)
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VIGENTE";
                }
                else
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VENCIDO";
                }
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);

            }


            return Json(LaListaConElModeloAMostrar);

        }

        [WebMethod]
        public JsonResult DescargarExcelTiquetesEnCola(int Id)
        {

            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesEnCola();
            List<Models.ModeloTiqueteExcel> LaListaConElModeloAMostrar = new List<ModeloTiqueteExcel>();
            DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
            foreach (var itemTiquete in LaListaDeTiquetes)
            {

                Models.ModeloTiqueteExcel ElModeloDeTiquete = new ModeloTiqueteExcel();
                ElModeloDeTiquete.DESCRIPCION_EQUIPO = itemTiquete.DescripcionEquipo;
                ElModeloDeTiquete.DETALLE_TIQUETE = itemTiquete.DescripcionEquipo;
                ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado;
                ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                ElModeloDeTiquete.ESTADO_ASIGNACION = itemTiquete.Estado_Asignacion;
                ElModeloDeTiquete.OBSERVACION = itemTiquete.Observacion;
                ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                ElModeloDeTiquete.FECHA_ACTUAL = FechaActual.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_ACTUAL = FechaActual.ToString("HH:mm");
                TimeSpan TimeSpam = FechaActual - itemTiquete.FechaRegistro;
                String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                if (itemTiquete.FechaEstimada > FechaActual)
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VIGENTE";
                }
                else
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VENCIDO";
                }
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);

            }

            return Json(LaListaConElModeloAMostrar);

        }

        [WebMethod]
        public JsonResult DescargarExcelColaAdministrativa(int Id)
        {
            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTiquetesEnColaAdminsitrativa();
            List<Models.ModeloTiqueteExcel> LaListaConElModeloAMostrar = new List<ModeloTiqueteExcel>();
            DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
            foreach (var itemTiquete in LaListaDeTiquetes)
            {

                Models.ModeloTiqueteExcel ElModeloDeTiquete = new ModeloTiqueteExcel();
                ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado;
                ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                ElModeloDeTiquete.FECHA_ACTUAL = FechaActual.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_ACTUAL = FechaActual.ToString("HH:mm");
                TimeSpan TimeSpam = FechaActual - itemTiquete.FechaRegistro;
                String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                if (itemTiquete.FechaEstimada > FechaActual)
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VIGENTE";
                }
                else
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VENCIDO";
                }
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);

            }


            return Json(LaListaConElModeloAMostrar);

        }

        [WebMethod]
        public JsonResult DescargarExcelCerrados(DateTime FechaBuscada, DateTime FechaFin)
        {

            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesCerradosRango(1, FechaBuscada, FechaFin);
            List<Models.ModeloTiqueteCerradoExcel> LaListaConElModeloAMostrar = new List<ModeloTiqueteCerradoExcel>();
            DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
            foreach (var itemTiquete in LaListaDeTiquetes)
            {

                Models.ModeloTiqueteCerradoExcel ElModeloDeTiquete = new ModeloTiqueteCerradoExcel();
                ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                ElModeloDeTiquete.DETALLE_TIQUETE = itemTiquete.Detalle;
                ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                ElModeloDeTiquete.DESCRIPCION_EQUIPO = itemTiquete.DescripcionEquipo;
                ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado;
                ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLiderCerrado(itemTiquete.Id));
                ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                ElModeloDeTiquete.DETALLE_CIERRE = itemTiquete.DetalleCierre;
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                ElModeloDeTiquete.FECHA_CIERRE = itemTiquete.FechaCierre.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_CIERRE = itemTiquete.FechaCierre.ToString("HH:mm");
                ElModeloDeTiquete.FECHA_ACTUAL = FechaActual.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_ACTUAL = FechaActual.ToString("HH:mm");
                ElModeloDeTiquete.LINEA_CONECTIVIDAD = itemTiquete.Linea_Conectividad;
                ElModeloDeTiquete.Fecha_Terminado = itemTiquete.Fecha_Terminado;

                if (itemTiquete.FechaEstimada > itemTiquete.FechaCierre)
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "CUMPLIO";
                    TimeSpan TimeSpam = itemTiquete.FechaEstimada - itemTiquete.FechaCierre;
                    String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                    ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                }
                else
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VENCIDO";
                    TimeSpan TimeSpam = itemTiquete.FechaCierre - itemTiquete.FechaEstimada;
                    String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                    ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                }
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);

            }


            return Json(LaListaConElModeloAMostrar);

        }

        [WebMethod]
        public JsonResult DescargarExcelCerradosPorCentroDeCostos(DateTime FechaBuscada, String CorreoUsuario)
        {

            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);


            var miLista = ElCoordinadorDeDepartamentos.ObtenerColasPorCentroDeCostos(ElUsuario.CentroDeCostos);
            SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
            ViewBag.miLista = miListaDeNombres;

            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesCerradosJefeTecnico(miLista, FechaBuscada);
            List<Models.ModeloTiqueteExcel> LaListaConElModeloAMostrar = new List<ModeloTiqueteExcel>();
            DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
            foreach (var itemTiquete in LaListaDeTiquetes)
            {

                Models.ModeloTiqueteExcel ElModeloDeTiquete = new ModeloTiqueteExcel();
                ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado;
                ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                ElModeloDeTiquete.FECHA_ACTUAL = FechaActual.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_ACTUAL = FechaActual.ToString("HH:mm");
                TimeSpan TimeSpam = FechaActual - itemTiquete.FechaRegistro;
                String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                if (itemTiquete.FechaEstimada > FechaActual)
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VIGENTE";
                }
                else
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VENCIDO";
                }
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);

            }


            return Json(LaListaConElModeloAMostrar);

        }

        [WebMethod]
        public JsonResult DescargarExcelTiquetesTerminadosPorCentroDeCostos(String CorreoUsuario)
        {

            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinadorDeHistorial = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            ProyectoMesaDeServicioV2.Models.HistorialDeTiquete ElHistorial = new ProyectoMesaDeServicioV2.Models.HistorialDeTiquete();
            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);


            var miLista = ElCoordinadorDeDepartamentos.ObtenerColasPorCentroDeCostos(ElUsuario.CentroDeCostos);
            SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
            ViewBag.miLista = miListaDeNombres;


            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesTerminadosJefeTecnico(miLista);
            List<Models.ModeloTiqueteExcelTerminado> LaListaConElModeloAMostrar = new List<ModeloTiqueteExcelTerminado>();
            DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
            foreach (var itemTiquete in LaListaDeTiquetes)
            {
                Models.ModeloTiqueteExcelTerminado ElModeloDeTiquete = new ModeloTiqueteExcelTerminado();
                ElHistorial = ElCoordinadorDeHistorial.ObtenerHistorialTerminado(itemTiquete.Id);
                ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerPrioridadTiquete(itemTiquete.Prioridad);
                ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                ElModeloDeTiquete.FECHA_TERMINADO = ElHistorial.FechaDeRegistro.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_TERMINADO = ElHistorial.FechaDeRegistro.ToString("HH:mm");
                TimeSpan TimeSpam = FechaActual - itemTiquete.FechaRegistro;
                String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
            }

            return Json(LaListaConElModeloAMostrar);

        }

        [WebMethod]
        public JsonResult DescargarExcelTiquetesEnAtencionPorCentroDeCostos(String CorreoUsuario)
        {

            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);


            var miLista = ElCoordinadorDeDepartamentos.ObtenerColasPorCentroDeCostos(ElUsuario.CentroDeCostos);
            SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
            ViewBag.miLista = miListaDeNombres;


            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesEnAtencionJefeTecnico(miLista);
            List<Models.ModeloTiqueteExcel> LaListaConElModeloAMostrar = new List<ModeloTiqueteExcel>();
            DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
            foreach (var itemTiquete in LaListaDeTiquetes)
            {

                Models.ModeloTiqueteExcel ElModeloDeTiquete = new ModeloTiqueteExcel();
                ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado;
                ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                ElModeloDeTiquete.FECHA_ACTUAL = FechaActual.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_ACTUAL = FechaActual.ToString("HH:mm");
                TimeSpan TimeSpam = FechaActual - itemTiquete.FechaRegistro;
                String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                if (itemTiquete.FechaEstimada > FechaActual)
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VIGENTE";
                }
                else
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VENCIDO";
                }
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);

            }


            return Json(LaListaConElModeloAMostrar);

        }

        [WebMethod]
        public JsonResult DescargarExcelTiquetesEnColaPorCentroDeCostos(String CorreoUsuario)
        {

            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
            ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(CorreoUsuario);


            var miLista = ElCoordinadorDeDepartamentos.ObtenerColasPorCentroDeCostos(ElUsuario.CentroDeCostos);
            SelectList miListaDeNombres = new SelectList(miLista, "Id", "Nombre");
            ViewBag.miLista = miListaDeNombres;




            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesEnColaJefeTecnico("", miLista);
            List<Models.ModeloTiqueteExcel> LaListaConElModeloAMostrar = new List<ModeloTiqueteExcel>();
            DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
            foreach (var itemTiquete in LaListaDeTiquetes)
            {

                Models.ModeloTiqueteExcel ElModeloDeTiquete = new ModeloTiqueteExcel();
                ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado;
                ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                ElModeloDeTiquete.FECHA_ACTUAL = FechaActual.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_ACTUAL = FechaActual.ToString("HH:mm");
                TimeSpan TimeSpam = FechaActual - itemTiquete.FechaRegistro;
                String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                if (itemTiquete.FechaEstimada > FechaActual)
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VIGENTE";
                }
                else
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VENCIDO";
                }
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);

            }

            return Json(LaListaConElModeloAMostrar);

        }

        [WebMethod]
        public JsonResult DescargarExcelSolicitudesEnProcesoClienteInterno(int Id)
        {
            List<Models.ModelosSolicitudesInternoExcel> LaListaConElModeloAMostrar = new List<Models.ModelosSolicitudesInternoExcel>();


            LogicaDeNegocios.CoordinadoDeSolicitudes ElCoordinadorDeSolicitudes = new LogicaDeNegocios.CoordinadoDeSolicitudes();

            List<ProyectoMesaDeServicioV2.Models.Solicitud_Preventa> LaListaDeSolicitudes = ElCoordinadorDeSolicitudes.ObtenerSolicitudesEnProceso();

            foreach (var itemSolicitud in LaListaDeSolicitudes)
            {
                Models.ModelosSolicitudesInternoExcel ElModeloDeSolicitud = new ModelosSolicitudesInternoExcel();
                ElModeloDeSolicitud.ID = itemSolicitud.Id;
                ElModeloDeSolicitud.CONSECUTIVO = itemSolicitud.Consecutivo;
                ElModeloDeSolicitud.NUM_TIQUETE = itemSolicitud.NumeroDeTiquete;
                ElModeloDeSolicitud.TITULO = itemSolicitud.Titulo;
                ElModeloDeSolicitud.CONSULTOR = itemSolicitud.NombreConsultor;

                if (itemSolicitud.IdPeticion.ToString() == "1")
                {
                    ElModeloDeSolicitud.TIPO_SOLICITUD = "PREVENTA";
                }
                else if (itemSolicitud.IdPeticion.ToString() == "2")
                {
                    ElModeloDeSolicitud.TIPO_SOLICITUD = "IMPLEMENTACIÓN";
                }

                if (itemSolicitud.IdPreventa.ToString() == "1")
                {
                    ElModeloDeSolicitud.TIPO_PREVENTA = "GOBIERNO";
                }
                else if (itemSolicitud.IdPreventa.ToString() == "2")
                {
                    ElModeloDeSolicitud.TIPO_PREVENTA = "CORPORATIVO";
                }

                ElModeloDeSolicitud.FECHA_REGISTRO = itemSolicitud.FechaRegistro.ToString();
                ElModeloDeSolicitud.FECHA_CORPORATIVA = itemSolicitud.FechaPlaneadaEmpresa.ToString();
                ElModeloDeSolicitud.FECHA_CLIENTE = itemSolicitud.FechaPlaneadaCliente.ToString();

                if (itemSolicitud.Estado == 2)
                {
                    ElModeloDeSolicitud.ESTADO = "EN PROCESO";
                }

                LaListaConElModeloAMostrar.Add(ElModeloDeSolicitud);
            }


            return Json(LaListaConElModeloAMostrar);

        }

        [WebMethod]
        public JsonResult DescargarExcelTiquetesBuscadorGeneral(String tipoParametro, String valorABuscar, String mes, DateTime fechaInicio, DateTime fechaFinal)
        {
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinador = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

            List<Models.ModeloTiqueteExcel> LaListaConElModeloAMostrar = new List<ModeloTiqueteExcel>();
            DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();

            if (tipoParametro == "Tiquete" && valorABuscar != "")
            {
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinador.BuscarGeneralPorTiqute(int.Parse(valorABuscar));

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiqueteExcel ElModeloDeTiquete = new ModeloTiqueteExcel();
                    ElModeloDeTiquete.DESCRIPCION_EQUIPO = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.DETALLE_TIQUETE = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                    ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                    ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                    ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                    ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                    ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                    ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                    ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                    ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                    ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                    ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                    ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                    ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                    ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado;
                    ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                    ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                    ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                    ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                    ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                    ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                    ElModeloDeTiquete.FECHA_ACTUAL = FechaActual.Date.ToString("dd/MM/yyyy");
                    ElModeloDeTiquete.HORA_ACTUAL = FechaActual.ToString("HH:mm");
                    TimeSpan TimeSpam = FechaActual - itemTiquete.FechaRegistro;
                    String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                    ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                    if (itemTiquete.FechaEstimada > FechaActual)
                    {
                        ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VIGENTE";
                    }
                    else
                    {
                        ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VENCIDO";
                    }
                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }

            }
            else if (tipoParametro == "Tiquete" && valorABuscar == "")
            {
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinador.BuscarGeneralPorTiquteFechas(fechaInicio, fechaFinal);

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiqueteExcel ElModeloDeTiquete = new ModeloTiqueteExcel();
                    ElModeloDeTiquete.DESCRIPCION_EQUIPO = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.DETALLE_TIQUETE = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                    ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                    ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                    ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                    ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                    ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                    ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                    ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                    ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                    ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                    ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                    ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                    ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                    ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado;
                    ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                    ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                    ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                    ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                    ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                    ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                    ElModeloDeTiquete.FECHA_ACTUAL = FechaActual.Date.ToString("dd/MM/yyyy");
                    ElModeloDeTiquete.HORA_ACTUAL = FechaActual.ToString("HH:mm");
                    TimeSpan TimeSpam = FechaActual - itemTiquete.FechaRegistro;
                    String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                    ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                    if (itemTiquete.FechaEstimada > FechaActual)
                    {
                        ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VIGENTE";
                    }
                    else
                    {
                        ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VENCIDO";
                    }
                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }

            }
            else if (tipoParametro == "Caso externo")
            {
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinador.BuscarGeneralPorCasoExterno(valorABuscar);

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiqueteExcel ElModeloDeTiquete = new ModeloTiqueteExcel();
                    ElModeloDeTiquete.DESCRIPCION_EQUIPO = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.DETALLE_TIQUETE = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                    ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                    ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                    ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                    ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                    ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                    ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                    ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                    ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                    ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                    ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                    ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                    ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                    ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado;
                    ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                    ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                    ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                    ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                    ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                    ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                    ElModeloDeTiquete.FECHA_ACTUAL = FechaActual.Date.ToString("dd/MM/yyyy");
                    ElModeloDeTiquete.HORA_ACTUAL = FechaActual.ToString("HH:mm");
                    TimeSpan TimeSpam = FechaActual - itemTiquete.FechaRegistro;
                    String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                    ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                    if (itemTiquete.FechaEstimada > FechaActual)
                    {
                        ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VIGENTE";
                    }
                    else
                    {
                        ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VENCIDO";
                    }
                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }
            }
            if (tipoParametro == "Cliente")
            {
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinador.BuscarGeneralPorClienteFechas(valorABuscar, fechaInicio, fechaFinal);

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiqueteExcel ElModeloDeTiquete = new ModeloTiqueteExcel();
                    ElModeloDeTiquete.DESCRIPCION_EQUIPO = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.DETALLE_TIQUETE = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                    ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                    ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                    ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                    ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                    ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                    ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                    ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                    ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                    ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                    ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                    ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                    ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                    ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado;
                    ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                    ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                    ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                    ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                    ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                    ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                    ElModeloDeTiquete.FECHA_ACTUAL = FechaActual.Date.ToString("dd/MM/yyyy");
                    ElModeloDeTiquete.HORA_ACTUAL = FechaActual.ToString("HH:mm");
                    TimeSpan TimeSpam = FechaActual - itemTiquete.FechaRegistro;
                    String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                    ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                    if (itemTiquete.FechaEstimada > FechaActual)
                    {
                        ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VIGENTE";
                    }
                    else
                    {
                        ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VENCIDO";
                    }
                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }

            }
            if (tipoParametro == "Linea de Conectividad")
            {
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinador.BuscarGeneralPorLineaConectividadFechas(valorABuscar, fechaInicio, fechaFinal);

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiqueteExcel ElModeloDeTiquete = new ModeloTiqueteExcel();
                    ElModeloDeTiquete.DESCRIPCION_EQUIPO = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.DETALLE_TIQUETE = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                    ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                    ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                    ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                    ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                    ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                    ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                    ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                    ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                    ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                    ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                    ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                    ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                    ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado;
                    ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                    ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                    ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                    ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                    ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                    ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                    ElModeloDeTiquete.FECHA_ACTUAL = FechaActual.Date.ToString("dd/MM/yyyy");
                    ElModeloDeTiquete.HORA_ACTUAL = FechaActual.ToString("HH:mm");
                    TimeSpan TimeSpam = FechaActual - itemTiquete.FechaRegistro;
                    String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                    ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                    if (itemTiquete.FechaEstimada > FechaActual)
                    {
                        ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VIGENTE";
                    }
                    else
                    {
                        ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VENCIDO";
                    }
                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }

            }
            if (tipoParametro == "Serie")
            {
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinador.BuscarGeneralPorSerie(valorABuscar, mes);

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiqueteExcel ElModeloDeTiquete = new ModeloTiqueteExcel();
                    ElModeloDeTiquete.DESCRIPCION_EQUIPO = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.DETALLE_TIQUETE = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                    ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                    ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                    ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                    ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                    ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                    ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                    ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                    ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                    ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                    ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                    ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                    ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                    ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado;
                    ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                    ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                    ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                    ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                    ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                    ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                    ElModeloDeTiquete.FECHA_ACTUAL = FechaActual.Date.ToString("dd/MM/yyyy");
                    ElModeloDeTiquete.HORA_ACTUAL = FechaActual.ToString("HH:mm");
                    TimeSpan TimeSpam = FechaActual - itemTiquete.FechaRegistro;
                    String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                    ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                    if (itemTiquete.FechaEstimada > FechaActual)
                    {
                        ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VIGENTE";
                    }
                    else
                    {
                        ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VENCIDO";
                    }
                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }
            }
            else if (tipoParametro == "Activo")
            {
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinador.BuscarGeneralPorActivo(valorABuscar, mes);

                foreach (var itemTiquete in LaListaDeTiquetes)
                {
                    Models.ModeloTiqueteExcel ElModeloDeTiquete = new ModeloTiqueteExcel();
                    ElModeloDeTiquete.DESCRIPCION_EQUIPO = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.DETALLE_TIQUETE = itemTiquete.DescripcionEquipo;
                    ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                    ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                    ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                    ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                    ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                    ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                    ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                    ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                    ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                    ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                    ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                    ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                    ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                    ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado;
                    ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                    ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                    ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                    ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                    ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                    ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                    ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                    ElModeloDeTiquete.FECHA_ACTUAL = FechaActual.Date.ToString("dd/MM/yyyy");
                    ElModeloDeTiquete.HORA_ACTUAL = FechaActual.ToString("HH:mm");
                    TimeSpan TimeSpam = FechaActual - itemTiquete.FechaRegistro;
                    String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                    ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                    if (itemTiquete.FechaEstimada > FechaActual)
                    {
                        ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VIGENTE";
                    }
                    else
                    {
                        ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VENCIDO";
                    }
                    LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
                }
            }

            return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);
        }

        [WebMethod]
        public JsonResult DescargarExcelTiquetesPausados(int Id)
        {

            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();

            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesPausados();
            List<Models.ModeloTiqueteExcel> LaListaConElModeloAMostrar = new List<ModeloTiqueteExcel>();
            DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();

            foreach (var itemTiquete in LaListaDeTiquetes)
            {
                Models.ModeloTiqueteExcel ElModeloDeTiquete = new ModeloTiqueteExcel();
                ElModeloDeTiquete.DESCRIPCION_EQUIPO = itemTiquete.DescripcionEquipo;
                ElModeloDeTiquete.DETALLE_TIQUETE = itemTiquete.DescripcionEquipo;
                ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado;
                ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLider(itemTiquete.Id));
                ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                ElModeloDeTiquete.FECHA_ACTUAL = FechaActual.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_ACTUAL = FechaActual.ToString("HH:mm");
                TimeSpan TimeSpam = FechaActual - itemTiquete.FechaRegistro;
                String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                if (itemTiquete.FechaEstimada > FechaActual)
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VIGENTE";
                }
                else
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VENCIDO";
                }
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);
            }


            return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);

        }

        [WebMethod]
        public JsonResult DescargarExcelGeneral(DateTime FechaInicial, DateTime FechaFinal)
        {

            LogicaDeNegocios.CoordinadorDeClientes ElCoordinadorDeClientes = new LogicaDeNegocios.CoordinadorDeClientes();
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
            LogicaDeNegocios.CoordinadorDeEstados ElCoordinadorDeEstados = new LogicaDeNegocios.CoordinadorDeEstados();
            LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeDepartamentos = new LogicaDeNegocios.CoordinadorDeColas();
            LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();
            LogicaDeNegocios.CoordinadorDeTecnicoTiquete ElCoordinadorDeAsignaciones = new LogicaDeNegocios.CoordinadorDeTecnicoTiquete();
            LogicaDeNegocios.CoordinadorDeTecnicos ElCoordinadorDeTecnicos = new LogicaDeNegocios.CoordinadorDeTecnicos();


            String FechaInicio = FechaInicial.ToString("yyyy-MM-dd");
            String FechaFin = FechaFinal.ToString("yyyy-MM-dd");
            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTodosLosTiquetesPorFechas(FechaInicio, FechaFin);
            List<Models.ModeloTiqueteCerradoExcel> LaListaConElModeloAMostrar = new List<ModeloTiqueteCerradoExcel>();
            DateTime FechaActual = LaFuncion.ObtenerFechaDelServidor();
            foreach (var itemTiquete in LaListaDeTiquetes)
            {

                Models.ModeloTiqueteCerradoExcel ElModeloDeTiquete = new ModeloTiqueteCerradoExcel();
                ElModeloDeTiquete.NUMERO_TIQUETE = itemTiquete.Id;
                ElModeloDeTiquete.NOMBRE_CLIENTE = itemTiquete.NombreDeEmpresa;
                ElModeloDeTiquete.CODIGO_CLIENTE = ElCoordinadorDeClientes.ObtenerCodigoJDE(itemTiquete.NombreDeEmpresa);
                ElModeloDeTiquete.NOMBRE_CONTACTO = itemTiquete.NombreDelCliente;
                ElModeloDeTiquete.APELLIDO_CONTACTO = itemTiquete.ApellidoDelCliente;
                ElModeloDeTiquete.TIPO_PETICION = itemTiquete.TipoDePeticion;
                ElModeloDeTiquete.TIPO_SERVICIO = itemTiquete.TipoDeServicio;
                ElModeloDeTiquete.TITULO = itemTiquete.Titulo;
                ElModeloDeTiquete.DETALLE_TIQUETE = itemTiquete.Detalle;
                ElModeloDeTiquete.ACTIVO = itemTiquete.NumeroDeActivo;
                ElModeloDeTiquete.SERIE_EQUIPO = itemTiquete.SerieDeEquipo;
                ElModeloDeTiquete.MODELO = itemTiquete.Modelo;
                ElModeloDeTiquete.MARCA = itemTiquete.Marca;
                ElModeloDeTiquete.DESCRIPCION_EQUIPO = itemTiquete.DescripcionEquipo;
                ElModeloDeTiquete.PRIORIDAD = ElCoordinadorDeEstados.ObtenerEstadosDePrioridadPorEstado(itemTiquete.Prioridad);
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado;
                ElModeloDeTiquete.TECNICO_LIDER = ElCoordinadorDeTecnicos.ObtenerNombreDelTecnico(ElCoordinadorDeAsignaciones.ObtenerTecnicoLiderCerrado(itemTiquete.Id));
                ElModeloDeTiquete.COLA = ElCoordinadorDeDepartamentos.ObtenerNombreDeCola(itemTiquete.IdCola);
                ElModeloDeTiquete.ESTADO = ElCoordinadorDeEstados.ObtenerEstadosTiquete(itemTiquete.Estado);
                ElModeloDeTiquete.ESTADO_ASIGNACION = itemTiquete.Estado_Asignacion;
                ElModeloDeTiquete.OBSERVACION = itemTiquete.Observacion;
                ElModeloDeTiquete.NUMERO_CASO = itemTiquete.NumeroDeCaso;
                ElModeloDeTiquete.DETALLE_CIERRE = itemTiquete.DetalleCierre;
                ElModeloDeTiquete.TIEMPO_SLA = itemTiquete.TiempoEstimado + " HORAS";
                ElModeloDeTiquete.FECHA_REGISTRO = itemTiquete.FechaRegistro.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_REGISTRO = itemTiquete.FechaRegistro.ToString("HH:mm");
                ElModeloDeTiquete.FECHA_CIERRE = itemTiquete.FechaCierre.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_CIERRE = itemTiquete.FechaCierre.ToString("HH:mm");
                ElModeloDeTiquete.FECHA_ACTUAL = FechaActual.Date.ToString("dd/MM/yyyy");
                ElModeloDeTiquete.HORA_ACTUAL = FechaActual.ToString("HH:mm");
                ElModeloDeTiquete.LINEA_CONECTIVIDAD = itemTiquete.Linea_Conectividad;

                if (itemTiquete.FechaEstimada > itemTiquete.FechaCierre)
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "CUMPLIO";
                    TimeSpan TimeSpam = itemTiquete.FechaEstimada - itemTiquete.FechaCierre;
                    String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                    ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                }
                else
                {
                    ElModeloDeTiquete.CUMPLIMIENTO_SLA = "VENCIDO";
                    TimeSpan TimeSpam = itemTiquete.FechaCierre - itemTiquete.FechaEstimada;
                    String Diferencia = TimeSpam.TotalHours.ToString() + " HORAS";
                    ElModeloDeTiquete.TIEMPO_TRANSCURRIDO = Diferencia;
                }
                LaListaConElModeloAMostrar.Add(ElModeloDeTiquete);

            }


            return Json(LaListaConElModeloAMostrar);

        }

        public JsonResult DescargarExcelHistorialInventario(DateTime FechaBuscada, String Usuario)
        {

            LogicaDeNegocios.CoordinadorDeHistorias ElCoordinador = new LogicaDeNegocios.CoordinadorDeHistorias();
            LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();

            ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario);

            List<ProyectoMesaDeServicioV2.Models.Historial.HistoricoVistaInventarios> ElHistorial = ElCoordinador.DescargarExcelHistorialInventario(FechaBuscada, ElUsuario.ID);
            List<Models.ModeloExcelHistoricoVistaInventarios> LaListaConElModeloAMostrar = new List<ModeloExcelHistoricoVistaInventarios>();

            foreach (var itemTiquete in ElHistorial)
            {
                Models.ModeloExcelHistoricoVistaInventarios ElModelo= new ModeloExcelHistoricoVistaInventarios();
                ElModelo.ID = itemTiquete.ID;
                ElModelo.Accion = itemTiquete.Accion;
                ElModelo.Serie = itemTiquete.Serie;
                ElModelo.Activo = itemTiquete.Activo;
                ElModelo.FechaRegistro = itemTiquete.FechaRegistro;
                ElModelo.ValorActual = itemTiquete.ValorActual;
                ElModelo.ValorAnterior = itemTiquete.ValorAnterior;
                ElModelo.ID_Inventario = itemTiquete.ID_Inventario;
                ElModelo.NombreDeUsuario = itemTiquete.NombreDeUsuario;

                LaListaConElModeloAMostrar.Add(ElModelo);
            }


            return Json(LaListaConElModeloAMostrar, JsonRequestBehavior.AllowGet);

        }

        [WebMethod]
        public JsonResult DescargarExcelRerporteKm(DateTime FechaInicio, DateTime FechaFin, double Monto)
        {

            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();
          
            DateTime FechaActual = Convert.ToDateTime(FechaInicio.ToString("dd-MM-yyyy 00:00:00.000"));
            DateTime FechaActualFin = Convert.ToDateTime(FechaFin.ToString("dd-MM-yyyy 23:59:59.000"));
            double CostoKm = Monto;
            List<ProyectoMesaDeServicioV2.Models.Reporteria.Reporte_Kilometraje> LaListaDelReporte = ElCoordinadorDeTiquetes.Consulta_Kilometraje(FechaActual, FechaActualFin, CostoKm);
            List<Models.Reporte_Kilometraje> LaListaConElModeloAMostrar = new List<Reporte_Kilometraje>();

            foreach (var item in LaListaDelReporte)
            {
                Models.Reporte_Kilometraje ElReporte = new Models.Reporte_Kilometraje();
                ElReporte.Estructura = item.Estructura;
                ElReporte.Tecnico = item.Tecnico;
                ElReporte.OT = item.OT;
                ElReporte.Cliente = item.Cliente;
                ElReporte.Objetivo = item.Objetivo;
                ElReporte.Lugar_Destino = item.Lugar_Destino;
                ElReporte.Fecha_Hora_Partida = item.Fecha_Hora_Partida.ToString();
                ElReporte.Tiempo_Duracion_HHMM = item.Tiempo_Duracion_HHMM;
                ElReporte.Tipo_Transporte = item.Tipo_Transporte;
                ElReporte.Transporte = item.Transporte;
                ElReporte.Km_Inicial = item.Km_Inicial;
                ElReporte.Km_Final = item.Km_Final;
                ElReporte.Km_Real = item.Km_Real;
                ElReporte.Monto = item.Monto;

                LaListaConElModeloAMostrar.Add(ElReporte);
            }



            return Json(LaListaConElModeloAMostrar);

        }
    }
}
