using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeEstadisticas
    {

        public List<Models.Models_Estadisticas.TiempoTranscurridoAlRegistrar> TiempoTranscurridoDeLlegadaDeCasoAlRegistro(String FechaInicio, String FechaFinal)
        {
            try
            {
                AccesoADatos.GestorDeEstadisticas ElGestor = new AccesoADatos.GestorDeEstadisticas();
                List<Models.Tiquete> LaListaDeTiempoTranscurrido = ElGestor.ObtenerListaDeTiempoTranscurridoAlRegistro(FechaInicio, FechaFinal);
                List<Models.Models_Estadisticas.TiempoTranscurridoAlRegistrar> LaListaConDiferencias = ObtenerDiferencia(LaListaDeTiempoTranscurrido);
                return LaListaConDiferencias;
            }
            catch (Exception e) {
                return null;
            }
        }

        public List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> CantidadDeTiquetesPorCliente(String FechaInicio, String FechaFinal) {
            try
            {
                AccesoADatos.GestorDeEstadisticas ElGestor = new AccesoADatos.GestorDeEstadisticas();
                List<Models.Tiquete> LaListaDeTiquetes = ElGestor.ObtenerTiquetesPorCliente(FechaInicio, FechaFinal);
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

        public List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> CantidadDeTiquetesPorPeticion(String FechaInicio, String FechaFinal)
        {
            try
            {
                AccesoADatos.GestorDeEstadisticas ElGestor = new AccesoADatos.GestorDeEstadisticas();
                List<Models.Tiquete> LaListaDeTiquetes = ElGestor.ObtenerTiquetesPorTipoDePeticion(FechaInicio, FechaFinal);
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

        //public List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> CantidadDeTiquetesPorAsesor(DateTime FechaInicio, DateTime FechaFinal)
        //{
        //    try
        //    {
        //        AccesoADatos.GestorDeEstadisticas ElGestor = new AccesoADatos.GestorDeEstadisticas();
        //        List<Models.Tiquete> LaListaDeTiquetes = ElGestor.ObtenerTiquetesPorTipoAsesor(FechaInicio, FechaFinal);
        //        List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaDeClientes = new List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente>();
        //        foreach (var item in LaListaDeTiquetes)
        //        {
        //            Models.Models_Estadisticas.CantidadDeTiquetesPorCliente ElCliente = new Models.Models_Estadisticas.CantidadDeTiquetesPorCliente();
        //            ElCliente.label = item.NombreDeEmpresa;
        //            ElCliente.y = item.Id;
        //            LaListaDeClientes.Add(ElCliente);
        //        }

        //        return LaListaDeClientes;
        //    }
        //    catch (Exception e)
        //    {
        //        return null;
        //    }
        //}

        //public List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> CantidadDeTiquetesPorDuracion(String FechaInicio, String FechaFinal)
        //{
        //    try
        //    {
        //        AccesoADatos.GestorDeEstadisticas ElGestor = new AccesoADatos.GestorDeEstadisticas();
        //        List<Models.Tiquete> LaListaDeTiquetes = ElGestor.ObtenerTiquetesPorDuracion(FechaInicio, FechaFinal);
        //        List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaDeClientes = new List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente>();
        //        foreach (var item in LaListaDeTiquetes)
        //        {
        //            Models.Models_Estadisticas.CantidadDeTiquetesPorCliente ElCliente = new Models.Models_Estadisticas.CantidadDeTiquetesPorCliente();
        //            ElCliente.label = item.NombreDeEmpresa;
        //            ElCliente.y = item.Id;
        //            LaListaDeClientes.Add(ElCliente);
        //        }

        //        return LaListaDeClientes;
        //    }
        //    catch (Exception e)
        //    {
        //        return null;
        //    }
        //}
        //public List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> CantidadDeTiquetesPorDivision(String FechaInicio, String FechaFinal)
        //{
        //    try
        //    {
        //        AccesoADatos.GestorDeEstadisticas ElGestor = new AccesoADatos.GestorDeEstadisticas();
        //        List<Models.Tiquete> LaListaDeTiquetes = ElGestor.ObtenerTiquetesPorDivision(FechaInicio, FechaFinal);
        //        List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaDeClientes = new List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente>();
        //        foreach (var item in LaListaDeTiquetes)
        //        {
        //            Models.Models_Estadisticas.CantidadDeTiquetesPorCliente ElCliente = new Models.Models_Estadisticas.CantidadDeTiquetesPorCliente();
        //            ElCliente.label = item.NombreDeEmpresa;
        //            ElCliente.y = item.Id;
        //            LaListaDeClientes.Add(ElCliente);
        //        }

        //        return LaListaDeClientes;
        //    }
        //    catch (Exception e)
        //    {
        //        return null;
        //    }
        //}
        //public List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> CantidadDeTiquetesAbiertosyCerrados(String FechaInicio, String FechaFinal)
        //{
        //    try
        //    {
        //        AccesoADatos.GestorDeEstadisticas ElGestor = new AccesoADatos.GestorDeEstadisticas();
        //        List<Models.Tiquete> LaListaDeTiquetes = ElGestor.ObtenerTiquetesAbiertosyCerrados(FechaInicio, FechaFinal);
        //        List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> LaListaDeClientes = new List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente>();
        //        foreach (var item in LaListaDeTiquetes)
        //        {
        //            Models.Models_Estadisticas.CantidadDeTiquetesPorCliente ElCliente = new Models.Models_Estadisticas.CantidadDeTiquetesPorCliente();
        //            ElCliente.label = item.NombreDeEmpresa;
        //            ElCliente.y = item.Id;
        //            LaListaDeClientes.Add(ElCliente);
        //        }

        //        return LaListaDeClientes;
        //    }
        //    catch (Exception e)
        //    {
        //        return null;
        //    }
        //}


        public List<Models.Models_Estadisticas.CantidadDeTiquetesPorCliente> CantidadDeTiquetesPorServicio(String FechaInicio, String FechaFinal)
        {
            try
            {
                AccesoADatos.GestorDeEstadisticas ElGestor = new AccesoADatos.GestorDeEstadisticas();
                List<Models.Tiquete> LaListaDeTiquetes = ElGestor.ObtenerTiquetesPorTipoDeServicio(FechaInicio, FechaFinal);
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

        private List<Models.Models_Estadisticas.TiempoTranscurridoAlRegistrar> ObtenerDiferencia(List<Models.Tiquete> LaLista)
        {
            List<Models.Models_Estadisticas.TiempoTranscurridoAlRegistrar> LaListaConDiferencias = new List<Models.Models_Estadisticas.TiempoTranscurridoAlRegistrar>();

            try
            {
                String PrimerDiaLaboral = "Monday";
                String UltimoDiaLaboral = "Friday";
                DateTime HoraDeSalida = DateTime.Parse("2001-01-01 20:00:00");
                DateTime HoraDeEntrada = DateTime.Parse("2001-01-01 06:00:00");

                

                foreach (var item in LaLista)
                {
                    Models.Models_Estadisticas.TiempoTranscurridoAlRegistrar LaEstadistica = new Models.Models_Estadisticas.TiempoTranscurridoAlRegistrar();
                    LaEstadistica.NumeroTiquete = item.Id;
                    LaEstadistica.NombreDelCliente = item.NombreDeEmpresa;
                    LaEstadistica.FechaDeRegistro = item.FechaRegistro;
                    LaEstadistica.FechaDeLlegada = item.FechaDeLlegadaAMesa;
                    ////////////////////////////////Calculo para promedio de horas
                    TimeSpan DiasTranscurridosZ = item.FechaRegistro.Date - item.FechaDeLlegadaAMesa.Date;

                    /////// Validacion para el fin de semana o dia no laboral
                    if (((item.FechaDeLlegadaAMesa.DayOfWeek.ToString() == PrimerDiaLaboral && item.FechaDeLlegadaAMesa.TimeOfDay < HoraDeEntrada.TimeOfDay)
                        || (item.FechaDeLlegadaAMesa.DayOfWeek.ToString() == UltimoDiaLaboral && item.FechaDeLlegadaAMesa.TimeOfDay > HoraDeSalida.TimeOfDay))
                        || (EsDiaLaboral(item.FechaDeLlegadaAMesa) == false))

                    {
                        if (item.FechaDeLlegadaAMesa.DayOfWeek.ToString() == "Saturday")
                        {
                            DateTime ProximaFechaValida = item.FechaDeLlegadaAMesa.AddDays(2);
                            String ProximaFechaValidaConHorasValidas = ProximaFechaValida.Date.ToString("dd/MM/yyyy") + " " + HoraDeEntrada.TimeOfDay;
                            HoraDeEntrada = DateTime.Parse(ProximaFechaValidaConHorasValidas);
                            DiasTranscurridosZ = item.FechaRegistro - HoraDeEntrada;
                            LaEstadistica.Diferencia = ObtenerTiempoTranscurridoAlRegistroDelTiquete(HoraDeEntrada, item.FechaRegistro, HoraDeEntrada.TimeOfDay, HoraDeSalida.TimeOfDay, DiasTranscurridosZ);
                            LaEstadistica.Horario = "FIN DE SEMANA";
                        }
                        else if (item.FechaDeLlegadaAMesa.DayOfWeek.ToString() == "Sunday")
                        {
                            DateTime ProximaFechaValida = item.FechaDeLlegadaAMesa.AddDays(1);
                            String ProximaFechaValidaConHorasValidas = ProximaFechaValida.Date.ToString("dd/MM/yyyy") + " " + HoraDeEntrada.TimeOfDay;
                            HoraDeEntrada = DateTime.Parse(ProximaFechaValidaConHorasValidas);
                            DiasTranscurridosZ = item.FechaRegistro - HoraDeEntrada;
                            LaEstadistica.Diferencia = ObtenerTiempoTranscurridoAlRegistroDelTiquete(HoraDeEntrada, item.FechaRegistro, HoraDeEntrada.TimeOfDay, HoraDeSalida.TimeOfDay, DiasTranscurridosZ);
                            LaEstadistica.Horario = "FIN DE SEMANA";
                        }
                        else {
                            DateTime ProximaFechaValida = item.FechaDeLlegadaAMesa.AddDays(3);
                            String ProximaFechaValidaConHorasValidas = ProximaFechaValida.Date.ToString("dd/MM/yyyy") + " " + HoraDeEntrada.TimeOfDay;
                            HoraDeEntrada = DateTime.Parse(ProximaFechaValidaConHorasValidas);
                            DiasTranscurridosZ = item.FechaRegistro - HoraDeEntrada;
                            LaEstadistica.Diferencia = ObtenerTiempoTranscurridoAlRegistroDelTiquete(HoraDeEntrada, item.FechaRegistro, HoraDeEntrada.TimeOfDay, HoraDeSalida.TimeOfDay, DiasTranscurridosZ);
                            LaEstadistica.Horario = "FIN DE SEMANA";
                        }
                        }
                    //////////////////////////////Validacion para horario laboral, pero no en hora laboral 
                    else if ((item.FechaDeLlegadaAMesa.TimeOfDay > HoraDeSalida.TimeOfDay || item.FechaDeLlegadaAMesa.TimeOfDay < HoraDeEntrada.TimeOfDay)
                        && (EsDiaLaboral(item.FechaDeLlegadaAMesa) == true))
                    {

                        DateTime MediaNoche = DateTime.Parse("2001-01-01 00:00:00");
                        TimeSpan MediaNocheHora = MediaNoche.TimeOfDay;
                        if (item.FechaDeLlegadaAMesa.TimeOfDay>MediaNocheHora && item.FechaDeLlegadaAMesa.TimeOfDay<HoraDeEntrada.TimeOfDay) {

                            DateTime ProximaFechaValida = item.FechaDeLlegadaAMesa.AddDays(0);
                            String ProximaFechaValidaConHorasValidas = ProximaFechaValida.Date.ToString("dd/MM/yyyy") + " " + HoraDeEntrada.TimeOfDay;
                            HoraDeEntrada = DateTime.Parse(ProximaFechaValidaConHorasValidas);
                            DiasTranscurridosZ = item.FechaRegistro.AddDays(0) - HoraDeEntrada;
                        } else
                        {

                            DateTime ProximaFechaValida = item.FechaDeLlegadaAMesa.AddDays(1);
                            String ProximaFechaValidaConHorasValidas = ProximaFechaValida.Date.ToString("dd/MM/yyyy") + " " + HoraDeEntrada.TimeOfDay;
                            HoraDeEntrada = DateTime.Parse(ProximaFechaValidaConHorasValidas);
                            DiasTranscurridosZ = item.FechaRegistro - HoraDeEntrada;

                        }

                        LaEstadistica.Diferencia = ObtenerTiempoTranscurridoAlRegistroDelTiquete(HoraDeEntrada, item.FechaRegistro, HoraDeEntrada.TimeOfDay, HoraDeSalida.TimeOfDay, DiasTranscurridosZ);
                        LaEstadistica.Horario = "FUERA DE HORARIO LABORAL";

                    }
                    ///////////////////////////// validacion horario laboral
                    else if (((item.FechaDeLlegadaAMesa.TimeOfDay <= HoraDeSalida.TimeOfDay && item.FechaDeLlegadaAMesa.TimeOfDay >= HoraDeEntrada.TimeOfDay)
                        && (item.FechaRegistro.TimeOfDay < HoraDeSalida.TimeOfDay && item.FechaRegistro.TimeOfDay >= HoraDeEntrada.TimeOfDay))
                        && (EsDiaLaboral(item.FechaDeLlegadaAMesa) == true))
                    {
                        if (DiasTranscurridosZ.Days > 0)
                        {
                            if (item.FechaDeLlegadaAMesa.DayOfWeek.ToString() == "Friday")
                            {
                                DateTime ProximaFechaValida = item.FechaDeLlegadaAMesa.AddDays(2);
                                String ProximaFechaValidaConHorasValidas = ProximaFechaValida.Date.ToString("dd/MM/yyyy") + " " + ProximaFechaValida.TimeOfDay;
                                DateTime NuevaFecha = DateTime.Parse(ProximaFechaValidaConHorasValidas);
                                DateTime FechaPivote = ProximaFechaValida.Date;
                                DiasTranscurridosZ = item.FechaRegistro - FechaPivote;

                                LaEstadistica.Diferencia = ObtenerTiempoTranscurridoAlRegistroDelTiquete(NuevaFecha, item.FechaRegistro, HoraDeEntrada.TimeOfDay, HoraDeSalida.TimeOfDay, DiasTranscurridosZ);
                                LaEstadistica.Horario = "EN HORARIO LABORAL, REGISTRO TARDIO";
                            }
                            else {

                                LaEstadistica.Diferencia = ObtenerTiempoTranscurridoAlRegistroDelTiquete(item.FechaDeLlegadaAMesa, item.FechaRegistro, HoraDeEntrada.TimeOfDay, HoraDeSalida.TimeOfDay, DiasTranscurridosZ);
                                LaEstadistica.Horario = "EN HORARIO LABORAL, REGISTRO TARDIO";
                            }
                            }
                        else
                        {
                            LaEstadistica.Diferencia = ObtenerTiempoTranscurridoAlRegistroDelTiquete(item.FechaDeLlegadaAMesa, item.FechaRegistro, HoraDeEntrada.TimeOfDay, HoraDeSalida.TimeOfDay, DiasTranscurridosZ);
                            LaEstadistica.Horario = "EN HORARIO LABORAL, REGISTRO NORMAL";
                        }
                    }
                    LaListaConDiferencias.Add(LaEstadistica);
                }
                return LaListaConDiferencias;
            }
            catch (Exception e) {
                return LaListaConDiferencias;
            }
        }

        private Boolean EsDiaLaboral(DateTime ElDia) {

            List<String> LaListaDeDias = new List<string>();
            LaListaDeDias.Add("Monday");
            LaListaDeDias.Add("Tuesday");
            LaListaDeDias.Add("Wednesday");
            LaListaDeDias.Add("Thursday");
            LaListaDeDias.Add("Friday");
            Boolean condicion = false;
            foreach (var item in LaListaDeDias)
            {
                if (item == ElDia.DayOfWeek.ToString()) {
                    condicion = true;
                    return condicion;
                }
            }

            return condicion;
        }

        private List<String> ObtenerDiasNolaborales() {
            List<String> LaListaDeDias = new List<string>();
            LaListaDeDias.Add("Monday");
            LaListaDeDias.Add("Tuesday");
            return LaListaDeDias;
        }
        private TimeSpan ObtenerTiempoTranscurridoAlRegistroDelTiquete(DateTime FechaLlegada, DateTime FechaRegistro, TimeSpan HoraDeEntrada, TimeSpan HoraDeSalida, TimeSpan DiasTranscurridosN)
        {
            try {
                TimeSpan TiempoDeLlegadaAmesaJ = TimeSpan.Parse("01:00:00");
                if (DiasTranscurridosN.Days > 0) {

                    TimeSpan DiferenciaDelHoraDeRegistroX = HoraDeSalida - FechaLlegada.TimeOfDay;
                    TimeSpan JornadaLaboralP = HoraDeSalida - HoraDeEntrada;
                    String CantidadDeHorasDeDiasPasados = (JornadaLaboralP.Hours * (DiasTranscurridosN.Days - 1)).ToString() + ":" + DiasTranscurridosN.Minutes + ":" + DiasTranscurridosN.Seconds;
                    TimeSpan CantidadDeHorasTranscurridasK = TimeSpan.Parse(CantidadDeHorasDeDiasPasados);
                    TimeSpan DiferenciaDeLlegadaQ = FechaRegistro.TimeOfDay - HoraDeEntrada;


                    TiempoDeLlegadaAmesaJ = DiferenciaDelHoraDeRegistroX + CantidadDeHorasTranscurridasK + DiferenciaDeLlegadaQ;

                    return TiempoDeLlegadaAmesaJ;
                } else
                {

                    TiempoDeLlegadaAmesaJ = FechaRegistro - FechaLlegada;
                    return TiempoDeLlegadaAmesaJ;
                }
            }
            catch (Exception e) {
                return TimeSpan.Parse("2001-01-01 00:00:00");
            }
        }
    }
}
