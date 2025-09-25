using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.SignalR;

namespace ProyectoMesaDeServicioV2.UI.Hubs
{
    public class NotificaciondosHub : Hub
    {
        public void Sendos(String name, String message, int idcola)
        {
            ProyectoMesaDeServicioV2.LogicaDeNegocios.CoordinadorDeColas ElCoordinadorDeColas = new LogicaDeNegocios.CoordinadorDeColas();
            ProyectoMesaDeServicioV2.Models.Cola LaCola = ElCoordinadorDeColas.ObtenerColaPorId(idcola);
            String centrodecostos = LaCola.CentroDeCostos;
            Clients.All.addNewMessageToPage(name, message, centrodecostos);
        }
    }
}