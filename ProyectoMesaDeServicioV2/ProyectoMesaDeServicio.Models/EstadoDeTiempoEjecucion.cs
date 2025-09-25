using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public enum EstadoDeTiempoEjecucion
    {
            FechaLlegadaSolicitud= 1,
            FechaRegistroSolicitud = 2,
            FechaAsignacion=3,
            FechaAtendiendo=4,
            FechaTerminado=5,
            FechaReprogramacion=6,
            FechaCierre=7,
            FechaDiferido=8,
            FechaCancelado=9,
            FechaReactivo=10
    }
}
