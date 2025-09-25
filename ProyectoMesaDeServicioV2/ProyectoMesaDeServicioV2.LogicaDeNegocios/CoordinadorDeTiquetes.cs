using ProyectoMesaDeServicioV2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeTiquetes
    {
        public Models.Tiquete ObtenerTiquete(int id)
        {

            Models.Tiquete ElTiquete = new Models.Tiquete();
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();

            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(id);

            return ElTiquete;
        }
        public Models.ECPDSTiqueteDesc ObtenerECPDS(int id)
        {

            Models.ECPDSTiqueteDesc ElTiquete = new Models.ECPDSTiqueteDesc();
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();

            ElTiquete = ElGestorDeTiquetes.ObtenerECPDS(id, 1);

            return ElTiquete;
        }
        public IEnumerable<System.Web.Mvc.SelectListItem> ECPDS_ObtenerEquipos()
        {

            List<Models.ECPDS_Equipos> equipos = new List<Models.ECPDS_Equipos>();
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            List<System.Web.Mvc.SelectListItem> EquiposL = new List<System.Web.Mvc.SelectListItem>();
            equipos = ElGestorDeTiquetes.ObtenerEquipos();
            if (equipos.Count > 0)
            {
                for (int i = 0; i < equipos.Count; i++)
                {
                    System.Web.Mvc.SelectListItem equipo = new System.Web.Mvc.SelectListItem();
                    equipo.Text = equipos[i].NombreEquipo;
                    equipo.Value = equipos[i].IdEquipo.ToString();
                    EquiposL.Add(equipo);
                }
            }
            return EquiposL;
        }
        public IEnumerable<System.Web.Mvc.SelectListItem> ECPDS_ObtenerCategorias(int id)
        {

            List<Models.ECPDS_Categorias> categorias = new List<Models.ECPDS_Categorias>();
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            List<System.Web.Mvc.SelectListItem> CategoriasL = new List<System.Web.Mvc.SelectListItem>();
            categorias = ElGestorDeTiquetes.ObtenerCategorias(id);
            if (categorias.Count > 0)
            {
                for (int i = 0; i < categorias.Count; i++)
                {
                    System.Web.Mvc.SelectListItem categoria = new System.Web.Mvc.SelectListItem();
                    categoria.Text = categorias[i].NombreCategoria;
                    categoria.Value = categorias[i].IdCategoria.ToString();
                    CategoriasL.Add(categoria);
                }
            }
            return CategoriasL;
        }

        public IEnumerable<System.Web.Mvc.SelectListItem> ECPDS_ObtenerDiagnosticos(int idProblema)
        {

            List<Models.ECPDS_Diagnosticos> diagnosticos = new List<Models.ECPDS_Diagnosticos>();
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            List<System.Web.Mvc.SelectListItem> DiagnosticosL = new List<System.Web.Mvc.SelectListItem>();
            diagnosticos = ElGestorDeTiquetes.ObtenerDiagnosticos(idProblema);
            if (diagnosticos.Count > 0)
            {
                for (int i = 0; i < diagnosticos.Count; i++)
                {
                    System.Web.Mvc.SelectListItem problema = new System.Web.Mvc.SelectListItem();
                    problema.Text = diagnosticos[i].NombreDiagnostico;
                    problema.Value = diagnosticos[i].IdDiagnostico.ToString();
                    DiagnosticosL.Add(problema);
                }
            }
            return DiagnosticosL;
        }

        public IEnumerable<System.Web.Mvc.SelectListItem> ECPDS_ObtenerSoluciones(int idDiagnostico)
        {

            List<Models.ECPDS_Soluciones> soluciones = new List<Models.ECPDS_Soluciones>();
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            List<System.Web.Mvc.SelectListItem> SolucionesL = new List<System.Web.Mvc.SelectListItem>();
            soluciones = ElGestorDeTiquetes.ObtenerSoluciones(idDiagnostico);
            if (soluciones.Count > 0)
            {
                for (int i = 0; i < soluciones.Count; i++)
                {
                    System.Web.Mvc.SelectListItem solucion = new System.Web.Mvc.SelectListItem();
                    solucion.Text = soluciones[i].NombreSolucion;
                    solucion.Value = soluciones[i].IdSolucion.ToString();
                    SolucionesL.Add(solucion);
                }
            }
            return SolucionesL;
        }
        public IEnumerable<System.Web.Mvc.SelectListItem> ECPDS_ObtenerProblemas(int idEquipo, int idCategoria)
        {

            List<Models.ECPDS_Problemas> problemas = new List<Models.ECPDS_Problemas>();
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            List<System.Web.Mvc.SelectListItem> ProblemasL = new List<System.Web.Mvc.SelectListItem>();
            problemas = ElGestorDeTiquetes.ObtenerProblemas(idEquipo, idCategoria);
            if (problemas.Count > 0)
            {
                for (int i = 0; i < problemas.Count; i++)
                {
                    System.Web.Mvc.SelectListItem problema = new System.Web.Mvc.SelectListItem();
                    problema.Text = problemas[i].NombreProblema;
                    problema.Value = problemas[i].IdProblema.ToString();
                    ProblemasL.Add(problema);
                }
            }
            return ProblemasL;
        }
        public Models.Tiquete ObtenerTiqueteF(int id)
        {

            Models.Tiquete ElTiquete = new Models.Tiquete();
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();

            ElTiquete = ElGestorDeTiquetes.ObtenerTiqueteF(id);

            return ElTiquete;
        }
        public Boolean ObtenerEstadoDeTiquete(int NumeroDeTiquete)
        {


            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Boolean Condicion = ElGestorDeTiquetes.ObtenerEstadoDeTiquete(NumeroDeTiquete);
            return Condicion;

        }

        public Boolean EliminarTiquetes()
        {


            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Boolean Condicion = ElGestorDeTiquetes.EliminarTiquetes();
            return Condicion;

        }
        public Boolean ExisteLineaConectividad(String LC)
        {


            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Boolean Condicion = ElGestorDeTiquetes.Consulta_Existe_Lc(LC);
            return Condicion;

        }

        public Boolean InsertarTiquetesAutomaticos()
        {


            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Boolean Condicion = ElGestorDeTiquetes.InsertarTiquetesAutomaticos();
            return Condicion;

        }
        public Models.Tiquete ObtenerTiquetePorValores(String Cliente, String Titulo, String Detalle, String NumeroDeCaso)
        {

            Models.Tiquete ElTiquete = new Models.Tiquete();
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();

            ElTiquete = ElGestorDeTiquetes.ObtenerTiquetePorValores(Cliente, Titulo, Detalle, NumeroDeCaso);

            return ElTiquete;
        }
        public Models.Tiquete ObtenerTiqueteParaAgregarAlHistorialCrear(String Cliente, String Titulo, String Detalle, String NumeroDeCaso)
        {
            Models.Tiquete ElTiquete = new Models.Tiquete();
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();

            ElTiquete = ElGestorDeTiquetes.ObtenerTiqueteParaAgregarAlHistorialCrear(Cliente, Titulo, Detalle, NumeroDeCaso);

            return ElTiquete;

        }
        public Models.Tiquete ObtenerTiqueteParaAgregarAlHistorialCrearSolicitudAsignada(String Cliente, String Titulo, String Detalle, String NumeroDeCaso)
        {
            Models.Tiquete ElTiquete = new Models.Tiquete();
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();

            ElTiquete = ElGestorDeTiquetes.ObtenerTiqueteParaAgregarAlHistorialCrearSolicitudAsignada(Cliente, Titulo, Detalle, NumeroDeCaso);

            return ElTiquete;

        }
        //public Models.Tiquete ObtenerTiquetePorNumeroDeSolicitud(int NumeroDeSolicitud)
        //{

        //    Models.Tiquete ElTiquete = new Models.Tiquete();
        //    AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();

        //    ElTiquete = ElGestorDeTiquetes.ObtenerTiqueteParaAgregarAlHistorialCrear(Cliente, Titulo, Detalle, NumeroDeCaso);

        //    return ElTiquete;
        //}
        public Models.Tiquete ObtenerTiqueteApi(int id)
        {

            Models.Tiquete ElTiquete = new Models.Tiquete();
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();

            ElTiquete = ElGestorDeTiquetes.ObtenerTiqueteAPI(id);

            return ElTiquete;
        }
        public List<Models.Tiquete> ObtenerTiquetesEnProesoApi(int NumeroTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTiqueteEnProcesoAPI(NumeroTiquete);
            LaListaOrdenada = LaListaDeTiquetes.OrderBy(Tiquete => Tiquete.Prioridad).ToList();
            return LaListaOrdenada;
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnCola()
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesEnCola();
            // LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }
        public List<Models.Tiquete> ObtenerTiquetesParaMapa()
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTiquetesEnEstadoAtendiendoYTerminado();
            LaListaOrdenada = LaListaDeTiquetes.OrderBy(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnColaJefeTecnico(String CentroDeCostos, List<Models.Cola> LaListaDeColas)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaFiltrada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesEnCola();
            foreach (var itemY in LaListaDeColas)
            {
                foreach (var itemX in LaListaDeTiquetes)
                {
                    if (itemY.Id == itemX.IdCola)
                    {
                        LaListaFiltrada.Add(itemX);
                    }
                }
            }
            //   LaListaOrdenada = LaListaFiltrada.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnColaJefeTecnicoFSE(String CentroDeCostos, List<Models.Cola> LaListaDeColas)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaFiltrada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesEnColaFSE();
            foreach (var itemY in LaListaDeColas)
            {
                foreach (var itemX in LaListaDeTiquetes)
                {
                    if (itemY.Id == itemX.IdCola)
                    {
                        LaListaFiltrada.Add(itemX);
                    }
                }
            }
            //   LaListaOrdenada = LaListaFiltrada.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }
        public List<Models.Tiquete> ObtenerTiquetesPorDepartamentoEnCola(int IdDepartamento)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();

            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTiquetesPorDepartamentoEnCola(IdDepartamento);
            LaListaOrdenada = LaListaDeTiquetes.OrderBy(Tiquete => Tiquete.Prioridad).ToList();
            return LaListaOrdenada;
        }
        public List<Models.Tiquete> ObtenerTiquetesPorDepartamentoEnAtencion(int IdDepartamento)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesEnProcesoDeAtencionPorDepartamentoParcial(IdDepartamento);
            //LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderBy(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }
        public List<Models.Tiquete> ObtenerTiquetesEnColaAdminsitrativa()
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesEnColaAdministrativa();
            //  LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }

        public List<Models.Tiquete> ObtenerTiquetesEnColaDiferidos()
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesDiferidos();
            //  LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }

        public List<Models.Tiquete> ObtenerTiquetesEnColaCancelados()
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesCancelados();
            //  LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }

        public List<Models.Tiquete> ObtenerTiquetesEnAtencion()
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            //DateTime FechaActual = DateTime.Now;
            // LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();

            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesEnProcesoDeAtencion();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }

        public List<ModeloTiqueteDTO> ObtenerTiquetesSegunEstado(IEnumerable<int> estados)
        {
            var gestor = new AccesoADatos.GestorDeTiquetes();


            
            return gestor.ObtenerInformacionTiqueteAtencion_DesdeSP(estados);
        }






        public List<Models.Tiquete> ObtenerTiquetesEnAtencionSGS()
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesEnProcesoDeAtencionSGS();
            // LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnAtencionJefeTecnico(List<Models.Cola> LaListaDeColas)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaFiltrada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesEnProcesoDeAtencion();
            foreach (var itemY in LaListaDeColas)
            {
                foreach (var itemX in LaListaDeTiquetes)
                {
                    if (itemY.Id == itemX.IdCola)
                    {
                        LaListaFiltrada.Add(itemX);
                    }
                }
            }
            // LaListaOrdenada = LaListaFiltrada.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaFiltrada.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnAtencionJefeTecnicoSGS(List<Models.Cola> LaListaDeColas)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaFiltrada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesEnProcesoDeAtencionSGS();
            foreach (var itemY in LaListaDeColas)
            {
                foreach (var itemX in LaListaDeTiquetes)
                {
                    if (itemY.Id == itemX.IdCola)
                    {
                        LaListaFiltrada.Add(itemX);
                    }
                }
            }
            // LaListaOrdenada = LaListaFiltrada.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaFiltrada.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesTerminados()
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesTerminados();
            //  LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesTerminadosFSE()
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesTerminadosFSE();
            //  LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesTerminadosJefeTecnico(List<Models.Cola> LaListaDeColas)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaFiltrada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesTerminados();
            foreach (var itemY in LaListaDeColas)
            {
                foreach (var itemX in LaListaDeTiquetes)
                {
                    if (itemY.Id == itemX.IdCola)
                    {
                        LaListaFiltrada.Add(itemX);
                    }
                }
            }
            //  LaListaOrdenada = LaListaFiltrada.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesCerrados(int IdDepartamento, DateTime FechaAComparar)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            return ElGestorDeTiquetes.ObtenerTodosLosTiquetesCerrados(IdDepartamento, FechaAComparar);
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesCerradosRango(int IdDepartamento, DateTime FechaAComparar, DateTime FechaFinal)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            return ElGestorDeTiquetes.ObtenerTodosLosTiquetesCerradosRango(IdDepartamento, FechaAComparar, FechaFinal);
        }
        public List<Models.ModeloTiqueteDTO> ObtenerTodosLosTiquetesCerradosRangoSP(DateTime FechaAComparar, DateTime FechaFinal)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            return ElGestorDeTiquetes.ObtenerTodosLosTiquetesCerradosRangoSP(FechaAComparar, FechaFinal);
        }

        public List<Models.TipoMoneda> ObtenerTodosTipoMoneda()
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            return ElGestorDeTiquetes.ObtenerTipoMoneda();
        }
        public List<Models.CondicionComercial> ObtenerCondicionComercial()
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            return ElGestorDeTiquetes.ObtenerCondicionComercial();
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesCerradosGeneral(DateTime FechaAComparar)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesCerradosGeneral(FechaAComparar);
            //  LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesCerradosGeneralSGS(DateTime FechaAComparar)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesCerradosGeneralSGS(FechaAComparar);
            //  LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesCerradosJefeTecnico(List<Models.Cola> LaListaDeColas, DateTime FechaAComparar)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaFiltrada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesCerradosGeneral(FechaAComparar);
            foreach (var itemY in LaListaDeColas)
            {
                foreach (var itemX in LaListaDeTiquetes)
                {
                    if (itemY.Id == itemX.IdCola)
                    {
                        LaListaFiltrada.Add(itemX);
                    }
                }
            }
            //  LaListaOrdenada = LaListaFiltrada.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }
        /// /////////////// Dashboard
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnColaAlMes(DateTime Fecha)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.ObtenerTiquetesEnColaAlMes(Fecha);

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnAtencionAlMes(DateTime Fecha)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.ObtenerTiquetesEnAtencionAlMes(Fecha);

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesTerminadosAlMes(DateTime Fecha)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.ObtenerTiquetesTerminadosAlMes(Fecha);

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnColaAlMesJefeTecnico(DateTime Fecha, List<Models.Cola> LaListaDeColas)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            List<Models.Tiquete> LaListaFiltrada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTiquetesEnColaAlMes(Fecha);
            foreach (var itemY in LaListaDeColas)
            {
                foreach (var itemX in LaListaDeTiquetes)
                {
                    if (itemY.Id == itemX.IdCola)
                    {
                        LaListaFiltrada.Add(itemX);
                    }
                }
            }

            return LaListaFiltrada;

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnAtencionAlMesJefeTecnico(DateTime Fecha, List<Models.Cola> LaListaDeColas)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            List<Models.Tiquete> LaListaFiltrada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTiquetesEnAtencionAlMes(Fecha);
            foreach (var itemY in LaListaDeColas)
            {
                foreach (var itemX in LaListaDeTiquetes)
                {
                    if (itemY.Id == itemX.IdCola)
                    {
                        LaListaFiltrada.Add(itemX);
                    }
                }
            }

            return LaListaFiltrada;
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesTerminadosAlMesJefeTecnico(DateTime Fecha, List<Models.Cola> LaListaDeColas)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            List<Models.Tiquete> LaListaFiltrada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTiquetesTerminadosAlMes(Fecha);
            foreach (var itemY in LaListaDeColas)
            {
                foreach (var itemX in LaListaDeTiquetes)
                {
                    if (itemY.Id == itemX.IdCola)
                    {
                        LaListaFiltrada.Add(itemX);
                    }
                }
            }

            return LaListaFiltrada;

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesCerradosAlMes(DateTime Fecha)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.ObtenerTiquetesCerradasAlMes(Fecha);

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnColaAlMesPorCola(DateTime Fecha, int IdCola)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.ObtenerTiquetesEnColaAlMesPorCola(Fecha, IdCola);

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesEnAtencionAlMesPorCola(DateTime Fecha, int IdCola)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.ObtenerTiquetesEnAtencionAlMesPorCola(Fecha, IdCola);

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesTerminadosAlMesPorCola(DateTime Fecha, int IdCola)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.ObtenerTiquetesTerminadosAlMesPorCola(Fecha, IdCola);

        }
        /// /////////////// Dashboard
        public String AgregarTiquete(Models.Tiquete ElNuevoTiquete)
        {
            try
            {
                AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
                ElNuevoTiquete.Estado = (int)EstadoDelTiquete.Registrada;
                return ElGestorDeTiquetes.AgregarTiquete(ElNuevoTiquete);
            }
            catch (Exception e)
            {
                return "El Error es: " + e.Message.ToString();
            }
        }

        public void AgregarECPDS(Models.ECPDSTiquete ECPDSTiquete)
        {
            try
            {
                AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
                ElGestorDeTiquetes.AgregarECPDS(ECPDSTiquete);
            }
            catch (Exception e)
            {
                e.Message.ToString();
            }
        }

        public void AgregarTiqueteEstadoAsignado(Models.Tiquete ElNuevoTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            ElNuevoTiquete.Estado = (int)EstadoDelTiquete.Asignada;
            ElGestorDeTiquetes.AgregarTiquete(ElNuevoTiquete);

        }
        public bool CerrarTiquete(Models.Tiquete ElTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            ElTiquete.Estado = (int)EstadoDelTiquete.Cerrada;
            return ElGestorDeTiquetes.CerrarTiquete(ElTiquete);
        }
        public void CerrarTiqueteJefeTecnico(Models.Tiquete ElTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            ElTiquete.Estado = (int)EstadoDelTiquete.CierreJefeTecnico;
            ElGestorDeTiquetes.CerrarTiquete(ElTiquete);
        }
        public void CambiarAEstadoEnCola(int IdTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.Registrada;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }
        public void CambiarAEstadoAsignado(int IdTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.Asignada;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }
        public void CambiarAEstadoAVista(int IdTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.Vista;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }
        public void CambiarAEstadoAEnProceso(int IdTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.EnProceso;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }

        public void CambiarAEstadoAtenciendo(int IdTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.Atendiendo;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }
        public void CambiarAEstadoTerminada(int IdTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.Terminada;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }
        public void CambiarAEstadoAEscaladoJerarquico(int IdTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.EscaladoJerarquico;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }
        public void CambiarAEstadoAEscaladoFuncional(int IdTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.EscaladoFucional;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }
        public void CambiarAEstadoAReprogramarAtencion(int IdTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.ReprogramarAtencion;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }
        public void CambiarTiqueteAEstadoAReprogramarPorEsperaPartes(int IdTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.EscaladoFabricante;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }
        public void CambiaEstadoACotizadoCliente(int IdTiquete)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.CotizacionCliente;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }
        public void CambiaEstadoAProcesoDeCotizacion(int IdTiquete)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.ProcesoCotizacion;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }
        public void CambiaEstadoACotizado(int IdTiquete)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.CotizacionCliente;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }
        public void CambiaEstadoACotizacionRechazada(int IdTiquete)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.CotizacionRechazada;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }
        public void CambiaEstadoATraslado(int IdTiquete)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.EnTraslado;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }

        public void CambiaEstadoDiferido(int IdTiquete)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.Diferido;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }

        public void CambiaEstadoCancelado(int IdTiquete)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.Cancelado;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }

        public void CambiaEstadoReactivar(int IdTiquete)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete = ElGestorDeTiquetes.ObtenerTiquete(IdTiquete);

            ElTiquete.Estado = (int)EstadoDelTiquete.Asignada;
            ElGestorDeTiquetes.CambiarEstado(ElTiquete);

        }

        public void CambiarDeCola(int IdCola, int NumeroDeTiquete)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            Models.Tiquete ElTiquete = new Models.Tiquete();
            ElTiquete.Id = NumeroDeTiquete;
            ElTiquete.IdCola = IdCola;

            ElGestorDeTiquetes.CambiarCola(ElTiquete);

        }
        public String EditarTiquete(Models.Tiquete ElTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            return ElGestorDeTiquetes.EditarTiquete(ElTiquete);
        }
        public String EditarTiqueteFSE(Models.Tiquete ElTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            return ElGestorDeTiquetes.EditarTiqueteFSE(ElTiquete);
        }
        /////////////////////////////////////////////////////////PORTAL WEB Y MESA NO SE USA
        public void AgregarTiquetePortalCliente(Models.Tiquete ElNuevoTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            ElNuevoTiquete.Estado = (int)EstadoDelTiquete.Nuevo;
            ElGestorDeTiquetes.AgregarTiquetePortal(ElNuevoTiquete);

        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesPortalCliente()
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesEnPortal();
            LaListaOrdenada = LaListaDeTiquetes.OrderBy(Tiquete => Tiquete.Prioridad).ToList();
            return LaListaOrdenada;
        }
        public void CambiarDetallesDeTiquetesNuevos(Models.Tiquete ElTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();

            ElTiquete.Estado = (int)EstadoDelTiquete.Registrada;
            ElGestorDeTiquetes.CambiarDetallesDeTiquetesNuevos(ElTiquete);
        }
        public Models.Tiquete ObtenerTiqueteNuevo(int id)
        {

            Models.Tiquete ElTiquete = new Models.Tiquete();
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();

            ElTiquete = ElGestorDeTiquetes.ObtenerTiqueteNuevo(id);

            return ElTiquete;
        }
        /////////////////////////////////////////////////////////PORTAL WEB Y MESA NO SE USA

        ///////////////////////////////////////////////////////////METODOS PARA CONTROLADOR GERENCIAL
        ///
        public List<Models.Tiquete> ObtenerTiquetesPendientesPorCola(List<Models.Cola> LaListaDeColas)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.ObtenerTiquetesPendientesPorCola(LaListaDeColas);
        }

        public List<Models.Tiquete> ObtenerTiquetesTerminadosPorCola(List<Models.Cola> LaListaDeColas)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.ObtenerTiquetesTerminadosPorCola(LaListaDeColas);
        }

        /////////////////////////////////////////////////////////////////REGISTRO DE TIEMPOS_EJECUCION

        public String RegistrarTiempoEjecucion(Models.TiemposEjecucion ElNuevoTiempo)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.RegistrarTiempoEjecucion(ElNuevoTiempo);
        }

        //METODOS BUSCADOR GENERAL
        public List<Models.Tiquete> BuscarGeneralPorTiqute(int idTiquete)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.BuscarGeneralPorTiquete(idTiquete);
        }
        public List<Models.Tiquete> BuscarGeneralPorTiquteFechas(DateTime fecha1, DateTime fecha2)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.BuscarGeneralPorTiqueteFechas(fecha1, fecha2);
        }
        public List<Models.Tiquete> BuscarGeneralPorCasoExterno(String numeroCaso)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.BuscarGeneralPorCasoExterno(numeroCaso);
        }
        public List<Models.Tiquete> BuscarGeneralPorClienteFechas(String cliente, DateTime fecha1, DateTime fecha2)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.BuscarGeneralPorClienteFechas(cliente, fecha1, fecha2);
        }
        public List<Models.Tiquete> BuscarGeneralPorLineaConectividadFechas(String linea, DateTime fecha1, DateTime fecha2)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.BuscarGeneralPorLineaConectividadFechas(linea, fecha1, fecha2);
        }
        public List<Models.Tiquete> BuscarGeneralPorSerie(String serieEquipo, String mes)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.BuscarGeneralPorSerie(serieEquipo, mes);
        }
        public List<Models.Tiquete> BuscarGeneralPorActivo(String activoEquipo, String mes)
        {
            AccesoADatos.GestorDeTiquetes ElGestor = new AccesoADatos.GestorDeTiquetes();
            return ElGestor.BuscarGeneralPorActivo(activoEquipo, mes);
        }
        public void PonerEnEjecucionTiquete(int id)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            ElGestorDeTiquetes.PonerEnEjecucionTiquete(id);
        }
        public void PonerEnEjecucionTecnico(int NumeroDeTiquete, int IdTecnico)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            ElGestorDeTiquetes.PonerEnEjecucionTecnico(NumeroDeTiquete, IdTecnico);
        }

        public List<Models.Tiquete> ObtenerTodosLosTiquetesPausados()
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesPausados();
            //  LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }
        public Models.Tiquete ObtenerTiqueteParaAgregarAlHistorialCrearSolicitudRegistrada(String Cliente, String Titulo, String Detalle, String NumeroDeCaso)
        {
            Models.Tiquete ElTiquete = new Models.Tiquete();
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();

            ElTiquete = ElGestorDeTiquetes.ObtenerTiqueteParaAgregarAlHistorialCrearSolicitudRegistrada(Cliente, Titulo, Detalle, NumeroDeCaso);

            return ElTiquete;

        }

        public List<Models.Tiquete> ObtenerTodosLosTiquetesPorFechas(String FechaInicio, String FechaFinal)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesPorFechas(FechaInicio, FechaFinal);
            //  LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }


        public List<Models.Tiquete> ObtenerTodosLosTiquetesxEstado(String Estado, int IdTecnico)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesxEstado(Estado, IdTecnico);
            //  LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            //LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }
        public List<Models.Tiquete> ObtenerTodosLosTiquetesxFSE(String Estado, int IdTecnico)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            DateTime FechaActual = DateTime.Now;
            List<Models.Tiquete> LaListaOrdenada = new List<Models.Tiquete>();
            List<Models.Tiquete> LaListaDeTiquetes = ElGestorDeTiquetes.ObtenerTodosLosTiquetesxEstadoFSE(Estado, IdTecnico);
            //  LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => (Tiquete.FechaEstimada.Date <= FechaActual.Date) && ((Tiquete.FechaEstimada.Hour + 6) >= FechaActual.Hour)).ToList();
            //LaListaOrdenada = LaListaDeTiquetes.OrderByDescending(Tiquete => Tiquete.Id).ToList();
            LaListaOrdenada = LaListaDeTiquetes.OrderBy(Tiquete => Tiquete.Id).ToList();
            return LaListaOrdenada;
        }

        public bool PuedeAtender(int IdTecnico)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            return ElGestorDeTiquetes.PuedeAtender(IdTecnico);
        }
        public int EstadoTecnicoTiquete(int IdTecnico, int IdTiquete)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            return ElGestorDeTiquetes.EstadoTecnicoTiquete(IdTecnico, IdTiquete);
        }
        public List<Models.Reporteria.Reporte_Kilometraje> Consulta_Kilometraje(DateTime FechaInicial, DateTime FechaFinal, double Costo)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            List<Models.Reporteria.Reporte_Kilometraje> LaListaDeReporte = ElGestorDeTiquetes.Consulta_Kilometraje(FechaInicial, FechaFinal, Costo);

            return LaListaDeReporte;
        }

        public void CerrarTiquete_Automatico(Models.Tiquete ElTiquete)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            ElTiquete.Estado = (int)EstadoDelTiquete.Cerrada;
            ElGestorDeTiquetes.CerrarTiquete(ElTiquete);
        }

        public void CambiarSLA_FSE(int Id_Tiquete)
        {
            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            ElGestorDeTiquetes.CambiarSLA_FSE(Id_Tiquete);
        }
        public void CambiarSLA_AjustePausa(int IdTiquete, int AjusteSLA)
        {

            AccesoADatos.GestorDeTiquetes ElGestorDeTiquetes = new AccesoADatos.GestorDeTiquetes();
            ElGestorDeTiquetes.CambiarSLA_AjustePausa(IdTiquete, AjusteSLA);

        }

    }

}