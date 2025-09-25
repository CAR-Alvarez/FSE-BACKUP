using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMesaDeServicioV2.LogicaDeNegocios
{
    public enum EstadoDeLaAsignacion
    {
        Asignada = 1,
        EnProceso =2,
        Atendiendo = 3,
        Escalado = 4,
        Desasignado = 5,
        Terminada =6,
        ReprogramarAtencion=7,
        Diferido = 8,
        Cancelado= 9,
        Visto = 10,
        EnTraslado = 11,
        EnPausa = 12

    }
}
