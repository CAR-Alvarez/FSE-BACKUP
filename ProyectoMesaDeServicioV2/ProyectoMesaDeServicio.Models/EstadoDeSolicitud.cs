using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public enum EstadoDeSolicitud
    {
        Registrado = 1,
        EnProceso = 2,
        EnAtencion = 3,
        Terminado = 4,
        Solicitud_Interna=5,
        Solicitud_Externa=6,
        Anulado = 7
    }
}
