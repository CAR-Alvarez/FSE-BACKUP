using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.SignalR;

namespace ProyectoMesaDeServicioV2.UI.Hubs
{
    public class SolicitudHub : Hub
    {
        public void Solicitud(String name, String message)
        {
            Clients.All.addNewMessageToPage(name, message);
        }
    }
}