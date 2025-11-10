using ProyectoMesaDeServicioV2.UI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.Services;

namespace ProyectoMesaDeServicioV2.UI.Controllers
{

    public class HomeController : Controller
    {
        public ActionResult Index(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {
            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacionAdministrativa = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 1);
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 2);
            Boolean CondicionDeAutorizacionComercial = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 7);
            Boolean AutorizacionTecnicoEnGuardia = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 12);

            if (CondicionDeAutorizacionAdministrativa == true || CondicionDeAutorizacionJefeTecnico == true)
            {
                return RedirectToAction("Dashboard", "Home", new { Usuario });
            }
            else if (CondicionDeAutorizacionComercial == true)
            {
                return RedirectToAction("Index", "SolicitudesInternas", new { Usuario });
            }
            else if (AutorizacionTecnicoEnGuardia == true)
            {
                return RedirectToAction("VerTodosLosTiquetesEnAtencionJefeTecnico", "Tiquetes", new { Usuario });
            }
            else if (Usuario.IDUSER == null)
            {
                FormsAuthentication.SignOut();
                return RedirectToAction("Index", "Main", Usuario);

            }
            return null;


        }
        public ActionResult Dashboard(Models.XJAUSIAOSIAJSNDJASAJQ7898ASHAJS Usuario)
        {

            Models.CustomAuthorizeAttribute LaAutorizacion = new CustomAuthorizeAttribute();
            Boolean CondicionDeAutorizacionAdministrativa = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 1);
            Boolean CondicionDeAutorizacionJefeTecnico = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 2);
            Boolean AutorizacionTecnicoEnGuardia = LaAutorizacion.EstaAutorizado(Usuario.IDUSER, 12);
            LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes ElCoordinadorDeNotificaciones = new LogicaDeNegocios.CoordinadorDeNotificacionDeTiquetes();
            LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinadorDeTiquetes = new LogicaDeNegocios.CoordinadorDeTiquetes();


            int SinAsignar = ElCoordinadorDeNotificaciones.ObtenerTiqueteSinAsignar();
            Session["SinAsignar"] = SinAsignar;

            //NOTIFICACIÓN DE NOTAS INTERNAS
            int cantNotas = ElCoordinadorDeNotificaciones.ObtenerNotas();
            Session["NotasInternas"] = cantNotas;

            List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetes = ElCoordinadorDeTiquetes.ObtenerTiquetesEnColaDiferidos();
            List<Models.ModeloTiquete> LaListaConElModeloAMostrar = new List<ModeloTiquete>();
            int cantDiferidos = 0;
            foreach (var itemTiquete in LaListaDeTiquetes)
            {
                
                    cantDiferidos = LaListaDeTiquetes.Count();

                
            }

            Session["Diferidos"] = cantDiferidos;

            if (CondicionDeAutorizacionAdministrativa == true)
            {
                ////////////////////////////////////////////////
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
                var miListaDeDepartamentos = ElCoordinadorDeColas.ObtenerColas();
                if (miListaDeDepartamentos.Count() == 0)
                {
                    ProyectoMesaDeServicioV2.Models.Cola LaCola = new ProyectoMesaDeServicioV2.Models.Cola();
                    LaCola.Id = 0;
                    LaCola.Nombre = "ERROR";
                    miListaDeDepartamentos.Add(LaCola);
                }
                SelectList miListaDeDepartamentosView = new SelectList(miListaDeDepartamentos, "Id", "Nombre");
                ViewBag.miListaDeDepartamentosView = miListaDeDepartamentosView;
                //////////////////////////////////////////
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinador = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

                DateTime FechaDelMes = LaFuncion.ObtenerFechaDelServidor();
                String MesYAño = String.Format("{0:y}", FechaDelMes);
                int Año = DateTime.Now.Year;
                DateTime Enero = DateTime.Parse("01/01/" + Año);
                DateTime Febrero = DateTime.Parse("01/02/" + Año);
                DateTime Marzo = DateTime.Parse("01/03/" + Año);
                DateTime Abril = DateTime.Parse("01/04/" + Año);
                DateTime Mayo = DateTime.Parse("01/05/" + Año);
                DateTime Junio = DateTime.Parse("01/06/" + Año);
                DateTime Julio = DateTime.Parse("01/07/" + Año);
                DateTime Agosto = DateTime.Parse("01/08/" + Año);
                DateTime Septiembre = DateTime.Parse("01/09/" + Año);
                DateTime Octubre = DateTime.Parse("01/10/" + Año);
                DateTime Noviembre = DateTime.Parse("01/11/" + Año);
                DateTime Diciembre = DateTime.Parse("01/12/" + Año);

                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnCola = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMes(FechaDelMes);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencion = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMes(FechaDelMes);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminados = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMes(FechaDelMes);
                ////////////////////////////////////////////////////////// ENERO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaEnero = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMes(Enero);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionEnero = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMes(Enero);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosEnero = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMes(Enero);
                ////////////////////////////////////////////////////////// FEBRERO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaFebrero = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMes(Febrero);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionFebrero = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMes(Febrero);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosFebrero = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMes(Febrero);
                ////////////////////////////////////////////////////////// MARZO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaMarzo = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMes(Marzo);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionMarzo = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMes(Marzo);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosMarzo = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMes(Marzo);
                ////////////////////////////////////////////////////////// ABRIL
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaAbril = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMes(Abril);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionAbril = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMes(Abril);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosAbril = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMes(Abril);
                ////////////////////////////////////////////////////////// MAYO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaMayo = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMes(Mayo);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionMayo = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMes(Mayo);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosMayo = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMes(Mayo);
                ////////////////////////////////////////////////////////// JUNIO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaJunio = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMes(Junio);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionJunio = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMes(Junio);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosJunio = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMes(Junio);
                ////////////////////////////////////////////////////////// JULIO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaJulio = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMes(Julio);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionJulio = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMes(Julio);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosJulio = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMes(Julio);
                ////////////////////////////////////////////////////////// AGOSTO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaAgosto = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMes(Agosto);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionAgosto = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMes(Agosto);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosAgosto = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMes(Agosto);
                ////////////////////////////////////////////////////////// SEPTIEMBRE
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaSeptiembre = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMes(Septiembre);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionSeptiembre = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMes(Septiembre);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosSeptiembre = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMes(Septiembre);
                ////////////////////////////////////////////////////////// OCTUBRE
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaOctubre = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMes(Octubre);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionOctubre = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMes(Octubre);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosOctubre = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMes(Octubre);
                ////////////////////////////////////////////////////////// NOVIEMBRE
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaNoviembre = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMes(Noviembre);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionNoviembre = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMes(Noviembre);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosNoviembre = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMes(Noviembre);
                ////////////////////////////////////////////////////////// DICIEMBRE
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaDiciembre = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMes(Diciembre);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionDiciembre = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMes(Diciembre);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosDiciembre = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMes(Diciembre);
                ////////////////////////////////////////////////////////// 



                int SumaTotalDeTiquetes = 0, TotalTiquetesEnCola = 0, TotalTiquetesEnAtencion = 0, TotalTiquetesTerminados = 0;
                int TotalColaEnero = 0, TotalAtencionEnero = 0, TotalTerminadosEnero = 0;
                int TotalColaFebrero = 0, TotalAtencionFebrero = 0, TotalTerminadosFebrero = 0;
                int TotalColaMarzo = 0, TotalAtencionMarzo = 0, TotalTerminadosMarzo = 0;
                int TotalColaAbril = 0, TotalAtencionAbril = 0, TotalTerminadosAbril = 0;
                int TotalColaMayo = 0, TotalAtencionMayo = 0, TotalTerminadosMayo = 0;
                int TotalColaJunio = 0, TotalAtencionJunio = 0, TotalTerminadosJunio = 0;
                int TotalColaJulio = 0, TotalAtencionJulio = 0, TotalTerminadosJulio = 0;
                int TotalColaAgosto = 0, TotalAtencionAgosto = 0, TotalTerminadosAgosto = 0;
                int TotalColaSeptiembre = 0, TotalAtencionSeptiembre = 0, TotalTerminadosSeptiembre = 0;
                int TotalColaOctubre = 0, TotalAtencionOctubre = 0, TotalTerminadosOctubre = 0;
                int TotalColaNoviembre = 0, TotalAtencionNoviembre = 0, TotalTerminadosNoviembre = 0;
                int TotalColaDiciembre = 0, TotalAtencionDiciembre = 0, TotalTerminadosDiciembre = 0;



                TotalColaEnero = LaListaDeTiquetesEnColaEnero.Count; TotalAtencionEnero = LaListaDeTiquetesEnAtencionEnero.Count; TotalTerminadosEnero = LaListaDeTiquetesTerminadosEnero.Count;
                TotalColaFebrero = LaListaDeTiquetesEnColaFebrero.Count; TotalAtencionFebrero = LaListaDeTiquetesEnAtencionFebrero.Count; TotalTerminadosFebrero = LaListaDeTiquetesTerminadosFebrero.Count;
                TotalColaMarzo = LaListaDeTiquetesEnColaMarzo.Count; TotalAtencionMarzo = LaListaDeTiquetesEnAtencionMarzo.Count; TotalTerminadosMarzo = LaListaDeTiquetesTerminadosMarzo.Count;
                TotalColaAbril = LaListaDeTiquetesEnColaAbril.Count;
                TotalAtencionAbril = LaListaDeTiquetesEnAtencionAbril.Count;
                TotalTerminadosAbril = LaListaDeTiquetesTerminadosAbril.Count;
                TotalColaMayo = LaListaDeTiquetesEnColaMayo.Count; TotalAtencionMayo = LaListaDeTiquetesEnAtencionMayo.Count; TotalTerminadosMayo = LaListaDeTiquetesTerminadosMayo.Count;
                TotalColaJunio = LaListaDeTiquetesEnColaJunio.Count; TotalAtencionJunio = LaListaDeTiquetesEnAtencionJunio.Count; TotalTerminadosJunio = LaListaDeTiquetesTerminadosJunio.Count;
                TotalColaJulio = LaListaDeTiquetesEnColaJulio.Count; TotalAtencionJulio = LaListaDeTiquetesEnAtencionJulio.Count; TotalTerminadosJulio = LaListaDeTiquetesTerminadosAgosto.Count;
                TotalColaAgosto = LaListaDeTiquetesEnColaAgosto.Count; TotalAtencionAgosto = LaListaDeTiquetesEnAtencionAgosto.Count; TotalTerminadosAgosto = LaListaDeTiquetesTerminadosAgosto.Count;
                TotalColaSeptiembre = LaListaDeTiquetesEnAtencionSeptiembre.Count; TotalAtencionSeptiembre = LaListaDeTiquetesEnAtencionSeptiembre.Count; TotalTerminadosSeptiembre = LaListaDeTiquetesTerminadosSeptiembre.Count;
                TotalColaOctubre = LaListaDeTiquetesEnAtencionOctubre.Count; TotalAtencionOctubre = LaListaDeTiquetesEnAtencionOctubre.Count; TotalTerminadosOctubre = LaListaDeTiquetesTerminadosOctubre.Count;
                TotalColaNoviembre = LaListaDeTiquetesEnColaNoviembre.Count; TotalAtencionNoviembre = LaListaDeTiquetesEnAtencionNoviembre.Count; TotalTerminadosNoviembre = LaListaDeTiquetesTerminadosNoviembre.Count;
                TotalColaDiciembre = LaListaDeTiquetesEnColaDiciembre.Count; TotalAtencionDiciembre = LaListaDeTiquetesEnAtencionDiciembre.Count; TotalTerminadosDiciembre = LaListaDeTiquetesTerminadosDiciembre.Count;

                Double PorcentajeEnCola, PorcentajeEnAtencion, PorcentajeTerminado;


                TotalTiquetesEnCola = LaListaDeTiquetesEnCola.Count();
                TotalTiquetesEnAtencion = LaListaDeTiquetesEnAtencion.Count();
                TotalTiquetesTerminados = LaListaDeTiquetesTerminados.Count();
                SumaTotalDeTiquetes = TotalTiquetesEnCola + TotalTiquetesEnAtencion + TotalTiquetesTerminados;

                PorcentajeEnCola = ((Double)TotalTiquetesEnCola / (Double)SumaTotalDeTiquetes) * 100;
                PorcentajeEnAtencion = ((Double)TotalTiquetesEnAtencion / (Double)SumaTotalDeTiquetes) * 100;
                PorcentajeTerminado = ((Double)TotalTiquetesTerminados / (Double)SumaTotalDeTiquetes) * 100;

                ///////////////////////////////////////////////////////////////////////
                ///
                if (PorcentajeEnCola.ToString().Equals("NaN"))
                {
                    PorcentajeEnCola = 0;
                }
                if (PorcentajeEnAtencion.ToString().Equals("NaN"))
                {
                    PorcentajeEnAtencion = 0;
                }
                if (PorcentajeTerminado.ToString().Equals("NaN"))
                {
                    PorcentajeTerminado = 0;
                }
                ViewBag.TiquetesTerminados = TotalTiquetesTerminados;
                ViewBag.TiquetesEnAtencion = TotalTiquetesEnAtencion;
                ViewBag.TiquetesEnCola = TotalTiquetesEnCola;

                ViewBag.PorcentajeEnCola = Decimal.Round(Decimal.Parse(PorcentajeEnCola.ToString()));
                ViewBag.PorcentajeEnAtencion = Decimal.Round(Decimal.Parse(PorcentajeEnAtencion.ToString()));
                ViewBag.PorcentajeTerminado = Decimal.Round(Decimal.Parse(PorcentajeTerminado.ToString()));

                ViewBag.ColaEnero = TotalColaEnero;
                ViewBag.AtencionEnero = TotalAtencionEnero;
                ViewBag.TerminadosEnero = TotalTerminadosEnero;

                ViewBag.ColaFebrero = TotalColaFebrero;
                ViewBag.AtencionFebrero = TotalAtencionFebrero;
                ViewBag.TerminadosFebrero = TotalTerminadosFebrero;

                ViewBag.ColaMarzo = TotalColaMarzo;
                ViewBag.AtencionMarzo = TotalAtencionMarzo;
                ViewBag.TerminadosMarzo = TotalTerminadosMarzo;

                ViewBag.ColaAbril = TotalColaAbril;
                ViewBag.AtencionAbril = TotalAtencionAbril;
                ViewBag.TerminadosAbril = TotalTerminadosAbril;

                ViewBag.ColaMayo = TotalColaMayo;
                ViewBag.AtencionMayo = TotalAtencionMayo;
                ViewBag.TerminadosMayo = TotalTerminadosMayo;

                ViewBag.ColaJunio = TotalColaJunio;
                ViewBag.AtencionJunio = TotalAtencionJunio;
                ViewBag.TerminadosJunio = TotalTerminadosJunio;

                ViewBag.ColaJulio = TotalColaJulio;
                ViewBag.AtencionJulio = TotalAtencionJulio;
                ViewBag.TerminadosJulio = TotalTerminadosJulio;

                ViewBag.ColaAgosto = TotalColaAgosto;
                ViewBag.AtencionAgosto = TotalAtencionAgosto;
                ViewBag.TerminadosAgosto = TotalTerminadosAgosto;

                ViewBag.ColaSeptiembre = TotalColaSeptiembre;
                ViewBag.AtencionSeptiembre = TotalAtencionSeptiembre;
                ViewBag.TerminadosSeptiembre = TotalTerminadosSeptiembre;

                ViewBag.ColaOctubre = TotalColaOctubre;
                ViewBag.AtencionOctubre = TotalAtencionOctubre;
                ViewBag.TerminadosOctubre = TotalTerminadosOctubre;

                ViewBag.ColaNoviembre = TotalColaNoviembre;
                ViewBag.AtencionNoviembre = TotalAtencionNoviembre;
                ViewBag.TerminadosNoviembre = TotalTerminadosNoviembre;

                ViewBag.ColaDiciembre = TotalColaDiciembre;
                ViewBag.AtencionDiciembre = TotalAtencionDiciembre;
                ViewBag.TerminadosDiciembre = TotalTerminadosDiciembre;
                //////////////////////////////////////////////////////////////////////////////////////////////


                ViewBag.MesYAño = MesYAño.ToUpper();
                ViewBag.TotalDeTiquetesAlMes = SumaTotalDeTiquetes;

                //dia lunes primer dia de esta semana actual

                DateTime FechaActual = DateTime.Now;
                DateTime PrimerDiaLaboral = DateTime.MinValue;
                PrimerDiaLaboral = FechaActual.AddDays(1 - Convert.ToDouble(FechaActual.DayOfWeek));
                DateTime FechaLaboralUno = PrimerDiaLaboral.Date;

                ViewBag.PrimerDiaDeLaSemana = FechaLaboralUno.Year + "-" + FechaLaboralUno.Month + "-" + FechaLaboralUno.Day;
                ViewBag.FechaActual = FechaActual.Year + "-" + FechaActual.Month + "-" + FechaActual.Day;

                //////

                return View();
            }
            else if (CondicionDeAutorizacionJefeTecnico == true)
            {
                ////////////////////////////////////////////////
                ///
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(Usuario.IDUSER);

                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
                var miListaDeDepartamentos = ElCoordinadorDeColas.ObtenerColasPorCentroDeCostos(ElUsuario.CentroDeCostos);
                SelectList miListaDeDepartamentosView = new SelectList(miListaDeDepartamentos, "Id", "Nombre");
                ViewBag.miListaDeDepartamentosView = miListaDeDepartamentosView;
                //////////////////////////////////////////
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinador = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

                DateTime FechaDelMes = LaFuncion.ObtenerFechaDelServidor();
                String MesYAño = String.Format("{0:y}", FechaDelMes);
                int Año = DateTime.Now.Year;
                DateTime Enero = DateTime.Parse("01/01/" + Año);
                DateTime Febrero = DateTime.Parse("01/02/" + Año);
                DateTime Marzo = DateTime.Parse("01/03/" + Año);
                DateTime Abril = DateTime.Parse("01/04/" + Año);
                DateTime Mayo = DateTime.Parse("01/05/" + Año);
                DateTime Junio = DateTime.Parse("01/06/" + Año);
                DateTime Julio = DateTime.Parse("01/07/" + Año);
                DateTime Agosto = DateTime.Parse("01/08/" + Año);
                DateTime Septiembre = DateTime.Parse("01/09/" + Año);
                DateTime Octubre = DateTime.Parse("01/10/" + Año);
                DateTime Noviembre = DateTime.Parse("01/11/" + Año);
                DateTime Diciembre = DateTime.Parse("01/12/" + Año);

                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnCola = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesJefeTecnico(FechaDelMes, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencion = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesJefeTecnico(FechaDelMes, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminados = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesJefeTecnico(FechaDelMes, miListaDeDepartamentos);
                ////////////////////////////////////////////////////////// ENERO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaEnero = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesJefeTecnico(Enero, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionEnero = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesJefeTecnico(Enero, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosEnero = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesJefeTecnico(Enero, miListaDeDepartamentos);
                ////////////////////////////////////////////////////////// FEBRERO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaFebrero = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesJefeTecnico(Febrero, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionFebrero = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesJefeTecnico(Febrero, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosFebrero = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesJefeTecnico(Febrero, miListaDeDepartamentos);
                ////////////////////////////////////////////////////////// MARZO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaMarzo = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesJefeTecnico(Marzo, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionMarzo = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesJefeTecnico(Marzo, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosMarzo = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesJefeTecnico(Marzo, miListaDeDepartamentos);
                ////////////////////////////////////////////////////////// ABRIL
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaAbril = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesJefeTecnico(Abril, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionAbril = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesJefeTecnico(Abril, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosAbril = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesJefeTecnico(Abril, miListaDeDepartamentos);
                ////////////////////////////////////////////////////////// MAYO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaMayo = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesJefeTecnico(Mayo, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionMayo = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesJefeTecnico(Mayo, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosMayo = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesJefeTecnico(Mayo, miListaDeDepartamentos);
                ////////////////////////////////////////////////////////// JUNIO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaJunio = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesJefeTecnico(Junio, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionJunio = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesJefeTecnico(Junio, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosJunio = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesJefeTecnico(Junio, miListaDeDepartamentos);
                ////////////////////////////////////////////////////////// JULIO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaJulio = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesJefeTecnico(Julio, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionJulio = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesJefeTecnico(Julio, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosJulio = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesJefeTecnico(Julio, miListaDeDepartamentos);
                ////////////////////////////////////////////////////////// AGOSTO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaAgosto = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesJefeTecnico(Agosto, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionAgosto = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesJefeTecnico(Agosto, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosAgosto = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesJefeTecnico(Agosto, miListaDeDepartamentos);
                ////////////////////////////////////////////////////////// SEPTIEMBRE
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaSeptiembre = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesJefeTecnico(Septiembre, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionSeptiembre = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesJefeTecnico(Septiembre, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosSeptiembre = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesJefeTecnico(Septiembre, miListaDeDepartamentos);
                ////////////////////////////////////////////////////////// OCTUBRE
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaOctubre = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesJefeTecnico(Octubre, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionOctubre = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesJefeTecnico(Octubre, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosOctubre = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesJefeTecnico(Octubre, miListaDeDepartamentos);
                ////////////////////////////////////////////////////////// NOVIEMBRE
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaNoviembre = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesJefeTecnico(Noviembre, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionNoviembre = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesJefeTecnico(Noviembre, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosNoviembre = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesJefeTecnico(Noviembre, miListaDeDepartamentos);
                ////////////////////////////////////////////////////////// DICIEMBRE
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaDiciembre = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesJefeTecnico(Diciembre, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionDiciembre = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesJefeTecnico(Diciembre, miListaDeDepartamentos);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosDiciembre = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesJefeTecnico(Diciembre, miListaDeDepartamentos);
                ////////////////////////////////////////////////////////// 



                int SumaTotalDeTiquetes = 0, TotalTiquetesEnCola = 0, TotalTiquetesEnAtencion = 0, TotalTiquetesTerminados = 0;
                int TotalColaEnero = 0, TotalAtencionEnero = 0, TotalTerminadosEnero = 0;
                int TotalColaFebrero = 0, TotalAtencionFebrero = 0, TotalTerminadosFebrero = 0;
                int TotalColaMarzo = 0, TotalAtencionMarzo = 0, TotalTerminadosMarzo = 0;
                int TotalColaAbril = 0, TotalAtencionAbril = 0, TotalTerminadosAbril = 0;
                int TotalColaMayo = 0, TotalAtencionMayo = 0, TotalTerminadosMayo = 0;
                int TotalColaJunio = 0, TotalAtencionJunio = 0, TotalTerminadosJunio = 0;
                int TotalColaJulio = 0, TotalAtencionJulio = 0, TotalTerminadosJulio = 0;
                int TotalColaAgosto = 0, TotalAtencionAgosto = 0, TotalTerminadosAgosto = 0;
                int TotalColaSeptiembre = 0, TotalAtencionSeptiembre = 0, TotalTerminadosSeptiembre = 0;
                int TotalColaOctubre = 0, TotalAtencionOctubre = 0, TotalTerminadosOctubre = 0;
                int TotalColaNoviembre = 0, TotalAtencionNoviembre = 0, TotalTerminadosNoviembre = 0;
                int TotalColaDiciembre = 0, TotalAtencionDiciembre = 0, TotalTerminadosDiciembre = 0;



                TotalColaEnero = LaListaDeTiquetesEnColaEnero.Count; TotalAtencionEnero = LaListaDeTiquetesEnAtencionEnero.Count; TotalTerminadosEnero = LaListaDeTiquetesTerminadosEnero.Count;
                TotalColaFebrero = LaListaDeTiquetesEnColaFebrero.Count; TotalAtencionFebrero = LaListaDeTiquetesEnAtencionFebrero.Count; TotalTerminadosFebrero = LaListaDeTiquetesTerminadosFebrero.Count;
                TotalColaMarzo = LaListaDeTiquetesEnColaMarzo.Count; TotalAtencionMarzo = LaListaDeTiquetesEnAtencionMarzo.Count; TotalTerminadosMarzo = LaListaDeTiquetesTerminadosMarzo.Count;
                TotalColaAbril = LaListaDeTiquetesEnColaAbril.Count; TotalAtencionAbril = LaListaDeTiquetesEnAtencionAbril.Count; TotalTerminadosAbril = LaListaDeTiquetesTerminadosAbril.Count;
                TotalColaMayo = LaListaDeTiquetesEnColaMayo.Count; TotalAtencionMayo = LaListaDeTiquetesEnAtencionMayo.Count; TotalTerminadosMayo = LaListaDeTiquetesTerminadosMayo.Count;
                TotalColaJunio = LaListaDeTiquetesEnColaJunio.Count; TotalAtencionJunio = LaListaDeTiquetesEnAtencionJunio.Count; TotalTerminadosJunio = LaListaDeTiquetesTerminadosJunio.Count;
                TotalColaJulio = LaListaDeTiquetesEnColaJulio.Count; TotalAtencionJulio = LaListaDeTiquetesEnAtencionJulio.Count; TotalTerminadosJulio = LaListaDeTiquetesTerminadosAgosto.Count;
                TotalColaAgosto = LaListaDeTiquetesEnColaAgosto.Count; TotalAtencionAgosto = LaListaDeTiquetesEnAtencionAgosto.Count; TotalTerminadosAgosto = LaListaDeTiquetesTerminadosAgosto.Count;
                TotalColaSeptiembre = LaListaDeTiquetesEnAtencionSeptiembre.Count; TotalAtencionSeptiembre = LaListaDeTiquetesEnAtencionSeptiembre.Count; TotalTerminadosSeptiembre = LaListaDeTiquetesTerminadosSeptiembre.Count;
                TotalColaOctubre = LaListaDeTiquetesEnAtencionOctubre.Count; TotalAtencionOctubre = LaListaDeTiquetesEnAtencionOctubre.Count; TotalTerminadosOctubre = LaListaDeTiquetesTerminadosOctubre.Count;
                TotalColaNoviembre = LaListaDeTiquetesEnColaNoviembre.Count; TotalAtencionNoviembre = LaListaDeTiquetesEnAtencionNoviembre.Count; TotalTerminadosNoviembre = LaListaDeTiquetesTerminadosNoviembre.Count;
                TotalColaDiciembre = LaListaDeTiquetesEnColaDiciembre.Count; TotalAtencionDiciembre = LaListaDeTiquetesEnAtencionDiciembre.Count; TotalTerminadosDiciembre = LaListaDeTiquetesTerminadosDiciembre.Count;

                Double PorcentajeEnCola = 0, PorcentajeEnAtencion = 0, PorcentajeTerminado = 0;


                TotalTiquetesEnCola = LaListaDeTiquetesEnCola.Count();
                TotalTiquetesEnAtencion = LaListaDeTiquetesEnAtencion.Count();
                TotalTiquetesTerminados = LaListaDeTiquetesTerminados.Count();
                SumaTotalDeTiquetes = TotalTiquetesEnCola + TotalTiquetesEnAtencion + TotalTiquetesTerminados;

                PorcentajeEnCola = ((Double)TotalTiquetesEnCola / (Double)SumaTotalDeTiquetes) * 100;
                PorcentajeEnAtencion = ((Double)TotalTiquetesEnAtencion / (Double)SumaTotalDeTiquetes) * 100;
                PorcentajeTerminado = ((Double)TotalTiquetesTerminados / (Double)SumaTotalDeTiquetes) * 100;

                ///////////////////////////////////////////////////////////////////////
                ///
                if (PorcentajeEnCola.ToString().Equals("NaN"))
                {
                    PorcentajeEnCola = 0;
                }
                if (PorcentajeEnAtencion.ToString().Equals("NaN"))
                {
                    PorcentajeEnAtencion = 0;
                }
                if (PorcentajeTerminado.ToString().Equals("NaN"))
                {
                    PorcentajeTerminado = 0;
                }
                ViewBag.TiquetesTerminados = TotalTiquetesTerminados;
                ViewBag.TiquetesEnAtencion = TotalTiquetesEnAtencion;
                ViewBag.TiquetesEnCola = TotalTiquetesEnCola;

                ViewBag.PorcentajeEnCola = Decimal.Round(Decimal.Parse(PorcentajeEnCola.ToString()));
                ViewBag.PorcentajeEnAtencion = Decimal.Round(Decimal.Parse(PorcentajeEnAtencion.ToString()));
                ViewBag.PorcentajeTerminado = Decimal.Round(Decimal.Parse(PorcentajeTerminado.ToString()));

                ViewBag.ColaEnero = TotalColaEnero;
                ViewBag.AtencionEnero = TotalAtencionEnero;
                ViewBag.TerminadosEnero = TotalTerminadosEnero;

                ViewBag.ColaFebrero = TotalColaFebrero;
                ViewBag.AtencionFebrero = TotalAtencionFebrero;
                ViewBag.TerminadosFebrero = TotalTerminadosFebrero;

                ViewBag.ColaMarzo = TotalColaMarzo;
                ViewBag.AtencionMarzo = TotalAtencionMarzo;
                ViewBag.TerminadosMarzo = TotalTerminadosMarzo;

                ViewBag.ColaAbril = TotalColaAbril;
                ViewBag.AtencionAbril = TotalAtencionAbril;
                ViewBag.TerminadosAbril = TotalTerminadosAbril;

                ViewBag.ColaMayo = TotalColaMayo;
                ViewBag.AtencionMayo = TotalAtencionMayo;
                ViewBag.TerminadosMayo = TotalTerminadosMayo;

                ViewBag.ColaJunio = TotalColaJunio;
                ViewBag.AtencionJunio = TotalAtencionJunio;
                ViewBag.TerminadosJunio = TotalTerminadosJunio;

                ViewBag.ColaJulio = TotalColaJulio;
                ViewBag.AtencionJulio = TotalAtencionJulio;
                ViewBag.TerminadosJulio = TotalTerminadosJulio;

                ViewBag.ColaAgosto = TotalColaAgosto;
                ViewBag.AtencionAgosto = TotalAtencionAgosto;
                ViewBag.TerminadosAgosto = TotalTerminadosAgosto;

                ViewBag.ColaSeptiembre = TotalColaSeptiembre;
                ViewBag.AtencionSeptiembre = TotalAtencionSeptiembre;
                ViewBag.TerminadosSeptiembre = TotalTerminadosSeptiembre;

                ViewBag.ColaOctubre = TotalColaOctubre;
                ViewBag.AtencionOctubre = TotalAtencionOctubre;
                ViewBag.TerminadosOctubre = TotalTerminadosOctubre;

                ViewBag.ColaNoviembre = TotalColaNoviembre;
                ViewBag.AtencionNoviembre = TotalAtencionNoviembre;
                ViewBag.TerminadosNoviembre = TotalTerminadosNoviembre;

                ViewBag.ColaDiciembre = TotalColaDiciembre;
                ViewBag.AtencionDiciembre = TotalAtencionDiciembre;
                ViewBag.TerminadosDiciembre = TotalTerminadosDiciembre;
                //////////////////////////////////////////////////////////////////////////////////////////////


                ViewBag.MesYAño = MesYAño.ToUpper();
                ViewBag.TotalDeTiquetesAlMes = SumaTotalDeTiquetes;





                return View();
            }
            else if (AutorizacionTecnicoEnGuardia == true)
            {
                return RedirectToAction("VerTodosLosTiquetesEnAtencion", "Tiquetes", Usuario);
            }
            else
            {
                return RedirectToAction("NoAutenticado", "Main");
            }

        }
        [WebMethod]
        public JsonResult ConsultarDashboarPorCola(int IdCola)
        {
            try
            {
                Models.ModeloJSonDashboard ElDashBoard = new Models.ModeloJSonDashboard();
                ////////////////////////////////////////////////
                LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
                var miListaDeDepartamentos = ElCoordinadorDeColas.ObtenerColas();
                SelectList miListaDeDepartamentosView = new SelectList(miListaDeDepartamentos, "Id", "Nombre");
                ViewBag.miListaDeDepartamentosView = miListaDeDepartamentosView;
                //////////////////////////////////////////
                LogicaDeNegocios.CoordinadorDeTiquetes ElCoordinador = new LogicaDeNegocios.CoordinadorDeTiquetes();
                LogicaDeNegocios.FuncionesGenerales LaFuncion = new LogicaDeNegocios.FuncionesGenerales();

                DateTime FechaDelMes = LaFuncion.ObtenerFechaDelServidor();
                String MesYAño = String.Format("{0:y}", FechaDelMes);
                int Año = DateTime.Now.Year;
                DateTime Enero = DateTime.Parse("01/01/" + Año);
                DateTime Febrero = DateTime.Parse("01/02/" + Año);
                DateTime Marzo = DateTime.Parse("01/03/" + Año);
                DateTime Abril = DateTime.Parse("01/04/" + Año);
                DateTime Mayo = DateTime.Parse("01/05/" + Año);
                DateTime Junio = DateTime.Parse("01/06/" + Año);
                DateTime Julio = DateTime.Parse("01/07/" + Año);
                DateTime Agosto = DateTime.Parse("01/08/" + Año);
                DateTime Septiembre = DateTime.Parse("01/09/" + Año);
                DateTime Octubre = DateTime.Parse("01/10/" + Año);
                DateTime Noviembre = DateTime.Parse("01/11/" + Año);
                DateTime Diciembre = DateTime.Parse("01/12/" + Año);

                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnCola = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesPorCola(FechaDelMes, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencion = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesPorCola(FechaDelMes, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminados = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesPorCola(FechaDelMes, IdCola);
                ////////////////////////////////////////////////////////// ENERO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaEnero = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesPorCola(Enero, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionEnero = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesPorCola(Enero, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosEnero = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesPorCola(Enero, IdCola);
                ////////////////////////////////////////////////////////// FEBRERO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaFebrero = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesPorCola(Febrero, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionFebrero = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesPorCola(Febrero, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosFebrero = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesPorCola(Febrero, IdCola);
                ////////////////////////////////////////////////////////// MARZO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaMarzo = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesPorCola(Marzo, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionMarzo = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesPorCola(Marzo, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosMarzo = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesPorCola(Marzo, IdCola);
                ////////////////////////////////////////////////////////// ABRIL
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaAbril = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesPorCola(Abril, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionAbril = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesPorCola(Abril, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosAbril = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesPorCola(Abril, IdCola);
                ////////////////////////////////////////////////////////// MAYO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaMayo = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesPorCola(Mayo, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionMayo = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesPorCola(Mayo, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosMayo = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesPorCola(Mayo, IdCola);
                ////////////////////////////////////////////////////////// JUNIO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaJunio = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesPorCola(Junio, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionJunio = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesPorCola(Junio, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosJunio = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesPorCola(Junio, IdCola);
                ////////////////////////////////////////////////////////// JULIO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaJulio = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesPorCola(Julio, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionJulio = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesPorCola(Julio, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosJulio = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesPorCola(Julio, IdCola);
                ////////////////////////////////////////////////////////// AGOSTO
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaAgosto = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesPorCola(Agosto, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionAgosto = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesPorCola(Agosto, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosAgosto = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesPorCola(Agosto, IdCola);
                ////////////////////////////////////////////////////////// SEPTIEMBRE
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaSeptiembre = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesPorCola(Septiembre, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionSeptiembre = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesPorCola(Septiembre, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosSeptiembre = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesPorCola(Septiembre, IdCola);
                ////////////////////////////////////////////////////////// OCTUBRE
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaOctubre = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesPorCola(Octubre, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionOctubre = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesPorCola(Octubre, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosOctubre = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesPorCola(Octubre, IdCola);
                ////////////////////////////////////////////////////////// NOVIEMBRE
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaNoviembre = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesPorCola(Noviembre, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionNoviembre = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesPorCola(Noviembre, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosNoviembre = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesPorCola(Noviembre, IdCola);
                ////////////////////////////////////////////////////////// DICIEMBRE
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnColaDiciembre = ElCoordinador.ObtenerTodosLosTiquetesEnColaAlMesPorCola(Diciembre, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesEnAtencionDiciembre = ElCoordinador.ObtenerTodosLosTiquetesEnAtencionAlMesPorCola(Diciembre, IdCola);
                List<ProyectoMesaDeServicioV2.Models.Tiquete> LaListaDeTiquetesTerminadosDiciembre = ElCoordinador.ObtenerTodosLosTiquetesTerminadosAlMesPorCola(Diciembre, IdCola);
                ////////////////////////////////////////////////////////// 



                int SumaTotalDeTiquetes = 0, TotalTiquetesEnCola = 0, TotalTiquetesEnAtencion = 0, TotalTiquetesTerminados = 0;
                int TotalColaEnero = 0, TotalAtencionEnero = 0, TotalTerminadosEnero = 0;
                int TotalColaFebrero = 0, TotalAtencionFebrero = 0, TotalTerminadosFebrero = 0;
                int TotalColaMarzo = 0, TotalAtencionMarzo = 0, TotalTerminadosMarzo = 0;
                int TotalColaAbril = 0, TotalAtencionAbril = 0, TotalTerminadosAbril = 0;
                int TotalColaMayo = 0, TotalAtencionMayo = 0, TotalTerminadosMayo = 0;
                int TotalColaJunio = 0, TotalAtencionJunio = 0, TotalTerminadosJunio = 0;
                int TotalColaJulio = 0, TotalAtencionJulio = 0, TotalTerminadosJulio = 0;
                int TotalColaAgosto = 0, TotalAtencionAgosto = 0, TotalTerminadosAgosto = 0;
                int TotalColaSeptiembre = 0, TotalAtencionSeptiembre = 0, TotalTerminadosSeptiembre = 0;
                int TotalColaOctubre = 0, TotalAtencionOctubre = 0, TotalTerminadosOctubre = 0;
                int TotalColaNoviembre = 0, TotalAtencionNoviembre = 0, TotalTerminadosNoviembre = 0;
                int TotalColaDiciembre = 0, TotalAtencionDiciembre = 0, TotalTerminadosDiciembre = 0;



                TotalColaEnero = LaListaDeTiquetesEnColaEnero.Count; TotalAtencionEnero = LaListaDeTiquetesEnAtencionEnero.Count; TotalTerminadosEnero = LaListaDeTiquetesTerminadosEnero.Count;
                TotalColaFebrero = LaListaDeTiquetesEnColaFebrero.Count; TotalAtencionFebrero = LaListaDeTiquetesEnAtencionFebrero.Count; TotalTerminadosFebrero = LaListaDeTiquetesTerminadosFebrero.Count;
                TotalColaMarzo = LaListaDeTiquetesEnColaMarzo.Count; TotalAtencionMarzo = LaListaDeTiquetesEnAtencionMarzo.Count; TotalTerminadosMarzo = LaListaDeTiquetesTerminadosMarzo.Count;
                TotalColaAbril = LaListaDeTiquetesEnColaAbril.Count;
                TotalAtencionAbril = LaListaDeTiquetesEnAtencionAbril.Count;
                TotalTerminadosAbril = LaListaDeTiquetesTerminadosAbril.Count;
                TotalColaMayo = LaListaDeTiquetesEnColaMayo.Count; TotalAtencionMayo = LaListaDeTiquetesEnAtencionMayo.Count; TotalTerminadosMayo = LaListaDeTiquetesTerminadosMayo.Count;
                TotalColaJunio = LaListaDeTiquetesEnColaJunio.Count; TotalAtencionJunio = LaListaDeTiquetesEnAtencionJunio.Count; TotalTerminadosJunio = LaListaDeTiquetesTerminadosJunio.Count;
                TotalColaJulio = LaListaDeTiquetesEnColaJulio.Count; TotalAtencionJulio = LaListaDeTiquetesEnAtencionJulio.Count; TotalTerminadosJulio = LaListaDeTiquetesTerminadosAgosto.Count;
                TotalColaAgosto = LaListaDeTiquetesEnColaAgosto.Count; TotalAtencionAgosto = LaListaDeTiquetesEnAtencionAgosto.Count; TotalTerminadosAgosto = LaListaDeTiquetesTerminadosAgosto.Count;
                TotalColaSeptiembre = LaListaDeTiquetesEnAtencionSeptiembre.Count; TotalAtencionSeptiembre = LaListaDeTiquetesEnAtencionSeptiembre.Count; TotalTerminadosSeptiembre = LaListaDeTiquetesTerminadosSeptiembre.Count;
                TotalColaOctubre = LaListaDeTiquetesEnAtencionOctubre.Count; TotalAtencionOctubre = LaListaDeTiquetesEnAtencionOctubre.Count; TotalTerminadosOctubre = LaListaDeTiquetesTerminadosOctubre.Count;
                TotalColaNoviembre = LaListaDeTiquetesEnColaNoviembre.Count; TotalAtencionNoviembre = LaListaDeTiquetesEnAtencionNoviembre.Count; TotalTerminadosNoviembre = LaListaDeTiquetesTerminadosNoviembre.Count;
                TotalColaDiciembre = LaListaDeTiquetesEnColaDiciembre.Count; TotalAtencionDiciembre = LaListaDeTiquetesEnAtencionDiciembre.Count; TotalTerminadosDiciembre = LaListaDeTiquetesTerminadosDiciembre.Count;

                Double PorcentajeEnCola, PorcentajeEnAtencion, PorcentajeTerminado;


                TotalTiquetesEnCola = LaListaDeTiquetesEnCola.Count();
                TotalTiquetesEnAtencion = LaListaDeTiquetesEnAtencion.Count();
                TotalTiquetesTerminados = LaListaDeTiquetesTerminados.Count();
                SumaTotalDeTiquetes = TotalTiquetesEnCola + TotalTiquetesEnAtencion + TotalTiquetesTerminados;

                PorcentajeEnCola = ((Double)TotalTiquetesEnCola / (Double)SumaTotalDeTiquetes) * 100;
                PorcentajeEnAtencion = ((Double)TotalTiquetesEnAtencion / (Double)SumaTotalDeTiquetes) * 100;
                PorcentajeTerminado = ((Double)TotalTiquetesTerminados / (Double)SumaTotalDeTiquetes) * 100;

                if (PorcentajeEnCola.ToString().Equals("NaN"))
                {
                    PorcentajeEnCola = 0;
                }
                if (PorcentajeEnAtencion.ToString().Equals("NaN"))
                {
                    PorcentajeEnAtencion = 0;
                }
                if (PorcentajeTerminado.ToString().Equals("NaN"))
                {
                    PorcentajeTerminado = 0;
                }
                ///////////////////////////////////////////////////////////////////////



                ViewBag.MesYAño = MesYAño.ToUpper();
                ElDashBoard.TotalDeTiquetesAlMes = SumaTotalDeTiquetes;
                ///////////////////////////////////////////////////////////////////////ENERO
                ElDashBoard.ColaEnero = TotalColaEnero;
                ElDashBoard.AtencionEnero = TotalAtencionEnero;
                ElDashBoard.TerminadosEnero = TotalTerminadosEnero;
                ///////////////////////////////////////////////////////////////////////FEBRERO
                ElDashBoard.ColaFebrero = TotalColaFebrero;
                ElDashBoard.AtencionFebrero = TotalAtencionFebrero;
                ElDashBoard.TerminadosFebrero = TotalTerminadosFebrero;
                ///////////////////////////////////////////////////////////////////////MARZO
                ///
                ElDashBoard.ColaMarzo = TotalColaMarzo;
                ElDashBoard.AtencionMarzo = TotalAtencionMarzo;
                ElDashBoard.TerminadosMarzo = TotalTerminadosMarzo;
                ///////////////////////////////////////////////////////////////////////ABRIL
                ///
                ElDashBoard.ColaAbril = TotalColaAbril;
                ElDashBoard.AtencionAbril = TotalAtencionAbril;
                ElDashBoard.TerminadosAbril = TotalTerminadosAbril;
                ///////////////////////////////////////////////////////////////////////MAYO
                ElDashBoard.ColaMayo = TotalColaMayo;
                ElDashBoard.AtencionMayo = TotalAtencionMayo;
                ElDashBoard.TerminadosMayo = TotalTerminadosMayo;
                ///////////////////////////////////////////////////////////////////////JUNIO
                ///
                ElDashBoard.ColaJunio = TotalColaJunio;
                ElDashBoard.AtencionJunio = TotalAtencionJunio;
                ElDashBoard.TerminadosMayo = TotalTerminadosMayo;
                ///////////////////////////////////////////////////////////////////////JULIO
                ///
                ElDashBoard.ColaJulio = TotalColaJulio;
                ElDashBoard.AtencionJulio = TotalAtencionJulio;
                ElDashBoard.TerminadosJulio = TotalTerminadosJulio;
                ///////////////////////////////////////////////////////////////////////AGOSTO
                ///
                ElDashBoard.ColaAgosto = TotalColaAgosto;
                ElDashBoard.AtencionAgosto = TotalAtencionAgosto;
                ElDashBoard.TerminadosAgosto = TotalTerminadosAgosto;
                ///////////////////////////////////////////////////////////////////////SEPTIEMBRE
                ///
                ElDashBoard.ColaSeptiembre = TotalColaSeptiembre;
                ElDashBoard.AtencionSeptiembre = TotalAtencionSeptiembre;
                ElDashBoard.TerminadosSeptiembre = TotalTerminadosSeptiembre;
                ///////////////////////////////////////////////////////////////////////OCTUBRE
                ///
                ElDashBoard.ColaOctubre = TotalColaOctubre;
                ElDashBoard.AtencionOctubre = TotalAtencionOctubre;
                ElDashBoard.TerminadosOctubre = TotalTerminadosOctubre;
                ///////////////////////////////////////////////////////////////////////NOVIEMBRE
                ///
                ElDashBoard.ColaNoviembre = TotalColaNoviembre;
                ElDashBoard.AtencionNoviembre = TotalAtencionNoviembre;
                ElDashBoard.TerminadosNoviembre = TotalTerminadosNoviembre;
                ///////////////////////////////////////////////////////////////////////DICIEMBRE
                ///
                ElDashBoard.ColaDiciembre = TotalColaDiciembre;
                ElDashBoard.AtencionDiciembre = TotalAtencionDiciembre;
                ElDashBoard.TerminadosDiciembre = TotalTerminadosDiciembre;

                ElDashBoard.TotalDeTiquetesTerminados = TotalTiquetesTerminados;
                ElDashBoard.TotalTiquetesEnAtencion = TotalTiquetesEnAtencion;
                ElDashBoard.TotalDeTiquetesEnCola = TotalTiquetesEnCola;

                ElDashBoard.PorcentajeEnCola = Decimal.Round(Decimal.Parse(PorcentajeEnCola.ToString()));
                ElDashBoard.PorcentajeEnAtencion = Decimal.Round(Decimal.Parse(PorcentajeEnAtencion.ToString()));
                ElDashBoard.PorcentajeTerminado = Decimal.Round(Decimal.Parse(PorcentajeTerminado.ToString()));

                return Json(ElDashBoard);

            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        [WebMethod]
        public JsonResult ConsultarCentroDeCostosDeUsuarioLogeado(String UsuarioLogeado)
        {
            try
            {
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeUsuarios ElCoordinadorDeUsuarios = new LogicaDeNegocios.CoordinadorDeUsuarios();
                ProyectoMesaDeServicioV2.Models.Usuarios ElUsuario = new ProyectoMesaDeServicioV2.Models.Usuarios();
                ElUsuario = ElCoordinadorDeUsuarios.ObtenerUsuario(UsuarioLogeado);
                return Json(ElUsuario, JsonRequestBehavior.AllowGet);

            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        [WebMethod]
        public JsonResult ObtenerTiemposDeRegistro(String FechaInicial, String FechaFinal)
        {
            try
            {
                //////////////////Formato de fecha
                /* String FechaInicialSinFormato = FechaInicial;
                 String Mes = FechaInicialSinFormato.Substring(0, 2) + "/";
                 String Dia = FechaInicialSinFormato.Substring(3, 3);
                 String DiaFormato = Dia.Replace("/", "");

                 FechaInicialSinFormato = FechaInicialSinFormato.Remove(0, 2).Insert(0, DiaFormato);
                 FechaInicialSinFormato = FechaInicialSinFormato.Remove(3, 3).Insert(3, Mes);
                 String FechaInicialFormatoFinal = FechaInicialSinFormato;
                 /////////////////////////////////////////////
                 ///
                 String FechaFinalSinFormato = FechaFinal;
                 String MesFinal = FechaFinalSinFormato.Substring(0, 2) + "/";
                 String DiaFinal = FechaFinalSinFormato.Substring(3, 3);
                 String DiaFormatoFinal = DiaFinal.Replace("/", "");

                 FechaFinalSinFormato = FechaFinalSinFormato.Remove(0, 2).Insert(0, DiaFormatoFinal);
                 FechaFinalSinFormato = FechaFinalSinFormato.Remove(3, 3).Insert(3, MesFinal);
                 String FechaFinalConFormato = FechaFinalSinFormato;
                 */
                ////////////////////////////////
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeEstadisticas ElCoordinadorDeEstadisticas = new LogicaDeNegocios.CoordinadorDeEstadisticas();
                List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.TiempoTranscurridoAlRegistrar> ElTiempo = new List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.TiempoTranscurridoAlRegistrar>();
                ElTiempo = ElCoordinadorDeEstadisticas.TiempoTranscurridoDeLlegadaDeCasoAlRegistro(FechaInicial, FechaFinal);

                List<Models.ModeloJsonTiemposRegistrados> LaListaAMostrar = new List<ModeloJsonTiemposRegistrados>();
                foreach (var item in ElTiempo)
                {
                    Models.ModeloJsonTiemposRegistrados ElTiempoAMostrar = new ModeloJsonTiemposRegistrados();
                    //////////////////////////////////////////Data set
                    ElTiempoAMostrar.label = item.FechaDeRegistro.ToString();
                    ElTiempoAMostrar.y = Double.Parse(item.Diferencia.Hours.ToString() + "." + item.Diferencia.Minutes.ToString(), System.Globalization.CultureInfo.InvariantCulture);
                    // ElTiempoAMostrar.DataSet.Add(ElDataSet);
                    ////////////////////////////////////////////
                    ElTiempoAMostrar.FechaDeLlegada = item.FechaDeLlegada.ToString("dd/MM/yyyy hh:mm:ss tt");
                    ElTiempoAMostrar.FechaDeRegistro = item.FechaDeRegistro.ToString("dd/MM/yyyy hh:mm:ss tt");
                    ElTiempoAMostrar.Horario = item.Horario;
                    ElTiempoAMostrar.Diferencia = item.Diferencia.Hours.ToString() + ":" + item.Diferencia.Minutes.ToString() + " Horas";
                    ElTiempoAMostrar.NombreDelCliente = item.NombreDelCliente;
                    ElTiempoAMostrar.NumeroTiquete = item.NumeroTiquete;
                    LaListaAMostrar.Add(ElTiempoAMostrar);
                }



                return Json(LaListaAMostrar, JsonRequestBehavior.AllowGet);

            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        [WebMethod]
        public JsonResult ObtenerCantidadDeTiquetesPorClientes(String FechaInicial, String FechaFinal)
        {
            try
            {
                //////////////////Formato de fecha
                /* String FechaInicialSinFormato = FechaInicial;
                 String Mes = FechaInicialSinFormato.Substring(0, 2) + "/";
                 String Dia = FechaInicialSinFormato.Substring(3, 3);
                 String DiaFormato = Dia.Replace("/", "");

                 FechaInicialSinFormato = FechaInicialSinFormato.Remove(0, 2).Insert(0, DiaFormato);
                 FechaInicialSinFormato = FechaInicialSinFormato.Remove(3, 3).Insert(3, Mes);
                 String FechaInicialFormatoFinal = FechaInicialSinFormato;
                 /////////////////////////////////////////////
                 ///
                 String FechaFinalSinFormato = FechaFinal;
                 String MesFinal = FechaFinalSinFormato.Substring(0, 2) + "/";
                 String DiaFinal = FechaFinalSinFormato.Substring(3, 3);
                 String DiaFormatoFinal = DiaFinal.Replace("/", "");

                 FechaFinalSinFormato = FechaFinalSinFormato.Remove(0, 2).Insert(0, DiaFormatoFinal);
                 FechaFinalSinFormato = FechaFinalSinFormato.Remove(3, 3).Insert(3, MesFinal);
                 String FechaFinalConFormato = FechaFinalSinFormato;
                 */
                ////////////////////////////////
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeEstadisticas ElCoordinadorDeEstadisticas = new LogicaDeNegocios.CoordinadorDeEstadisticas();
                List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrar = ElCoordinadorDeEstadisticas.CantidadDeTiquetesPorCliente(FechaInicial, FechaFinal);

                return Json(LaListaAMostrar, JsonRequestBehavior.AllowGet);

            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        [WebMethod]
        public JsonResult ObtenerCantidadDeTiquetesPorPeticion(String FechaInicial, String FechaFinal)
        {
            try
            {
                //////////////////Formato de fecha
                /* String FechaInicialSinFormato = FechaInicial;
                 String Mes = FechaInicialSinFormato.Substring(0, 2) + "/";
                 String Dia = FechaInicialSinFormato.Substring(3, 3);
                 String DiaFormato = Dia.Replace("/", "");

                 FechaInicialSinFormato = FechaInicialSinFormato.Remove(0, 2).Insert(0, DiaFormato);
                 FechaInicialSinFormato = FechaInicialSinFormato.Remove(3, 3).Insert(3, Mes);
                 String FechaInicialFormatoFinal = FechaInicialSinFormato;
                 /////////////////////////////////////////////
                 ///
                 String FechaFinalSinFormato = FechaFinal;
                 String MesFinal = FechaFinalSinFormato.Substring(0, 2) + "/";
                 String DiaFinal = FechaFinalSinFormato.Substring(3, 3);
                 String DiaFormatoFinal = DiaFinal.Replace("/", "");

                 FechaFinalSinFormato = FechaFinalSinFormato.Remove(0, 2).Insert(0, DiaFormatoFinal);
                 FechaFinalSinFormato = FechaFinalSinFormato.Remove(3, 3).Insert(3, MesFinal);
                 String FechaFinalConFormato = FechaFinalSinFormato;
                 */
                ////////////////////////////////
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeEstadisticas ElCoordinadorDeEstadisticas = new LogicaDeNegocios.CoordinadorDeEstadisticas();
                List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrar = ElCoordinadorDeEstadisticas.CantidadDeTiquetesPorPeticion(FechaInicial, FechaFinal);

                return Json(LaListaAMostrar, JsonRequestBehavior.AllowGet);

            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        [WebMethod]
        public JsonResult ObtenerCantidadDeTiquetesPorServicio(String FechaInicial, String FechaFinal)
        {
            try
            {
                //////////////////Formato de fecha
                /* String FechaInicialSinFormato = FechaInicial;
                 String Mes = FechaInicialSinFormato.Substring(0, 2) + "/";
                 String Dia = FechaInicialSinFormato.Substring(3, 3);
                 String DiaFormato = Dia.Replace("/", "");

                 FechaInicialSinFormato = FechaInicialSinFormato.Remove(0, 2).Insert(0, DiaFormato);
                 FechaInicialSinFormato = FechaInicialSinFormato.Remove(3, 3).Insert(3, Mes);
                 String FechaInicialFormatoFinal = FechaInicialSinFormato;
                 /////////////////////////////////////////////
                 ///
                 String FechaFinalSinFormato = FechaFinal;
                 String MesFinal = FechaFinalSinFormato.Substring(0, 2) + "/";
                 String DiaFinal = FechaFinalSinFormato.Substring(3, 3);
                 String DiaFormatoFinal = DiaFinal.Replace("/", "");

                 FechaFinalSinFormato = FechaFinalSinFormato.Remove(0, 2).Insert(0, DiaFormatoFinal);
                 FechaFinalSinFormato = FechaFinalSinFormato.Remove(3, 3).Insert(3, MesFinal);
                 String FechaFinalConFormato = FechaFinalSinFormato;
                 */
                ////////////////////////////////
                ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeEstadisticas ElCoordinadorDeEstadisticas = new LogicaDeNegocios.CoordinadorDeEstadisticas();
                List<ProyectoMesaDeServicioV2.Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaAMostrar = ElCoordinadorDeEstadisticas.CantidadDeTiquetesPorServicio(FechaInicial, FechaFinal);

                return Json(LaListaAMostrar, JsonRequestBehavior.AllowGet);

            }
            catch (Exception error)
            {
                return Json("Ha ocurrido un error. El Error es: " + error);
            }
        }
        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        [AllowAnonymous]
        public ActionResult NoAutenticado()
        {
            return View();
        }
        [HttpPost]
        public JsonResult ConsultarLugares()
        {
            //CARGAR LOS LUGARES

            LogicaDeNegocios.CoordinadorDeEquipos ElCoordinador = new LogicaDeNegocios.CoordinadorDeEquipos();
            List<ProyectoMesaDeServicioV2.Models.Equipo> LaListaDeLugares = ElCoordinador.BuscarLugar();

            List<Models.ModeloEquipo> miListaMostrar = new List<Models.ModeloEquipo>();

            Models.ModeloEquipo SeleccioneElLugar = new Models.ModeloEquipo();
            SeleccioneElLugar.EDIFICIO = "Seleccione Lugar";
            miListaMostrar.Add(SeleccioneElLugar);
            foreach (var item in LaListaDeLugares)
            {
                Models.ModeloEquipo ElLugar = new Models.ModeloEquipo();
                ElLugar.EDIFICIO = item.EDIFICIO;

                miListaMostrar.Add(ElLugar);
            }




            return Json(miListaMostrar, JsonRequestBehavior.AllowGet);
        }
    }
}