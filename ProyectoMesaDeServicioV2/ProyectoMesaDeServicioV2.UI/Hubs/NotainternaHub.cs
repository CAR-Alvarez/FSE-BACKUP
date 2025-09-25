using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.SignalR;

namespace ProyectoMesaDeServicioV2.UI.Hubs
{
    public class NotainternaHub : Hub
    {
        public void Sendnota(String Detalle, int IdTiquete, String NombreUsuario, String ApellidoUsuario, String FechaRegistro)
        {
            Detalle = Detalle.ToUpper();
            NombreUsuario = NombreUsuario.ToUpper();
            ApellidoUsuario = ApellidoUsuario.ToUpper();
                Clients.All.addNewMessageToPage(Detalle, IdTiquete, NombreUsuario, ApellidoUsuario, FechaRegistro);

        }
    }
}