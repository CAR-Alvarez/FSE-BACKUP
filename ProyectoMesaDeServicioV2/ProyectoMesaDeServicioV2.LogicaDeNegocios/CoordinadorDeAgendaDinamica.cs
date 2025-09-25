using ProyectoMesaDeServicioV2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public class CoordinadorDeAgendaDinamica
    {
        public List<ProyectoMesaDeServicioV2.Models.AgendaDinamica> ObtenerDatosAgendaDinamica()
        {

            AccesoADatos.GestorDeAgendaDinamica ElGestorDeAgendaDinamica = new AccesoADatos.GestorDeAgendaDinamica();
            
            List<AgendaDinamica> agendaDinamicas;
            try
            {
                agendaDinamicas = ElGestorDeAgendaDinamica.ObtenerDatosAgendaDinamica();

                foreach (var item in agendaDinamicas)
                {
                    if (item.CODIGO_TECNICO != null)
                    {
                        item.Tecnicos = ElGestorDeAgendaDinamica.ObtenerDatosTecnicoByCodigoTecnico(item.CODIGO_TECNICO);
                    }
                    else {
                        item.Tecnicos = new List<ProyectoMesaDeServicioV2.Models.AgendaDinamica.Tecnico>();
                    }
                    item.EstructurasOrganizacionales = ElGestorDeAgendaDinamica.ObtenerEstructurasOrgByCodigoEstructuraOrg(item.COD_ESTRUCTURA_ORG);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            return agendaDinamicas;

        }

        public List<ProyectoMesaDeServicioV2.Models.AgendaDinamica.EstructuraOrganizacional> ObtenerEstructurasOrganizacionales()
        {

            AccesoADatos.GestorDeAgendaDinamica ElGestorDeAgendaDinamica = new AccesoADatos.GestorDeAgendaDinamica();
            _ = new List<AgendaDinamica.EstructuraOrganizacional>();
            List<AgendaDinamica.EstructuraOrganizacional> ListEstructurasOrganizacionales;
            try
            {
                ListEstructurasOrganizacionales = ElGestorDeAgendaDinamica.ObtenerEstructurasOrganizacionales();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            return ListEstructurasOrganizacionales;

        }

        public List<ProyectoMesaDeServicioV2.Models.AgendaDinamica.Tecnico> ObtenerListaTecnicos()
        {

            AccesoADatos.GestorDeAgendaDinamica ElGestorDeAgendaDinamica = new AccesoADatos.GestorDeAgendaDinamica();
            _ = new List<AgendaDinamica.Tecnico>();
            List<AgendaDinamica.Tecnico> ListTecnicos;
            try
            {
                ListTecnicos = ElGestorDeAgendaDinamica.ObtenerListaTecnicos();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            return ListTecnicos;

        }



    }
}
