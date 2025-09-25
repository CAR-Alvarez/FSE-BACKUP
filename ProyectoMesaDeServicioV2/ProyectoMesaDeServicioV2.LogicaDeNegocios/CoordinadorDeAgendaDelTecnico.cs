using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeAgendaDelTecnico
    {
        public List<Models.AgendaDelTecnico> ObtenerLaAgendaDelTecnico(int IdTecnico)
        {
            AccesoADatos.GestorDeAgendaDelTecnico ElGestorDeAgenda = new AccesoADatos.GestorDeAgendaDelTecnico();
            return ElGestorDeAgenda.ObtenerAgendaDelTecnico(IdTecnico);
        }

        public void Agregar(Models.AgendaDelTecnico LaNuevaAgendaDelTecnico)
        {
            try
            {
                AccesoADatos.GestorDeAgendaDelTecnico ElGestorDeAgenda = new AccesoADatos.GestorDeAgendaDelTecnico();
                LaNuevaAgendaDelTecnico.Estado = (int)EstadoDeLaAgenda.Asignada;
                ElGestorDeAgenda.Agregar(LaNuevaAgendaDelTecnico);
            }
            catch (Exception error)
            {
                String ElError = error.Message.ToString();

            }
        }

        public void CambiarAEstadoTerminada(int NumeroDeTiquete)
        {
            AccesoADatos.GestorDeAgendaDelTecnico ElGestorDeAgenda = new AccesoADatos.GestorDeAgendaDelTecnico();
            Models.AgendaDelTecnico LaAgendaDelTecnico = ElGestorDeAgenda.ObtenerAgendaDelTecnicoPorNumeroDeTiquete(NumeroDeTiquete);
            LaAgendaDelTecnico.Estado = (int)EstadoDeLaAgenda.Terminada;
            ElGestorDeAgenda.CambiarEstado(LaAgendaDelTecnico);

        }

        public void CambiarAEstadoEliminada(int NumeroDeTiquete,int IdTecnico)
        {
            AccesoADatos.GestorDeAgendaDelTecnico ElGestorDeAgenda = new AccesoADatos.GestorDeAgendaDelTecnico();
            Models.AgendaDelTecnico LaAgendaDelTecnico = ElGestorDeAgenda.ObtenerAgendaDelTecnicoPorNumeroDeTiqueteEIdTecnico(NumeroDeTiquete, IdTecnico);
            LaAgendaDelTecnico.Estado = (int)EstadoDeLaAgenda.Eliminada;
            ElGestorDeAgenda.CambiarEstadoEnEliminacion(LaAgendaDelTecnico);

        }

        public void ActualizarAgenda(DateTime FechaDeInicio, DateTime FechaDeFinal, int NumeroDeTiquete, int IdTecnico)
        {
            AccesoADatos.GestorDeAgendaDelTecnico ElGestorDeAgenda = new AccesoADatos.GestorDeAgendaDelTecnico();
            Models.AgendaDelTecnico LaAgendaDelTecnico = ElGestorDeAgenda.ObtenerAgendaDelTecnicoPorNumeroDeTiqueteYIdTecnico(NumeroDeTiquete,IdTecnico);
            LaAgendaDelTecnico.FechaInicio = FechaDeInicio;
            LaAgendaDelTecnico.FechaFinal = FechaDeFinal;
            ElGestorDeAgenda.ActualizarAgenda(LaAgendaDelTecnico);

        }


    }

}
